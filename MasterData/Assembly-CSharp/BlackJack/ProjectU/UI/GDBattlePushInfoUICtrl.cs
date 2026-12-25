using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDBattlePushInfoUICtrl : UIControllerBase
{
	private Transform[] m_itemDummy;

	private GameObject[] m_gotObjects;

	private List<CommonItemIconUIController> m_itemCtrls;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGButton;

	[AutoBind("./Detail/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Detail/LevelAndAchieveGroup/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelValueText;

	[AutoBind("./Detail/LevelAndAchieveGroup/AchieveGroup/AchieveValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achieveValueText;

	[AutoBind("./Detail/LevelAndAchieveGroup/AchieveGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_achieveButton;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_gotoButton;

	[AutoBind("./Detail/ItemGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy1;

	[AutoBind("./Detail/ItemGroup/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy2;

	[AutoBind("./Detail/ItemGroup/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy3;

	[AutoBind("./Detail/ItemGroup/ItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy4;

	[AutoBind("./Detail/ItemGroup/ItemDummy5", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy5;

	[AutoBind("./Detail/ItemGroup/Got1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_got1;

	[AutoBind("./Detail/ItemGroup/Got2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_got2;

	[AutoBind("./Detail/ItemGroup/Got3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_got3;

	[AutoBind("./Detail/ItemGroup/Got4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_got4;

	[AutoBind("./Detail/ItemGroup/Got5", AutoBindAttribute.InitState.NotInit, false)]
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

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainStateCtrl, p1 ? "Show" : "Close");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, uIPlayingEffectInfo);
	}

	public void UpdateView(ConfigDataGDTribulationNormalBattleInfo p1, ConfigDataBattleSceneInfo p2)
	{
		m_titleText.SetTextSafely(p2.SceneName);
		m_descText.SetTextSafely(p1.SceneDesc);
		m_levelValueText.SetTextSafely(p2.DefaultNpcLevel);
		UpdateRewardInfo(p1);
		UpdateAchieveInfo(p2);
	}

	private void UpdateRewardInfo(ConfigDataGDTribulationNormalBattleInfo p1)
	{
		for (int i = 0; i < 5; i++)
		{
			m_itemCtrls.get_Item(i).SetActiveSafely(p2: false);
			m_gotObjects[i].SetActiveSafely(p2: false);
		}
		UIUtility.RefreshItemCtrlListByDropGroup(m_itemCtrls, p1.FirstPassDropId, p3: true);
		GDTribulationLevelInfo gDTribulationLevelInfo = GDTribulationMainUtil.GetGDTribulationLevelInfo(p1.ID);
		if (gDTribulationLevelInfo == null || !gDTribulationLevelInfo.FirstPass)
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
