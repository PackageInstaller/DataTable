#define LOG_PUBLISH
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class BattleMainSelectItem_TreasureBox : IBattleMainSelectItem, IResetable
{
	private int mItemId;

	private ulong mItemNameId;

	private Sprite mSpr;

	public bool OnInit(int _id)
	{
		mItemId = _id;
		DropItemConfig dropItemConfig = PbConfigManager.GetTables().TbDropItemConfig.Get(mItemId);
		if (dropItemConfig == null)
		{
			Log.Error($"[InteractSelectItemInfo]DropItemId {mItemId} Not Find in DropItemConfig!!! ");
			return false;
		}
		mItemNameId = (ulong)dropItemConfig.Name;
		Tables tables = GameConfigManager.GetTables(MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (tables == null)
		{
			Log.Error($"[InteractSelectItemInfo]DropItemId {mItemId} Not Find Tables!!! ");
			return false;
		}
		mSpr = AssetFacade4Battle.LoadSprite(tables.TBIcon.DataMap.get_Item(dropItemConfig.Icon).SpritePath);
		return true;
	}

	public void Reset()
	{
		mItemId = 0;
		mItemNameId = 0uL;
		mSpr = null;
	}

	public int GetId()
	{
		return mItemId;
	}

	public ulong GetItemNameId()
	{
		return mItemNameId;
	}

	public Sprite GetItemIcon()
	{
		return mSpr;
	}
}
