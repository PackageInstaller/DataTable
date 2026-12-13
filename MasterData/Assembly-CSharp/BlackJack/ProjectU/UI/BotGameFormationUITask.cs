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

public class BotGameFormationUITask(string _1) : UITask(typeof(BotGameFormationUITask).Name)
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

	public static BotGameFormationUITask StartUITask(UIIntent _1, bool _1 = false)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(BotGameFormationUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_FormationPosDic, null);
		uIIntentReturnable.SetParam(ParamKey_ShowOldWorldTips, _1);
		BotGameFormationUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as BotGameFormationUITask;
		if (obj == null)
		{
			Debug.LogError("start BotGameFormationUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(null);
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(null);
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
		GameObject gameObject = unitySceneLayer.UnitySceneRootObjs.Find((GameObject gameObject2) => gameObject2.name == "CampConfig");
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
			if (!GameStaticVar.gamePlayer._0024FVd(curEquipSeparatorType))
			{
				EquipSeparatorWrapper.SendEnterEquipSeparator(BotGameUtility.GetCurEquipSeparatorType());
			}
			if (m_formationPosDic == null)
			{
				m_formationPosDic = new Dictionary<int, int>();
				BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024UkD();
				for (int i = 0; i < 8; i++)
				{
					m_formationPosDic.set_Item(i, (botGameGSEntryInfo != null && botGameGSEntryInfo.DisplayInfo.FormationPosInfos.Count > i) ? botGameGSEntryInfo.DisplayInfo.FormationPosInfos.get_Item(i).CharId : 0);
				}
			}
			m_actorSign = ActorSign.ActorSign_Ice;
			m_actorCareer = CareerType.CareerType_Guard;
		}
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshCharList))
		{
			m_charList.Clear();
			IEnumerable<IStaticActor> enumerable = GameStaticVar.gamePlayer._0024QmD();
			List<IStaticActor> list = new List<IStaticActor>();
			BotGameGSEntryInfo botGameGSEntryInfo2 = GameStaticVar.gamePlayer._0024UkD();
			bool flag = botGameGSEntryInfo2 != null && BotGameUtility.IsOldWorldMode(botGameGSEntryInfo2.EntryId);
			foreach (IStaticActor item in enumerable)
			{
				if (item._0024cFC() == m_actorSign && item._0024eFC() == m_actorCareer && (!flag || BotGameUtility.IsCharAllowed(item._0024MIC(), botGameGSEntryInfo2.Conf.AllowedCharIds)))
				{
					list.Add(item);
				}
			}
			list.Sort((IStaticActor staticActor2, IStaticActor staticActor) => staticActor._0024dJC() - staticActor2._0024dJC());
			foreach (IStaticActor item2 in list)
			{
				m_charList.Add(item2._0024MIC());
			}
		}
		m_timeTicker = 0f;
	}

	protected override void UpdateView()
	{
		CommonUITask.Instance.HideFadeOutLoadingFadeIn();
		BotGameUtility.HideScene();
		m_mainCtrl.UpdatePanel(m_actorSign, m_actorCareer, m_charList, m_formationPosDic.Values.ToList(), IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshCharList));
		if (IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType.RefreshChar3D))
		{
			m_sceneCtrl.UpdateCharacters(m_formationPosDic);
		}
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			bool flag = false;
			if (m_currIntent is UIIntentCustom uIIntentCustom)
			{
				flag = uIIntentCustom.GetStructParam<bool>(ParamKey_ShowOldWorldTips);
				uIIntentCustom.RemoveParam(ParamKey_ShowOldWorldTips);
			}
			BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024UkD();
			if ((botGameGSEntryInfo != null && BotGameUtility.IsOldWorldMode(botGameGSEntryInfo.EntryId) && !m_hasShownOldWorldTip) & flag)
			{
				m_hasShownOldWorldTip = true;
				string text = StringTableId.StringTableId_BotGameOldeWorldTip1.GetString();
				string text2 = StringTableId.StringTableId_BotGameOldeWorldTip0.GetString();
				MessageTipBoxUITask.StartUITask(text, text2, DateTime.MinValue);
			}
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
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

	private void OnSceneHeroClick(int _1)
	{
		if (GameStaticVar.gamePlayer._0024qmD(_1) == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < 8; i++)
		{
			if (m_formationPosDic.get_Item(i) == _1)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_BotGameEditFormationConfimTip), () =>
			{
				OnHeroItemClick(_1);
			}, () =>
			{
			});
		}
	}

	private void OnHeroItemClick(int _1)
	{
		if (GameStaticVar.gamePlayer._0024qmD(_1) == null)
		{
			return;
		}
		for (int i = 0; i < 8; i++)
		{
			if (m_formationPosDic.get_Item(i) == _1)
			{
				m_formationPosDic.set_Item(i, 0);
				EnablePipelineStateMask(PipeLineStateMaskType.RefreshChar3D);
				StartUpdatePipeLine();
				return;
			}
		}
		for (int j = 0; j < 8; j++)
		{
			if (m_formationPosDic.get_Item(j) == 0)
			{
				m_formationPosDic.set_Item(j, _1);
				EnablePipelineStateMask(PipeLineStateMaskType.RefreshChar3D);
				StartUpdatePipeLine();
				return;
			}
		}
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_TeamIsFull);
	}

	private void OnHeroItemCheckButtonClick(int _1)
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			uIIntentCustom.SetParam(ParamKey_FormationPosDic, m_formationPosDic);
		}
		EquipSeparatorData equipSeparatorData = new EquipSeparatorData(BotGameUtility.GetCurEquipSeparatorType());
		equipSeparatorData.OrderFirstCharIds = m_formationPosDic.Values.ToList();
		equipSeparatorData.SelectCharId = _1;
		BotGameGSEntryInfo botGameGSEntryInfo = GameStaticVar.gamePlayer._0024UkD();
		if (BotGameUtility.IsOldWorldMode(botGameGSEntryInfo.EntryId))
		{
			RepeatedField<int> allowedCharIds = botGameGSEntryInfo.Conf.AllowedCharIds;
			Singleton<EquipSeparatorDataManager>.Instance.EnterEquipSeparator(botGameGSEntryInfo.Conf.ESType);
			Singleton<EquipSeparatorDataManager>.Instance.ReloadAllActor(_1: false);
			IEnumerable<IStaticActor> allActorList = Singleton<EquipSeparatorDataManager>.Instance.GetAllActorList();
			List<int> list = new List<int>();
			foreach (IStaticActor item2 in allActorList)
			{
				int item = item2._0024MIC();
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

	private void OnBackButtonClick(UIControllerBase _1)
	{
		BotGameGSEntryInfo entryInfo = GameStaticVar.gamePlayer._0024UkD();
		int num = 0;
		bool flag = false;
		for (int i = 0; i < 8; i++)
		{
			if (m_formationPosDic.get_Item(i) != 0)
			{
				num++;
			}
			CharSimplestInfo valueSafely = entryInfo.DisplayInfo.FormationPosInfos.GetValueSafely(i);
			if (valueSafely == null || m_formationPosDic.get_Item(i) != valueSafely.CharId)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			ClosePanel();
			return;
		}
		if (num < 8)
		{
			MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_BotGameFormationCharNotEnoughTip), ClosePanel, () =>
			{
			});
			return;
		}
		MessageBox.Show(ConfigDataUtils._0024nGb(entryInfo.IsJoin ? StringTableId.StringTableId_BotGameFormationSaveTip : StringTableId.StringTableId_BotGameFormationJoinTip), () =>
		{
			if (entryInfo.IsJoin)
			{
				BotGameFormationUpdateNetTask botGameFormationUpdateNetTask = new BotGameFormationUpdateNetTask(m_formationPosDic.Values.ToList());
				botGameFormationUpdateNetTask.EventOnStop += (Task task) =>
				{
					_ = task is BotGameFormationUpdateNetTask;
				};
				botGameFormationUpdateNetTask.Start();
			}
			else
			{
				BotGameJoinNetTask botGameJoinNetTask = new BotGameJoinNetTask(m_formationPosDic.Values.ToList());
				botGameJoinNetTask.EventOnStop += (Task task) =>
				{
					_ = task is BotGameJoinNetTask;
				};
				botGameJoinNetTask.Start();
			}
			ClosePanel();
		}, ClosePanel);
	}

	private void OnDescButtonClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BotGameSetFormation);
	}

	private void OnOldWorldDescClick(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_BotGameOldWorld);
	}

	private void OnActorSignItemClick(ActorSign _1)
	{
		if (m_actorSign != _1)
		{
			m_actorSign = _1;
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshCharList);
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshChar3D);
			StartUpdatePipeLine();
		}
	}

	private void OnCareerTypeItemClick(CareerType _1)
	{
		if (m_actorCareer != _1)
		{
			m_actorCareer = _1;
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshCharList);
			EnablePipelineStateMask(PipeLineStateMaskType.RefreshChar3D);
			StartUpdatePipeLine();
		}
	}

	private void OnSortButtonClick(UIControllerBase _1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>(m_formationPosDic);
		BotGameFormationSortUITask.StartUITask(m_currIntent, dictionary);
	}

	private void ClosePanel()
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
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

	private void OnRefresh3DPos(Dictionary<int, int> _1)
	{
		for (int i = 0; i < 8; i++)
		{
			if (_1.ContainsKey(i))
			{
				m_formationPosDic.set_Item(i, _1.get_Item(i));
			}
			else
			{
				m_formationPosDic.set_Item(i, 0);
			}
		}
		EnablePipelineStateMask(PipeLineStateMaskType.RefreshChar3D);
		StartUpdatePipeLine();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_formationPosDic = uIIntentCustom.GetClassParam<Dictionary<int, int>>(ParamKey_FormationPosDic);
			uIIntentCustom.SetParam(ParamKey_FormationPosDic, null);
		}
		EnablePipelineStateMask(PipeLineStateMaskType.RefreshChar3D);
		EnablePipelineStateMask(PipeLineStateMaskType.RefreshCharList);
	}

	private void RegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024QNb<Dictionary<int, int>>(EventID.BotGame_SorFormation, OnRefresh3DPos);
	}

	private void UnRegisterNetEvent()
	{
		Singleton<EventManager>.Instance._0024tNb<Dictionary<int, int>>(EventID.BotGame_SorFormation, OnRefresh3DPos);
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
