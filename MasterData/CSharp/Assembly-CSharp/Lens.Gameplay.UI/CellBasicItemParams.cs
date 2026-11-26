using System;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellBasicItemParams : UIOptions
{
	public int index;

	public int itemType;

	public int itemId;

	public ulong guid;

	public int itemNum;

	public int needItemNum;

	public uint sortArg1;

	public uint sortArg2;

	public string itemName;

	public string itemDesc;

	public string customIcon;

	public bool noTip;

	public bool noReddot;

	public string reddotKey;

	public int limitType;

	public double deadTime;

	public bool bShowLimitTxt;

	public bool bUsing;

	public string img_rarity;

	public int elementEffect;

	public Action<CellBasicItemParams> callback;

	public Action<CellBasicItemParams> longClickCallback;

	public Action<CellBasicItemParams> longPressCallback;

	public Action<CellBasicItemParams> upCallback;

	public Action selectCallback;

	public Action deselectCallback;

	public bool qualityLineActive;

	public bool bSel;

	public bool bIgnoreFoodBuff;

	public bool bShowNumZero;

	public bool hasGet;

	public int eggAffix;

	public bool bshowProfessionDiff;

	public int profession;

	public bool isExtraGot;

	public bool isCompareHeroPos;

	public ulong compareHeroGuid;

	public override void OnReset()
	{
		base.OnReset();
		itemType = 0;
		itemId = 0;
		itemName = "";
		guid = 0uL;
		itemNum = 0;
		needItemNum = 0;
		customIcon = "";
		noTip = false;
		noReddot = false;
		reddotKey = null;
		limitType = 0;
		deadTime = 0.0;
		bShowLimitTxt = false;
		bUsing = false;
		img_rarity = "";
		elementEffect = 0;
		callback = null;
		longClickCallback = null;
		longPressCallback = null;
		upCallback = null;
		qualityLineActive = true;
		hasGet = false;
		bIgnoreFoodBuff = false;
		isExtraGot = false;
		eggAffix = 0;
		bshowProfessionDiff = false;
		profession = 0;
		compareHeroGuid = 0uL;
		isCompareHeroPos = false;
	}
}
