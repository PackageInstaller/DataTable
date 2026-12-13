namespace BlackJack.ProjectU.UI;

public abstract class TaiWuMapComponentBase
{
	private TaiWuMapLayerBase m_owner;

	protected TaiWuMapLayerBase Owner => m_owner;

	public virtual void Init(TaiWuMapLayerBase _1)
	{
		m_owner = _1;
	}

	public virtual void Clear()
	{
	}
}
