using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BotGameFormationUITask(string p1) : UITask(typeof(BotGameFormationUITask).Name)
{
	protected enum PipeLineStateMaskType
	{
		RefreshCharList,
		RefreshChar3D
	}

	private static string ParamKey_FormationPosDic = "FormationPosDic";

	private static string ParamKey_ShowOldWorldTips = "0";

	private float m_timeTicker;

	private ActorSign m_actorSign;

	private CareerType m_actorCareer;

	private List<int> m_charList = new List<int>();

	public Dictionary<int, int> m_formationPosDic;

	private bool m_hasShownOldWorldTip;

	private int m_entryId;

	private readonly HashSet<int> m_hiddenCharIds = new HashSet<int>();

	private BotGameFormationUpdateNetTask m_formationUpdateNetTask;

	private BotGameFormationUIController m_mainCtrl;

	private BotGameFormationSceneController m_sceneCtrl;

	private const int m_formationMaxCount = 8;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_layerName = "BotGameFormationUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiaZhuPrefab_ABS/XiaZhuLineUpUIPrefab.prefab",
			m_isUILayer = true
		},
		new LayerDesc
		{
			m_layerName = "BotGameFormationSceneLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/Scenes/LandScape01Series/Maps/Camp_LandScape_ABS/XiaZhu03.unity",
			m_isUILayer = false
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BotGameFormationUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BotGameFormationUIController"),
			m_ctrlName = "BotGameFormationUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BotGameFormationUITask StartUITask(UIIntent p1, bool p2 = false)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(BotGameFormationUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_FormationPosDic, null);
		uIIntentReturnable.SetParam(ParamKey_ShowOldWorldTips, p2);
		BotGameFormationUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as BotGameFormationUITask;
		if (obj == null)
		{
			Debug.LogError("start BotGameFormationUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(null);
		m_formationPosDic = null;
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(null);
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
			m_mainCtrl.SetButtonClickListener("m_sortButton", null);
			m_mainCtrl.SetButtonClickListener("m_oldWorldBtn", null);
			m_mainCtrl.EventOnActorSignItemClick -= OnActorSignItemClick;
			m_mainCtrl.EventOnCareerTypeItemClick -= OnCareerTypeItemClick;
			m_mainCtrl.EventOnHeroItemClick -= OnHeroItemClick;
			m_mainCtrl.EventOnHeroItemCheckButtonClick -= OnHeroItemCheckButtonClick;
		}
		if (m_sceneCtrl != null)
		{
			m_sceneCtrl.EventOnHeroClick -= OnSceneHeroClick;
		}
		if (m_formationUpdateNetTask != null)
		{
			m_formationUpdateNetTask.EventOnStop -= OnFormationUpdateStopped;
			m_formationUpdateNetTask = null;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BotGameFormationUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_descButton", OnDescButtonClick);
			m_mainCtrl.SetButtonClickListener("m_sortButton", OnSortButtonClick);
			m_mainCtrl.SetButtonClickListener("m_oldWorldBtn", OnOldWorldDescClick);
			m_mainCtrl.EventOnActorSignItemClick += OnActorSignItemClick;
			m_mainCtrl.EventOnCareerTypeItemClick += OnCareerTypeItemClick;
			m_mainCtrl.EventOnHeroItemClick += OnHeroItemClick;
			m_mainCtrl.EventOnHeroItemCheckButtonClick += OnHeroItemCheckButtonClick;
		}
		UnitySceneLayer unitySceneLayer = m_layerArray[1] as UnitySceneLayer;
		if (unitySceneLayer == null)
		{
			return;
		}
		GameObject gameObject = unitySceneLayer.UnitySceneRootObjs.Find((GameObject p1) => p1.name == "CampConfig");
		if (!(gameObject == null))
		{
			m_sceneCtrl = GameObjectUtility.AddControllerToGameObject<BotGameFormationSceneController>(gameObject);
			if (m_sceneCtrl != null)
			{
				m_sceneCtrl.InitPanel(unitySceneLayer.UnitySceneRootObjs);
				m_sceneCtrl.EventOnHeroClick += OnSceneHeroClick;
			}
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
			EquipSeparatorType curEquipSeparatorType = BotGameUtility.GetCurEquipSeparatorType();
			if (!GameStaticVar.gamePlayer._0024HWd(curEquipSeparatorType))
			{
				EquipSeparatorWrapper.SendEnterEquipSeparator(BotGameUtility.GetCurEquipSeparatorType());
			}
			if (m_formationPosDic == null)
			{
				m_formationPosDic = new Dictionary<int, int>();
				BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024WlD();
				m_entryId = botGameGSEntryInfo?.EntryId ?? 0;
				m_hiddenCharIds.Clear();
				if (botGameGSEntryInfo?.DisplayInfo?.HiddenCharIds != null)
				{
					m_hiddenCharIds.UnionWith(botGameGSEntryInfo.DisplayInfo.HiddenCharIds);
				}
				for (int i = 0; i < 8; i++)
				{
					m_formationPosDic.set_Item(i, (botGameGSEntryInfo != null && botGameGSEntryInfo.DisplayInfo?.FormationPosInfos?.Count > i) ? botGameGSEntryInfo.DisplayInfo.FormationPosInfos.get_Item(i).CharId : 0);
				}
			}
			m_actorSign = ActorSign.ActorSign_Ice;
			m_actorCareer = CareerType.CareerType_Guard;
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshCharList))
		{
			m_charList.Clear();
			IEnumerable<IStaticActor> enumerable = GameStaticVar.gamePlayer._0024SnD();
			List<IStaticActor> list = new List<IStaticActor>();
			BotGameGSEntryInfo botGameGSEntryInfo2 = GameStaticVar.gamePlayer._0024WlD();
			bool flag = botGameGSEntryInfo2 != null && BotGameUtility.IsOldWorldMode(botGameGSEntryInfo2.EntryId);
			foreach (IStaticActor item in enumerable)
			{
				if (item._0024XgC() == m_actorSign && item._0024ZgC() == m_actorCareer && (!flag || BotGameUtility.IsCharAllowed(item._0024IJC(), botGameGSEntryInfo2.Conf.AllowedCharIds)))
				{
					list.Add(item);
				}
			}
			list.Sort((IStaticActor p1, IStaticActor p2) => p2._0024AKC() - p1._0024AKC());
			foreach (IStaticActor item2 in list)
			{
				m_charList.Add(item2._0024IJC());
			}
		}
		m_timeTicker = 0f;
	}

	protected override void UpdateView()
	{
		CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		BotGameUtility.HideScene();
		List<int> p = (from key in Enumerable.Range(0, 8)
			select m_formationPosDic.get_Item(key)).ToList();
		m_mainCtrl.UpdatePanel(m_actorSign, m_actorCareer, m_charList, p, IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshCharList), m_hiddenCharIds);
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshChar3D))
		{
			m_sceneCtrl.UpdateCharacters(m_formationPosDic, m_hiddenCharIds);
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			bool flag = false;
			if (m_currIntent is UIIntentCustom uIIntentCustom)
			{
				flag = uIIntentCustom.GetStructParam<bool>(ParamKey_ShowOldWorldTips);
				uIIntentCustom.RemoveParam(ParamKey_ShowOldWorldTips);
			}
			BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024WlD();
			if ((botGameGSEntryInfo != null && BotGameUtility.IsOldWorldMode(botGameGSEntryInfo.EntryId) && !m_hasShownOldWorldTip) & flag)
			{
				m_hasShownOldWorldTip = true;
				string p2 = StringTableId.StringTableId_BotGameOldeWorldTip1.GetString();
				string p3 = StringTableId.StringTableId_BotGameOldeWorldTip0.GetString();
				MessageTipBoxUITask.StartUITask(p2, p3, DateTime.MinValue);
			}
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		m_timeTicker -= Time.unscaledDeltaTime;
		if (m_mainCtrl != null && m_timeTicker < 0.0001f)
		{
			m_mainCtrl.UpdateTime();
			m_timeTicker = 1f;
		}
	}

	private void OnSceneHeroClick(int p1)
	{
		if (GameStaticVar.gamePlayer._0024snD(p1) == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < 8; i++)
		{
			if (m_formationPosDic.get_Item(i) == p1)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_BotGameEditFormationConfimTip), () =>
			{
				OnHeroItemClick(p1);
			}, () =>
			{
			});
		}
	}

	private void OnHeroItemClick(int p1)
	{
		if (m_formationUpdateNetTask != null || GameStaticVar.gamePlayer._0024snD(p1) == null)
		{
			return;
		}
		for (int i = 0; i < 8; i++)
		{
			if (m_formationPosDic.get_Item(i) == p1)
			{
				m_formationPosDic.set_Item(i, 0);
				m_hiddenCharIds.Remove(p1);
				EnablePipelineStateMask(PipeLineStateMaskType.RefreshChar3D);
				StartUpdatePipeLine();
				return;
			}
		}
		for (int j = 0; j < 8; j++)
		{
			if (m_formationPosDic.get_Item(j) == 0)
			{
				m_formationPosDic.set_Item(j, p1);
				EnablePipelineStateMask(PipeLineStateMaskType.RefreshChar3D);
				StartUpdatePipeLine();
				return;
			}
		}
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_TeamIsFull);
	}

	private void OnHeroItemCheckButtonClick(int p1)
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam(ParamKey_FormationPosDic, m_formationPosDic);
		}
		EquipSeparatorData equipSeparatorData = new EquipSeparatorData(BotGameUtility.GetCurEquipSeparatorType());
		equipSeparatorData.OrderFirstCharIds = m_formationPosDic.Values.ToList();
		equipSeparatorData.SelectCharId = p1;
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024WlD();
		if (BotGameUtility.IsOldWorldMode(botGameGSEntryInfo.EntryId))
		{
			RepeatedField<int> allowedCharIds = botGameGSEntryInfo.Conf.AllowedCharIds;
			Singleton<EquipSeparatorDataManager>.Instance.EnterEquipSeparator(botGameGSEntryInfo.Conf.ESType);
			Singleton<EquipSeparatorDataManager>.Instance.ReloadAllActor(p1: false);
			IEnumerable<IStaticActor> allActorList = Singleton<EquipSeparatorDataManager>.Instance.GetAllActorList();
			List<int> list = new List<int>();
			foreach (IStaticActor item2 in allActorList)
			{
				int item = item2._0024IJC();
				if (allowedCharIds == null || !allowedCharIds.Contains(item))
				{
					list.Add(item);
				}
			}
			equipSeparatorData.ForbidCharIds = list;
		}
		EquipSeparatorMainUITask.StartUITask(CurrentIntent, equipSeparatorData, (bool flag) =>
		{
			if (flag)
			{
				Stop();
			}
		});
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		if (m_formationUpdateNetTask != null)
		{
			return;
		}
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024WlD();
		if (botGameGSEntryInfo == null || botGameGSEntryInfo.EntryId != m_entryId || botGameGSEntryInfo._0024zFb(GameStaticVar.gamePlayer._0024PUd()) != BotGameSeasonStage.MatchStage)
		{
			ClosePanel();
			return;
		}
		BotGameDisplayInfo displayInfo = botGameGSEntryInfo.DisplayInfo;
		int num = 0;
		HashSet<int> hiddenCharIds = m_hiddenCharIds;
		IEnumerable<int> enumerable = displayInfo?.HiddenCharIds;
		bool flag = !hiddenCharIds.SetEquals(enumerable ?? Enumerable.Empty<int>());
		for (int i = 0; i < 8; i++)
		{
			if (m_formationPosDic.get_Item(i) != 0)
			{
				num++;
			}
			CharSimplestInfo obj = ((displayInfo != null) ? displayInfo.FormationPosInfos.GetValueSafely(i) : null);
			if (m_formationPosDic.get_Item(i) != (obj?.CharId ?? 0))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			ClosePanel();
		}
		else if (num < 8)
		{
			MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_BotGameFormationCharNotEnoughTip), ClosePanel, () =>
			{
			});
		}
		else
		{
			MessageBox.Show(ConfigDataUtils._0024thb(botGameGSEntryInfo.IsJoin ? StringTableId.StringTableId_BotGameFormationSaveTip : StringTableId.StringTableId_BotGameFormationJoinTip), SaveFormation, ClosePanel);
		}
	}

	private void SaveFormation()
	{
		if (m_formationUpdateNetTask != null)
		{
			return;
		}
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024WlD();
		if (botGameGSEntryInfo == null || botGameGSEntryInfo.EntryId != m_entryId || botGameGSEntryInfo._0024zFb(GameStaticVar.gamePlayer._0024PUd()) != BotGameSeasonStage.MatchStage)
		{
			CommonUtility.ShowErrorCodeStringInfo(15403);
			return;
		}
		List<int> list = (from key in Enumerable.Range(0, 8)
			select m_formationPosDic.get_Item(key)).ToList();
		List<int> p = list.Where(m_hiddenCharIds.Contains).ToList();
		if (!botGameGSEntryInfo.IsJoin)
		{
			new BotGameJoinNetTask(list, p).Start();
			ClosePanel();
			return;
		}
		m_formationUpdateNetTask = new BotGameFormationUpdateNetTask(list, p);
		m_formationUpdateNetTask.SetAutoRetry(p1: false);
		m_formationUpdateNetTask.EventOnStop += OnFormationUpdateStopped;
		if (!m_formationUpdateNetTask.Start() && m_formationUpdateNetTask != null)
		{
			OnFormationUpdateStopped(m_formationUpdateNetTask);
		}
	}

	private void OnFormationUpdateStopped(Task p1)
	{
		BotGameFormationUpdateNetTask botGameFormationUpdateNetTask = (BotGameFormationUpdateNetTask)p1;
		botGameFormationUpdateNetTask.EventOnStop -= OnFormationUpdateStopped;
		m_formationUpdateNetTask = null;
		if (botGameFormationUpdateNetTask.Result == 0)
		{
			ClosePanel();
		}
		else if (botGameFormationUpdateNetTask.Result == -99)
		{
			CommonUtility.ShowErrorCodeStringInfo(botGameFormationUpdateNetTask.Result);
		}
	}

	private void OnDescButtonClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BotGameSetFormation);
	}

	private void OnOldWorldDescClick(UIControllerBase p1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BotGameOldWorld);
	}

	private void OnActorSignItemClick(ActorSign p1)
	{
		if (m_actorSign != p1)
		{
			m_actorSign = p1;
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshCharList);
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshChar3D);
			StartUpdatePipeLine();
		}
	}

	private void OnCareerTypeItemClick(CareerType p1)
	{
		if (m_actorCareer != p1)
		{
			m_actorCareer = p1;
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshCharList);
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshChar3D);
			StartUpdatePipeLine();
		}
	}

	private void OnSortButtonClick(UIControllerBase p1)
	{
		if (m_formationUpdateNetTask == null)
		{
			BotGameFormationSortUITask.StartUITask(m_currIntent, m_entryId, m_formationPosDic, m_hiddenCharIds);
		}
	}

	private void ClosePanel()
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				BotGameUtility.ShowScene();
				ReturnPrevUITask(() =>
				{
					CommonUITask.Instance.HideFadeOutLoadingFadeIn();
					Stop();
				});
			});
		});
	}

	private void OnRefresh3DPos(Dictionary<int, int> p1, HashSet<int> p2)
	{
		for (int i = 0; i < 8; i++)
		{
			if (p1.ContainsKey(i))
			{
				m_formationPosDic.set_Item(i, p1.get_Item(i));
			}
			else
			{
				m_formationPosDic.set_Item(i, 0);
			}
		}
		m_hiddenCharIds.Clear();
		m_hiddenCharIds.UnionWith(p2);
		m_hiddenCharIds.IntersectWith(m_formationPosDic.Values);
		EnablePipelineStateMask(PipeLineStateMaskType.RefreshChar3D);
		StartUpdatePipeLine();
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		UIIntentCustom uIIntentCustom = p1 as UIIntentCustom;
		Dictionary<int, int> dictionary = uIIntentCustom?.GetClassParam<Dictionary<int, int>>(ParamKey_FormationPosDic);
		if (dictionary != null)
		{
			m_formationPosDic = dictionary;
			uIIntentCustom.SetParam(ParamKey_FormationPosDic, null);
		}
		EnablePipelineStateMask(PipeLineStateMaskType.RefreshChar3D);
		EnablePipelineStateMask(PipeLineStateMaskType.RefreshCharList);
	}

	private void RegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024xob<Dictionary<int, int>, HashSet<int>>(EventID.BotGame_SorFormation, OnRefresh3DPos);
	}

	private void UnRegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024Zob<Dictionary<int, int>, HashSet<int>>(EventID.BotGame_SorFormation, OnRefresh3DPos);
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
