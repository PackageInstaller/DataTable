using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI.Util;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.ShopContent;

public class CellShopRecommendPetDress : UIModule
{
	protected const string IMG_PET_ICON = "img_pet_icon";

	protected const string TXT_PET_NAME = "txt_pet_name";

	protected const string BTN_CLICK = "btn_click";

	protected const string IMG_PET_FRAME = "img_pet_frame";

	protected const string IMG_PET_OUTLINE = "img_pet_outline";

	protected const string BTN_POINT_ENTER = "btn_pointEnter";

	protected const string BTN_POINT_EXIT = "btn_pointExit";

	protected LImageBinderWrap<string> m_imgPetIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPetName;

	protected LButtonBinderWrap<UnityAction> m_btnClick;

	protected LImageBinderWrap<string> m_imgPetFrame;

	protected LImageBinderWrap<string> m_imgPetOutline;

	protected LButtonBinderWrap<UnityAction> m_btnPointEnter;

	protected LButtonBinderWrap<UnityAction> m_btnPointExit;

	private RewardData m_rewardData;

	private int m_recommendId;

	private int m_index;

	private Action<int> m_enterCallback;

	private Action<int> m_exitCallback;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgPetIcon = new LImageBinderWrap<string>("img_pet_icon", bind);
		m_txtPetName = new LTextMeshProUGUIBinderWrap<string>("txt_pet_name", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
		m_imgPetFrame = new LImageBinderWrap<string>("img_pet_frame", bind);
		m_imgPetOutline = new LImageBinderWrap<string>("img_pet_outline", bind);
		m_btnPointEnter = new LButtonBinderWrap<UnityAction>("btn_pointEnter", bind);
		m_btnPointExit = new LButtonBinderWrap<UnityAction>("btn_pointExit", bind);
	}

	public override void Created()
	{
		m_btnClick.Add = OnBtnClick;
		m_btnPointEnter.Add = OnBtnPointEnter;
		m_btnPointExit.Add = OnBtnPointExit;
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		m_btnClick.Remove = OnBtnClick;
		m_btnPointEnter.Remove = OnBtnPointEnter;
		m_btnPointExit.Remove = OnBtnPointExit;
		m_enterCallback = null;
		m_exitCallback = null;
		base.OnClose();
	}

	private void OnBtnClick()
	{
		if (m_rewardData.itemId != 0)
		{
			LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", m_rewardData.itemType, m_rewardData.itemId);
		}
	}

	private void OnBtnPointEnter()
	{
		if (m_enterCallback != null)
		{
			m_enterCallback(m_index);
		}
	}

	private void OnBtnPointExit()
	{
		if (m_exitCallback != null)
		{
			m_exitCallback(m_index);
		}
	}

	public void BindPointEvent(Action<int> enter, Action<int> exit)
	{
		m_enterCallback = enter;
		m_exitCallback = exit;
	}

	public void SetCellData(RewardData data, int recommendId, int index = 0)
	{
		m_rewardData = data;
		m_recommendId = recommendId;
		m_index = index;
		RefreshCell();
	}

	private void RefreshCell()
	{
		if (bind != null && m_rewardData.itemId > 0)
		{
			TDPetSkin data = TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetData(m_rewardData.itemId);
			if (data != null)
			{
				TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(data.kiboId);
				m_txtPetName.Value = data2.name.ToString();
			}
			RefreshDynamicPic();
		}
	}

	private void RefreshDynamicPic()
	{
		string[] pic = TDBaseTable<TDMallShopRecommendTable, TDMallShopRecommend, int>.GetData(m_recommendId).pic;
		if (pic != null && pic.Length != 0)
		{
			int num = pic.Length;
			int num2 = m_index * 3;
			m_imgPetIcon.Value = ((num > num2) ? pic[num2] : string.Empty);
			m_imgPetFrame.Value = ((num > num2 + 1) ? pic[num2 + 1] : string.Empty);
			m_imgPetOutline.Value = ((num > num2 + 2) ? pic[num2 + 2] : string.Empty);
		}
	}
}
