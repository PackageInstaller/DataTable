using System;

namespace BlackJack.ProjectU.Common;

public class BattleCompChoose : BattleCompBase, IBattleCompChoose, IBattleCompBase
{
	private IBattleCompEventPipe _0024KV;

	protected Func<int, int, bool> m_chooseAction;

	public BattleCompChoose(IBattleCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		_0024KV = m_owner._0024ryC();
		return true;
	}

	public virtual bool _0024dbd(int _1, int _1, int _1)
	{
		if (!m_chooseAction(_1, _1))
		{
			return false;
		}
		if (_1 == 0)
		{
			BattleEventChooseDialogConfirm battleEventChooseDialogConfirm = new BattleEventChooseDialogConfirm(_1);
			_0024EyA(battleEventChooseDialogConfirm);
		}
		m_chooseAction = null;
		return true;
	}

	public void _0024Dbd()
	{
		m_chooseAction = null;
	}

	public bool _0024ebd()
	{
		return m_chooseAction != null;
	}

	public bool _0024Ebd(Func<int, int, bool> _1)
	{
		if (m_chooseAction == null)
		{
			m_chooseAction = _1;
			return true;
		}
		return false;
	}
}
