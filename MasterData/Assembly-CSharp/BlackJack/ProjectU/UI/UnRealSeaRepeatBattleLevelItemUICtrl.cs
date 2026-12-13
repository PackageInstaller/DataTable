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

public sealed class UnRealSeaRepeatBattleLevelItemUICtrl : UIControllerBase
{
	private ConfigDataUnrealSeaLevelInfo m_Cfg;

	private int m_iEnergyCost;

	private int m_iActivityID;

	private bool m_activityEnd;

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

	[AutoBind("./SweepButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnSweep;

	[AutoBind("./BlessingBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBlessing;

	[AutoBind("./BattleButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goRedMark;

	[AutoBind("./ChapterFontGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goPass;

	[AutoBind("./ChapterFontGroup/Good", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goPerfect;

	[AutoBind("./ChapterFontGroup/Clear", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goClear;

	[AutoBind("./GotGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goGot;

	public CommonUIStateController m_uiState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_uiState = transform.GetComponent<CommonUIStateController>();
		m_btnStart.onClick.AddListener(OnStart);
		m_btnSweep.OnClick.AddListener(OnSweep);
		if (m_btnBlessing != null)
		{
			m_btnBlessing.OnClick.AddListener(OnBlessBtnClicked);
		}
	}

	public void Init()
	{
		m_uiState = transform.GetComponent<CommonUIStateController>();
		m_btnStart.onClick.RemoveListener(OnStart);
		m_btnStart.onClick.AddListener(OnStart);
		m_btnSweep.OnClick.RemoveListener(OnSweep);
		m_btnSweep.OnClick.AddListener(OnSweep);
		if (m_btnBlessing != null)
		{
			m_btnBlessing.OnClick.RemoveListener(OnBlessBtnClicked);
			m_btnBlessing.OnClick.AddListener(OnBlessBtnClicked);
		}
	}

	public void ShowItem(ConfigDataUnrealSeaLevelInfo _1, int _1, bool _1, GameObjectPool<CommonItemIconUIController> _1, bool _1 = false)
	{
		m_Cfg = _1;
		m_iActivityID = _1;
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		bool flag = false;
		m_txtEnergyCount.text = "";
		m_txtName.text = ConfigDataUtils._0024kGb(_1.DescStrKey);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1.BattleSceneId);
		if (configDataBattleSceneInfo != null)
		{
			string arg = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_LevelFormat), configDataBattleSceneInfo.DefaultNpcLevel);
			m_txtLevel.text = $"[{arg}]";
		}
		else
		{
			m_txtLevel.text = "";
		}
		m_iEnergyCost = 0;
		m_goGot.SetActiveSafely(_1: false);
		if (_1)
		{
			flag = projectUPlayerContext.GamePlayer._0024WTD(m_Cfg.ID);
			m_iEnergyCost = (flag ? m_Cfg.EnergySuccess : m_Cfg.FirstEnergySuccess);
			m_txtEnergyCount.text = m_iEnergyCost.ToString();
			CommonLogicUtil.ConvertDropIdToBagItemBase(flag ? m_Cfg.DropId : m_Cfg.FirstRewardDropId, out var _2);
			if ((_2.Count == 0) & flag)
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(_1.FirstRewardDropId, out _2);
				m_goGot.SetActiveSafely(_1: true);
			}
			int i;
			for (i = 0; i < _2.Count && i < m_goRwdRoot.transform.childCount; i++)
			{
				CommonItemIconUIController commonItemIconUIController = _1.Allocate();
				commonItemIconUIController.transform.SetParent(m_goRwdRoot.transform.GetChild(i), worldPositionStays: false);
				commonItemIconUIController.SetItemInfo(_2.get_Item(i), _2.get_Item(i).m_count > 0);
				commonItemIconUIController.RegisterDefaultItemClick();
				if (m_goGot.activeSelf)
				{
					m_goGot.transform.GetChild(i).SetActiveSafely(_1: true);
				}
			}
			if (m_goGot.activeSelf)
			{
				for (; i < m_goGot.transform.childCount; i++)
				{
					m_goGot.transform.GetChild(i).SetActiveSafely(_1: false);
				}
			}
		}
		m_goRedMark.SetActiveSafely(_1: false);
		m_btnSweep.SetActiveSafely(_1: false);
		m_btnBlessing.SetActiveSafely(_1: false);
		m_activityEnd = _1;
		CommonUIStateController component = m_btnStart.GetComponent<CommonUIStateController>();
		if (component != null)
		{
			if (_1)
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
			m_goPass.SetActiveSafely(_1: true);
			m_goPerfect.SetActiveSafely(_1: false);
			m_goClear.SetActiveSafely(_1: true);
			m_btnSweep.SetActiveSafely(!_1 && !OperateActivityUIUtil.IsPastActivity(_1));
			m_btnBlessing.SetActiveSafely(!_1);
			return;
		}
		if (_1)
		{
			if (m_uiState != null)
			{
				m_uiState.SetToUIStateExtra("Normal");
			}
			if (m_goRedMark != null)
			{
				m_goRedMark.SetActiveSafely(!_1 && UnRealSeaDetailUICtrl.HasNewBattle(_1.BattleSceneId));
			}
		}
		else if (m_uiState != null)
		{
			m_uiState.SetToUIStateExtra("Grey");
		}
		m_goPass.SetActiveSafely(_1: false);
	}

	public void OnStart()
	{
		if (!UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, m_Cfg.BattleSceneId))
		{
			if (m_activityEnd)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			else if (!(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024bDD(m_iEnergyCost))
			{
				TipWindowUITask.ShowTipWindow(2005, TipWindowUITask.TipType.Normal);
				BuyEnergyUITask.StartUITask();
			}
			else
			{
				UnRealSeaDetailUICtrl.ClearNew(m_Cfg.BattleSceneId);
				CacheBattlePreIntent();
				new UnRealSeaBattleReqNetTask(m_iActivityID, m_Cfg).Start();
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

	public void OnSweep()
	{
		if (OperateActivityUIUtil.IsPastActivity(m_iActivityID))
		{
			return;
		}
		if (m_activityEnd)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			return;
		}
		if (!(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024DuD(m_iActivityID, m_Cfg.ID, out var ))
		{
			TipWindowUITask.ShowTipWindow(, TipWindowUITask.TipType.Normal);
			if ( == 2005)
			{
				BuyEnergyUITask.StartUITask();
			}
			return;
		}
		BattleResultDataCollection collection = new BattleResultDataCollection();
		collection.Init();
		collection.CollectFromGamePlayer();
		UnRealSeaBattleSweepReqNetTask netTask = new UnRealSeaBattleSweepReqNetTask(m_iActivityID, m_Cfg);
		netTask.EventOnUnrealSeaDlgRecRewardAck = (int num, int num2, List<BagItem> list) =>
		{
			if (num == 0)
			{
				collection.CollectFromTaskAfterReceive(netTask);
				SweepResultUITask.StartTaskUnRealSea(m_iActivityID, num2, collection, null, delegate
				{
					Singleton<EventManager>.Instance._0024RNb(EventID.Bag_ItemChange);
				});
			}
			else
			{
				TipWindowUITask.ShowTipWindow(num, TipWindowUITask.TipType.Normal);
			}
		};
		netTask.Start();
	}

	public void OnBlessBtnClicked()
	{
		UnchartedBlessTipUITask.StartTask(m_btnBlessing.transform as RectTransform);
	}

	public void ShowAchievementUITask()
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(m_Cfg.BattleSceneId);
		if (configDataBattleSceneInfo != null)
		{
			AchievementUITask.Show(configDataBattleSceneInfo);
		}
	}
}
