using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class SixXuanXuLevelDetailUITask : UITask
{
	public const string ParamKey_EntryId = "EntryId";

	public const string ParamKey_LevelId = "LevelId";

	private SixXuanXuLevelDetailUIController m_mainCtrl;

	private ConfigDataSixXuanXuLevelInfo m_levelInfo;

	private SixXuanXuLevelRecordInfo m_recordInfo;

	private int m_entryId;

	private int m_levelId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "SixXuanXuLevelDetailUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB71LiuDaoGuiXuPrefab/OB71LiuDaoChapterDetailUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SixXuanXuLevelDetailUILayer",
			m_attachPath = "./",
			m_ctrlName = "SixXuanXuLevelDetailUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SixXuanXuLevelDetailUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent _1, int _1, int _1, Action<bool> _1 = null, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SixXuanXuLevelDetailUITask).Name);
		uIIntentReturnable.SetParam("EntryId", _1);
		uIIntentReturnable.SetParam("LevelId", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1);
	}

	public SixXuanXuLevelDetailUITask(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SixXuanXuLevelDetailUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnHeroItemClick += OnHeroItemClick;
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_fightButton", OnFightButtonClick);
			m_mainCtrl.SetButtonClickListener("m_resetButton", OnResetButtonClick);
		}
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnHeroItemClick -= OnHeroItemClick;
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", null);
			m_mainCtrl.SetButtonClickListener("m_fightButton", null);
			m_mainCtrl.SetButtonClickListener("m_resetButton", null);
		}
		base.OnStop();
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		RefreshData();
	}

	protected override void UpdateView()
	{
		if (!(m_mainCtrl == null))
		{
			m_mainCtrl.UpdateView(m_entryId, m_levelInfo, m_recordInfo);
			if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
			{
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
			}
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>("EntryId");
			m_levelId = uIIntentCustom.GetStructParam<int>("LevelId");
		}
	}

	private void RefreshData()
	{
		m_levelInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuLevelInfo(m_levelId);
		m_recordInfo = SixXuanXuUtil.GetLevelRecord(m_entryId, m_levelId);
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				ReturnPrevUITask();
			}
		});
	}

	private void OnFightButtonClick(UIControllerBase _1)
	{
		if (m_levelInfo == null)
		{
			return;
		}
		int _2 = int.MinValue;
		if (GameStaticVar.gamePlayer == null || !GameStaticVar.gamePlayer._0024nee(m_entryId, m_levelInfo.ID, out _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
		}
		else
		{
			if (SixXuanXuUtil.GetBattleSceneConfig(m_levelInfo) == null)
			{
				return;
			}
			new SixXuanXuBattleStartNetTask(m_entryId, m_levelInfo.ID).Send((SixXuanXuBattleStartNetTask sixXuanXuBattleStartNetTask) =>
			{
				if (sixXuanXuBattleStartNetTask != null)
				{
					if (sixXuanXuBattleStartNetTask.Result != 0)
					{
						TipWindowUITask.ShowTipWindow(sixXuanXuBattleStartNetTask.Result, TipWindowUITask.TipType.Normal);
					}
					else
					{
						BattleStaticVar.PreIntent = SixXuanXuUtil.GetMainUITaskIntent();
						Singleton<HappeningManager>.Instance.StartHappening(BattleType.BattleType_SixXuanXu, m_levelInfo.BattleSceneId, null);
					}
				}
			});
		}
	}

	private void OnResetButtonClick(UIControllerBase _1)
	{
		if (m_levelInfo == null || !SixXuanXuUtil.IsChallengeLevel(m_levelInfo))
		{
			return;
		}
		int _2 = int.MinValue;
		if (GameStaticVar.gamePlayer == null || !GameStaticVar.gamePlayer._0024oee(m_entryId, m_levelInfo.ID, out _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		MessageBox.Show(StringTableId.StringTableId_JiuRuCompanionResetTip, () =>
		{
			new SixXuanXuChallengeResetNetTask(m_entryId, m_levelInfo.ID).Send((SixXuanXuChallengeResetNetTask sixXuanXuChallengeResetNetTask) =>
			{
				if (sixXuanXuChallengeResetNetTask != null)
				{
					if (sixXuanXuChallengeResetNetTask.Result != 0)
					{
						TipWindowUITask.ShowTipWindow(sixXuanXuChallengeResetNetTask.Result, TipWindowUITask.TipType.Normal);
					}
					else
					{
						RefreshData();
						StartUpdatePipeLine();
					}
				}
			});
		}, null);
	}

	private void OnHeroItemClick(CharSimpleInfo _1)
	{
		if (_1 != null)
		{
			CharacterSinlgeDetailUITask.StartUITask(_1, null, false);
		}
	}
}
