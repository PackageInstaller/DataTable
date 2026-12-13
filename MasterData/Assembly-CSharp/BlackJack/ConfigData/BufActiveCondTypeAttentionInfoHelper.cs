using System.Collections.Generic;

namespace BlackJack.ConfigData;

public class BufActiveCondTypeAttentionInfoHelper
{
	public static readonly BufActiveCondTypeAttentionInfoHelper Instance = new BufActiveCondTypeAttentionInfoHelper();

	private Dictionary<BufFuncType, List<ActorBufActiveCondType>> m_funcType2ActiveCondTypes = new Dictionary<BufFuncType, List<ActorBufActiveCondType>>(EqualityComparerConfigData.m_bufFuncTypeComparer);

	public bool IsAttentionActiveCond(BufFuncType _1, ActorBufActiveCondType _1)
	{
		if (_1 == ActorBufActiveCondType.ActorBufActiveCondType_CondOrCombine || _1 == ActorBufActiveCondType.ActorBufActiveCondType_CondAndCombine)
		{
			return true;
		}
		if (!m_funcType2ActiveCondTypes.ContainsKey(_1))
		{
			return false;
		}
		return m_funcType2ActiveCondTypes.get_Item(_1).Contains(_1);
	}
}
