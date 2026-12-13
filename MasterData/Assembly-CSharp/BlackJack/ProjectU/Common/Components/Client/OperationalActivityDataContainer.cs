using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class OperationalActivityDataContainer : OperationalActivityDataContainerBase, IOperationalActivityDataContainer, IOperationalActivityDataContainerBase
{
	protected OperationalActivityDataSection m_ds;

	public virtual void _0024SED(OperationalActivityDataSection _1)
	{
		base._0024nDE(_1);
		m_ds = _1;
	}
}
