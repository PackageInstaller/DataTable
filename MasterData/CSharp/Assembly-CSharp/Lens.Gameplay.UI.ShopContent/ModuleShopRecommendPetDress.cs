using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.ShopContent;

public class ModuleShopRecommendPetDress : MoudleShopRecommendBase
{
	protected const string ACTIVE_SOLD_OUT = "active_sold_out";

	protected const string ACTIVE_BTN_GOTO = "active_btn_goto";

	protected const string BTN_GOTO = "btn_goto";

	protected const string MODULE_SHOP_TAG = "module_shop_tag";

	protected const string ACTIVE_SHOP_TAG = "active_shop_tag";

	protected const string CELL_PET_DRESS_MAIN = "cell_petDress_main";

	protected const string CELL_PET_DRESS_1 = "cell_petDress_1";

	protected const string CELL_PET_DRESS_2 = "cell_petDress_2";

	protected const string CELL_PET_DRESS_3 = "cell_petDress_3";

	protected const string ACTIVE_LIMIT_TIME = "active_limit_time";

	protected const string TXT_TIME = "txt_time";

	protected const string TXT_BTN_NAME = "txt_btn_name";

	protected const string ACTIVE_ARROW = "active_arrow";

	protected GameObjectBinderWrapBool m_activeSoldOut;

	protected GameObjectBinderWrapBool m_activeBtnGoto;

	protected LButtonBinderWrap<UnityAction> m_btnGoto;

	protected UIBindingBinderWrap<ShopTagItem> m_moduleShopTag;

	protected GameObjectBinderWrapBool m_activeShopTag;

	protected UIBindingBinderWrap<CellShopRecommendPetDress> m_cellPetDressMain;

	protected UIBindingBinderWrap<CellShopRecommendPetDress> m_cellPetDress1;

	protected UIBindingBinderWrap<CellShopRecommendPetDress> m_cellPetDress2;

	protected UIBindingBinderWrap<CellShopRecommendPetDress> m_cellPetDress3;

	protected GameObjectBinderWrapBool m_activeLimitTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtTime;

	protected LTextMeshProUGUIBinderWrap<string> m_txtBtnName;

	protected GameObjectBinderWrapBool m_activeArrow;

	protected const string ANIM = "anim";

	protected const string IMG_VX_DOT = "img_vx_dot";

	protected const string IMG_VX_DOT2 = "img_vx_dot2";

	protected const string RECT_PET3 = "rect_pet3";

	protected const string RECT_PET2 = "rect_pet2";

	protected const string RECT_PET1 = "rect_pet1";

	protected Animator m_anim;

	protected LImage m_imgVxDot;

	protected LImage m_imgVxDot2;

	protected RectTransform m_rectPet3;

	protected RectTransform m_rectPet2;

	protected RectTransform m_rectPet1;

	private int m_shopId;

	private bool m_isSoldOut;

	private List<RewardData> m_rewardDataList = new List<RewardData>();

	private AssetOperation m_mainPetTextureOperation;

	private int m_siblingIndex1;

	private int m_siblingIndex2;

	private int m_siblingIndex3;

	public override void BindComponent()
	{
		base.BindComponent();
		m_anim = bind.GetComponent<Animator>("anim");
		m_imgVxDot = bind.GetComponent<LImage>("img_vx_dot");
		m_imgVxDot2 = bind.GetComponent<LImage>("img_vx_dot2");
		m_rectPet3 = bind.GetComponent<RectTransform>("rect_pet3");
		m_rectPet2 = bind.GetComponent<RectTransform>("rect_pet2");
		m_rectPet1 = bind.GetComponent<RectTransform>("rect_pet1");
		m_activeSoldOut = new GameObjectBinderWrapBool("active_sold_out", bind);
		m_activeBtnGoto = new GameObjectBinderWrapBool("active_btn_goto", bind);
		m_btnGoto = new LButtonBinderWrap<UnityAction>("btn_goto", bind);
		m_moduleShopTag = new UIBindingBinderWrap<ShopTagItem>("module_shop_tag", bind, this);
		m_activeShopTag = new GameObjectBinderWrapBool("active_shop_tag", bind);
		m_cellPetDressMain = new UIBindingBinderWrap<CellShopRecommendPetDress>("cell_petDress_main", bind, this);
		m_cellPetDress1 = new UIBindingBinderWrap<CellShopRecommendPetDress>("cell_petDress_1", bind, this);
		m_cellPetDress2 = new UIBindingBinderWrap<CellShopRecommendPetDress>("cell_petDress_2", bind, this);
		m_cellPetDress3 = new UIBindingBinderWrap<CellShopRecommendPetDress>("cell_petDress_3", bind, this);
		m_activeLimitTime = new GameObjectBinderWrapBool("active_limit_time", bind);
		m_txtTime = new LTextMeshProUGUIBinderWrap<string>("txt_time", bind);
		m_txtBtnName = new LTextMeshProUGUIBinderWrap<string>("txt_btn_name", bind);
		m_activeArrow = new GameObjectBinderWrapBool("active_arrow", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleShopTag.Dispose();
		m_cellPetDressMain.Dispose();
		m_cellPetDress1.Dispose();
		m_cellPetDress2.Dispose();
		m_cellPetDress3.Dispose();
	}

	public override void Created()
	{
		m_btnGoto.Add = OnBtnClickGoto;
	}

	public override void OnClose()
	{
		base.OnClose();
		if (m_mainPetTextureOperation.IsValid)
		{
			m_mainPetTextureOperation.Dispose();
		}
		m_mainPetTextureOperation = default;
	}

	public override void OnSumTabChanged(int sumTabId)
	{
		base.OnSumTabChanged(sumTabId);
		AudioManager.Play("Play_SFX_System_UI_Shop_Tab_Switch_L4");
	}

	public override void RefreshModule()
	{
		InitShopData();
		InitPetSiblingIndex();
		RefreshSpecialTips(m_moduleShopTag, m_tdShopRecommend.specialTips);
		UpdateSoldOutStatus();
		RefreshSoldOut();
		RefreshRewardContent();
		LoadMainPetMaskTexture();
	}

	private void LoadMainPetMaskTexture()
	{
		string[] pic = TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetData(m_recommendId).pic;
		if (pic == null || pic.Length == 0)
		{
			return;
		}
		string text = pic[0];
		if (!string.IsNullOrEmpty(text))
		{
			if (m_mainPetTextureOperation.IsValid)
			{
				m_mainPetTextureOperation.Dispose();
			}
			m_mainPetTextureOperation = LuaUtility.LoadTexture(text, (Texture tex) =>
			{
				m_imgVxDot.material.SetTexture("_MaskTex", tex);
				m_imgVxDot2.material.SetTexture("_MaskTex", tex);
			});
		}
	}

	private void InitShopData()
	{
		List<List<int>> goodsParam = m_tdShopRecommend.goodsParam;
		if (goodsParam != null && goodsParam.Count > 0)
		{
			List<int> list = goodsParam.get_Item(0);
			if (list.Count >= 3)
			{
				m_shopId = list.get_Item(2);
			}
		}
	}

	protected override void OnEventBuyGoodsSuccess(int shopId, int goodsId)
	{
		if (m_shopId == shopId)
		{
			m_timer?.AddTimerOnce("RefreshSoldOutStatusTimer", (float deltaTime) =>
			{
				UpdateSoldOutStatus();
				RefreshSoldOut();
			}, 0.1f);
		}
	}

	private void OnBtnClickGoto()
	{
		if (m_shopStore.IsShopRecommendSystemOpen())
		{
			m_shopStore.JumpToMallStore(m_shopId);
			TriggerJumpClickStaticPoint();
		}
	}

	private void UpdateSoldOutStatus()
	{
		m_isSoldOut = m_shopStore.CheckSoldOutRecommendPetDress(m_recommendId);
	}

	private void RefreshSoldOut()
	{
		m_activeSoldOut.Value = false;
		m_activeBtnGoto.Value = true;
		m_txtBtnName.Value = GetBtnStatusStr(m_isSoldOut);
		m_activeArrow.Value = !m_isSoldOut;
	}

	private void InitRewardData()
	{
		List<List<int>> param = m_tdShopRecommend.param;
		if (m_rewardDataList.Count > 0)
		{
			m_rewardDataList.Clear();
		}
		if (param == null || param.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < param.Count; i++)
		{
			List<int> list = param.get_Item(i);
			if (list.Count > 2)
			{
				RewardData item = new RewardData
				{
					itemType = list.get_Item(0),
					itemId = list.get_Item(1),
					itemNum = list.get_Item(2)
				};
				m_rewardDataList.Add(item);
			}
		}
	}

	private void RefreshRewardContent()
	{
		InitRewardData();
		SetCellRewardData(m_cellPetDressMain, 0);
		SetCellRewardData(m_cellPetDress1, 1);
		SetCellRewardData(m_cellPetDress2, 2);
		SetCellRewardData(m_cellPetDress3, 3);
	}

	private void SetCellRewardData(UIBindingBinderWrap<CellShopRecommendPetDress> cell, int index)
	{
		if (index >= 0 && index < m_rewardDataList.Count)
		{
			cell.Value.SetCellData(m_rewardDataList.get_Item(index), m_recommendId, index);
			if (index != 0)
			{
				cell.Value.BindPointEvent(OnCellPointEnter, OnCellPointExit);
			}
		}
	}

	private void OnCellPointEnter(int index)
	{
		PlayAnim(index);
		SetPetAsLastSibling(index);
	}

	private void OnCellPointExit(int index)
	{
		PlayAnim(0);
		ResetPetSiblingIndex(index);
	}

	public override void SetTimeTxt(string txt)
	{
		if (bind != null)
		{
			m_txtTime.Value = txt;
		}
	}

	protected override void OnHideDateTime()
	{
		base.OnHideDateTime();
		m_activeLimitTime.Value = false;
	}

	protected override void OnShowDateTime()
	{
		base.OnShowDateTime();
		m_activeLimitTime.Value = true;
	}

	private void PlayAnim(int status)
	{
		if (bind != null)
		{
			m_anim.SetInteger("status", status);
		}
	}

	private void InitPetSiblingIndex()
	{
		m_siblingIndex1 = m_rectPet1.GetSiblingIndex();
		m_siblingIndex2 = m_rectPet2.GetSiblingIndex();
		m_siblingIndex3 = m_rectPet3.GetSiblingIndex();
	}

	private void ResetPetSiblingIndex(int index)
	{
		if (bind != null)
		{
			switch (index)
			{
			case 1:
				m_rectPet1.SetSiblingIndex(m_siblingIndex1);
				break;
			case 2:
				m_rectPet2.SetSiblingIndex(m_siblingIndex2);
				break;
			case 3:
				m_rectPet3.SetSiblingIndex(m_siblingIndex3);
				break;
			}
		}
	}

	private void SetPetAsLastSibling(int index)
	{
		if (bind != null)
		{
			switch (index)
			{
			case 1:
				m_rectPet1.SetAsLastSibling();
				break;
			case 2:
				m_rectPet2.SetAsLastSibling();
				break;
			case 3:
				m_rectPet3.SetAsLastSibling();
				break;
			}
		}
	}
}
