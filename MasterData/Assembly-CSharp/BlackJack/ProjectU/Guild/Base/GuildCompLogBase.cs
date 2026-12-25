using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildCompLogBase : GuildCompBase, IGuildCompLogBase, IGuildCompBase, IGuildLogBase
{
	protected readonly IGuildLogDataContainerBase m_dcBase;

	protected IGuildCompEventPipeBase m_compEventPipeBase;

	protected IGuildCompBasicBase m_compBasicBase;

	protected GuildCompLogBase(IGuildCompOwner p1, IGuildLogDataContainerBase p2)
		: base(p1)
	{
		m_dcBase = p2;
	}

	public override bool PostInit()
	{
		if (!base.PostInit())
		{
			return false;
		}
		m_compEventPipeBase = _0024eG()._0024EdC();
		m_compBasicBase = _0024eG()._0024cdC();
		return true;
	}

	public IEnumerable<GuildLogInfo> _0024wcC()
	{
		return m_dcBase._0024UDC();
	}
}
