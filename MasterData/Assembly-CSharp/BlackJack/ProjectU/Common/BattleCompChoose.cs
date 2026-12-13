using System;

namespace BlackJack.ProjectU.Common;

public class BattleCompChoose : BattleCompBase, IBattleCompChoose, IBattleCompBase
{
	private IBattleCompEventPipe _0024NV;

	protected Func<int, int, bool> m_chooseAction;

	public BattleCompChoose(IBattleCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		_0024NV = m_owner._0024tCd();
		return true;
	}

	public virtual bool _0024fFd(int _1, int _1, int _1)
	{
		if (!m_chooseAction(_1, _1))
		{
			return false;
		}
		if (_1 == 0)
		{
			BattleEventChooseDialogConfirm battleEventChooseDialogConfirm = new BattleEventChooseDialogConfirm(_1);
			_0024gyA(battleEventChooseDialogConfirm);
		}
		m_chooseAction = null;
		return true;
	}

	public void _0024FFd()
	{
		m_chooseAction = null;
	}

	public bool _0024gFd()
	{
		return m_chooseAction != null;
	}

	public bool _0024GFd(Func<int, int, bool> _1)
	{
		if (m_chooseAction == null)
		{
			m_chooseAction = _1;
			return true;
		}
		return false;
	}
}
