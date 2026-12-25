using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class OperationalActivityDataContainer : OperationalActivityDataContainerBase, IOperationalActivityDataContainer, IOperationalActivityDataContainerBase
{
	protected OperationalActivityDataSection m_ds;

	public virtual void _0024UFD(OperationalActivityDataSection p1)
	{
		base._0024DfE(p1);
		m_ds = p1;
	}
}
