using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameTalentTree2LevelItemUIController : RollScrollItem
{
	private int m_levelId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./RewardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_levelRewardButton;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./RewardGroup/IconGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rewardImage;

	[AutoBind("./RewardGroup/IconGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardCountText;

	[AutoBind("./RewardGroup/IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardRoot;

	[AutoBind("./LeftLevelGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelText;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./DescriptionScrollView/Viewport/Content/DescriptionText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	public int LevelId => m_levelId;

	public event Action<int, GameObject> EventOnLevelRewardButtonClick;

	public event Action<RollScrollItem> EventOnLevelItemClick;

	public void Init()
	{
		m_button.onClick.AddListener(OnLevelItemClick);
		m_levelRewardButton.onClick.AddListener(OnLevelRewardButtonClick);
	}

	public void UpdateItem(int _1)
	{
		int num = GameStaticVar.gamePlayer._0024tWD();
		m_levelId = _1;
		ConfigDataTearlessGateFaBaoFacultyTotalLevelEffectInfo configDataTearlessGateFaBaoFacultyTotalLevelEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFaBaoFacultyTotalLevelEffectInfo(m_levelId);
		ConfigDataTearlessGateFacultyEffectInfo configDataTearlessGateFacultyEffectInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateFacultyEffectInfo(configDataTearlessGateFaBaoFacultyTotalLevelEffectInfo.EffectIds.Any() ? configDataTearlessGateFaBaoFacultyTotalLevelEffectInfo.EffectIds.get_Item(0) : 0);
		if (configDataTearlessGateFacultyEffectInfo != null)
		{
			m_image.sprite = AssetUtility.GetSprite(configDataTearlessGateFacultyEffectInfo.Icon);
			m_image.SetNativeSize();
			m_nameText.text = ConfigDataUtils._0024kGb(configDataTearlessGateFacultyEffectInfo.NameStrKey);
			m_descText.text = ConfigDataUtils._0024kGb(configDataTearlessGateFacultyEffectInfo.DescStrKey);
		}
		m_levelText.text = configDataTearlessGateFaBaoFacultyTotalLevelEffectInfo.ID.ToString();
		m_stateCtrl.SetToUIStateExtra((num >= m_levelId) ? "Normal" : "Grey");
		int totalLevelProgressRewardId = FlopGameTalentTree2Util.GetTotalLevelProgressRewardId(_1);
		bool flag = GameStaticVar.gamePlayer._0024uWD(totalLevelProgressRewardId, _1);
		int totalLevelRewardDropId = FlopGameTalentTree2Util.GetTotalLevelRewardDropId(_1);
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(totalLevelRewardDropId, list);
		if ((list.Count == 0) | flag)
		{
			m_rewardRoot.SetActiveSafely(_1: false);
			return;
		}
		m_rewardRoot.SetActiveSafely(_1: true);
		m_rewardCountText.text = list.get_Item(0).Count.ToString();
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(list.get_Item(0).ItemId);
		m_rewardImage.sprite = AssetUtility.GetSprite((configDataItemInfo != null) ? configDataItemInfo.ItemIcon : string.Empty);
	}

	public override void SetSelectState(bool _1)
	{
	}

	private void OnLevelRewardButtonClick()
	{
		if (EventOnLevelRewardButtonClick != null)
		{
			EventOnLevelRewardButtonClick(m_levelId, m_levelRewardButton.gameObject);
		}
	}

	private void OnLevelItemClick()
	{
		if (EventOnLevelItemClick != null)
		{
			EventOnLevelItemClick(this);
		}
	}
}
