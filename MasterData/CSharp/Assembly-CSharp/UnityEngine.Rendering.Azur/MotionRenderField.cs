using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;

namespace UnityEngine.Rendering.Azur;

[ExecuteInEditMode]
public class MotionRenderField : RenderField
{
	public enum FOLLOW_MODE
	{
		LOOK_AT_NODE,
		CAMERA_NODE
	}

	public GameObject m_Target;

	public FOLLOW_MODE m_FollowMode;

	public Vector3 offset = new Vector3(0f, 0f, 0f);

	private WeatherMotionElement m_weatherElement;

	private EWeatherGroup m_oldGroupType;

	protected override void OnEnable()
	{
		base.OnEnable();
		if (m_weatherElement == null && RealWeatherController.TryGetModuleByType<WeatherMotionElement>(out m_weatherElement))
		{
			m_weatherElement.RegisterField(this);
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		if (m_weatherElement != null)
		{
			m_weatherElement.UnRegisterField(this);
			m_weatherElement = null;
		}
		m_Target = null;
	}

	public override void InternalUpdate(float deltaTime)
	{
		if (m_oldGroupType != groupType && m_weatherElement != null)
		{
			m_weatherElement.UnRegisterField(this);
			m_weatherElement = null;
		}
		if (m_weatherElement == null && RealWeatherController.TryGetModuleByType<WeatherMotionElement>(out m_weatherElement))
		{
			m_weatherElement.RegisterField(this);
		}
		bool flag = AzurWorld.StoryMgr?.IsPlaying ?? false;
		bool flag2 = m_FollowMode == FOLLOW_MODE.LOOK_AT_NODE && !flag;
		if (flag2)
		{
			m_Target = CameraManager.GetLookAtNode();
		}
		else
		{
			m_Target = ((CameraManager.mainCamera != null) ? CameraManager.mainCamera.gameObject : Camera.main?.gameObject);
		}
		if (m_Target != null)
		{
			transform.position = m_Target.transform.position + offset;
			if (!flag2)
			{
				transform.position += m_Target.transform.forward * 3f;
			}
		}
		base.InternalUpdate(deltaTime);
	}
}
