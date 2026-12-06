using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.PlayerModule;
using UnityEngine;
using UnityEngine.Rendering;

public class EasyCameraSchema : MonoBehaviour
{
	[Header("静态")]
	public bool stat;

	[Header("镜头旋转灵敏度")]
	public float rotateRatio = 0.1f;

	[Header("镜头旋转角度")]
	public float rotateRangeH = 60f;

	[Header("镜头滑动速度")]
	public float swipeSpeed = 2f;

	[Header("镜头滑动矫正")]
	public float swipeRatio = 0.1f;

	[Header("锚点范围")]
	public List<Vector3> anchors = new List<Vector3>();

	[Header("矫正速度")]
	public float fixRatio = 0.1f;

	[Header("[配置摄像机fov]")]
	public float cameraFov;

	[Header("[配置摄像机近远端]")]
	public Vector2 cameraNearAndFar;

	[Header("[配置光照旋转]")]
	public Vector3 lightRotate;

	[Header("[配置光照颜色]")]
	public Color colorLight = Color.white;

	[Header("[配置光照强度]")]
	public float colorIntensity;

	[Header("[配置后效]")]
	public VolumeProfile volumeProfile;

	[Header("展示位")]
	public ShowScene[] showScenes = new ShowScene[0];

	private Vector3 _basePos = Vector3.zero;

	private Vector3 _baseRot = Vector3.zero;

	private Vector3 _followAnchor = Vector3.back;

	private int _id;

	public Vector3 Position => transform.position;

	public Quaternion Rotation => transform.rotation;

	public int ID => _id;

	public void Init(int id)
	{
		_id = id;
		_basePos = transform.position;
		_baseRot = transform.forward;
		_followAnchor = Vector3.back;
		Camera component = gameObject.GetComponent<Camera>();
		if (component != null)
		{
			component.enabled = false;
		}
	}

	public void Reset()
	{
		transform.position = _basePos;
		transform.forward = _baseRot;
	}

	public void Set(Vector3 pos, Quaternion rot)
	{
		transform.position = pos;
		transform.rotation = rot;
	}

	public bool IsContains(ShowScene scene)
	{
		bool result = false;
		if (showScenes != null && showScenes.Length != 0)
		{
			for (int i = 0; i < showScenes.Length; i++)
			{
				if (scene == showScenes[i])
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public void AssignCameraSetting(Camera target)
	{
		if (!(target == null))
		{
			target.transform.position = transform.position;
			target.transform.rotation = transform.rotation;
			target.fieldOfView = cameraFov;
			target.nearClipPlane = cameraNearAndFar.x;
			target.farClipPlane = cameraNearAndFar.y;
		}
	}

	public void AssignLightSetting()
	{
		if (MonoSingleton<WorldSceneMgr>.Valid() && MonoSingleton<WorldSceneMgr>.Get().CurrentWorldCharacterLight != null)
		{
			Light currentWorldCharacterLight = MonoSingleton<WorldSceneMgr>.Get().CurrentWorldCharacterLight;
			currentWorldCharacterLight.transform.eulerAngles = lightRotate;
			currentWorldCharacterLight.color = colorLight;
			currentWorldCharacterLight.intensity = colorIntensity;
		}
	}

	public void AssignPostProfile()
	{
		if (volumeProfile != null && MonoSingleton<WorldSceneMgr>.Valid() && MonoSingleton<WorldSceneMgr>.Get().CurrentWorldRenderVolume != null)
		{
			MonoSingleton<WorldSceneMgr>.Get().CurrentWorldRenderVolume.profile = volumeProfile;
		}
	}

	public void SetPosition(Vector3 pos)
	{
		transform.position = pos;
	}

	public void SetRotation(Vector3 axis, float angle)
	{
		_ = 0f;
		if (Mathf.Abs(Vector3.SignedAngle(_baseRot, transform.forward, transform.up) + angle * rotateRatio) <= rotateRangeH)
		{
			transform.Rotate(axis, angle * rotateRatio);
		}
	}

	public void SetSwipeRotation(Vector3 axis, float angle)
	{
		int num = ((angle > 0f) ? 1 : (-1));
		if (Mathf.Abs(Vector3.SignedAngle(_baseRot, transform.forward, transform.up) + (float)num * rotateRatio) <= rotateRangeH)
		{
			if (_followAnchor != Vector3.back)
			{
				float num2 = _followAnchor.y - ConvertAngle(transform.eulerAngles.y);
				if (Mathf.Abs(num2) > 0.001f)
				{
					num2 = Mathf.Lerp(0f, num2, swipeRatio);
					transform.Rotate(axis, num2);
				}
				else
				{
					transform.Rotate(axis, num2);
					Singleton<SignalManager>.Get()?.Find<Signal_Touch_SwipeEnd>()?.Invoke();
				}
			}
			else if (swipeSpeed == 0f)
			{
				Singleton<SignalManager>.Get()?.Find<Signal_Touch_SwipeEnd>()?.Invoke();
			}
			else
			{
				transform.Rotate(axis, (float)num * swipeSpeed);
			}
		}
		else
		{
			Singleton<SignalManager>.Get()?.Find<Signal_Touch_SwipeEnd>()?.Invoke();
		}
	}

	public bool Lerp()
	{
		if (fixRatio == 0f)
		{
			return false;
		}
		float num = CheckNearestAnchorAngle();
		if (Mathf.Abs(num) <= 0.001f)
		{
			transform.Rotate(Vector3.up, num);
			return false;
		}
		float angle = Mathf.Lerp(0f, num, fixRatio);
		transform.Rotate(Vector3.up, angle);
		return true;
	}

	public void SetFollowAnchor(int sign)
	{
		if (sign == 0 || anchors == null || anchors.Count <= 0)
		{
			return;
		}
		float num = 0f;
		float f = float.MaxValue;
		for (int i = 0; i < anchors.Count; i++)
		{
			num = anchors.get_Item(i).y - ConvertAngle(transform.eulerAngles.y);
			if (num < -180f)
			{
				num += 360f;
			}
			else if (num > 180f)
			{
				num -= 360f;
			}
			if (!(num * (float)sign <= 0f) && Mathf.Abs(num) < Mathf.Abs(f))
			{
				f = num;
				_followAnchor = anchors.get_Item(i);
			}
		}
	}

	private float CheckNearestAnchorAngle()
	{
		if (anchors == null || anchors.Count == 0)
		{
			return 0f;
		}
		float num = 0f;
		float num2 = 360f;
		for (int i = 0; i < anchors.Count; i++)
		{
			num = anchors.get_Item(i).y - ConvertAngle(transform.eulerAngles.y);
			if (Mathf.Abs(num) < Mathf.Abs(num2))
			{
				num2 = num;
			}
		}
		return num2;
	}

	private float ConvertAngle(float angle)
	{
		if (angle < -180f)
		{
			angle += 360f;
		}
		else if (angle > 180f)
		{
			angle -= 360f;
		}
		return angle;
	}
}
