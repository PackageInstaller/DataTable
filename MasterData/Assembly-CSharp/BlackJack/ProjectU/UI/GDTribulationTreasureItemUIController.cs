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

	public void UpdateView(int _1, int _1, int _1)
	{
		TreasureId = _1;
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024xWd(_1);
		ConfigDataGDTribulationTreasureInfo configDataGDTribulationTreasureInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationTreasureInfo(_1);
		if (configDataGDTribulationTreasureInfo != null && gDTribulationEntryInfo != null)
		{
			bool flag = GDTribulationSpUtil.IsTreasureUnlock(_1);
			bool flag2 = GDTribulationSpUtil.IsTreasureCareerRight(_1, _1);
			int num = gDTribulationEntryInfo._0024Wib(_1);
			CommonUIStateController stateCtrl = m_stateCtrl;
			string text;
			if (flag)
			{
				text = ((!flag2) ? "Gray" : "Common");
			}
			else
			{
				text = "Lock";
			}
			stateCtrl.SetToUIStateExtra(text);
			m_understateCtrl.SetToUIStateExtra((num > 0) ? "Hero" : "Gold");
			m_new.SetActiveSafely(GDTribulationSpUtil.IsNewTreasure(_1, _1));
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

	public void SelectTreasure(int _1)
	{
		m_selectObj.SetActiveSafely(_1 == TreasureId);
		if (_1 == TreasureId)
		{
			m_new.SetActiveSafely(_1: false);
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
