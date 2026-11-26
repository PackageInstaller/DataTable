using System;
using System.Collections.Generic;
using Gameplay.UI.Manager.Reward;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Manager.Reward;

public class RewardPageParam
{
	public bool ignoreQueueCheck;

	public bool forceShow;

	public bool skipPetCatalogCount;

	public string title;

	public bool useStaticBackground = true;

	public Action closeCallback;

	public Action<bool> openCallback;

	public List<CellBasicItemParams> itemList;

	public List<object> titleList;

	public InteractType interactType;

	public int itemType;

	public int itemId;

	public ulong guid;

	public int configId;

	public int id;

	public ulong petGuid;

	public bool isPreview;

	public object pet;

	public List<Protocal.Cs.CommonItem> flyItemList;

	public bool replaceIfSame;

	public Action onSkipAll;

	public List<RewardItemInfo> gachaShowItems;
}
