using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class BattleCompEventDispatcher4CTriditionalStyle : BattleCompEventDispatcher
{
	private BattleCompSceneActionHandler4CTriditionalStyle _0024DU;

	public BattleCompEventDispatcher4CTriditionalStyle(IBattleCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		_0024DU = m_owner._0024TyC() as BattleCompSceneActionHandler4CTriditionalStyle;
		if (_0024DU == null)
		{
			return false;
		}
		return true;
	}

	protected void _0024MUA(int _1, List<int> _1)
	{
		foreach (IBattleEventListener listener in m_listenerList)
		{
			listener.OnPopSelectBuf(_1, _1);
		}
	}
}
