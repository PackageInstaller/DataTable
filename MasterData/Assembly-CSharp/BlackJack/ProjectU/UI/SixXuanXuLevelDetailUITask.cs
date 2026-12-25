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

	public static void StartUITask(UIIntent p1, int p2, int p3, Action<bool> p4 = null, Action<bool> p5 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SixXuanXuLevelDetailUITask).Name);
		uIIntentReturnable.SetParam("EntryId", p2);
		uIIntentReturnable.SetParam("LevelId", p3);
		UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p5);
	}

	public SixXuanXuLevelDetailUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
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
				PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
			}
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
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

	private void OnBackButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				ReturnPrevUITask();
			}
		});
	}

	private void OnFightButtonClick(UIControllerBase p1)
	{
		if (m_levelInfo == null)
		{
			return;
		}
		int p2 = int.MinValue;
		if (GameStaticVar.gamePlayer == null || !GameStaticVar.gamePlayer._0024Vfe(m_entryId, m_levelInfo.ID, out p2))
		{
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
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

	private void OnResetButtonClick(UIControllerBase p1)
	{
		if (m_levelInfo == null || !SixXuanXuUtil.IsChallengeLevel(m_levelInfo))
		{
			return;
		}
		int p2 = int.MinValue;
		if (GameStaticVar.gamePlayer == null || !GameStaticVar.gamePlayer._0024Wfe(m_entryId, m_levelInfo.ID, out p2))
		{
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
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

	private void OnHeroItemClick(CharSimpleInfo p1)
	{
		if (p1 != null)
		{
			CharacterSinlgeDetailUITask.StartUITask(p1, null, p3: false);
		}
	}
}
