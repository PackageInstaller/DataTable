using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDTutorialActivity
{
	public int rowOffset;

	public int id => TDBaseTable<TDTutorialActivityTable, TDTutorialActivity, int>.GetInstance().GetInt(rowOffset, 0);

	public int tutorialTypeId => TDBaseTable<TDTutorialActivityTable, TDTutorialActivity, int>.GetInstance().GetInt(rowOffset, 1);

	public bool isDefault => TDBaseTable<TDTutorialActivityTable, TDTutorialActivity, int>.GetInstance().GetBool(rowOffset, 2);

	public LangString tutorialName => Singleton<TableMgr>.Instance.GetLangStr("tutorial_activity", TDBaseTable<TDTutorialActivityTable, TDTutorialActivity, int>.GetInstance().GetVString(rowOffset, 3));

	public List<int> guidePicId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDTutorialActivityTable, TDTutorialActivity, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDTutorialActivity left, TDTutorialActivity right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTutorialActivity left, TDTutorialActivity right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTutorialActivity? left, TDTutorialActivity? right)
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

	public static bool operator !=(TDTutorialActivity? left, TDTutorialActivity? right)
	{
		return !(left == right);
	}
}
