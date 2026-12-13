using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengeTeamEditUITask(string _1) : UITask(typeof(NewBossChallengeTeamEditUITask).Name)
{
	private int m_entryId;

	private BossChallengeExEntryInfo m_exEntryInfo;

	private ConfigDataBossChallengeExEntryInfo m_mfg;

	private int m_levelId;

	private int m_charDetailId;

	private NewBossChallengeTeamEditUIController m_mainCtrl;

	private List<int> m_teamHeroIds = new List<int>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "NewBossChallengeTeamEditUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BossChallengePrefab_ABS/PreformationUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "NewBossChallengeTeamEditUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.NewBossChallengeTeamEditUIController"),
			m_ctrlName = "NewBossChallengeTeamEditUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartTask(UIIntent _1, int _1, Action<bool> _1 = null)
	{
		if (NewBossChallengeUtils.IsNewBossChallengeOpen(_1: true))
		{
			UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(NewBossChallengeTeamEditUITask).Name);
			uIIntentReturnable.SetParam("level", _1);
			UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, null, _1);
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		RegisterNetEvent();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		RegisterNetEvent();
		return base.OnResume(_1, _1);
	}

	protected override void OnPause()
	{
		UnRegisterNetEvent();
		base.OnPause();
	}

	protected override void OnStop()
	{
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as NewBossChallengeTeamEditUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnBackCb);
			m_mainCtrl.SetButtonClickListener("m_clearBtn", OnClearCurrentLevelTeam);
			m_mainCtrl.SetButtonClickListener("m_autoBtn", OnCurrentLevelTeamAuto);
			m_mainCtrl.SetButtonClickListener("m_clearAllBtn", OnClearAllLevelTeam);
			m_mainCtrl.EventOnHeroClick = OnHeroClick;
			m_mainCtrl.EventOnHeroDetailClick = OnHeroDetailClick;
			m_mainCtrl.EventonLevelItemClick = OnLevelItemClick;
			m_mainCtrl.EventOnGodDemonSlotClick = OnHunLianClickCb;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isTaskResume)
		{
			return m_currPipeLineCtx.m_isInitPipeLine;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_entryId = GameStaticVar.gamePlayer._0024spd();
		m_exEntryInfo = GameStaticVar.gamePlayer._0024HfD(m_entryId);
		m_mfg = ConfigDataLoader.Instance.GetConfigDataBossChallengeExEntryInfo(m_entryId);
		if (!m_mfg.LevelList.Contains(m_levelId))
		{
			m_levelId = m_mfg.LevelList.get_Item(0);
		}
	}

	protected override void UpdateView()
	{
		bool flag = m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume;
		if (flag)
		{
			if (m_mfg.EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
			{
				EquipSeparatorWrapper.EnterEquipSeparator(Name, m_mfg.EquipSeparatorType);
			}
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		m_mainCtrl.TryUpdateHeroDetail(m_charDetailId);
		m_mainCtrl.UpdateView(flag, m_exEntryInfo, m_levelId);
	}

	private void OnBackCb(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				ReturnPrevUITask();
			}
		});
	}

	private void OnClearCurrentLevelTeam(UIControllerBase _1)
	{
		if (!m_exEntryInfo.LevelInfos.ContainsKey(m_levelId))
		{
			return;
		}
		if (m_exEntryInfo.LevelInfos.get_Item(m_levelId).State == BossChallengeExLevelSate.Cleared)
		{
			CommonUtility.ShowErrorCodeStringInfo(12011);
			return;
		}
		m_teamHeroIds.Clear();
		NewBossChallengeFormationSetNetTask newBossChallengeFormationSetNetTask = new NewBossChallengeFormationSetNetTask(m_levelId, _1: true, _1: true, m_teamHeroIds);
		newBossChallengeFormationSetNetTask.EventOnStop += (Task task) =>
		{
			NewBossChallengeFormationSetNetTask newBossChallengeFormationSetNetTask2 = task as NewBossChallengeFormationSetNetTask;
			if (newBossChallengeFormationSetNetTask2.Result != 0)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(newBossChallengeFormationSetNetTask2.Result);
			}
			else
			{
				StartUpdateView();
			}
		};
		newBossChallengeFormationSetNetTask.Start();
	}

	private void OnClearAllLevelTeam(UIControllerBase _1)
	{
		Action action = () =>
		{
			NewBossChallengeFormationClearAllNetTask newBossChallengeFormationClearAllNetTask = new NewBossChallengeFormationClearAllNetTask(m_exEntryInfo.Id);
			newBossChallengeFormationClearAllNetTask.EventOnStop += (Task task) =>
			{
				NewBossChallengeFormationClearAllNetTask newBossChallengeFormationClearAllNetTask2 = task as NewBossChallengeFormationClearAllNetTask;
				if (newBossChallengeFormationClearAllNetTask2.Result != 0)
				{
					CommonUtility.ShowErroCodesStringInfoAndSpecial(newBossChallengeFormationClearAllNetTask2.Result);
				}
				else
				{
					StartUpdateView();
				}
			};
			newBossChallengeFormationClearAllNetTask.Start();
		};
		MessageBox.Show(StringTableId.StringTableId_NewBossChallengeTeamBuildTip3.GetString(), action, null, MessageBoxType.Normal, _1: true);
	}

	private void OnCurrentLevelTeamAuto(UIControllerBase _1)
	{
		List<StaticActor> list = CustomizedCharacterUIUtility.GetStaticActorsPreview((m_mfg.EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow) ? CharacterDetailDataType.EquipSeparator : CharacterDetailDataType.Normal).Cast<StaticActor>().ToList();
		CharacterUtil.HeroSort(list, CharacterSortType.Power);
		m_teamHeroIds.Clear();
		IEnumerable<int> enumerable = GameStaticVar.gamePlayer._0024IfD(m_levelId);
		if (enumerable != null)
		{
			m_teamHeroIds.AddRange(enumerable);
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_BossChallengeExtFormationMax);
		if (m_teamHeroIds.Count >= configDataConfigableConstInt)
		{
			return;
		}
		foreach (StaticActor item in list)
		{
			BossChallengeExLevelInfo heroBelongLevelInfo = GetHeroBelongLevelInfo(item._0024QeC());
			if (heroBelongLevelInfo == null && !GodDemonUIUtil.IsFormationGodDemonConflict(item, m_teamHeroIds, (int num) => GetStaticActor(num), out var _))
			{
				m_teamHeroIds.Add(item._0024QeC());
				if (m_teamHeroIds.Count >= configDataConfigableConstInt)
				{
					break;
				}
			}
		}
		NewBossChallengeFormationSetNetTask newBossChallengeFormationSetNetTask = new NewBossChallengeFormationSetNetTask(m_levelId, _1: true, _1: true, m_teamHeroIds);
		newBossChallengeFormationSetNetTask.EventOnStop += (Task task) =>
		{
			NewBossChallengeFormationSetNetTask newBossChallengeFormationSetNetTask2 = task as NewBossChallengeFormationSetNetTask;
			if (newBossChallengeFormationSetNetTask2.Result != 0)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(newBossChallengeFormationSetNetTask2.Result);
			}
			else
			{
				StartUpdateView();
			}
		};
		newBossChallengeFormationSetNetTask.Start();
	}

	private void OnLevelItemClick(int _1)
	{
		m_levelId = _1;
		(m_currIntent as UIIntentCustom).SetParam("level", m_levelId);
	}

	private void OnHeroClick(int _1)
	{
		BossChallengeExLevelInfo heroBelongLevelInfo = GetHeroBelongLevelInfo(_1);
		bool flag = heroBelongLevelInfo != null;
		bool isEquip = _1 > 0;
		int levelId = m_levelId;
		m_teamHeroIds.Clear();
		Action action = () =>
		{
			NewBossChallengeFormationSetNetTask newBossChallengeFormationSetNetTask = new NewBossChallengeFormationSetNetTask(levelId, isEquip, _1: false, m_teamHeroIds);
			newBossChallengeFormationSetNetTask.EventOnStop += (Task task) =>
			{
				NewBossChallengeFormationSetNetTask newBossChallengeFormationSetNetTask2 = task as NewBossChallengeFormationSetNetTask;
				if (newBossChallengeFormationSetNetTask2.Result != 0)
				{
					CommonUtility.ShowErroCodesStringInfoAndSpecial(newBossChallengeFormationSetNetTask2.Result);
				}
				else
				{
					if (isEquip)
					{
						List<int> list = GameStaticVar.gamePlayer._0024IfD(m_levelId).ToList();
						GodDemonUIUtil.ShowFormationTips(GetStaticActor(_1), list, (int num) => GetStaticActor(num));
					}
					StartUpdateView();
				}
			};
			newBossChallengeFormationSetNetTask.Start();
		};
		bool flag2 = false;
		if (flag)
		{
			if (heroBelongLevelInfo.Id != m_levelId)
			{
				string name = GameStaticVar.gamePlayer._0024ahD(_1)._0024mGd().Name;
				if (heroBelongLevelInfo.State == BossChallengeExLevelSate.Cleared)
				{
					TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_NewBossChallengeTeamBuildTip1.GetString(), name, heroBelongLevelInfo.ConfExLevelInfo.LevelDifficulty));
					return;
				}
				isEquip = false;
				levelId = heroBelongLevelInfo.Id;
				if (MessageBox.NeedConfirm(ENMessageBoxConfirmMask.NewBossChallengeTeamBuild))
				{
					flag2 = true;
					MessageBox.Show(string.Format(StringTableId.StringTableId_NewBossChallengeTeamBuildTip2.GetString(), name, heroBelongLevelInfo.ConfExLevelInfo.LevelDifficulty), action, null, (bool flag3) =>
					{
						MessageBox.SetConfirmMask(ENMessageBoxConfirmMask.NewBossChallengeTeamBuild, !flag3);
					}, "", MessageBoxType.Normal, _1: true);
				}
			}
			else
			{
				isEquip = false;
			}
		}
		m_teamHeroIds.Add(_1);
		if (!flag2)
		{
			GameStaticVar.gamePlayer._0024ifD(levelId, isEquip, _1: false, m_teamHeroIds, out var _2);
			if (_2 != 0)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(_2);
			}
			else
			{
				action();
			}
		}
	}

	private StaticActor GetStaticActor(int _1)
	{
		return CustomizedCharacterUIUtility.GetStaticActor((m_mfg.EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow) ? CharacterDetailDataType.EquipSeparator : CharacterDetailDataType.Normal, _1) as StaticActor;
	}

	private void OnHeroDetailClick(int _1)
	{
		m_charDetailId = _1;
		if (m_mfg.EquipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow)
		{
			EquipSeparatorMainUITask.StartUITask(m_mfg.EquipSeparatorType, m_currIntent, (bool flag) =>
			{
				if (flag)
				{
					Pause();
				}
			}, CharacterSortType.Power, _1);
		}
		else
		{
			m_mainCtrl.TryUpdateHeroDetail(_1, _1: true);
		}
	}

	private void OnHunLianClickCb(int _1, int _1)
	{
		EquipSeparatorType equipSeparatorType = m_mfg.EquipSeparatorType;
		CharacterDetailDataType characterDetailDataType = ((equipSeparatorType != EquipSeparatorType.EquipSeparatorType_Unknow) ? CharacterDetailDataType.EquipSeparator : CharacterDetailDataType.Normal);
		if (!(CustomizedCharacterUIUtility.GetStaticActor(characterDetailDataType, _1) is StaticActor staticActor))
		{
			Debug.LogError("GuildBuildTeam HunLianClick charId=" + _1);
			return;
		}
		List<int> list = GameStaticVar.gamePlayer._0024IfD(m_levelId).ToList();
		GodDemonChangeJoinUITask.StartTask(staticActor, m_currIntent, new GodDemonChangeJoinIntentData(_1, equipSeparatorType, characterDetailDataType, null, null, list), (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private BossChallengeExLevelInfo GetHeroBelongLevelInfo(int _1)
	{
		foreach (KeyValuePair<int, BossChallengeExLevelInfo> levelInfo in m_exEntryInfo.LevelInfos)
		{
			IEnumerable<int> enumerable = GameStaticVar.gamePlayer._0024IfD(levelInfo.Key);
			if (enumerable != null && enumerable.Contains(_1))
			{
				return levelInfo.Value;
			}
		}
		return null;
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_levelId = uIIntentCustom.GetStructParam<int>("level");
		}
	}

	private void RegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd += OnPlayerInfoInitEnd;
		}
	}

	private void UnRegisterNetEvent()
	{
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerInfoInitEnd -= OnPlayerInfoInitEnd;
		}
	}

	private void OnPlayerInfoInitEnd()
	{
		StartUpdatePipeLine();
	}
}
