using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellScienceProduct : UIModule
{
	private const string CELL_ITEM = "cellItem";

	private const string ON_CLICK = "onClick";

	private UIBindingBinderWrap<CellBasicItem> m_cellItem;

	private LButtonBinderWrap<UnityAction> m_onClick;

	private const string SELECT_ICON = "selectIcon";

	private const string ICON_BG = "iconBg";

	private RectTransform m_selectIcon;

	private LImage m_iconBg;

	private int m_id;

	private int m_itemId;

	private int m_itemType;

	public int ProductId => m_id;

	public override void BindComponent()
	{
		base.BindComponent();
		m_selectIcon = bind.GetComponent<RectTransform>("selectIcon");
		m_iconBg = bind.GetComponent<LImage>("iconBg");
		m_cellItem = new UIBindingBinderWrap<CellBasicItem>("cellItem", bind, this);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_cellItem.Dispose();
	}

	public override void Created()
	{
		m_onClick.Add = OpenProductInfo;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_itemId = 0;
		m_itemType = 0;
		m_selectIcon.gameObject.ActiveTrans(isActive: false);
	}

	public void SetData(int id)
	{
		m_id = id;
		Refresh();
	}

	public void Refresh()
	{
		TDProducts data = TDBaseTable<TDProductsTable, TDProducts, int>.GetData(m_id);
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		list.Clear();
		data.rewardId.ToListInt(list);
		if (list.Count == 0)
		{
			MJLog.LogError("product 配置有误，productId = {0}", m_id);
			m_cellItem.Value.gameObject.ActiveTrans(isActive: false);
			m_itemId = 0;
			m_itemType = 0;
			return;
		}
		m_cellItem.Value.gameObject.ActiveTrans(isActive: true);
		int itemType = list.get_Item(0);
		int itemId = (m_itemId = list.get_Item(1));
		m_itemType = itemType;
		CellBasicItemParams data2 = new CellBasicItemParams
		{
			itemType = itemType,
			itemId = itemId,
			itemNum = 0,
			noReddot = true,
			noTip = true,
			bIgnoreFoodBuff = false
		};
		m_cellItem.Value.SetDataContent(data2, -1);
		RewardData data3 = new RewardData
		{
			itemId = itemId,
			itemType = itemType,
			itemNum = 0
		};
		m_iconBg.LoadSprite($"Assets/Arts/UI/Page/HomeProductBuilding/tex_homebuilding_bg_raritysqrtd_{RewardUtil.GetRewardQuality(data3)}.png");
		AzurCollectionPool<List<int>, int>.Release(list);
	}

	public void OpenProductInfo()
	{
		ModuleHomeScienceRight moduleHomeScienceRight = parent as ModuleHomeScienceRight;
		RectTransform obj = moduleHomeScienceRight.gameObject.transform as RectTransform;
		_ = moduleHomeScienceRight.gameObject.transform.parent;
		float x = obj.anchoredPosition.x;
		HomeInfoParams homeInfoParams = ClassManager.Get<HomeInfoParams>();
		homeInfoParams.id = m_itemId;
		homeInfoParams.itemType = m_itemType;
		if (homeInfoParams.GetModuleType() == 0)
		{
			ClassManager.Free(homeInfoParams);
			return;
		}
		PageTipBubbleNew page = UIManager.GetPage<PageTipBubbleNew>(PageTipBubbleNew.Name);
		if (ModuleHomeInfoTip.Instance != null && page != null)
		{
			page.StopHideSelf();
			ModuleHomeInfoTip.Instance.Reset();
			ModuleHomeInfoTip.Instance.SetData(homeInfoParams.GetModuleType(), m_itemId);
			ClassManager.Free(homeInfoParams);
			moduleHomeScienceRight.SelectProduct(m_id);
			return;
		}
		UIManager.Close(PageTipBubbleNew.Name);
		UITipBubbleParams uITipBubbleParams = ClassManager.Get<UITipBubbleParams>();
		uITipBubbleParams.prefabPath = "UI/Pages/Home/HomeLevel/moduleHomeLevelInfoTip.prefab";
		uITipBubbleParams.moduleType = typeof(ModuleHomeInfoTip);
		uITipBubbleParams.trans = moduleHomeScienceRight.gameObject.transform;
		uITipBubbleParams.pointTo = ((x < 0f) ? 2 : 0);
		uITipBubbleParams.bCanTouch = true;
		uITipBubbleParams.alpha = 0f;
		uITipBubbleParams.borderDistance = new Vector2(10f, 10f);
		uITipBubbleParams.transSize = new Vector2(0f, 10f);
		uITipBubbleParams.posOffset = new Vector2((x < 0f) ? 222f : (-250f), 10f);
		uITipBubbleParams.bHideArrow = true;
		uITipBubbleParams.delayClickHideSelf = true;
		uITipBubbleParams.delayClickHideSelfFrameNum = (int)(1f / Time.smoothDeltaTime) / 4;
		uITipBubbleParams.moduleOptions = homeInfoParams;
		UIManager.Open(PageTipBubbleNew.Name, uITipBubbleParams);
		moduleHomeScienceRight.SelectProduct(m_id);
	}

	public void OnSelectItem(int productId)
	{
		m_selectIcon.gameObject.ActiveTrans(productId == m_id);
	}
}
