using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompEventDispatcher4CTriditionalStyle : BattleCompEventDispatcher
{
	private BattleCompSceneActionHandler4CTriditionalStyle _0024hU;

	public BattleCompEventDispatcher4CTriditionalStyle(IBattleCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		_0024hU = m_owner._0024VCd() as BattleCompSceneActionHandler4CTriditionalStyle;
		if (_0024hU == null)
		{
			return false;
		}
		return true;
	}

	protected void _0024oUA(int _1, List<int> _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnPopSelectBuf(_1, _1);
		}
	}
}
