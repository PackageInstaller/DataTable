using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnRealSea3DBLZCMainLevelPanelUIController : UIControllerBase
{
	private int m_dropId;

	private List<CommonUIStateController> m_rewardItemStateCtrls = new List<CommonUIStateController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./LevelNameGroup/Infor/ItemGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelReward1;

	[AutoBind("./LevelNameGroup/Infor/ItemGroup/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelReward2;

	[AutoBind("./LevelNameGroup/Infor/ItemGroup/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelReward3;

	[AutoBind("./ButtonR/BattleButton/HungryGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_energyGroup;

	[AutoBind("./ButtonR/BattleButton/HungryGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyValueText;

	[AutoBind("./ButtonR/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./LevelNameGroup/LevelName/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_title;

	[AutoBind("./LevelNameGroup/Infor/InfoText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_infoTxt;

	public ConfigDataUnrealSeaInfo SeaInfoCnf { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardItemStateCtrls.Add(m_levelReward1);
		m_rewardItemStateCtrls.Add(m_levelReward2);
		m_rewardItemStateCtrls.Add(m_levelReward3);
	}

	public void UpdateLevel(int _1, ConfigDataUnrealSeaInfo _1)
	{
		SeaInfoCnf = _1;
		m_title.text = _1.Name;
		m_infoTxt.text = SeaInfoCnf.Scenario;
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(_1);
		bool flag = GameStaticVar.gamePlayer._0024xTD(_1.ID);
		GameStaticVar.gamePlayer._0024yTD(configDataUnrealSeaSetting.ActivityID, _1.ID, out var _);
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ((_1.BattleSectionId > 0) ? ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(_1.BattleSectionId) : null);
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ((configDataUnrealSeaBattleSectionInfo != null && configDataUnrealSeaBattleSectionInfo.StartLevel > 0) ? ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel) : null);
		m_energyValueText.text = ((flag || configDataUnrealSeaLevelInfo == null) ? "0" : configDataUnrealSeaLevelInfo.FirstEnergySuccess.ToString());
		m_energyGroup.SetActiveSafely(!flag);
		if (configDataUnrealSeaLevelInfo == null)
		{
			return;
		}
		int num = (UnRealSea3DBLZCUtil.IsPermanentSetting(_1) ? configDataUnrealSeaLevelInfo.CommonFirstRewardDropId : configDataUnrealSeaLevelInfo.FirstRewardDropId);
		bool num2 = m_dropId == num && _1 == SeaInfoCnf;
		m_dropId = num;
		if (num2)
		{
			return;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(num, out var _3);
		int num3 = Mathf.Min(m_rewardItemStateCtrls.Count, _3.Count);
		for (int i = 0; i < num3; i++)
		{
			BagItem bagItem = _3.get_Item(i);
			CommonUIStateController commonUIStateController = m_rewardItemStateCtrls.get_Item(i);
			CommonItemIconUIController componentInChildren = commonUIStateController.gameObject.GetComponentInChildren<CommonItemIconUIController>();
			if (null == componentInChildren)
			{
				componentInChildren = CommonItemIconUIController.CreateItemIcon(commonUIStateController.transform, bagItem, true, true);
			}
			else
			{
				componentInChildren.SetItemInfo(bagItem);
			}
			commonUIStateController.SetToUIStateExtra(flag ? "Got" : "Normal");
		}
		for (int j = num3; j < m_rewardItemStateCtrls.Count; j++)
		{
			m_rewardItemStateCtrls.get_Item(j).SetToUIStateExtra("Normal", true);
			m_rewardItemStateCtrls.get_Item(j).SetActiveSafely(_1: false);
		}
	}
}
