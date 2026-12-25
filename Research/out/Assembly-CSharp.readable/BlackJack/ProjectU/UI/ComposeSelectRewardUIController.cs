using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class ComposeSelectRewardUIController : UIControllerBase
{
	public Action ActionOnRewardPanelClose;

	private List<CommonItemIconUIController> m_rewardlst = new List<CommonItemIconUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectCardRewardStateCtrl;

	[AutoBind("./BlackBGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bgButton;

	[AutoBind("./Detail/ItemGroup/Detail/TimesText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timesText;

	[AutoBind("./Detail/ItemGroup/Detail/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1;

	[AutoBind("./Detail/ItemGroup/Detail/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy2;

	[AutoBind("./Detail/ItemGroup/Detail/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy3;

	[AutoBind("./Detail/ItemGroup/Detail/TitleText1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_title1Text;

	[AutoBind("./Detail/ItemGroup/Detail/TitleText2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_title2Text;

	[AutoBind("./Detail/ItemGroup/Detail/TitleText3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_title3Text;

	[AutoBind("./Detail/ItemGroup/Detail/TitleText4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_title4Text;

	[AutoBind("./Detail/ItemGroup/Detail/TitleText5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_title5Text;

	[AutoBind("./Detail/ItemGroup/Detail/TitleText6", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_title6Text;

	[AutoBind("./Detail/RewardLevelGroup/LowImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_lowImage;

	[AutoBind("./Detail/RewardLevelGroup/MiddleImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_middleImage;

	[AutoBind("./Detail/RewardLevelGroup/TopImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_topImage;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public void ShowView(SelectRecipeType p1)
	{
		m_selectCardRewardStateCtrl.SetToUIStateExtra("Show");
		ShowTitle(p1);
		ShowReward(p1);
	}

	private void ShowTitle(SelectRecipeType p1)
	{
		GameObject[] array = new GameObject[6] { m_title1Text, m_title2Text, m_title3Text, m_title4Text, m_title5Text, m_title6Text };
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActiveSafely(p2: false);
		}
		m_lowImage.SetActiveSafely(p2: false);
		m_middleImage.SetActiveSafely(p2: false);
		m_topImage.SetActiveSafely(p2: false);
		switch (p1)
		{
		case SelectRecipeType.Low:
			m_middleImage.SetActiveSafely(p2: true);
			m_title3Text.SetActiveSafely(p2: true);
			m_title4Text.SetActiveSafely(p2: true);
			break;
		case SelectRecipeType.Middle:
			m_middleImage.SetActiveSafely(p2: true);
			m_title3Text.SetActiveSafely(p2: true);
			m_title4Text.SetActiveSafely(p2: true);
			break;
		default:
			m_topImage.SetActiveSafely(p2: true);
			m_title5Text.SetActiveSafely(p2: true);
			m_title6Text.SetActiveSafely(p2: true);
			break;
		}
	}

	private void ShowReward(SelectRecipeType p1)
	{
		ConfigDataTripodSelectPoolInfo configDataTripodSelectPoolInfo = ConfigDataLoader.Instance.GetConfigDataTripodSelectPoolInfo(1);
		if (configDataTripodSelectPoolInfo == null || configDataTripodSelectPoolInfo.Groups.Count < 3)
		{
			return;
		}
		ConfigDataTripodDropGroupInfo recipeGroupDropInfo = GetRecipeGroupDropInfo(configDataTripodSelectPoolInfo);
		int p2 = recipeGroupDropInfo.NormalDropId;
		if (p1 == SelectRecipeType.High)
		{
			p2 = recipeGroupDropInfo.BestDropId;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(p2, out var p3);
		for (int i = 0; i < m_rewardlst.Count; i++)
		{
			CommonItemIconUIController commonItemIconUIController = m_rewardlst.get_Item(i);
			if (i < p3.Count)
			{
				commonItemIconUIController.SetActiveSafely(p2: true);
				commonItemIconUIController.SetItemInfo(p3.get_Item(i), p2: false);
				commonItemIconUIController.RegisterDefaultItemClick();
			}
			else
			{
				commonItemIconUIController.SetActiveSafely(p2: false);
			}
		}
		int selectedTimes = m_playerContext.GamePlayer.GetSelectedTimes();
		int num = ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_SelectRecipeBestSelectTimes) - selectedTimes;
		string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_ComposeSelectCardTip2);
		if (num > 0)
		{
			m_timesText.SetActiveSafely(p2: true);
			m_timesText.text = string.Format(format, num);
		}
		else
		{
			m_timesText.SetActiveSafely(p2: false);
		}
	}

	private ConfigDataTripodDropGroupInfo GetRecipeGroupDropInfo(ConfigDataTripodSelectPoolInfo p1)
	{
		int groupId = p1.Groups.get_Item(p1.Groups.Count - 1).GroupId;
		int num = m_playerContext.GamePlayer._0024wjD();
		for (int i = 0; i < p1.Groups.Count; i++)
		{
			if (p1.Groups.get_Item(i).Level >= num)
			{
				groupId = p1.Groups.get_Item(i).GroupId;
				break;
			}
		}
		return ConfigDataLoader.Instance.GetConfigDataTripodDropGroupInfo(groupId);
	}

	protected override void OnBindFiledsCompleted()
	{
		m_bgButton.onClick.AddListener(OnCloseCb);
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		GameObject[] array = new GameObject[3] { m_itemDummy1, m_itemDummy2, m_itemDummy3 };
		for (int i = 0; i < array.Length; i++)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset);
			PrefabControllerCreater.CreateAllControllers(gameObject);
			gameObject.transform.SetParent(array[i].transform, worldPositionStays: false);
			CommonItemIconUIController component = gameObject.GetComponent<CommonItemIconUIController>();
			m_rewardlst.Add(component);
		}
	}

	private void OnCloseCb()
	{
		m_selectCardRewardStateCtrl.SetToUIStateExtra("Close");
		if (ActionOnRewardPanelClose != null)
		{
			ActionOnRewardPanelClose();
		}
	}
}
