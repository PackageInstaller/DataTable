using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardCharacterSelectPanelUITask(string p1) : UITask(typeof(SoulAbyssNewHardCharacterSelectPanelUITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		RefreshCharacterList
	}

	private static string ParamKey_SelectIndex = "SelectIndex";

	private static string ParamKey_ActionOnClose = "ActionOnClose";

	private SoulAbyssNewHardCharacterSelectPanelUIController m_mainCtrl;

	private AbyssChallengeRoundInfo m_roundInfo;

	private List<int> m_charId = new List<int>();

	private List<int> m_activeAssistList = new List<int>();

	private List<int> m_inactiveAssistList = new List<int>();

	private int m_selectIndex;

	private AbyssChallengePosEffectInfo m_posInfo;

	private Action m_actionOnClose;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SoulAbyssNewHardCharacterSelectPanelUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/AybssOfSoul_ABS/HeroesActionUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SoulAbyssNewHardCharacterSelectPanelUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SoulAbyssNewHardCharacterSelectPanelUIController"),
			m_ctrlName = "SoulAbyssNewHardCharacterSelectPanelUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SoulAbyssNewHardCharacterSelectPanelUITask StartUITask(int p1, Action p2 = null)
	{
		if (!SoulAbyssNewHardUtil.IsFuncOpen(p1: true))
		{
			return null;
		}
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SoulAbyssNewHardCharacterSelectPanelUITask).Name);
		uIIntentCustom.SetParam(ParamKey_SelectIndex, p1);
		uIIntentCustom.SetParam(ParamKey_ActionOnClose, p2);
		SoulAbyssNewHardCharacterSelectPanelUITask obj = UIManager.Instance.StartUITask(uIIntentCustom) as SoulAbyssNewHardCharacterSelectPanelUITask;
		if (obj == null)
		{
			Debug.LogError("start SoulAbyssNewHardCharacterSelectPanelUITask failed.");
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
			m_mainCtrl.SetButtonClickListener("m_backBGButton", null);
			m_mainCtrl.SetButtonClickListener("m_battleButton", null);
			m_mainCtrl.EventOnFormationHeroItemClick -= OnLastHalfFormationHeroItemClick;
			m_mainCtrl.EventOnAssistItemClick -= OnAssistItemClick;
			m_mainCtrl.EventOnHeroItemClick -= OnHeroItemClick;
			m_mainCtrl.EventOnFormationDescButtonClick -= OnFormationDescButtonClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SoulAbyssNewHardCharacterSelectPanelUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_backBGButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_battleButton", OnBattleButtonClick);
			m_mainCtrl.EventOnFormationHeroItemClick += OnLastHalfFormationHeroItemClick;
			m_mainCtrl.EventOnAssistItemClick += OnAssistItemClick;
			m_mainCtrl.EventOnHeroItemClick += OnHeroItemClick;
			m_mainCtrl.EventOnFormationDescButtonClick += OnFormationDescButtonClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_roundInfo = GameStaticVar.gamePlayer._0024EhD();
			List<AbyssChallengePosEffectInfo> secondPosEffects = m_roundInfo.SecondPosEffects;
			if (m_selectIndex >= secondPosEffects.Count)
			{
				m_selectIndex = 0;
			}
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshCharacterList))
		{
			List<AbyssChallengePosEffectInfo> secondPosEffects2 = m_roundInfo.SecondPosEffects;
			m_posInfo = secondPosEffects2.GetValueSafely(m_selectIndex);
			m_charId.Clear();
			foreach (IStaticActor item in GameStaticVar.gamePlayer._0024SnD())
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(item._0024IJC());
				if (configDataCharacterInfo != null && !UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_CharacterLock, configDataCharacterInfo.ID, p3: false))
				{
					m_charId.Add(item._0024IJC());
				}
			}
			m_charId.Sort(SortCharId);
		}
		m_activeAssistList.Clear();
		m_inactiveAssistList.Clear();
		List<CharAssistUint> list = new List<CharAssistUint>();
		foreach (int secondFormationCharId in m_roundInfo.SecondFormationCharIds)
		{
			if (secondFormationCharId != 0)
			{
				list.Add(new CharAssistUint
				{
					m_charId = secondFormationCharId
				});
			}
		}
		List<CharAssistUint> list2 = new List<CharAssistUint>(list.Count);
		foreach (int secondFormationCharId2 in m_roundInfo.SecondFormationCharIds)
		{
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(secondFormationCharId2);
			if (staticActor == null)
			{
				continue;
			}
			foreach (int item2 in staticActor._0024TKC())
			{
				list2.Clear();
				list2.AddRange(list);
				if (BattleAssistHelper._0024dEb(item2, list2, out var _))
				{
					if (!m_activeAssistList.Contains(item2))
					{
						m_activeAssistList.Add(item2);
					}
				}
				else if (!m_inactiveAssistList.Contains(item2))
				{
					m_inactiveAssistList.Add(item2);
				}
			}
		}
	}

	private int SortCharId(int p1, int p2)
	{
		int num = 0;
		int num2 = 0;
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p1);
		IStaticActor staticActor2 = GameStaticVar.gamePlayer._0024snD(p2);
		if (staticActor._0024ZgC() == m_posInfo.Career)
		{
			num += 2;
		}
		if (staticActor._0024XgC() == m_posInfo.Sign)
		{
			num++;
		}
		if (staticActor2._0024ZgC() == m_posInfo.Career)
		{
			num2 += 2;
		}
		if (staticActor2._0024XgC() == m_posInfo.Sign)
		{
			num2++;
		}
		if (num != num2)
		{
			return num2 - num;
		}
		if (staticActor._0024AKC() != staticActor2._0024AKC())
		{
			return staticActor2._0024AKC() - staticActor._0024AKC();
		}
		return p1 - p2;
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_roundInfo, m_selectIndex, m_charId, m_activeAssistList, m_inactiveAssistList, IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshCharacterList));
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("SoulAbyssNewHardCharacterSelectPanelUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (m_actionOnClose != null)
			{
				Action actionOnClose = m_actionOnClose;
				m_actionOnClose = null;
				actionOnClose();
			}
			Pause();
		});
	}

	private void OnBattleButtonClick(UIControllerBase p1)
	{
		Debug.Log("SoulAbyssNewHardCharacterSelectPanelUITask.OnBattleButtonClick");
		SoulAbyssNewHardUtil.StartBattle(m_roundInfo, m_roundInfo.SecondHalfConfId);
	}

	private void OnLastHalfFormationHeroItemClick(int p1)
	{
		Debug.Log("SoulAbyssNewHardCharacterSelectPanelUITask.OnLastHalfFormationHeroItemClick");
		if (m_selectIndex == p1)
		{
			if (m_roundInfo.SecondFormationCharIds.GetValueSafely(m_selectIndex, 0) != 0)
			{
				SoulAbyssNewHardSetCharOfPosNetTask soulAbyssNewHardSetCharOfPosNetTask = new SoulAbyssNewHardSetCharOfPosNetTask(m_roundInfo.Round, p1, 0);
				soulAbyssNewHardSetCharOfPosNetTask.EventOnStop += (Task task) =>
				{
					StartUpdatePipeLine();
				};
				soulAbyssNewHardSetCharOfPosNetTask.Start();
			}
		}
		else
		{
			m_selectIndex = p1;
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshCharacterList);
			StartUpdatePipeLine();
		}
	}

	private void OnHeroItemClick(int p1)
	{
		Debug.Log("SoulAbyssNewHardCharacterSelectPanelUITask.OnHeroItemClick");
		if (m_roundInfo.SecondFormationCharIds.Contains(p1))
		{
			if (m_roundInfo.SecondFormationCharIds.GetValueSafely(m_selectIndex, 0) != p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AlreadyDeployHero);
				return;
			}
			p1 = 0;
		}
		SoulAbyssNewHardSetCharOfPosNetTask soulAbyssNewHardSetCharOfPosNetTask = new SoulAbyssNewHardSetCharOfPosNetTask(m_roundInfo.Round, m_selectIndex, p1);
		soulAbyssNewHardSetCharOfPosNetTask.EventOnStop += (Task task) =>
		{
			CheckSceneActorEquipAndWeaponStone(p1);
			StartUpdatePipeLine();
		};
		soulAbyssNewHardSetCharOfPosNetTask.Start();
	}

	private void OnAssistItemClick(int p1, GameObject p2)
	{
		Debug.Log("SoulAbyssNewHardCharacterSelectPanelUITask.OnAssistItemClick");
		m_mainCtrl.ShowOrHideAssistDetailPanel(p1: true, p1, p2);
	}

	private void OnFormationDescButtonClick()
	{
		Debug.Log("SoulAbyssNewHardCharacterSelectPanelUITask.OnAssistItemClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_AbysslChallengeNewHardFormationDesc);
	}

	private void CheckSceneActorEquipAndWeaponStone(int p1)
	{
		if (GameStaticVar.gamePlayer._0024ItD(EquipSeparatorType.EquipSeparatorType_AbysslChallengeNewHard, p1) is StaticActor p2)
		{
			GodDemonUIUtil.ShowFormationTips(p2, m_roundInfo.SecondFormationCharIds, (int p3) => GameStaticVar.gamePlayer._0024ItD(EquipSeparatorType.EquipSeparatorType_AbysslChallengeNewHard, p3) as StaticActor);
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_selectIndex = uIIntentCustom.GetStructParam<int>(ParamKey_SelectIndex);
			m_actionOnClose = uIIntentCustom.GetClassParam<Action>(ParamKey_ActionOnClose);
		}
		EnablePipelineStateMask(PipeLineStateMaskType.RefreshCharacterList);
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType p1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)p1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType p1)
	{
		GetPipeLineCtx().AddUpdateMask((int)p1);
	}
}
