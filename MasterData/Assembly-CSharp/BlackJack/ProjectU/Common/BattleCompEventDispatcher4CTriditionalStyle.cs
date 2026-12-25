using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompEventDispatcher4CTriditionalStyle : BattleCompEventDispatcher
{
	private BattleCompSceneActionHandler4CTriditionalStyle _0024SU;

	public BattleCompEventDispatcher4CTriditionalStyle(IBattleCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		_0024SU = m_owner._0024XDd() as BattleCompSceneActionHandler4CTriditionalStyle;
		if (_0024SU == null)
		{
			return false;
		}
		return true;
	}

	protected void _0024ivA(int p1, List<int> p2)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnPopSelectBuf(p1, p2);
		}
	}
}
