using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.UI;

public class SouShenCardDetailUITask(string p1) : UITask(typeof(SouShenCardDetailUITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		RefreshData
	}

	private static string ParamKey_GroupId = "GroupId";

	private static string ParamKey_CardId = "CardId";

	private static string ParamKey_ShowGetPath = "ShowGetPath";

	private static string ParamKey_IsLeft = "p3";

	private static string ParamKey_IsNpcCard = "IsNpcCard";

	private static string ParamKey_SkillPositive = "sk1";

	private static string ParamKey_SkillPassitive = "sk2";

	private static string ParamKey_StayOnTop = "StayOnTop";

	private static string ParamKey_ShowCard = "ShowCard";

	private SouShenCardDetailUIController m_mainCtrl;

	private SouShenCharacterSelectSkillUIController m_skillPanelCtrl;

	private SouShenCardSkillDetailUIController m_skillDescCtrl;

	private List<int> m_positiveSkillIds;

	private List<int> m_passtiveSkillIds;

	private int m_groupId;

	private int m_cardId;

	private bool m_showGetPathPanel;

	private bool m_isShowLeft;

	private bool m_isNpcCard;

	private StaticActor m_actor;

	private SouShenCharacterCard m_characterInfo;

	private BlackJack.UtilityTools.Tuple<bool, bool, int> m_defaultLayerSetting = new BlackJack.UtilityTools.Tuple<bool, bool, int>(p1: false, p2: false, 0);

	private const string m_characterMode = "CharacterMode";

	private const string m_monsterMode = "MonsterMode";

	private const string m_spellMode = "SpellMode";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "SouShenCardDetailUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodGroupingPopupUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "SouShenCardDetailSkillChangeUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodSkillChangeUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SouShenCardDetailUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SouShenCardDetailUIController"),
			m_ctrlName = "SouShenCardDetailUIController"
		},
		new UIControllerDesc
		{
			m_attachLayerName = "SouShenCardDetailSkillChangeUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SouShenCharacterSelectSkillUIController"),
			m_ctrlName = "SouShenCharacterSelectSkillUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static SouShenCardDetailUITask StartUITask(UIIntent p1, int p2, int p3, bool p4 = true, bool p5 = false, bool p6 = false)
	{
		string text = ((p1 != null) ? p1.TargetTaskName : string.Empty);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SouShenCardDetailUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_GroupId, p2);
		uIIntentReturnable.SetParam(ParamKey_CardId, p3);
		uIIntentReturnable.SetParam(ParamKey_ShowGetPath, p4);
		uIIntentReturnable.SetParam(ParamKey_IsLeft, p5);
		uIIntentReturnable.SetParam(ParamKey_IsNpcCard, p6);
		SouShenCardDetailUITask souShenCardDetailUITask = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as SouShenCardDetailUITask;
		if (souShenCardDetailUITask == null)
		{
			Debug.LogError("start SouShenCardDetailUITask failed.");
		}
		Debug.Log($"SouShenCardDetailUITask StartUITask {text} {p2} {p3} {p6}");
		return souShenCardDetailUITask;
	}

	public static SouShenCardDetailUITask StartUITask(UIIntent p1, int p2, List<int> p3, List<int> p4)
	{
		string arg = ((p1 != null) ? p1.TargetTaskName : string.Empty);
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SouShenCardDetailUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_GroupId, 0);
		uIIntentReturnable.SetParam(ParamKey_CardId, p2);
		uIIntentReturnable.SetParam(ParamKey_ShowGetPath, false);
		uIIntentReturnable.SetParam(ParamKey_IsLeft, true);
		uIIntentReturnable.SetParam(ParamKey_IsNpcCard, true);
		uIIntentReturnable.SetParam(ParamKey_SkillPositive, p3);
		uIIntentReturnable.SetParam(ParamKey_SkillPassitive, p4);
		SouShenCardDetailUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as SouShenCardDetailUITask;
		if (obj == null)
		{
			Debug.LogError("start SouShenCardDetailUITask failed.");
		}
		Debug.Log($"SouShenCardDetailUITask StartUITask {arg} {p2}");
		return obj;
	}

	public static SouShenCardDetailUITask StartUITask(UIIntent p1, int p2, bool p3 = true, bool p4 = true, bool p5 = false)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(SouShenCardDetailUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_GroupId, 0);
		uIIntentReturnable.SetParam(ParamKey_CardId, p2);
		uIIntentReturnable.SetParam(ParamKey_IsLeft, p5);
		uIIntentReturnable.SetParam(ParamKey_ShowGetPath, false);
		uIIntentReturnable.SetParam(ParamKey_IsNpcCard, false);
		uIIntentReturnable.SetParam(ParamKey_ShowCard, p3);
		uIIntentReturnable.SetParam(ParamKey_StayOnTop, p4);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as SouShenCardDetailUITask;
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
			m_mainCtrl.CardDetailPanelCtrl.SetButtonClickListener("m_changeSkillButton", null);
			m_mainCtrl.CardDetailPanelCtrl.SetButtonClickListener("m_skillCostDescButton", null);
			SouShenCardDetailGetPathPanelUIController getPathPanelCtrl = m_mainCtrl.GetPathPanelCtrl;
			getPathPanelCtrl.EventOnGetPathButtonGoClick = (Action<GetPathData>)Delegate.Remove(getPathPanelCtrl.EventOnGetPathButtonGoClick, new Action<GetPathData>(OnGetPathItemClick));
			SouShenCardDetailUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnSkillClick = (Action<int, SkillTypeEnum>)Delegate.Remove(mainCtrl.EventOnSkillClick, new Action<int, SkillTypeEnum>(OnSkillItemClick));
			m_mainCtrl.EventOnContentLinkTextClick -= OnSkillDetailLinkClick;
		}
		if (m_skillPanelCtrl != null)
		{
			m_skillPanelCtrl.SetButtonClickListener("m_skillCostDescButton", null);
			m_skillPanelCtrl.EventOnClose -= OnSkillPanelClose;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SouShenCardDetailUIController;
		}
		if (m_uiCtrlArray.Length > 1)
		{
			m_skillPanelCtrl = m_uiCtrlArray[1] as SouShenCharacterSelectSkillUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.CardDetailPanelCtrl.SetButtonClickListener("m_changeSkillButton", OnChangeSkillButtonClick);
			m_mainCtrl.CardDetailPanelCtrl.SetButtonClickListener("m_skillCostDescButton", OnHeroCostDescButtonClick);
			SouShenCardDetailGetPathPanelUIController getPathPanelCtrl = m_mainCtrl.GetPathPanelCtrl;
			getPathPanelCtrl.EventOnGetPathButtonGoClick = (Action<GetPathData>)Delegate.Combine(getPathPanelCtrl.EventOnGetPathButtonGoClick, new Action<GetPathData>(OnGetPathItemClick));
			SouShenCardDetailUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnSkillClick = (Action<int, SkillTypeEnum>)Delegate.Combine(mainCtrl.EventOnSkillClick, new Action<int, SkillTypeEnum>(OnSkillItemClick));
			m_mainCtrl.EventOnContentLinkTextClick += OnSkillDetailLinkClick;
		}
		if (m_skillPanelCtrl != null)
		{
			m_skillPanelCtrl.SetButtonClickListener("m_skillCostDescButton", OnHeroCostDescButtonClick);
			m_skillPanelCtrl.EventOnClose += OnSkillPanelClose;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume && !IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshData))
		{
			return;
		}
		m_actor = null;
		switch (ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(m_cardId).CardType)
		{
		case SouShenCardType.SouShenCardType_Character:
		{
			if (!m_isNpcCard)
			{
				ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(m_cardId);
				m_actor = SouShenUIUtility.GetCharacterCardStaticActor(m_cardId, m_groupId);
				if (m_actor == null)
				{
					m_actor = StaticActor.Builder._0024wOB(configDataSouShenCharacterCardInfo.CharacterId, StaticActorSourceFromType.SouShenCharacterCard) as StaticActor;
				}
				m_characterInfo = GameStaticVar.gamePlayer._0024ncD(m_groupId, m_cardId);
				if (m_characterInfo == null)
				{
					m_characterInfo = GameStaticVar.gamePlayer._0024KcD(m_cardId);
					IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(configDataSouShenCharacterCardInfo.CharacterId);
					if (staticActor != null && m_characterInfo != null)
					{
						m_characterInfo._0024EkB(staticActor, Singleton<SouShenLocalDataManager>.Instance.GetLocalCharCardSkill(m_cardId));
					}
				}
				break;
			}
			ConfigDataSouShenNPCCardGroupCharInfo configDataSouShenNPCCardGroupCharInfo = ConfigDataLoader.Instance.GetConfigDataSouShenNPCCardGroupCharInfo(m_groupId);
			ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo2 = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(m_cardId);
			List<int> list = new List<int>();
			if (configDataSouShenNPCCardGroupCharInfo != null)
			{
				list.Add(configDataSouShenNPCCardGroupCharInfo.SkillId1);
				list.Add(configDataSouShenNPCCardGroupCharInfo.SkillId2);
				list.Add(configDataSouShenNPCCardGroupCharInfo.SkillId3);
			}
			else
			{
				if (m_positiveSkillIds != null)
				{
					list.AddRange(m_positiveSkillIds);
				}
				if (m_passtiveSkillIds != null)
				{
					list.AddRange(m_passtiveSkillIds);
				}
			}
			int p = SouShenCardGroupEditUtil.GetSouShenCardCost(m_cardId, list, null) * 100;
			m_actor = SouShenCharacterHelper._0024hkB(configDataSouShenCharacterCardInfo2.CharacterId, 0, p) as StaticActor;
			m_characterInfo = new SouShenCharacterCard(configDataSouShenCharacterCardInfo2);
			m_characterInfo._0024EkB(m_actor, list);
			break;
		}
		case SouShenCardType.SouShenCardType_Monster:
			m_actor = GameStaticVar.gamePlayer._0024pcD(m_cardId) as StaticActor;
			break;
		}
	}

	protected override void UpdateView()
	{
		if (TryBringMainLayerToTop4CardShow() && NeedShowCard())
		{
			m_mainCtrl.AttachCardItem(m_cardId);
		}
		m_mainCtrl.UpdatePanel(m_groupId, m_cardId, m_actor, m_characterInfo, m_isNpcCard);
		m_mainCtrl.GetPathPanelCtrl.SetActiveSafely(BattleStaticVar.mainBattle == null && m_showGetPathPanel && m_mainCtrl.GetPathPanelCtrl.gameObject.activeSelf);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			Debug.Log("SouShenCardDetailUITask.UpdateView PlayUIProcess");
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true, m_isShowLeft));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("SouShenCardDetailUITask.OnBackButtonClick");
		LayerLayoutDesc[] componentsInChildren = MainLayer.GetComponentsInChildren<LayerLayoutDesc>(includeInactive: true);
		if (m_defaultLayerSetting.Item1 && componentsInChildren.Length != 0)
		{
			componentsInChildren[0].StayOnTop = m_defaultLayerSetting.Item2;
			componentsInChildren[0].Priority = m_defaultLayerSetting.Item3;
			m_defaultLayerSetting = new BlackJack.UtilityTools.Tuple<bool, bool, int>(p1: false, p2: false, 0);
		}
		if (m_mainCtrl.m_mainStateCtrl.CheckCurrentUIStatePlaying())
		{
			return;
		}
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false, m_isShowLeft), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			m_mainCtrl.DetachCardItem();
			if ((m_currIntent as UIIntentReturnable).PrevTaskIntent != null)
			{
				ReturnPrevUITask();
			}
			Pause();
		});
	}

	private void OnGetPathItemClick(GetPathData p1)
	{
		Debug.Log("SouShenCardDetailUITask.OnGetPathItemClick");
		if (BattleStaticVar.mainBattle != null || !m_showGetPathPanel)
		{
			return;
		}
		UIIntent uIIntent = ((m_currIntent is UIIntentReturnable uIIntentReturnable) ? uIIntentReturnable.PrevTaskIntent : null);
		if (p1.PathType != GetPathType.GetPathType_SouShenCardCompound)
		{
			if (uIIntent != null)
			{
				UIManager.Instance.PauseUITask(uIIntent.TargetTaskName);
			}
			Pause();
		}
		ItemApproachExtension.StartUITaskByItemApproachData(p1, uIIntent);
	}

	private void OnChangeSkillButtonClick(UIControllerBase p1)
	{
		Debug.Log("SouShenCardDetailUITask.OnChangeSkillButtonClick");
		if (!m_isNpcCard && GameStaticVar.gamePlayer._0024KcD(m_cardId) != null)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
			CommonUIStateEffectProcess p2 = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_skillPanelCtrl.m_panelState, "Show"));
			m_skillPanelCtrl.UpdateCharacterView(m_groupId, m_cardId, m_characterInfo);
			PlayUIProcess(p2);
		}
	}

	private void OnSkillPanelClose()
	{
		Debug.Log("SouShenCardDetailUITask.OnSkillPanelClose");
		CommonUIStateEffectProcess p = UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_skillPanelCtrl.m_panelState, "Close"));
		PlayUIProcess(p, p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				SceneManager.Instance.PopLayer(m_layerArray[1]);
				EnablePipelineStateMask(PipeLineStateMaskType.RefreshData);
				StartUpdatePipeLine();
			}
		});
	}

	private void OnSkillItemClick(int p1, SkillTypeEnum p2)
	{
		Debug.Log("SouShenCardDetailUITask.OnSkillItemClick");
		if (p1 > 0)
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(m_cardId);
			m_mainCtrl.ShowSkillDesc(p1, p2, configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character);
		}
	}

	private void OnSkillDetailLinkClick(string p1, string p2)
	{
		Debug.Log("SouShenCardDetailUITask.OnSkillDetailLinkClick");
		if (p1.Equals("skill"))
		{
			int p3 = int.Parse(p2);
			SkillTypeEnum p4 = ((ConfigDataLoader.Instance.GetConfigDataSkillInfo(p3) != null) ? SkillTypeEnum.PositiveSkill : SkillTypeEnum.PassiveSkill);
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(m_cardId);
			m_mainCtrl.ShowSkillDesc(p3, p4, configDataSouShenCardInfo.CardType == SouShenCardType.SouShenCardType_Character);
		}
		else if (p1.Equals("buff"))
		{
			int p5 = int.Parse(p2);
			m_mainCtrl.ShowBufDesc(p5);
		}
	}

	private void OnHeroCostDescButtonClick(UIControllerBase p1)
	{
		Debug.Log("SouShenCardDetailUITask.OnHeroCostDescButtonClick");
		ButtonEx buttonEx = ((p1 is SouShenCardDetailPanelUIController) ? (p1 as SouShenCardDetailPanelUIController).m_skillCostDescButton : (p1 as SouShenCharacterSelectSkillUIController).m_skillCostDescButton);
		CharacterBuffDescUITask.StartTask((null == buttonEx) ? p1.gameObject : buttonEx.gameObject, StringTableId.StringTableId_SouShenCardGroupEditTip15.GetString(), StringTableId.StringTableId_SouShenCardGroupEditTip16.GetString());
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_cardId = uIIntentCustom.GetStructParam<int>(ParamKey_CardId);
			m_groupId = uIIntentCustom.GetStructParam<int>(ParamKey_GroupId);
			m_showGetPathPanel = uIIntentCustom.GetStructParam<bool>(ParamKey_ShowGetPath);
			m_isShowLeft = uIIntentCustom.GetStructParam<bool>(ParamKey_IsLeft);
			m_isNpcCard = uIIntentCustom.GetStructParam<bool>(ParamKey_IsNpcCard);
			m_positiveSkillIds = uIIntentCustom.GetClassParam<List<int>>(ParamKey_SkillPositive);
			m_passtiveSkillIds = uIIntentCustom.GetClassParam<List<int>>(ParamKey_SkillPassitive);
		}
	}

	private bool TryBringMainLayerToTop4CardShow()
	{
		if (CurrentIntent is UIIntentCustom uIIntentCustom)
		{
			LayerLayoutDesc[] componentsInChildren = MainLayer.GetComponentsInChildren<LayerLayoutDesc>(includeInactive: true);
			if (uIIntentCustom.GetStructParam<bool>(ParamKey_StayOnTop))
			{
				if (componentsInChildren != null && componentsInChildren.Length != 0)
				{
					m_defaultLayerSetting = new BlackJack.UtilityTools.Tuple<bool, bool, int>(p1: true, componentsInChildren[0].StayOnTop, componentsInChildren[0].Priority);
					componentsInChildren[0].StayOnTop = true;
					componentsInChildren[0].Priority = 150;
				}
				return true;
			}
		}
		return false;
	}

	private bool NeedShowCard()
	{
		if (CurrentIntent is UIIntentCustom uIIntentCustom)
		{
			return uIIntentCustom.GetStructParam<bool>(ParamKey_ShowCard);
		}
		return false;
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
