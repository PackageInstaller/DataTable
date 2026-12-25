using System.Collections.Generic;

namespace BlackJack.ConfigData;

public class BufActiveCondTypeAttentionInfoHelper
{
	public static readonly BufActiveCondTypeAttentionInfoHelper Instance = new BufActiveCondTypeAttentionInfoHelper();

	private Dictionary<BufFuncType, List<ActorBufActiveCondType>> m_funcType2ActiveCondTypes = new Dictionary<BufFuncType, List<ActorBufActiveCondType>>(EqualityComparerConfigData.m_bufFuncTypeComparer);

	public bool IsAttentionActiveCond(BufFuncType p1, ActorBufActiveCondType p2)
	{
		if (p2 == ActorBufActiveCondType.ActorBufActiveCondType_CondOrCombine || p2 == ActorBufActiveCondType.ActorBufActiveCondType_CondAndCombine)
		{
			return true;
		}
		if (!m_funcType2ActiveCondTypes.ContainsKey(p1))
		{
			return false;
		}
		return m_funcType2ActiveCondTypes.get_Item(p1).Contains(p2);
	}
}
