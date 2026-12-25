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

	public void UpdateLevel(int p1, ConfigDataUnrealSeaInfo p2)
	{
		SeaInfoCnf = p2;
		m_title.text = p2.Name;
		m_infoTxt.text = SeaInfoCnf.Scenario;
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(p1);
		bool flag = GameStaticVar.gamePlayer._0024Qae(p2.ID);
		GameStaticVar.gamePlayer._0024Rae(configDataUnrealSeaSetting.ActivityID, p2.ID, out var _);
		ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ((p2.BattleSectionId > 0) ? ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(p2.BattleSectionId) : null);
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ((configDataUnrealSeaBattleSectionInfo != null && configDataUnrealSeaBattleSectionInfo.StartLevel > 0) ? ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel) : null);
		m_energyValueText.text = ((flag || configDataUnrealSeaLevelInfo == null) ? "0" : configDataUnrealSeaLevelInfo.FirstEnergySuccess.ToString());
		m_energyGroup.SetActiveSafely(!flag);
		if (configDataUnrealSeaLevelInfo == null)
		{
			return;
		}
		int num = (UnRealSea3DBLZCUtil.IsPermanentSetting(p1) ? configDataUnrealSeaLevelInfo.CommonFirstRewardDropId : configDataUnrealSeaLevelInfo.FirstRewardDropId);
		bool num2 = m_dropId == num && p2 == SeaInfoCnf;
		m_dropId = num;
		if (num2)
		{
			return;
		}
		CommonLogicUtil.ConvertDropIdToBagItemBase(num, out var p4);
		int num3 = Mathf.Min(m_rewardItemStateCtrls.Count, p4.Count);
		for (int i = 0; i < num3; i++)
		{
			BagItem bagItem = p4.get_Item(i);
			CommonUIStateController commonUIStateController = m_rewardItemStateCtrls.get_Item(i);
			CommonItemIconUIController componentInChildren = commonUIStateController.gameObject.GetComponentInChildren<CommonItemIconUIController>();
			if (null == componentInChildren)
			{
				componentInChildren = CommonItemIconUIController.CreateItemIcon(commonUIStateController.transform, bagItem, p3: true, p4: true);
			}
			else
			{
				componentInChildren.SetItemInfo(bagItem);
			}
			commonUIStateController.SetToUIStateExtra(flag ? "Got" : "Normal");
		}
		for (int j = num3; j < m_rewardItemStateCtrls.Count; j++)
		{
			m_rewardItemStateCtrls.get_Item(j).SetToUIStateExtra("Normal", p2: true);
			m_rewardItemStateCtrls.get_Item(j).SetActiveSafely(p2: false);
		}
	}
}
