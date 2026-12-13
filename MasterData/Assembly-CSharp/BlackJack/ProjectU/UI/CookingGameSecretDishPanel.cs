using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CookingGameSecretDishPanel : UIControllerBase
{
	private List<Image> m_imageList = new List<Image>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_blackBGButton;

	[AutoBind("./Detail/UnKnowGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_unknowDescText;

	[AutoBind("./Detail/TipsGroup/IconText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_iconText;

	[AutoBind("./Detail/TipsGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_tipsDescText;

	[AutoBind("./Detail/TipsGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_tipsIcon;

	[AutoBind("./Detail/TipsGroup/SpicesGroup/SpicesImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_spicesImage;

	[AutoBind("./Detail/TipsGroup/SpicesGroup/SpicesImage (1)", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_spicesImage1;

	[AutoBind("./Detail/TipsGroup/SpicesGroup/SpicesImage (2)", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_spicesImage2;

	[AutoBind("./Detail/TipsGroup/SpicesGroup/SpicesImage (3)", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_spicesImage3;

	[AutoBind("./Detail/TipsGroup/SpicesGroup/SpicesImage (4)", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_spicesImage4;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_blackBGButton.onClick.AddListener(() =>
		{
			m_state.SetToUIStateExtra("Close");
		});
		m_imageList.Add(m_spicesImage);
		m_imageList.Add(m_spicesImage1);
		m_imageList.Add(m_spicesImage2);
		m_imageList.Add(m_spicesImage3);
		m_imageList.Add(m_spicesImage4);
	}

	public void UpdateView(ConfigDataFoodInfo _1, CookingHomeBuilding _1)
	{
		if (_1.IsPreciousUnlockedDelicious(_1.ID))
		{
			m_state.SetToUIStateExtra("ShowTips");
		}
		else
		{
			m_state.SetToUIStateExtra("ShowUnKnow");
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.DeliciousFoodId);
		m_tipsIcon.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		m_iconText.text = ConfigDataUtils._0024MGb(configDataItemInfo.ItemNameStrKey);
		string text = ConfigDataUtils._0024MGb(_1.SecretDishDescriptionStrKey);
		m_tipsDescText.text = text;
		m_unknowDescText.text = text;
		RepeatedField<HomeCookingSeasoningType> needSeasoningSequqnce = _1.NeedSeasoningSequqnce;
		for (int i = 0; i < m_imageList.Count; i++)
		{
			Image image = m_imageList.get_Item(i);
			if (i > needSeasoningSequqnce.Count)
			{
				image.SetActiveSafely(_1: false);
				continue;
			}
			HomeCookingSeasoningType homeCookingSeasoningType = _1.NeedSeasoningSequqnce.get_Item(i);
			ConfigDataCookingSeasoningInfo configDataCookingSeasoningInfo = ConfigDataLoader.Instance.GetConfigDataCookingSeasoningInfo((int)homeCookingSeasoningType);
			image.SetActiveSafely(_1: true);
			image.sprite = AssetUtility.GetSprite(configDataCookingSeasoningInfo.SeasoningImagePath);
		}
	}
}
