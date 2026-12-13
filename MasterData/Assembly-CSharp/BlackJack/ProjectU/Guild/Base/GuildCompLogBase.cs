using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildCompLogBase : GuildCompBase, IGuildCompLogBase, IGuildCompBase, IGuildLogBase
{
	protected readonly IGuildLogDataContainerBase m_dcBase;

	protected IGuildCompEventPipeBase m_compEventPipeBase;

	protected IGuildCompBasicBase m_compBasicBase;

	protected GuildCompLogBase(IGuildCompOwner _1, IGuildLogDataContainerBase _1)
		: base(_1)
	{
		m_dcBase = _1;
	}

	public override bool PostInit()
	{
		if (!base.PostInit())
		{
			return false;
		}
		m_compEventPipeBase = _0024DG()._0024NXc();
		m_compBasicBase = _0024DG()._0024lXc();
		return true;
	}

	public IEnumerable<GuildLogInfo> _0024fxc()
	{
		return m_dcBase._0024DYc();
	}
}
