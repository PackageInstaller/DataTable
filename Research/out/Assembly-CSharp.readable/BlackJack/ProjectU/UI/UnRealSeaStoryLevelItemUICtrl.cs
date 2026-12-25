using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class UnRealSeaStoryLevelItemUICtrl : UIControllerBase
{
	public List<CommonItemIconUIController> m_rwditemList = new List<CommonItemIconUIController>();

	private ConfigDataUnrealSeaBattleSectionInfo m_Cfg;

	private ConfigDataUnrealSeaLevelInfo m_lvCfg;

	private int m_activityID;

	private bool m_activityEnd;

	private int m_iEnergyCost;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtLevel;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRwdRoot;

	[AutoBind("./EngryGroup/CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtEnergyCount;

	[AutoBind("./BattleButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnStart;

	[AutoBind("./ChapterFontGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goPass;

	[AutoBind("./ChapterFontGroup/Good", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goPerfect;

	[AutoBind("./ChapterFontGroup/Clear", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goClear;

	[AutoBind("./BattleButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRedMark;

	[AutoBind("./GotGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goGot;

	public CommonUIStateController m_uiState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_uiState = transform.GetComponent<CommonUIStateController>();
		m_btnStart.onClick.AddListener(OnStart);
	}

	public void Init()
	{
		m_uiState = transform.GetComponent<CommonUIStateController>();
		m_btnStart.onClick.RemoveListener(OnStart);
		m_btnStart.onClick.AddListener(OnStart);
	}

	public void ShowItem(int p1, ConfigDataUnrealSeaBattleSectionInfo p2, ConfigDataUnrealSeaLevelInfo p3, GameObjectPool<CommonItemIconUIController> p4, bool p5 = false)
	{
		m_Cfg = p2;
		m_activityID = p1;
		m_lvCfg = p3;
		m_txtName.text = ConfigDataUtils._0024Shb(p3.DescStrKey);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p3.BattleSceneId);
		if (configDataBattleSceneInfo != null)
		{
			string arg = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_LevelFormat), configDataBattleSceneInfo.DefaultNpcLevel);
			m_txtLevel.text = $"[{arg}]";
		}
		else
		{
			m_txtLevel.text = "";
		}
		bool flag = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024qae(m_lvCfg.ID);
		m_goGot.SetActiveSafely(p2: false);
		CommonLogicUtil.ConvertDropIdToBagItemBase(flag ? p3.DropId : p3.FirstRewardDropId, out var p6);
		if ((p6.Count == 0) & flag)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(p3.FirstRewardDropId, out p6);
			m_goGot.SetActiveSafely(p2: true);
		}
		int i;
		for (i = 0; i < p6.Count && i < m_goRwdRoot.transform.childCount; i++)
		{
			CommonItemIconUIController commonItemIconUIController = p4.Allocate();
			commonItemIconUIController.transform.SetParent(m_goRwdRoot.transform.GetChild(i), worldPositionStays: false);
			commonItemIconUIController.SetItemInfo(p6.get_Item(i), p6.get_Item(i).m_count > 0);
			commonItemIconUIController.RegisterDefaultItemClick();
			if (m_goGot.activeSelf)
			{
				m_goGot.transform.GetChild(i).SetActiveSafely(p2: true);
			}
		}
		if (m_goGot.activeSelf)
		{
			for (; i < m_goGot.transform.childCount; i++)
			{
				m_goGot.transform.GetChild(i).SetActiveSafely(p2: false);
			}
		}
		m_txtEnergyCount.text = "";
		m_iEnergyCost = (flag ? m_lvCfg.EnergySuccess : m_lvCfg.FirstEnergySuccess);
		m_txtEnergyCount.text = m_iEnergyCost.ToString();
		m_goRedMark.SetActiveSafely(p2: false);
		m_activityEnd = p5;
		CommonUIStateController component = m_btnStart.GetComponent<CommonUIStateController>();
		if (component != null)
		{
			if (p5)
			{
				component.SetToUIStateExtra("Grey");
			}
			else
			{
				component.SetToUIStateExtra("Normal");
			}
		}
		if (flag)
		{
			if (m_uiState != null)
			{
				m_uiState.SetToUIStateExtra("Normal");
			}
			m_goPass.SetActiveSafely(p2: true);
			m_goPerfect.SetActiveSafely(p2: false);
			m_goClear.SetActiveSafely(p2: true);
			return;
		}
		if (m_uiState != null)
		{
			m_uiState.SetToUIStateExtra("First");
		}
		m_goPass.SetActiveSafely(p2: false);
		if (m_goRedMark != null)
		{
			m_goRedMark.SetActiveSafely(!p5 && UnRealSeaDetailUICtrl.HasNewBattle(p3.BattleSceneId));
		}
	}

	public void OnStart()
	{
		if (!UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, m_lvCfg.BattleSceneId))
		{
			if (m_activityEnd)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			else if (!(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024BJD(m_iEnergyCost))
			{
				TipWindowUITask.ShowTipWindow(2005, TipWindowUITask.TipType.Normal);
				BuyEnergyUITask.StartUITask();
			}
			else
			{
				UnRealSeaDetailUICtrl.ClearNew(m_lvCfg.BattleSceneId);
				CacheBattlePreIntent();
				new UnRealSeaBattleReqNetTask(m_activityID, m_lvCfg).Start();
			}
		}
	}

	private void CacheBattlePreIntent()
	{
		MultiplexLinearActivityUITask multiplexLinearActivityUITask = UIUtility.FindUITaskWithType<MultiplexLinearActivityUITask>();
		if (multiplexLinearActivityUITask != null)
		{
			BattleStaticVar.PreIntent = multiplexLinearActivityUITask.CurrentIntent;
			return;
		}
		UnRealSeaManualUITask unRealSeaManualUITask = UIUtility.FindUITaskWithType<UnRealSeaManualUITask>();
		if (unRealSeaManualUITask != null)
		{
			BattleStaticVar.PreIntent = unRealSeaManualUITask.CurrentIntent;
		}
	}
}
