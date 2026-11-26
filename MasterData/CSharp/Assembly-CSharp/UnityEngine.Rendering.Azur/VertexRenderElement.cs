namespace UnityEngine.Rendering.Azur;

[ExecuteInEditMode]
public class VertexRenderElement : RenderElement
{
	private WeatherVertexElement m_weatherElement;

	private EWeatherGroup m_oldGroupType;

	protected override void OnEnable()
	{
		base.OnEnable();
		if (m_weatherElement != null)
		{
			m_weatherElement.UnRegisterElement(this);
			m_weatherElement = null;
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		if (m_weatherElement != null)
		{
			m_weatherElement.UnRegisterElement(this);
			m_weatherElement = null;
		}
	}

	protected override void InternalUpdateTick()
	{
		if (m_oldGroupType != groupType && m_weatherElement != null)
		{
			m_weatherElement.UnRegisterElement(this);
			m_weatherElement = null;
		}
		if (m_weatherElement == null && RealWeatherController.TryGetModuleByType<WeatherVertexElement>(out m_weatherElement))
		{
			m_weatherElement.RegisterElement(this);
		}
		base.InternalUpdateTick();
	}

	protected override bool CheckDirty()
	{
		if (m_oldGroupType == groupType && !(m_weatherElement == null))
		{
			return base.CheckDirty();
		}
		return true;
	}

	protected override void SyncDirtySnapshot()
	{
		base.SyncDirtySnapshot();
		m_oldGroupType = groupType;
	}
}
