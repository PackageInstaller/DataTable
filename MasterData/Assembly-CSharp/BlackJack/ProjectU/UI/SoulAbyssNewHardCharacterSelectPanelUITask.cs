using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardCharacterSelectPanelUITask(string _1) : UITask(typeof(SoulAbyssNewHardCharacterSelectPanelUITask).Name)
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

	public static SoulAbyssNewHardCharacterSelectPanelUITask StartUITask(int _1, Action _1 = null)
	{
		if (!SoulAbyssNewHardUtil.IsFuncOpen(_1: true))
		{
			return null;
		}
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SoulAbyssNewHardCharacterSelectPanelUITask).Name);
		uIIntentCustom.SetParam(ParamKey_SelectIndex, _1);
		uIIntentCustom.SetParam(ParamKey_ActionOnClose, _1);
		SoulAbyssNewHardCharacterSelectPanelUITask obj = UIManager.Instance.StartUITask(uIIntentCustom) as SoulAbyssNewHardCharacterSelectPanelUITask;
		if (obj == null)
		{
			Debug.LogError("start SoulAbyssNewHardCharacterSelectPanelUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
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
			m_roundInfo = GameStaticVar.gamePlayer._0024CgD();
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
			foreach (IStaticActor item in GameStaticVar.gamePlayer._0024QmD())
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(item._0024MIC());
				if (configDataCharacterInfo != null && !UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_CharacterLock, configDataCharacterInfo.ID, false))
				{
					m_charId.Add(item._0024MIC());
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
			IStaticActor staticActor = GameStaticVar.gamePlayer._0024qmD(secondFormationCharId2);
			if (staticActor == null)
			{
				continue;
			}
			foreach (int item2 in staticActor._0024wJC())
			{
				list2.Clear();
				list2.AddRange(list);
				if (BattleAssistHelper._0024XDb(item2, list2, out var _))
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

	private int SortCharId(int _1, int _1)
	{
		int num = 0;
		int num2 = 0;
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024qmD(_1);
		IStaticActor staticActor2 = GameStaticVar.gamePlayer._0024qmD(_1);
		if (staticActor._0024eFC() == m_posInfo.Career)
		{
			num += 2;
		}
		if (staticActor._0024cFC() == m_posInfo.Sign)
		{
			num++;
		}
		if (staticActor2._0024eFC() == m_posInfo.Career)
		{
			num2 += 2;
		}
		if (staticActor2._0024cFC() == m_posInfo.Sign)
		{
			num2++;
		}
		if (num != num2)
		{
			return num2 - num;
		}
		if (staticActor._0024dJC() != staticActor2._0024dJC())
		{
			return staticActor2._0024dJC() - staticActor._0024dJC();
		}
		return _1 - _1;
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdatePanel(m_roundInfo, m_selectIndex, m_charId, m_activeAssistList, m_inactiveAssistList, IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshCharacterList));
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("SoulAbyssNewHardCharacterSelectPanelUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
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

	private void OnBattleButtonClick(UIControllerBase _1)
	{
		Debug.Log("SoulAbyssNewHardCharacterSelectPanelUITask.OnBattleButtonClick");
		SoulAbyssNewHardUtil.StartBattle(m_roundInfo, m_roundInfo.SecondHalfConfId);
	}

	private void OnLastHalfFormationHeroItemClick(int _1)
	{
		Debug.Log("SoulAbyssNewHardCharacterSelectPanelUITask.OnLastHalfFormationHeroItemClick");
		if (m_selectIndex == _1)
		{
			if (m_roundInfo.SecondFormationCharIds.GetValueSafely(m_selectIndex, 0) != 0)
			{
				SoulAbyssNewHardSetCharOfPosNetTask soulAbyssNewHardSetCharOfPosNetTask = new SoulAbyssNewHardSetCharOfPosNetTask(m_roundInfo.Round, _1, 0);
				soulAbyssNewHardSetCharOfPosNetTask.EventOnStop += delegate
				{
					StartUpdatePipeLine();
				};
				soulAbyssNewHardSetCharOfPosNetTask.Start();
			}
		}
		else
		{
			m_selectIndex = _1;
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshCharacterList);
			StartUpdatePipeLine();
		}
	}

	private void OnHeroItemClick(int _1)
	{
		Debug.Log("SoulAbyssNewHardCharacterSelectPanelUITask.OnHeroItemClick");
		if (m_roundInfo.SecondFormationCharIds.Contains(_1))
		{
			if (m_roundInfo.SecondFormationCharIds.GetValueSafely(m_selectIndex, 0) != _1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AlreadyDeployHero);
				return;
			}
			_1 = 0;
		}
		SoulAbyssNewHardSetCharOfPosNetTask soulAbyssNewHardSetCharOfPosNetTask = new SoulAbyssNewHardSetCharOfPosNetTask(m_roundInfo.Round, m_selectIndex, _1);
		soulAbyssNewHardSetCharOfPosNetTask.EventOnStop += delegate
		{
			CheckSceneActorEquipAndWeaponStone(_1);
			StartUpdatePipeLine();
		};
		soulAbyssNewHardSetCharOfPosNetTask.Start();
	}

	private void OnAssistItemClick(int _1, GameObject _1)
	{
		Debug.Log("SoulAbyssNewHardCharacterSelectPanelUITask.OnAssistItemClick");
		m_mainCtrl.ShowOrHideAssistDetailPanel(_1: true, _1, _1);
	}

	private void OnFormationDescButtonClick()
	{
		Debug.Log("SoulAbyssNewHardCharacterSelectPanelUITask.OnAssistItemClick");
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_AbysslChallengeNewHardFormationDesc);
	}

	private void CheckSceneActorEquipAndWeaponStone(int _1)
	{
		if (GameStaticVar.gamePlayer._0024GsD(EquipSeparatorType.EquipSeparatorType_AbysslChallengeNewHard, _1) is StaticActor staticActor)
		{
			GodDemonUIUtil.ShowFormationTips(staticActor, m_roundInfo.SecondFormationCharIds, (int num) => GameStaticVar.gamePlayer._0024GsD(EquipSeparatorType.EquipSeparatorType_AbysslChallengeNewHard, num) as StaticActor);
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		GetPipeLineCtx().AddUpdateMask((int)_1);
	}
}
