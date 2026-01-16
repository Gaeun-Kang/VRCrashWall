using Meta.XR.MRUtilityKit;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class Rinaboard : MonoBehaviour
{
    [SerializeField] private Transform Player;
    [SerializeField] private Transform controllerTransform;

    [Header("Gun")]
    [SerializeField] private Vector3 SpawnPosition;
    private Vector3 CurrentPosition;
    public GameObject RinaBoard;
    public GameObject SpawnedBoard;

    [Header("Beam")]
    public GameObject hitImpactPrefab;
    public LayerMask layerMask;
    public OVRInput.RawButton AttackButton;
    public LineRenderer BeamPrefab;
    [SerializeField] private float maxBeamDis = 2;
     private float BeamTime = 0.2f;
    public Transform BeamPoint;
    public UnityEvent<GameObject> OnBeamHit;

    [Header("move")]
    [SerializeField] private float speed = 2.0f;
    [SerializeField] private float height = 0.2f;
    [SerializeField] private float rotationSpeed = 5f;




    void Awake()
    {
        //player 기준으로 Z축 위치에 Gun 객체 생성하기 
        SpawnPosition = Player.position;
        SpawnPosition.y += 0.5f;
        SpawnPosition.z += 0.3f;

        SpawnedBoard = Instantiate(RinaBoard, SpawnPosition, Quaternion.identity);
        CurrentPosition = SpawnedBoard.transform.position;
    }

    void Start()
    {
        if (BeamPoint == null)
        {
            BeamPoint = SpawnedBoard.transform.Find("BeamShootPoint");
        }
    }

    private void Update()
    {
        move();

        if ((OVRInput.GetDown(OVRInput.RawButton.LHandTrigger) ||
               OVRInput.GetDown(OVRInput.RawButton.RHandTrigger))) 
        {
        
            RayAttack();
        }
        
    }

    private void move()
    {
        //Move Vector3.up
        float moveY = Mathf.Sin(Time.time * speed) * height;
        SpawnedBoard.transform.position = CurrentPosition + Vector3.up * moveY;
        
        //Rotation
        Vector3 forwardDir = controllerTransform.forward;
        Quaternion BoardRotation = Quaternion.LookRotation(forwardDir);
        SpawnedBoard.transform.rotation = Quaternion.Slerp(BoardRotation, BoardRotation, Time.deltaTime * rotationSpeed);
    }

    public void RayAttack()
    {
        //Beam Instantiate
        LineRenderer Beam = Instantiate(BeamPrefab);
        Beam.positionCount = 2;
        Beam.SetPosition(0, BeamPoint.position);
        Vector3 endPoint = Vector3.zero;

        //Ray
        Ray ray = new Ray(BeamPoint.position, BeamPoint.forward);
        bool IsHit = Physics.Raycast(ray, out RaycastHit hit, maxBeamDis, layerMask);
     

        if (IsHit)
        {
            endPoint = hit.point;

            Quaternion rayImpactRotation = Quaternion.LookRotation(-hit.normal);
            GameObject hitImpact = Instantiate(hitImpactPrefab, hit.point, rayImpactRotation);
            OnBeamHit?.Invoke(hit.collider.gameObject);
            Destroy(hitImpact, BeamTime);
        }
        else
        {
            endPoint = BeamPoint.position + BeamPoint.forward * maxBeamDis;
            
        }

        //Beam Destroy
        Beam.SetPosition(1, endPoint);
        Destroy(Beam.gameObject, BeamTime);
    }
}
