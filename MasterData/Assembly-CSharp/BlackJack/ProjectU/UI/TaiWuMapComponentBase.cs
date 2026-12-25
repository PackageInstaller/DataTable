namespace BlackJack.ProjectU.UI;

public abstract class TaiWuMapComponentBase
{
	private TaiWuMapLayerBase m_owner;

	protected TaiWuMapLayerBase Owner => m_owner;

	public virtual void Init(TaiWuMapLayerBase p1)
	{
		m_owner = p1;
	}

	public virtual void Clear()
	{
	}
}
