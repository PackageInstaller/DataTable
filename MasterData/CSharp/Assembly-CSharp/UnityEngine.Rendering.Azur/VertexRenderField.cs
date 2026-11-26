namespace UnityEngine.Rendering.Azur;

[ExecuteInEditMode]
public class VertexRenderField : RenderField
{
	private WeatherVertexElement m_weatherElement;

	private EWeatherGroup m_oldGroupType;

	protected override void OnEnable()
	{
		base.OnEnable();
		if (m_weatherElement != null)
		{
			m_weatherElement.UnRegisterField(this);
			m_weatherElement = null;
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
	}

	public override void InternalUpdate(float deltaTime)
	{
		if (m_oldGroupType != groupType && m_weatherElement != null)
		{
			m_weatherElement.UnRegisterField(this);
			m_weatherElement = null;
		}
		if (m_weatherElement == null && RealWeatherController.TryGetModuleByType<WeatherVertexElement>(out m_weatherElement))
		{
			m_weatherElement.RegisterField(this);
		}
		base.InternalUpdate(deltaTime);
	}
}
