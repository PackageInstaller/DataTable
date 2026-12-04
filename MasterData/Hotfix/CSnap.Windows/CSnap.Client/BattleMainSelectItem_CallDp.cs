using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class BattleMainSelectItem_CallDp : IBattleMainSelectItem, IResetable
{
	private int mItemId;

	private ulong mItemNameId;

	private Sprite mSpr;

	public bool OnInit(int _id)
	{
		mItemId = _id;
		mItemNameId = (ulong)PbConfigManager.GetTables().TbGameConst.Get(60003).IntData;
		mSpr = null;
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
