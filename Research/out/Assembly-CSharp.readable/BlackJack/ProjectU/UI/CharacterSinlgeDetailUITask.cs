using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterSinlgeDetailUITask(string p1) : UITask(typeof(CharacterSinlgeDetailUITask).Name)
{
	private CharacterSingleDetailUIController m_mainCtrl;

	private CharSimpleInfo m_charInfo;

	private bool m_isShowReplace;

	public Action OnReplace;

	private Dictionary<CharacterShowSwitchType, bool> m_showState;

	private const string ShowStateStrKey = "ShowState";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CharacterSingleDetailUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/RankHeroDetailUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterSingleDetailUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterSingleDetailUIController"),
			m_ctrlName = "CharacterSingleDetailUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void ShowCharacterSingleDetailInfo(string p1, int p2, bool p3 = false, Action p4 = null)
	{
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (p1 == projectUPlayerContext.GamePlayer._0024qkD() && projectUPlayerContext.GamePlayer._0024snD(p2) != null)
		{
			StartUITask(projectUPlayerContext.GamePlayer._0024snD(p2)._0024pMD(), null, p3, p4);
			return;
		}
		GetCharSimpleInfoNetTask netTask = new GetCharSimpleInfoNetTask(p1, p2);
		netTask.EventOnStop += (Task task) =>
		{
			GetCharSimpleInfoNetTask getCharSimpleInfoNetTask = task as GetCharSimpleInfoNetTask;
			if (getCharSimpleInfoNetTask.Result == 0)
			{
				if (getCharSimpleInfoNetTask.CharSimpleInfo == null)
				{
					Debug.LogError("in ShowCharacterSingleDetailInfo, info is null !");
				}
				else
				{
					StartUITask(getCharSimpleInfoNetTask.CharSimpleInfo, getCharSimpleInfoNetTask.ShowState, p3: false);
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(netTask.Result);
			}
		};
		netTask.Start();
	}

	public static CharacterSinlgeDetailUITask StartUITask(CharSimpleInfo p1, Dictionary<CharacterShowSwitchType, bool> p2, bool p3, Action p4 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CharacterSinlgeDetailUITask).Name);
		uIIntentCustom.SetParam("CharSimpleInfo", p1);
		uIIntentCustom.SetParam("IsShowRepalce", p3);
		uIIntentCustom.SetParam("ShowState", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom) is CharacterSinlgeDetailUITask characterSinlgeDetailUITask))
		{
			Debug.LogError("start HeroSelectUITask error! ");
			return null;
		}
		characterSinlgeDetailUITask.OnReplace = p4;
		return characterSinlgeDetailUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(m_charInfo.CharId);
		m_assets.Add(configDataCharacterInfo.GetCharacterHeadIconPath());
		int talentSkillId = m_charInfo.TalentSkillId;
		if (talentSkillId != 0)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataPassiveSkillInfo(talentSkillId);
			m_assets.Add(configDataPassiveSkillInfo.Icon);
		}
		foreach (int selectedActiveSkillId in m_charInfo.SelectedActiveSkillIds)
		{
			SkillUIInfo skillUIInfo = new SkillUIInfo(selectedActiveSkillId, SkillTypeEnum.PositiveSkill);
			CollectSprite(m_assets, skillUIInfo.m_icon);
		}
		foreach (int selectedPassiveSkillId in m_charInfo.SelectedPassiveSkillIds)
		{
			SkillUIInfo skillUIInfo2 = new SkillUIInfo(selectedPassiveSkillId, SkillTypeEnum.PassiveSkill);
			CollectSprite(m_assets, skillUIInfo2.m_icon);
		}
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as CharacterSingleDetailUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnBackButtonClick += SingleDetailUIControlle_OnBack;
			m_mainCtrl.SetButtonClickListener("m_replaceButton", OnReplaceBtnCb);
			m_mainCtrl.EventOnShowSimpleInfo += SingleDetailUIController_OnUnitSkill;
		}
		UIUtility.SetLayerProperty(MainLayer, 150);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnBackButtonClick -= SingleDetailUIControlle_OnBack;
			m_mainCtrl.EventOnShowSimpleInfo -= SingleDetailUIController_OnUnitSkill;
			m_mainCtrl = null;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateShowPanelState());
		}
		m_mainCtrl.UpdateView(m_charInfo, m_showState, m_isShowReplace);
	}

	protected override void PostUpdateView()
	{
	}

	private void SingleDetailUIControlle_OnBack()
	{
		PlayUIProcess(m_mainCtrl.CreateClosePanelState(), p2: true, (UIProcess p1, bool p2) =>
		{
			Pause();
		});
	}

	private void SingleDetailUIController_OnUnitSkill(CharSimpleInfo p1)
	{
	}

	private void OnReplaceBtnCb(UIControllerBase p1)
	{
		if (m_isShowReplace)
		{
			Pause();
			if (OnReplace != null)
			{
				OnReplace();
			}
		}
	}

	private void InitDataFromUIIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_charInfo = uIIntentCustom.GetClassParam<CharSimpleInfo>("CharSimpleInfo");
			m_isShowReplace = uIIntentCustom.GetStructParam<bool>("IsShowRepalce");
			m_showState = uIIntentCustom.GetClassParam<Dictionary<CharacterShowSwitchType, bool>>("ShowState");
		}
	}
}
