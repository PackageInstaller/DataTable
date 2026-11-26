using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Utility;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellCollectionOutput : UIModule
{
	private const string GO_ITEM = "go_item";

	private const string GO_RARE = "go_rare";

	private const string IMG_RARE = "img_rare";

	private const string IMG_ICON_FX = "img_icon_fx";

	private GameObjectBinderWrapBool m_goItem;

	private GameObjectBinderWrapBool m_goRare;

	private LImageBinderWrap<string> m_imgRare;

	private LImageBinderWrap<string> m_imgIconFx;

	private const string RECT_CELL_ICON_BAG = "rectCellIconBag";

	private const string ANIM_CELL_ICON = "anim_cellIcon";

	private const string ANIM_CELL_COLLECTION_OUTPUT = "anim_cellCollectionOutput";

	private RectTransform m_rectCellIconBag;

	private Animation m_animCellIcon;

	private Animation m_animCellCollectionOutput;

	private CellCollectionOutputParams m_cacheData;

	public TableComponent<CellIconBag> m_cellIconBag;

	public CellIconBag cellIconBag;

	private TimerComponent timer;

	private int cacheItemType;

	private int cacheItemId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectCellIconBag = bind.GetComponent<RectTransform>("rectCellIconBag");
		m_animCellIcon = bind.GetComponent<Animation>("anim_cellIcon");
		m_animCellCollectionOutput = bind.GetComponent<Animation>("anim_cellCollectionOutput");
		m_goItem = new GameObjectBinderWrapBool("go_item", bind);
		m_goRare = new GameObjectBinderWrapBool("go_rare", bind);
		m_imgRare = new LImageBinderWrap<string>("img_rare", bind);
		m_imgIconFx = new LImageBinderWrap<string>("img_icon_fx", bind);
	}

	public override void Created()
	{
		m_cellIconBag = AddComponent<TableComponent<CellIconBag>>();
		cellIconBag = m_cellIconBag.Spawn(m_rectCellIconBag.gameObject, 0);
		timer = AddComponent<TimerComponent>();
	}

	public override void OnClose()
	{
		cacheItemType = 0;
		cacheItemId = 0;
		timer.ClearTimer();
		base.OnClose();
	}

	public void SetData(CellCollectionOutputParams data, bool needPlayAnim = false)
	{
		if (data.itemType == 0 || data.itemId == 0)
		{
			SetEmpty();
			return;
		}
		bool flag = cacheItemType != data.itemType || data.itemId == 0;
		flag &= needPlayAnim;
		cacheItemType = data.itemType;
		cacheItemId = data.itemId;
		if (cacheItemType == 0 || cacheItemId == 0)
		{
			SetEmpty();
			return;
		}
		TDProductsCollectionType data2 = TDBaseTable<TDProductsCollectionTypeTable, TDProductsCollectionType, int>.GetData(TDBaseTable<TDProductsCollectionTable, TDProductsCollection, int>.GetData(data.productId).dropType);
		m_goItem.Value = true;
		int num = data.num;
		cellIconBag.SetGeneralContent(data.itemType, data.itemId, num);
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(data.itemType, data.itemId);
		m_imgIconFx.Value = itemConfig.icon;
		bool isShowInOutput = data2.isShowInOutput;
		m_goRare.Value = isShowInOutput;
		if (isShowInOutput)
		{
			m_imgRare.Value = data2.icon.GetValueOrDefault(0, "");
		}
		if (flag)
		{
			PlayAnim(isShowInOutput, data.index);
		}
	}

	public void SetEmpty()
	{
		m_goItem.Value = false;
		m_goRare.Value = false;
		timer.ClearTimer();
	}

	private void PlayAnim(bool isRare, int index)
	{
		m_animCellIcon.Stop();
		m_animCellIcon.Play("anim_cellicon_init");
		string animation = "anim_cellicon_Nget";
		m_animCellIcon.Play(animation);
	}
}
