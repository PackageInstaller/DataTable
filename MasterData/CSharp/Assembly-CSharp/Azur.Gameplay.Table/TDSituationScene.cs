using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDSituationScene
{
	public int rowOffset;

	public int id => TDBaseTable<TDSituationSceneTable, TDSituationScene, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString scenesName => Singleton<TableMgr>.Instance.GetLangStr("situation_scene", TDBaseTable<TDSituationSceneTable, TDSituationScene, int>.GetInstance().GetVString(rowOffset, 1));

	public string sceneResource => TDBaseTable<TDSituationSceneTable, TDSituationScene, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString sceneResourceVStr => TDBaseTable<TDSituationSceneTable, TDSituationScene, int>.GetInstance().GetVString(rowOffset, 2);

	public string[] sceneIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDSituationSceneTable, TDSituationScene, int>.GetInstance().GetVString(rowOffset, 3));

	public string unlock => TDBaseTable<TDSituationSceneTable, TDSituationScene, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString unlockVStr => TDBaseTable<TDSituationSceneTable, TDSituationScene, int>.GetInstance().GetVString(rowOffset, 4);

	public static bool operator ==(TDSituationScene left, TDSituationScene right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSituationScene left, TDSituationScene right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSituationScene? left, TDSituationScene? right)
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

	public static bool operator !=(TDSituationScene? left, TDSituationScene? right)
	{
		return !(left == right);
	}
}
