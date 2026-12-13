using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class OperationalActivityDataContainer : OperationalActivityDataContainerBase, IOperationalActivityDataContainer, IOperationalActivityDataContainerBase
{
	protected OperationalActivityDataSection m_ds;

	public virtual void _0024vZd(OperationalActivityDataSection _1)
	{
		base._0024Exe(_1);
		m_ds = _1;
	}
}
