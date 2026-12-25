using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationGroupLevelItemUIUIController : UIControllerBase
{
	private Transform[] m_itemDummy;

	private GameObject[] m_gotObjects;

	private List<CommonItemIconUIController> m_itemCtrls;

	public ConfigDataGDTribulationLevelInfo LevelInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./UnlockGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTitleText;

	[AutoBind("./UnlockGroup/ChapterFontGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_passTipTrans;

	[AutoBind("./UnlockGroup/LevelGroup/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelValueText;

	[AutoBind("./UnlockGroup/AchGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achieveValueText;

	[AutoBind("./UnlockGroup/AchGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_achieveButton;

	[AutoBind("./UnlockGroup/BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_battleButton;

	[AutoBind("./UnlockGroup/ItemGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy1;

	[AutoBind("./UnlockGroup/ItemGroup/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy2;

	[AutoBind("./UnlockGroup/ItemGroup/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy3;

	[AutoBind("./UnlockGroup/ItemGroup/ItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy4;

	[AutoBind("./UnlockGroup/ItemGroup/ItemDummy5", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy5;

	[AutoBind("./UnlockGroup/GotGroup/Got1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_got1;

	[AutoBind("./UnlockGroup/GotGroup/Got2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_got2;

	[AutoBind("./UnlockGroup/GotGroup/Got3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_got3;

	[AutoBind("./UnlockGroup/GotGroup/Got4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_got4;

	[AutoBind("./UnlockGroup/GotGroup/Got5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_got5;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemDummy = new Transform[5] { m_itemDummy1, m_itemDummy2, m_itemDummy3, m_itemDummy4, m_itemDummy5 };
		m_gotObjects = new GameObject[5] { m_got1, m_got2, m_got3, m_got4, m_got5 };
		m_itemCtrls = new List<CommonItemIconUIController>(5);
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		for (int i = 0; i < 5; i++)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset, m_itemDummy[i]);
			PrefabControllerCreater.CreateAllControllers(gameObject);
			CommonItemIconUIController component = gameObject.GetComponent<CommonItemIconUIController>();
			component.RegisterDefaultItemClick();
			m_itemCtrls.Add(component);
			m_itemCtrls.get_Item(i).SetActiveSafely(p2: false);
		}
	}

	public override void Clear()
	{
		base.Clear();
		m_itemCtrls.Clear();
		m_itemCtrls = null;
	}

	public void UpdateView(ConfigDataGDTribulationLevelInfo p1)
	{
		LevelInfo = p1;
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1.NormalBattleInfo.BattleSceneID);
		if (configDataBattleSceneInfo != null)
		{
			m_levelTitleText.SetTextSafely(configDataBattleSceneInfo.SceneName);
			m_levelValueText.SetTextSafely(configDataBattleSceneInfo.DefaultNpcLevel);
			m_mainStateCtrl.SetToUIStateExtra(GDTribulationMainUtil.IsLevelUnlock(p1.EntryId, p1.ID) ? "Normal" : "Lock");
			UpdateRewardInfo(p1);
			UpdateAchieveInfo(configDataBattleSceneInfo);
		}
	}

	private void UpdateRewardInfo(ConfigDataGDTribulationLevelInfo p1)
	{
		for (int i = 0; i < 5; i++)
		{
			m_itemCtrls.get_Item(i).SetActiveSafely(p2: false);
			m_gotObjects[i].SetActiveSafely(p2: false);
		}
		UIUtility.RefreshItemCtrlListByDropGroup(m_itemCtrls, p1.NormalBattleInfo.FirstPassDropId, p3: true);
		bool flag = GDTribulationMainUtil.GetGDTribulationLevelInfo(p1.ID)?.FirstPass ?? false;
		m_passTipTrans.SetActiveSafely(flag);
		if (!flag)
		{
			return;
		}
		for (int j = 0; j < 5; j++)
		{
			if (m_itemCtrls.get_Item(j).gameObject.activeSelf)
			{
				m_itemCtrls.get_Item(j).ShowGreyState();
				m_gotObjects[j].SetActiveSafely(p2: true);
			}
		}
	}

	private void UpdateAchieveInfo(ConfigDataBattleSceneInfo p1)
	{
		List<ConfigDataBattleAchievementInfo> list = BattleHelper._0024HVb(p1, BattleType.BattleType_None);
		int num = 0;
		int num2 = 0;
		foreach (ConfigDataBattleAchievementInfo item in list)
		{
			if (!item.IsHide)
			{
				if (AchievementUtility.IsAchievementCompleted(item.ID))
				{
					num2++;
				}
				num++;
			}
		}
		m_achieveValueText.SetTextSafely($"{num2}/{num}");
	}
}
