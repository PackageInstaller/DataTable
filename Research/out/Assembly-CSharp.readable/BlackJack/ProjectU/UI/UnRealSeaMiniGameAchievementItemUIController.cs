using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaMiniGameAchievementItemUIController : UIControllerBase
{
	public List<CommonItemIconUIController> m_itemUIControllers;

	private int m_achievementId;

	[AutoBind("./ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1;

	[AutoBind("./ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy2;

	[AutoBind("./ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy3;

	[AutoBind("./ItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy4;

	[AutoBind("./GoToButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_goToButton;

	[AutoBind("./TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achievementTitleText;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achievementDes;

	[AutoBind("./ProgressGroup/ProgessBar", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressBar;

	[AutoBind("./ProgressGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateController;

	[AutoBind("./Evreyday", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_tagRoot;

	[AutoBind("./Evreyday/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_tagText;

	public event Action<int> EventOnRewardBtnClick;

	public void UpdateView(ILBGamePlayerProcessingMissionBase p1)
	{
		m_tagRoot.SetActiveSafely(p2: false);
		ConfigDataMissionInfo configDataMissionInfo = p1._0024Gje();
		if (m_achievementTitleText.text == null)
		{
			Debug.LogError("m_achievementTitleText.text is null!");
			return;
		}
		m_achievementTitleText.text = ConfigDataUtils._0024Shb(configDataMissionInfo.TitleStrKey);
		m_achievementDes.text = ConfigDataUtils._0024Shb(configDataMissionInfo.DescStrKey);
		m_achievementId = p1._0024Hje();
		FillRewardItem(configDataMissionInfo.DropReward);
		ShowProgress(p1._0024Ije(), p1._0024jje());
		if (p1._0024ije())
		{
			CreateNormalUIProcess().Start();
		}
		else
		{
			CreateUnavailableUIProcess().Start();
		}
	}

	public void UpdateView(ConfigDataMissionInfo p1)
	{
		m_achievementTitleText.text = ConfigDataUtils._0024Shb(p1.TitleStrKey);
		m_achievementDes.text = ConfigDataUtils._0024Shb(p1.DescStrKey);
		m_achievementId = p1.ID;
		FillRewardItem(p1.DropReward);
		int num = p1._0024zJb(0);
		ShowProgress(num, num);
		CreateDoneUIProcess().Start();
	}

	public UIProcess CreateNormalUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateController, "Normal", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateUnavailableUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateController, "Unavailable", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateDoneUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_uiStateController, "Done", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void InitController()
	{
		Debug.Log("初始化 itemController!");
		m_itemUIControllers = new List<CommonItemIconUIController>();
		CommonItemIconUIController item = UIUtility.AttachCommonItemIconCtrl(m_itemDummy1.transform, p2: true, p3: false);
		CommonItemIconUIController item2 = UIUtility.AttachCommonItemIconCtrl(m_itemDummy2.transform, p2: true, p3: false);
		CommonItemIconUIController item3 = UIUtility.AttachCommonItemIconCtrl(m_itemDummy3.transform, p2: true, p3: false);
		CommonItemIconUIController item4 = UIUtility.AttachCommonItemIconCtrl(m_itemDummy4.transform, p2: true, p3: false);
		m_itemUIControllers.Add(item);
		m_itemUIControllers.Add(item2);
		m_itemUIControllers.Add(item3);
		m_itemUIControllers.Add(item4);
		Debug.Log("itemController item count" + m_itemUIControllers.Count);
	}

	private void FillRewardItem(int p1)
	{
		if (m_itemUIControllers == null)
		{
			Debug.LogError("m_itemUIControllers is null");
			return;
		}
		foreach (CommonItemIconUIController itemUIController in m_itemUIControllers)
		{
			itemUIController.SetActiveSafely(p2: false);
		}
		ConfigDataDropGroupInfo configDataDropGroupInfo = ConfigDataLoader.Instance.GetConfigDataDropGroupInfo(p1);
		if (configDataDropGroupInfo != null)
		{
			_ = configDataDropGroupInfo.ShowItems;
			CommonLogicUtil.ConvertDropIdToBagItemBase(p1, out var p2);
			for (int i = 0; i < p2.Count && i < 4; i++)
			{
				m_itemUIControllers.get_Item(i).SetActiveSafely(p2: true);
				m_itemUIControllers.get_Item(i).SetItemInfo(p2.get_Item(i));
				m_itemUIControllers.get_Item(i).RegisterDefaultItemClick();
			}
		}
	}

	private void ShowProgress(int p1, int p2)
	{
		m_progressBar.fillAmount = (float)p1 / (float)p2;
		m_valueText.text = $"<size=40><color=#F19149FF>{p1.ToString()}</color></size>/{p2.ToString()}";
	}
}
