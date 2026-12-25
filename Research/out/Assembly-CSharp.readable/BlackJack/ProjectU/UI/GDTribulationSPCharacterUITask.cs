using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class GDTribulationSPCharacterUITask(string p1) : UITask(typeof(GDTribulationSPCharacterUITask).Name)
{
	private static string ParamKey_EntryId = "EntryId";

	private static string ParamKey_SpCharInfo = "SpCharInfo";

	private int m_entryId;

	private GDTribulationSPCharInfo m_spCharInfo;

	private GDTribulationSPCharacterUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GDTribulationSPCharacterUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/ShenMoJieQiHeroDetailUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GDTribulationSPCharacterUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDTribulationSPCharacterUIController"),
			m_ctrlName = "GDTribulationSPCharacterUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GDTribulationSPCharacterUITask StartUITask(UIIntent p1, int p2, int p3)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(p2);
		if (gDTribulationEntryInfo == null || !gDTribulationEntryInfo.SPCharInfos.ContainsKey(p3))
		{
			return null;
		}
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(GDTribulationSPCharacterUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, p2);
		uIIntentReturnable.SetParam(ParamKey_SpCharInfo, gDTribulationEntryInfo.SPCharInfos.get_Item(p3));
		GDTribulationSPCharacterUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as GDTribulationSPCharacterUITask;
		if (obj == null)
		{
			Debug.LogError("start GDTribulationSPCharacterUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_descButton", null);
			m_mainCtrl.SetButtonClickListener("m_restButton", null);
			m_mainCtrl.SetButtonClickListener("m_changeTreasureButton", null);
			m_mainCtrl.SetButtonClickListener("m_selectTreasureButton", null);
			m_mainCtrl.SetButtonClickListener("m_energyBuyButton", null);
			m_mainCtrl.SetButtonClickListener("m_jueXueHuaShenButton", null);
			m_mainCtrl.SetButtonClickListener("m_equipButton", null);
			m_mainCtrl.SetButtonClickListener("m_spButton1", null);
			m_mainCtrl.SetButtonClickListener("m_spButton2", null);
			m_mainCtrl.EventOnSkillBuyButtonClick -= OnSkillLearnButtonClick;
			m_mainCtrl.EventOnSkillItemClick -= OnSkillItemClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GDTribulationSPCharacterUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_restButton", OnResetButtonClick);
			m_mainCtrl.SetButtonClickListener("m_changeTreasureButton", OnChangeTreasureButtonClick);
			m_mainCtrl.SetButtonClickListener("m_selectTreasureButton", OnChangeTreasureButtonClick);
			m_mainCtrl.SetButtonClickListener("m_energyBuyButton", OnEnergyBuyButtonClick);
			m_mainCtrl.SetButtonClickListener("m_jueXueHuaShenButton", OnJueXueHuaShenButtonClick);
			m_mainCtrl.SetButtonClickListener("m_equipButton", OnEquipSeparatorBtnClick);
			m_mainCtrl.SetButtonClickListener("m_spButton1", OnSpButton1Click);
			m_mainCtrl.SetButtonClickListener("m_spButton2", OnSpButton2Click);
			m_mainCtrl.EventOnSkillBuyButtonClick += OnSkillLearnButtonClick;
			m_mainCtrl.EventOnSkillItemClick += OnSkillItemClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = m_currPipeLineCtx.m_isTaskResume;
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_entryId, m_spCharInfo);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(m_entryId);
			if (gDTribulationEntryInfo != null)
			{
				EquipSeparatorWrapper.EnterEquipSeparator(Name, gDTribulationEntryInfo.Config.ESType);
			}
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnSpButton1Click(UIControllerBase p1)
	{
		Debug.Log("GDTribulationSPCharacterUITask.OnSpButtonClick");
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataGDTribulationEntryInfo.SPItemID);
		CommonUITask.Instance.ShowItemDescView(configDataItemInfo.ItemType, configDataItemInfo.ID, m_mainCtrl.m_spButton1.gameObject);
	}

	private void OnSpButton2Click(UIControllerBase p1)
	{
		Debug.Log("GDTribulationSPCharacterUITask.OnSpButtonClick");
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataGDTribulationEntryInfo.SPItemID);
		CommonUITask.Instance.ShowItemDescView(configDataItemInfo.ItemType, configDataItemInfo.ID, m_mainCtrl.m_spButton2.gameObject);
	}

	private void OnSkillItemClick(int p1, SkillTypeEnum p2)
	{
		Debug.Log("GDTribulationSPCharacterUITask.OnSkillItemClick");
		CommonSkillDescUITask.StartUITask(p1, p2);
	}

	private void OnEnergyBuyButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationSPCharacterUITask.OnEnergyBuyButtonClick");
		Action p2 = () =>
		{
			int preEnergy = GDTribulationMainUtil.GetSpCharacterEnergy(m_entryId, m_spCharInfo.CharId);
			GDSpCharacterEnergyBuyNetTask gDSpCharacterEnergyBuyNetTask = new GDSpCharacterEnergyBuyNetTask(m_entryId, m_spCharInfo.CharId);
			gDSpCharacterEnergyBuyNetTask.EventOnStop += (Task task) =>
			{
				if (task is GDSpCharacterEnergyBuyNetTask { IsNetworkError: false } gDSpCharacterEnergyBuyNetTask2)
				{
					if (gDSpCharacterEnergyBuyNetTask2.Result != 0)
					{
						TipWindowUITask.ShowTipWindow(gDSpCharacterEnergyBuyNetTask2.Result, TipWindowUITask.TipType.Normal);
					}
					else
					{
						StartUpdatePipeLine();
						int spCharacterEnergy = GDTribulationMainUtil.GetSpCharacterEnergy(m_entryId, m_spCharInfo.CharId);
						m_mainCtrl.ShowEnergyUpgradeEffect(preEnergy, spCharacterEnergy);
					}
				}
			};
			gDSpCharacterEnergyBuyNetTask.Start();
		};
		int needSPPoints = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId).SPCharSetupCfg.GetNeedSPPoints(m_spCharInfo.UpInnerCosts + 1);
		MessageBox.Show(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_GDTSpCharacterBuyEnergyTip), needSPPoints), p2, null);
	}

	private void OnSkillLearnButtonClick(int p1, SkillTypeEnum p2)
	{
		Debug.Log("GDTribulationSPCharacterUITask.OnSkillLearnButtonClick");
		Action p3 = () =>
		{
			GDSpCharacterLearnSkillNetTask gDSpCharacterLearnSkillNetTask = new GDSpCharacterLearnSkillNetTask(m_entryId, m_spCharInfo.CharId, p1);
			gDSpCharacterLearnSkillNetTask.EventOnStop += (Task task) =>
			{
				if (task is GDSpCharacterLearnSkillNetTask { IsNetworkError: false } gDSpCharacterLearnSkillNetTask2)
				{
					if (gDSpCharacterLearnSkillNetTask2.Result != 0)
					{
						TipWindowUITask.ShowTipWindow(gDSpCharacterLearnSkillNetTask2.Result, TipWindowUITask.TipType.Normal);
					}
					else
					{
						StartUpdatePipeLine();
						EquipSeparatorWrapper.GetStaticActor(m_spCharInfo.CharId, p2: true);
					}
				}
			};
			gDSpCharacterLearnSkillNetTask.Start();
		};
		int num = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId)?.SPCharSetupCfg.Study3CNeedSp ?? 0;
		MessageBox.Show(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_GDTSpCharacterStudySkillTip), num), p3, null);
	}

	private void OnJueXueHuaShenButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationSPCharacterUITask.OnJueXueHuaShenButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_GDTribulationSPCharSkill);
	}

	private void OnEquipSeparatorBtnClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationSPCharacterUITask.OnEquipSeparatorBtnClick");
		if (!GDTribulationMainUtil.IsFuncOpen(m_entryId, p2: true))
		{
			return;
		}
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(m_entryId);
		if (configDataGDTribulationEntryInfo == null)
		{
			return;
		}
		EquipSeparatorMainUITask.StartUITask(configDataGDTribulationEntryInfo.ESType, m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		}, CharacterSortType.Power, m_spCharInfo.CharId);
	}

	private void OnResetButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationSPCharacterUITask.ResetButtonClick");
		MessageBox.Show(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_GDTSpCharacterResetTip), GDTribulationSpUtil.GetSPCharacterCostPoint(m_entryId, m_spCharInfo.CharId)), OnResetButtonSecondConfirm, null);
	}

	private void OnResetButtonSecondConfirm()
	{
		bool flag = false;
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(m_entryId);
		if (gDTribulationEntryInfo.LevelInfos != null)
		{
			foreach (KeyValuePair<int, GDTribulationLevelInfo> levelInfo in gDTribulationEntryInfo.LevelInfos)
			{
				if (ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(levelInfo.Value.LevelID).LevelType != GDTribulationLevelType.GDTribulationLevelType_BossBattle || levelInfo.Value.BattleRecordInfos == null)
				{
					continue;
				}
				foreach (GDTribulationBattleRecordInfo battleRecordInfo in levelInfo.Value.BattleRecordInfos)
				{
					if (battleRecordInfo.CharInfos.Find((CharSimpleInfo p1) => p1.CharId == m_spCharInfo.CharId) != null)
					{
						flag = true;
						break;
					}
				}
			}
		}
		if (flag)
		{
			MessageBox.Show(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_GDTSpCharacterResetTip2), GDTribulationSpUtil.GetSPCharacterCostPoint(m_entryId, m_spCharInfo.CharId)), DoResetChar, null);
		}
		else
		{
			DoResetChar();
		}
	}

	private void DoResetChar()
	{
		GDSpCharacterResetNetTask gDSpCharacterResetNetTask = new GDSpCharacterResetNetTask(m_entryId, m_spCharInfo.CharId);
		gDSpCharacterResetNetTask.EventOnStop += (Task p1) =>
		{
			if (p1 is GDSpCharacterResetNetTask { IsNetworkError: false } gDSpCharacterResetNetTask2)
			{
				if (gDSpCharacterResetNetTask2.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(gDSpCharacterResetNetTask2.Result, TipWindowUITask.TipType.Normal);
				}
				else
				{
					EquipSeparatorWrapper.GetStaticActor(m_spCharInfo.CharId, p2: true);
					StartUpdatePipeLine();
				}
			}
		};
		gDSpCharacterResetNetTask.Start();
	}

	private void OnChangeTreasureButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationSPCharacterUITask.OnChangeTreasureButtonClick");
		GDTribulationTreasureListUITask.StartUITask(m_entryId, m_currIntent, m_spCharInfo.CharId, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationSPCharacterUITask.OnBackButtonClick");
		GDTribulationSpUtil.UpdateSpCharacterSpPoint(m_entryId);
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("GDTribulationSPCharacterUITask.OnDescButtonClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_GDTribulationSPChar);
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
			m_spCharInfo = uIIntentCustom.GetClassParam<GDTribulationSPCharInfo>(ParamKey_SpCharInfo);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
