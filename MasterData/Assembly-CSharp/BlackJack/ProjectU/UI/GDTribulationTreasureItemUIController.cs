using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationTreasureItemUIController : UIControllerBase
{
	public Action<int> OnItemClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./QualityImage/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_name;

	[AutoBind("./GoldGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_price;

	[AutoBind("./GoldGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_spIconImage;

	[AutoBind("./SelectedImage", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_selectObj;

	[AutoBind("./HeroImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_heroImage;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./UnderState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_understateCtrl;

	[AutoBind("./NewGroup", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_new;

	[AutoBind("./PlaceGroup", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_place;

	[AutoBind("./PlaceGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_placeTxt;

	public int TreasureId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.onClick.AddListener(OnButtonClick);
	}

	public void UpdateView(int p1, int p2, int p3)
	{
		TreasureId = p3;
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(p1);
		ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(p3);
		if (configDataGDTribulationTreasureInfo != null && gDTribulationEntryInfo != null)
		{
			bool flag = GDTribulationSpUtil.IsTreasureUnlock(p3);
			bool flag2 = GDTribulationSpUtil.IsTreasureCareerRight(p3, p2);
			int num = gDTribulationEntryInfo._0024Cjb(p3);
			CommonUIStateController stateCtrl = m_stateCtrl;
			string p4;
			if (flag)
			{
				p4 = ((!flag2) ? "Gray" : "Common");
			}
			else
			{
				p4 = "Lock";
			}
			stateCtrl.SetToUIStateExtra(p4);
			m_understateCtrl.SetToUIStateExtra((num > 0) ? "Hero" : "Gold");
			m_new.SetActiveSafely(GDTribulationSpUtil.IsNewTreasure(p1, p3));
			if (num > 0)
			{
				m_heroImage.sprite = UIUtility.GetHeadIconWithSkin(num);
			}
			else
			{
				m_price.text = configDataGDTribulationTreasureInfo.EquipNeedSp.ToString();
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(gDTribulationEntryInfo.Config.SPItemID);
				m_spIconImage.sprite = ((configDataItemInfo != null) ? AssetUtility.GetSprite(configDataItemInfo.ItemIcon) : null);
			}
			m_name.text = configDataGDTribulationTreasureInfo.TreasureName;
			m_iconImage.sprite = AssetUtility.GetSprite(configDataGDTribulationTreasureInfo.Icon);
		}
	}

	public void SelectTreasure(int p1)
	{
		m_selectObj.SetActiveSafely(p1 == TreasureId);
		if (p1 == TreasureId)
		{
			m_new.SetActiveSafely(p2: false);
		}
	}

	private void OnButtonClick()
	{
		if (OnItemClick != null)
		{
			OnItemClick(TreasureId);
		}
	}
}
