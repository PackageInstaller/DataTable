using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDClothingWardrobeScene
{
	public int rowOffset;

	public int id => TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetInstance().GetInt(rowOffset, 0);

	public int clothingOrder => TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetInstance().GetInt(rowOffset, 1);

	public int wardrobeOrder => TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetInstance().GetInt(rowOffset, 2);

	public int skinOrder => TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetInstance().GetInt(rowOffset, 3);

	public List<int> onShelves => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetInstance().GetVString(rowOffset, 4));

	public string icon => TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString iconVStr => TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetInstance().GetVString(rowOffset, 5);

	public LangString scenesName => Singleton<TableMgr>.Instance.GetLangStr("clothing_wardrobe_scene", TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetInstance().GetVString(rowOffset, 6));

	public string sceneResource => TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString sceneResourceVStr => TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetInstance().GetVString(rowOffset, 7);

	public string mobileSceneResource => TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString mobileSceneResourceVStr => TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetInstance().GetVString(rowOffset, 8);

	public string skinCameraLeft => TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString skinCameraLeftVStr => TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetInstance().GetVString(rowOffset, 9);

	public string skinCameraCenter => TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString skinCameraCenterVStr => TDBaseTable<TDClothingWardrobeSceneTable, TDClothingWardrobeScene, int>.GetInstance().GetVString(rowOffset, 10);

	public static bool operator ==(TDClothingWardrobeScene left, TDClothingWardrobeScene right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDClothingWardrobeScene left, TDClothingWardrobeScene right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDClothingWardrobeScene? left, TDClothingWardrobeScene? right)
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

	public static bool operator !=(TDClothingWardrobeScene? left, TDClothingWardrobeScene? right)
	{
		return !(left == right);
	}
}
