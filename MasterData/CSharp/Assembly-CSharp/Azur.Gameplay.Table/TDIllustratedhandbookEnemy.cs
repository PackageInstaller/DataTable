using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDIllustratedhandbookEnemy
{
	public int rowOffset;

	public int id => TDBaseTable<TDIllustratedhandbookEnemyTable, TDIllustratedhandbookEnemy, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("illustratedhandbook_enemy", TDBaseTable<TDIllustratedhandbookEnemyTable, TDIllustratedhandbookEnemy, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("illustratedhandbook_enemy", TDBaseTable<TDIllustratedhandbookEnemyTable, TDIllustratedhandbookEnemy, int>.GetInstance().GetVString(rowOffset, 2));

	public int unitId => TDBaseTable<TDIllustratedhandbookEnemyTable, TDIllustratedhandbookEnemy, int>.GetInstance().GetInt(rowOffset, 3);

	public int handbookenemytype => TDBaseTable<TDIllustratedhandbookEnemyTable, TDIllustratedhandbookEnemy, int>.GetInstance().GetInt(rowOffset, 4);

	public int handbookenemyScale => TDBaseTable<TDIllustratedhandbookEnemyTable, TDIllustratedhandbookEnemy, int>.GetInstance().GetInt(rowOffset, 5);

	public string handbookenemyPositionOffset => TDBaseTable<TDIllustratedhandbookEnemyTable, TDIllustratedhandbookEnemy, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString handbookenemyPositionOffsetVStr => TDBaseTable<TDIllustratedhandbookEnemyTable, TDIllustratedhandbookEnemy, int>.GetInstance().GetVString(rowOffset, 6);

	public string handbookenemyRotation => TDBaseTable<TDIllustratedhandbookEnemyTable, TDIllustratedhandbookEnemy, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString handbookenemyRotationVStr => TDBaseTable<TDIllustratedhandbookEnemyTable, TDIllustratedhandbookEnemy, int>.GetInstance().GetVString(rowOffset, 7);

	public static bool operator ==(TDIllustratedhandbookEnemy left, TDIllustratedhandbookEnemy right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDIllustratedhandbookEnemy left, TDIllustratedhandbookEnemy right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDIllustratedhandbookEnemy? left, TDIllustratedhandbookEnemy? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDIllustratedhandbookEnemy? left, TDIllustratedhandbookEnemy? right)
	{
		return !(left == right);
	}
}
