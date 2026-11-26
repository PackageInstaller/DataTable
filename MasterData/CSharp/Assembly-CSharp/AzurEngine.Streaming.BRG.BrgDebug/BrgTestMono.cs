using AzurEngine.Internal.BRG;
using AzurEngine.Streaming.BRG.FillAll;
using UnityEngine;

namespace AzurEngine.Streaming.BRG.BrgDebug;

[ExecuteInEditMode]
public class BrgTestMono : MonoBehaviour
{
	public RunMode runmode = RunMode.DebugWithAssetsPath;

	public string sceneName = "unity_forestfield_art";

	public bool isMobile;

	public bool useShadowProxy;

	private BrgManager _manager;

	[Header("Camera Patrol (HLOD/BRG 切换测试)")]
	public Camera targetCamera;

	public float moveSpeed = 50f;

	public Vector2 rectMin = new Vector2(-500f, -500f);

	public Vector2 rectMax = new Vector2(500f, 500f);

	private bool _isPatrolling;

	private float _lockedY;

	private int _edgeIdx;

	public void OnEnable()
	{
	}

	public void OnValidate()
	{
		Singleton<BrgManager>.Get().UseShadowProxy(useShadowProxy);
	}

	public void Enable()
	{
		if (Application.isPlaying && runmode == RunMode.DebugWithAssets)
		{
			Debug.LogError("Cannot use RunMode.DebugWithAssets in play mode.");
		}
		else if (!Application.isPlaying && runmode != RunMode.DebugWithAssets)
		{
			Debug.LogError("Only RunMode.DebugWithAssets is allowed in edit mode.");
		}
		else
		{
			Singleton<BrgManager>.Get().Init(sceneName, runmode, isMobile);
		}
	}

	private void Update()
	{
		Singleton<BrgManager>.Get().Update();
		UpdateCameraPatrol();
	}

	public void StartCameraMove()
	{
		if (targetCamera == null)
		{
			targetCamera = Camera.main;
		}
		if (targetCamera == null)
		{
			Debug.LogError("[BrgTestMono] StartCameraMove failed: targetCamera is null and Camera.main not found.");
			return;
		}
		if (rectMin.x >= rectMax.x || rectMin.y >= rectMax.y)
		{
			Debug.LogError("[BrgTestMono] StartCameraMove failed: rectMin must be less than rectMax.");
			return;
		}
		_lockedY = targetCamera.transform.position.y;
		targetCamera.transform.position = new Vector3(rectMin.x, _lockedY, rectMin.y);
		_edgeIdx = 0;
		_isPatrolling = true;
	}

	public void StopCameraMove()
	{
		_isPatrolling = false;
	}

	private void UpdateCameraPatrol()
	{
		if (!_isPatrolling || targetCamera == null)
		{
			return;
		}
		float num = moveSpeed * Time.deltaTime;
		if (num <= 0f)
		{
			return;
		}
		Vector3 vector = targetCamera.transform.position;
		vector.y = _lockedY;
		int num2 = 8;
		while (num > 0f && num2-- > 0)
		{
			Vector3 vector2 = _edgeIdx switch
			{
				0 => new Vector3(rectMax.x, _lockedY, rectMin.y), 
				1 => new Vector3(rectMax.x, _lockedY, rectMax.y), 
				2 => new Vector3(rectMin.x, _lockedY, rectMax.y), 
				_ => new Vector3(rectMin.x, _lockedY, rectMin.y), 
			};
			Vector3 vector3 = vector2 - vector;
			float magnitude = vector3.magnitude;
			if (magnitude <= num)
			{
				vector = vector2;
				num -= magnitude;
				_edgeIdx = (_edgeIdx + 1) & 3;
			}
			else
			{
				vector += vector3 * (num / magnitude);
				num = 0f;
			}
		}
		targetCamera.transform.position = vector;
	}

	private void LateUpdate()
	{
		Singleton<BrgManager>.Get().LateUpdate();
	}

	public void Disable()
	{
		Singleton<BrgManager>.Get().Reset();
	}

	private void OnDisable()
	{
	}
}
