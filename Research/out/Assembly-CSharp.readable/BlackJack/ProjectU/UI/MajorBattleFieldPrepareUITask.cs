using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldPrepareUITask(string p1) : UITask(p1)
{
	private int m_entryId;

	private ConfigDataMajorBattleFieldEntryInfo m_conf;

	private MajorBattleFieldPrepareRoster m_roster;

	private MajorBattleFieldPrepareUIController m_ctrl;

	private CharFiltrateInfo m_filter = new CharFiltrateInfo();

	private bool m_resetScroll = true;

	private readonly List<int> m_commanders = new List<int>();

	private readonly List<int> m_deputies = new List<int>();

	private readonly Dictionary<int, StaticActor> m_actors = new Dictionary<int, StaticActor>();

	private readonly List<StaticActor> m_visibleActors = new List<StaticActor>();

	private readonly List<Type> m_filterTypes = new List<Type>
	{
		typeof(Rarity),
		typeof(ActorSign),
		typeof(CareerType)
	};

	private readonly LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MajorBattleFieldPrepareUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB75SanGuoPrefab_ABS/OB75SanGuoPrepareBattleUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_controllers = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MajorBattleFieldPrepareUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MajorBattleFieldPrepareUIController"),
			m_ctrlName = "MajorBattleFieldPrepareUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_controllers;

	public static void StartUITask(UIIntent p1, int p2, Action<bool> p3 = null)
	{
		MajorBattleFieldLogUtil.LogRelease("[大战场] MajorBattleFieldPrepareUITask.StartUITask EntryId:" + p2);
		ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(p2);
		if (configDataMajorBattleFieldEntryInfo == null)
		{
			MajorBattleFieldLogUtil.LogRelease("[大战场] P03 entry config missing EntryId:" + p2, LogType.Error);
			if (p3 != null)
			{
				p3(obj: false);
			}
			return;
		}
		if (!GameStaticVar.gamePlayer._0024AtD(configDataMajorBattleFieldEntryInfo.EquipSeparatorType, out var p4))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p4);
			if (p3 != null)
			{
				p3(obj: false);
			}
			return;
		}
		new EquipSeparatorEnterReqNetTask(configDataMajorBattleFieldEntryInfo.EquipSeparatorType).Send((EquipSeparatorEnterReqNetTask equipSeparatorEnterReqNetTask) =>
		{
			if (equipSeparatorEnterReqNetTask.Result != 0)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(equipSeparatorEnterReqNetTask.Result);
				if (p3 != null)
				{
					p3(obj: false);
				}
			}
			else
			{
				UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, "MajorBattleFieldPrepareUITask");
				uIIntentReturnable.SetParam("EntryId", p2);
				UIManager.Instance.StartUITask(uIIntentReturnable, p2: true, p3: false, null, p3);
			}
		});
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		ReadIntent(p1);
		return base.OnStart(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		ReadIntent(p1);
		return base.OnNewIntent(p1, p2);
	}

	private void ReadIntent(UIIntent p1)
	{
		int structParam = ((UIIntentCustom)p1).GetStructParam<int>("EntryId");
		if (m_entryId != structParam || m_roster == null)
		{
			m_entryId = structParam;
			m_roster = null;
			m_filter = new CharFiltrateInfo();
			m_resetScroll = true;
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_ctrl = (MajorBattleFieldPrepareUIController)m_uiCtrlArray[0];
		m_ctrl.SetButtonClickListener("m_backButton", OnBack);
		m_ctrl.SetButtonClickListener("m_startButton", OnStartBattle);
		m_ctrl.SetButtonClickListener("m_filterButton", OnFilter);
		m_ctrl.SetButtonClickListener("m_equipButton", OnEquip);
		m_ctrl.SetButtonClickListener("m_commanderEffectButton", OnCommanderEffect);
		m_ctrl.SetButtonClickListener("m_featuredButton", OnFeatured);
		m_ctrl.EventOnSelectCharacter += OnSelectCharacter;
		m_ctrl.EventOnEquipCharacter += OpenEquip;
		m_ctrl.EventOnSelectSlot += OnSelectSlot;
		m_ctrl.EventOnRemoveSlot += OnRemoveSlot;
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_conf = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(m_entryId);
		if (m_conf == null)
		{
			MajorBattleFieldLogUtil.LogRelease("[大战场] P03 refresh entry config missing EntryId:" + m_entryId, LogType.Error);
			return;
		}
		if (m_roster == null)
		{
			m_roster = new MajorBattleFieldPrepareRoster(m_conf.CommanderCount, m_conf.MaxDeputyCount);
		}
		m_actors.Clear();
		m_visibleActors.Clear();
		EquipSeparatorWrapper.EnterEquipSeparator(Name, m_conf.EquipSeparatorType, p3: true);
		foreach (StaticActor value in Singleton<EquipSeparatorDataManager>.Instance.GetAllActors().Values)
		{
			m_actors.set_Item(value._0024IJC(), value);
			if (m_filter.FiltrateChar(value._0024IJC()))
			{
				m_visibleActors.Add(value);
			}
		}
		m_visibleActors.Sort(CompareActors);
		m_roster.CopyLists(m_commanders, m_deputies);
	}

	private static int CompareActors(StaticActor p1, StaticActor p2)
	{
		return EquipSeparatorMainUITask.CompareHeroes(p1, p2);
	}

	protected override void UpdateView()
	{
		if (m_conf != null && m_roster != null)
		{
			RefreshSelection();
			if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
			{
				PlayUIProcess(m_ctrl.CreateShowPanelState(p1: true));
			}
			TryOpenCurrentRun();
		}
	}

	private void RefreshSelection()
	{
		m_roster.CopyLists(m_commanders, m_deputies);
		bool p = m_playerContext.GamePlayer._0024JDe(m_entryId, m_commanders, m_deputies, out var _);
		m_ctrl.Refresh(m_conf, m_visibleActors, m_actors, m_roster, m_commanders, m_deputies, CalculateSupply(), p, m_resetScroll, m_filter.HasValue());
		m_resetScroll = false;
	}

	private long CalculateSupply()
	{
		long num = ((long)m_commanders.Count + (long)m_deputies.Count) * m_conf.SingleSupplyCost;
		SupplyExtraCostItem supplyExtraCostItem = m_conf.BattleSupplyExtraCost.FirstOrDefault((SupplyExtraCostItem p1) => p1.Count == m_deputies.Count - m_conf.MinDeputyCount);
		if (m_deputies.Count >= m_conf.MinDeputyCount && supplyExtraCostItem != null && supplyExtraCostItem.Cost >= 0)
		{
			num += supplyExtraCostItem.Cost;
		}
		foreach (int commander in m_commanders)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(commander);
			foreach (ConfigDataMajorBattleFieldCommanderEffectGroupInfo value in ConfigDataLoader.Instance.GetAllConfigDataMajorBattleFieldCommanderEffectGroupInfo().Values)
			{
				if (value.GroupId != m_conf.CommanderEffectGroupId || value.Career != configDataCharacterInfo.Career)
				{
					continue;
				}
				foreach (int effectId in value.EffectIds)
				{
					ConfigDataMajorBattleFieldCommanderEffectInfo configDataMajorBattleFieldCommanderEffectInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldCommanderEffectInfo(effectId);
					if (configDataMajorBattleFieldCommanderEffectInfo == null)
					{
						MajorBattleFieldLogUtil.LogRelease("[大战场] P03 commander effect missing EffectId:" + effectId, LogType.Error);
					}
					else if (configDataMajorBattleFieldCommanderEffectInfo.Type == MajorBattleFieldCommanderEffectType.MajorBattleFieldCommanderEffectType_DaySupplyCostDelta)
					{
						num += configDataMajorBattleFieldCommanderEffectInfo.P1;
					}
				}
			}
		}
		return Math.Max(0L, num);
	}

	private void OnSelectCharacter(int p1)
	{
		if (!m_actors.ContainsKey(p1))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(16223);
			return;
		}
		if (!m_roster.Toggle(p1))
		{
			if (p1 > 0 && m_roster.SelectedIndex < 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_FormationActorNumEnough);
			}
			else
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(16206);
			}
		}
		RefreshSelection();
	}

	private void OnSelectSlot(bool p1, int p2)
	{
		int character = m_roster.GetCharacter(p1, p2);
		if (character != 0)
		{
			OpenEquip(character);
			return;
		}
		m_roster.SelectEmptyGroup(p1);
		RefreshSelection();
	}

	private void OnRemoveSlot(bool p1, int p2)
	{
		m_roster.Remove(p1, p2);
		RefreshSelection();
	}

	private void OnStartBattle(UIControllerBase p1)
	{
		if (!TryOpenCurrentRun())
		{
			m_roster.CopyLists(m_commanders, m_deputies);
			if (!m_playerContext.GamePlayer._0024JDe(m_entryId, m_commanders, m_deputies, out var p2))
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(p2);
				RefreshSelection();
			}
			else
			{
				new MajorBattleFieldRunStartReqNetTask(m_entryId, m_commanders, m_deputies).Send(OnRunStartCompleted);
			}
		}
	}

	private void OnRunStartCompleted(MajorBattleFieldRunStartReqNetTask p1)
	{
		if (State == TaskState.Running && !TryOpenCurrentRun(p1.Changes, p1.Result == 0))
		{
			if (p1.Result == 0 || p1.Result == 16203 || p1.Result == 16224)
			{
				int p2 = ((p1.Result == 0) ? 16224 : p1.Result);
				MajorBattleFieldLogUtil.LogRelease("[大战场] P03 run start has no CurrentRun EntryId:" + m_entryId + " Result:" + p1.Result, LogType.Error);
				CommonUtility.ShowErroCodesStringInfoAndSpecial(p2);
			}
			else
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(p1.Result);
				StartUpdatePipeLine();
			}
		}
	}

	private bool TryOpenCurrentRun(MajorBattleFieldOperationResultInfo p1 = null, bool p2 = false)
	{
		if (m_playerContext.GamePlayer._0024pDe(m_entryId) == null)
		{
			return false;
		}
		UIIntent uIIntent = ((!(m_currIntent is UIIntentReturnable uIIntentReturnable)) ? m_currIntent : uIIntentReturnable.PrevTaskIntent);
		if (uIIntent is UIIntentReturnable { TargetTaskName: "MajorBattleFieldStageUITask", PrevTaskIntent: not null } uIIntentReturnable2)
		{
			uIIntent = uIIntentReturnable2.PrevTaskIntent;
		}
		MajorBattleFieldMapUITask.StartUITask(uIIntent, m_entryId, p1, OnLeaveCompleted, p2);
		return true;
	}

	protected override void OnReconnectInitEnd()
	{
		StartUpdatePipeLine();
	}

	private void OnBack(UIControllerBase p1)
	{
		ReturnPrevUITask();
		PlayUIProcess(m_ctrl.CreateShowPanelState(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
		});
	}

	private void OnLeaveCompleted(bool p1)
	{
		if (p1 && State == TaskState.Running)
		{
			PlayUIProcess(m_ctrl.CreateShowPanelState(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
			{
				Stop();
			});
		}
	}

	private void OnEquip(UIControllerBase p1)
	{
		OpenEquip(0);
	}

	private void OpenEquip(int p1)
	{
		EquipSeparatorMainUITask.StartUITask(m_conf.EquipSeparatorType, m_currIntent, null, CharacterSortType.Power, p1);
	}

	private void OnFilter(UIControllerBase p1)
	{
		CharFiltrateInfo filter = new CharFiltrateInfo();
		filter.Copy(m_filter);
		CharacterFiltrateUITask.StartUITask(null, filter, m_filterTypes, () =>
		{
			if (State == TaskState.Running)
			{
				m_filter.Copy(filter);
				m_resetScroll = true;
				StartUpdatePipeLine();
			}
		});
	}

	private void OnCommanderEffect(UIControllerBase p1)
	{
		MajorBattleFieldCommanderEffectUITask.StartUITask(m_entryId);
	}

	private void OnFeatured(UIControllerBase p1)
	{
		MajorBattleFieldFeaturedCharacterUITask.StartUITask(m_entryId);
	}

	protected override void OnStop()
	{
		if (m_ctrl != null)
		{
			m_ctrl.EventOnSelectCharacter -= OnSelectCharacter;
			m_ctrl.EventOnEquipCharacter -= OpenEquip;
			m_ctrl.EventOnSelectSlot -= OnSelectSlot;
			m_ctrl.EventOnRemoveSlot -= OnRemoveSlot;
		}
		m_roster = null;
		m_commanders.Clear();
		m_deputies.Clear();
		m_actors.Clear();
		m_visibleActors.Clear();
		m_filter = new CharFiltrateInfo();
		base.OnStop();
		m_ctrl = null;
	}
}
