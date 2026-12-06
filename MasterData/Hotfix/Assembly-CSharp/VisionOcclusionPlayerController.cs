using UnityEngine;

public class VisionOcclusionPlayerController : MonoBehaviour
{
	[Tooltip("角色移动速度")]
	[Header("移动设置")]
	public float moveSpeed = 5f;

	[Header("自定义移动轴")]
	[Tooltip("纵向移动轴，比如(0,0,1)表示W/S沿世界Z轴移动")]
	public Vector3 axisForward = Vector3.forward;

	[Tooltip("横向移动轴，比如(1,0,0)表示A/D沿世界X轴移动")]
	public Vector3 axisRight = Vector3.right;

	[Tooltip("用于鼠标射线检测的地面高度")]
	[Header("朝向设置")]
	public float groundY;

	private float DBOMODNHHCD;

	private float JDABACIHBBP;

	private Camera FDNDJLBEJCG;

	private void FPBOBFLGMOB()
	{
		if (FDNDJLBEJCG == null)
		{
			return;
		}
		Ray ray = FDNDJLBEJCG.ScreenPointToRay(Input.mousePosition);
		float y = ray.direction.y;
		if (Mathf.Abs(y) < 0.0001f)
		{
			return;
		}
		float num = (groundY - ray.origin.y) / y;
		if (!(num < 0f))
		{
			Vector3 forward = ray.origin + ray.direction * num - transform.position;
			forward.y = 0f;
			if (!(forward.sqrMagnitude < 0.0001f))
			{
				transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
			}
		}
	}

	private void Awake()
	{
		FDNDJLBEJCG = Camera.main;
	}

	private void PFLAILEGOKN()
	{
		Vector3 vector = axisForward;
		Vector3 vector2 = axisRight;
		vector.y = 0f;
		vector2.y = 0f;
		if (vector.sqrMagnitude > 0.0001f)
		{
			vector.Normalize();
		}
		if (vector2.sqrMagnitude > 0.0001f)
		{
			vector2.Normalize();
		}
		Vector3 vector3 = vector * JDABACIHBBP + vector2 * DBOMODNHHCD;
		if (vector3.sqrMagnitude > 1f)
		{
			vector3.Normalize();
		}
		transform.position += vector3 * moveSpeed * Time.deltaTime;
	}

	private void GEEKBAODEAM()
	{
		DBOMODNHHCD = Input.GetAxisRaw("Horizontal");
		JDABACIHBBP = Input.GetAxisRaw("Vertical");
	}

	private void Update()
	{
		GEEKBAODEAM();
		PFLAILEGOKN();
		FPBOBFLGMOB();
	}
}
