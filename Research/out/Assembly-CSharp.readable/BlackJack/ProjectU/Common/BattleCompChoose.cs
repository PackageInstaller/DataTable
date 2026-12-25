using System;

namespace BlackJack.ProjectU.Common;

public class BattleCompChoose : BattleCompBase, IBattleCompChoose, IBattleCompBase
{
	private IBattleCompEventPipe _0024ew;

	protected Func<int, int, bool> m_chooseAction;

	public BattleCompChoose(IBattleCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		_0024ew = m_owner._0024vDd();
		return true;
	}

	public virtual bool _0024hGd(int p1, int p2, int p3)
	{
		if (!m_chooseAction(p1, p2))
		{
			return false;
		}
		if (p3 == 0)
		{
			BattleEventChooseDialogConfirm p4 = new BattleEventChooseDialogConfirm(p2);
			_0024aYA(p4);
		}
		m_chooseAction = null;
		return true;
	}

	public void _0024HGd()
	{
		m_chooseAction = null;
	}

	public bool _0024iGd()
	{
		return m_chooseAction != null;
	}

	public bool _0024IGd(Func<int, int, bool> p1)
	{
		if (m_chooseAction == null)
		{
			m_chooseAction = p1;
			return true;
		}
		return false;
	}
}
