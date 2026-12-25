namespace BlackJack.ProjectU.Common;

public class BattleCompFight4MajorBattleField(IBattleCompOwner p1, uint p2) : BattleCompFight4PVE(p1, p2)
{
	private int _0024ht = -1;

	public override void _0024lVC(BattleEvent p1)
	{
		base._0024lVC(p1);
		switch (p1._0024bzA())
		{
		case BattleEventType.BattleEventType_OnBattleTurnEnd:
			if (_0024ht != _0024jad())
			{
				_0024ht = _0024jad();
				((Battle4MajorBattleField)m_owner)._0024xzA(_0024ht + 1, p2: true);
			}
			break;
		case BattleEventType.BattleEventType_OnWin:
			if (_0024jad() == 0 && _0024ht != 0)
			{
				_0024ht = 0;
				((Battle4MajorBattleField)m_owner)._0024xzA(1, p2: false);
			}
			break;
		}
	}
}
