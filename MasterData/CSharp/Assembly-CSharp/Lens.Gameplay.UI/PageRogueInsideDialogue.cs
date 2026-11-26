using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cinemachine;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.UI;

[CSPage("PageRogueInsideDialogue")]
public class PageRogueInsideDialogue : Page, IEscSystem, IUISystem
{
	public class DialogueEventOption : UIOptions
	{
		public int m_id;

		public int m_gatherId;

		public ERogueDialogueEvent m_dialogueEvent;

		public string m_desc;

		public string m_imgIcon;

		public override void OnReset()
		{
			base.OnReset();
			m_id = 0;
			m_gatherId = 0;
			m_dialogueEvent = ERogueDialogueEvent.None;
			m_desc = "";
			m_imgIcon = "";
		}
	}

	public class DialogueEventOptions : UIOptions
	{
		public int m_dialogueId;

		public int m_NpcDialogueId;

		public List<DialogueEventOption> m_dialogueEventLst;

		public override void OnReset()
		{
			base.OnReset();
			m_dialogueId = 0;
			m_NpcDialogueId = 0;
			m_dialogueEventLst = new List<DialogueEventOption>();
		}
	}

	public class DialogueStoryOptions : UIOptions
	{
		public List<int> m_dialogueIdLst;

		public List<int> m_eventIndexLst;

		public Action m_onClose;

		public override void OnReset()
		{
			base.OnReset();
			m_dialogueIdLst = new List<int>();
			m_eventIndexLst = new List<int>();
			m_onClose = null;
		}
	}

	private const string BTN_STORY_VIEW = "btn_storyView";

	private const string BTN_NEXT = "btn_next";

	private const string TXT_TITLE = "txt_title";

	private const string TXT_NAME = "txt_name";

	private const string TXT_CONTENT = "txt_content";

	private const string GO_CONTENT = "go_content";

	private const string GO_EVENT_VIEW = "go_eventView";

	private const string GO_DIALOGUE_CG = "go_dialogueCG";

	private const string IMG_DIALOGUE_CG = "img_dialogueCG";

	private const string GO_BTN_NEXT = "go_btnNext";

	private LButtonBinderWrap<UnityAction> m_btnStoryView;

	private LButtonBinderWrap<UnityAction> m_btnNext;

	private LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LTextMeshProUGUIBinderWrap<string> m_txtContent;

	private GameObjectBinderWrapBool m_goContent;

	private GameObjectBinderWrapBool m_goEventView;

	private GameObjectBinderWrapBool m_goDialogueCg;

	private LImageBinderWrap<string> m_imgDialogueCg;

	private GameObjectBinderWrapBool m_goBtnNext;

	private const string MODULE_CURRENCY = "moduleCurrency";

	private const string LIST_EVENT = "list_event";

	private const string VOLUME = "Volume";

	private const string TXT_CONTENT_TYPEWRITER = "txt_contentTypewriter";

	private const string BLUR_BACKGROUND = "blurBackground";

	private UIBinding m_moduleCurrency;

	private LList m_listEvent;

	private Volume m_volume;

	private TypewriterEffect m_txtContentTypewriter;

	private LBlurBackground m_blurBackground;

	private ModuleCurrency m_moduleCurrencyBind;

	private EntityHandle m_WorldEntityHandle;

	private DialogueOptions m_dialogueOptions;

	private UINPCLightModule npcLight;

	private TableComponent<CellRogueInsideEventItem> m_RogueDialogueEvent;

	private List<DialogueEventOption> m_DialogueEventOptionLst;

	private TDRogueEmergenciesOrigin rogueEmergenciesOrigin;

	private TimerComponent m_timer;

	private Dictionary<int, TDRogueEmergenciesGather> m_gathersDic;

	private Dictionary<int, int> m_eventSelect;

	private int m_DialogueNowId;

	private int m_DialogueCount = 1;

	private string m_playName = "";

	private bool m_IsTrigger = true;

	private KiboExpression m_kiboExpression;

	private PlayableAnimator m_npcAnimator;

	private string m_animDefault = "";

	private bool m_inPlayTheNext;

	private List<string> m_npcAnim = new List<string>();

	private int m_playAnimMaxCount;

	private int m_playAnimNowCount;

	private const string m_timerAnimDefault = "AnimDefault";

	private const string m_timerDialogueNext = "DialogueTimerNext";

	private const string m_timerDialogueClose = "DialogueTimerClose";

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleCurrency = bind.GetComponent<UIBinding>("moduleCurrency");
		m_listEvent = bind.GetComponent<LList>("list_event");
		m_volume = bind.GetComponent<Volume>("Volume");
		m_txtContentTypewriter = bind.GetComponent<TypewriterEffect>("txt_contentTypewriter");
		m_blurBackground = bind.GetComponent<LBlurBackground>("blurBackground");
		m_btnStoryView = new LButtonBinderWrap<UnityAction>("btn_storyView", bind);
		m_btnNext = new LButtonBinderWrap<UnityAction>("btn_next", bind);
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtContent = new LTextMeshProUGUIBinderWrap<string>("txt_content", bind);
		m_goContent = new GameObjectBinderWrapBool("go_content", bind);
		m_goEventView = new GameObjectBinderWrapBool("go_eventView", bind);
		m_goDialogueCg = new GameObjectBinderWrapBool("go_dialogueCG", bind);
		m_imgDialogueCg = new LImageBinderWrap<string>("img_dialogueCG", bind);
		m_goBtnNext = new GameObjectBinderWrapBool("go_btnNext", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_moduleCurrencyBind = AddModule<ModuleCurrency, GameObject>(this, m_moduleCurrency.gameObject);
		m_btnStoryView.Add = OnOpenStoryView;
		m_btnNext.Add = OnClickNextDialogue;
		m_playName = LuaShitManager.GetTable("L_PlayerStore").DoFunc<string>("getPlayerName");
		m_RogueDialogueEvent = AddComponent<TableComponent<CellRogueInsideEventItem>>();
		LList listEvent = m_listEvent;
		listEvent.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listEvent.onAddHandler, new Action<GameObject, int, bool>(AddRogueEvent));
	}

	public override void OnPreOpen()
	{
		AudioManager.Play("Play_SFX_System_UI_Roguelike_Event_Enter");
		m_gathersDic = new Dictionary<int, TDRogueEmergenciesGather>();
		OnStoryClose();
		RefreshPage();
		RefreshCurrencyUpdate();
		if (rogueEmergenciesOrigin.type == 0)
		{
			m_kiboExpression = m_WorldEntityHandle?.GetEntity<WorldEntity>()?.model.Get<KiboExpression>();
			m_npcAnimator = m_WorldEntityHandle?.GetEntity<WorldEntity>()?.data.animator;
		}
		m_blurBackground.enabled = rogueEmergenciesOrigin.type == 1;
		GameObject gameObject = m_WorldEntityHandle?.GetEntity<WorldEntity>()?.model.gameObject;
		if (gameObject != null)
		{
			npcLight = UINPCLightModule.CreateLight(gameObject);
		}
		AzurWorld.rogueMgr.RegisterEvent(ERogueEvent.RogueNextDialogue, OnNextDialogue);
	}

	public override void OnClose()
	{
		OnCloseCallback();
		m_timer.ClearTimer();
		m_btnStoryView.Remove = OnOpenStoryView;
		m_btnNext.Remove = OnClickNextDialogue;
		LList listEvent = m_listEvent;
		listEvent.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listEvent.onAddHandler, new Action<GameObject, int, bool>(AddRogueEvent));
		AzurWorld.rogueMgr.UnregisterEvent(ERogueEvent.RogueNextDialogue, OnNextDialogue);
		UINPCLightModule.ReleaseLightObj(npcLight);
		UnloadVirtualCamera(m_WorldEntityHandle);
		if (m_dialogueOptions != null)
		{
			AzurWorld.service.map.TryInteractObject(m_dialogueOptions.m_NpcDialogueId);
		}
	}

	private void OnNextDialogue(ERogueEvent id, VarList args)
	{
		int num = args.GetInt(0);
		TDRogueEmergenciesGather data = TDBaseTable<TDRogueEmergenciesGatherTable, TDRogueEmergenciesGather, int>.GetData(num);
		if (data != null)
		{
			OnStoryClose();
			m_goBtnNext.Value = data.isselection != 99;
			m_goEventView.Value = data.isselection == 99;
			StartDialogue(num);
		}
		else
		{
			UIManager.Close(name);
		}
	}

	private void RefreshCurrencyUpdate()
	{
		int rogueCurrencyId = AzurWorld.rogueMgr.rogueRuntimeData.currencyData.rogueCurrencyId;
		int rogueCurrencyNum = AzurWorld.rogueMgr.rogueRuntimeData.currencyData.rogueCurrencyNum;
		if (rogueCurrencyId != 0 && TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(rogueCurrencyId) != null)
		{
			m_moduleCurrencyBind.AddCurrency(rogueCurrencyId, rogueCurrencyNum, isRogueInside: true);
		}
	}

	private void RefreshPage()
	{
		m_dialogueOptions = options as DialogueOptions;
		if (m_dialogueOptions != null)
		{
			rogueEmergenciesOrigin = TDBaseTable<TDRogueEmergenciesOriginTable, TDRogueEmergenciesOrigin, int>.GetData(m_dialogueOptions.m_rogueDialogueOrigin);
			m_goDialogueCg.Value = rogueEmergenciesOrigin.type == 1;
			if (rogueEmergenciesOrigin.type == 1)
			{
				m_imgDialogueCg.Value = rogueEmergenciesOrigin.cG[0];
			}
			m_txtTitle.Value = m_dialogueOptions.m_dialogueTitle;
			m_gathersDic = new Dictionary<int, TDRogueEmergenciesGather>();
			m_DialogueNowId = m_dialogueOptions.m_dialogueId;
			RefreshDialogueContent();
			m_WorldEntityHandle = AzurWorld.WorldMapMgr.TryGetEntity(m_dialogueOptions.m_NpcDialogueId);
			LoadVirtualCamera(m_WorldEntityHandle);
			m_volume.weight = m_dialogueOptions.m_rogueCinema.m_volume;
		}
	}

	private void StartDialogue(int nextId)
	{
		if (nextId <= 0)
		{
			m_timer.AddTimerOnce("DialogueTimerClose", (float time) =>
			{
				UIManager.Close(name);
			}, 0.5f);
		}
		else
		{
			m_DialogueNowId = nextId;
			RefreshDialogueContent();
		}
	}

	private void RefreshDialogueContent()
	{
		TDRogueEmergenciesGather data = TDBaseTable<TDRogueEmergenciesGatherTable, TDRogueEmergenciesGather, int>.GetData(m_DialogueNowId);
		m_gathersDic.Add(m_DialogueNowId, data);
		SetDialogueStatus(data);
		m_txtContentTypewriter.RemoveCompletedCallback();
		if (rogueEmergenciesOrigin.type == 0)
		{
			if (string.IsNullOrEmpty(m_animDefault))
			{
				m_animDefault = m_WorldEntityHandle?.GetEntity<WorldEntity>()?.data.animator.GetCurrentStateName(0);
			}
			if (m_npcAnimator != null)
			{
				string action = data.action;
				m_npcAnim.Clear();
				string[] array = action.Split("|");
				foreach (string text in array)
				{
					if (!string.IsNullOrEmpty(text))
					{
						m_npcAnim.Add(text);
					}
				}
				m_playAnimMaxCount = m_npcAnim.Count;
				m_playAnimNowCount = 0;
				ContinuouslyPlayAnim();
			}
			if (m_kiboExpression != null && data.kiboemotion != 0)
			{
				m_kiboExpression.LockExpression = false;
				m_kiboExpression.SetEyeAndMouth(data.kiboemotion);
				m_kiboExpression.LockExpression = true;
			}
		}
		if (m_gathersDic.get_Item(m_DialogueNowId).isselection == 99)
		{
			OnFinishDialogue();
		}
		else
		{
			m_txtContentTypewriter.SetCompletedCallback(OnFinishContent);
			m_txtContentTypewriter.StartTyping(data.speechcontent.value);
		}
		m_IsTrigger = true;
	}

	private void ContinuouslyPlayAnim()
	{
		if (m_timer.FindTimer("AnimDefault"))
		{
			m_timer.RemoveTimer("AnimDefault");
		}
		if (m_playAnimMaxCount > 0 && m_playAnimNowCount < m_playAnimMaxCount)
		{
			string stateName = m_npcAnim.get_Item(m_playAnimNowCount);
			if (!m_npcAnimator.HasState(m_npcAnim.get_Item(m_playAnimNowCount)))
			{
				return;
			}
			m_npcAnimator.Play(stateName, 0);
			m_playAnimNowCount++;
			float valueOrDefault = m_npcAnimator.GetStateLength(stateName).GetValueOrDefault();
			if (m_playAnimNowCount >= m_playAnimMaxCount)
			{
				m_timer.AddTimerOnce("AnimDefault", (float time) =>
				{
					if (!string.IsNullOrEmpty(m_animDefault))
					{
						m_npcAnimator.Play(m_animDefault, 0);
					}
				}, valueOrDefault);
				return;
			}
			m_timer.AddTimerOnce("AnimDefault", (float time) =>
			{
				if (m_playAnimMaxCount > 0 && m_playAnimNowCount < m_playAnimMaxCount)
				{
					ContinuouslyPlayAnim();
				}
			}, valueOrDefault);
		}
		else if (!string.IsNullOrEmpty(m_animDefault))
		{
			m_npcAnimator.Play(m_animDefault, 0);
		}
	}

	private void OnFinishContent()
	{
		m_inPlayTheNext = true;
		m_IsTrigger = true;
	}

	private void OnFinishDialogue()
	{
		if (!m_gathersDic.ContainsKey(m_DialogueNowId))
		{
			return;
		}
		TDRogueEmergenciesGather tDRogueEmergenciesGather = m_gathersDic.get_Item(m_DialogueNowId);
		if (tDRogueEmergenciesGather.isselection == 99)
		{
			m_timer.AddTimerOnce("DialogueTimerNext", (float time) =>
			{
				RefreshDialogueEvent();
			}, 0.5f);
			return;
		}
		m_goBtnNext.Value = true;
		m_goEventView.Value = false;
		int nextId = tDRogueEmergenciesGather.jumpconfig.get_Item(0);
		StartDialogue(nextId);
	}

	private void RefreshDialogueEvent()
	{
		TDRogueEmergenciesGather tDRogueEmergenciesGather = m_gathersDic.get_Item(m_DialogueNowId);
		m_goBtnNext.Value = false;
		m_goEventView.Value = true;
		if (m_DialogueEventOptionLst == null)
		{
			m_DialogueEventOptionLst = new List<DialogueEventOption>();
		}
		m_DialogueEventOptionLst.Clear();
		List<int> jumpconfig = tDRogueEmergenciesGather.jumpconfig;
		bool flag = tDRogueEmergenciesGather.choiceicon.Count == jumpconfig.Count;
		for (int i = 0; i < jumpconfig.Count; i++)
		{
			DialogueEventOption dialogueEventOption = ClassManager.Get<DialogueEventOption>();
			dialogueEventOption.OnReset();
			dialogueEventOption.m_id = jumpconfig.get_Item(i);
			dialogueEventOption.m_gatherId = m_DialogueNowId;
			dialogueEventOption.m_desc = tDRogueEmergenciesGather.jumptext.get_Item(i).value;
			if (flag && tDRogueEmergenciesGather.choiceicon.get_Item(i).Count > 0)
			{
				dialogueEventOption.m_imgIcon = tDRogueEmergenciesGather.choiceicon.get_Item(i).get_Item(0);
			}
			dialogueEventOption.m_dialogueEvent = ERogueDialogueEvent.DialogueEvent;
			m_DialogueEventOptionLst.Add(dialogueEventOption);
		}
		m_listEvent.totalCount = m_DialogueEventOptionLst.Count;
		m_listEvent.ReloadData();
	}

	private void OnClickNextDialogue()
	{
		if (m_IsTrigger)
		{
			m_IsTrigger = false;
			if (m_inPlayTheNext)
			{
				OnFinishDialogue();
				m_inPlayTheNext = false;
			}
			else
			{
				m_txtContentTypewriter.SkipTyping();
			}
		}
	}

	private void AddRogueEvent(GameObject go, int index, bool isAnim)
	{
		CellRogueInsideEventItem cellRogueInsideEventItem = m_RogueDialogueEvent.Spawn(go, index);
		cellRogueInsideEventItem.OnSelect = OnSelectEvent;
		cellRogueInsideEventItem.RefreshData(m_DialogueEventOptionLst.get_Item(index));
	}

	private void OnSelectEvent(int id, int gatherId)
	{
		foreach (CellRogueInsideEventItem item in m_RogueDialogueEvent)
		{
			item.SetActiveSelect(item.GetById() == id);
		}
		if (m_eventSelect == null)
		{
			m_eventSelect = new Dictionary<int, int>();
		}
		TDRogueEmergenciesGather data = TDBaseTable<TDRogueEmergenciesGatherTable, TDRogueEmergenciesGather, int>.GetData(gatherId);
		int value = 0;
		if (data.jumpconfig != null)
		{
			List<int> jumpconfig = data.jumpconfig;
			for (int i = 0; i < jumpconfig.Count; i++)
			{
				if (jumpconfig.get_Item(i) == id)
				{
					value = i;
					break;
				}
			}
		}
		if (!m_eventSelect.ContainsKey(gatherId))
		{
			m_eventSelect.Add(gatherId, value);
		}
		else
		{
			m_eventSelect.set_Item(gatherId, value);
		}
		m_goEventView.Value = false;
		m_goContent.Value = false;
		AzurWorld.rogueMgr.netReq.ReqLikeEventSelect((uint)gatherId, (uint)id);
	}

	private void SetDialogueStatus(TDRogueEmergenciesGather emergenciesGather)
	{
		m_txtName.Value = "";
		switch ((ERogueDialogueType)emergenciesGather.charactertype)
		{
		case ERogueDialogueType.NpcDialogue:
			m_txtName.Value = emergenciesGather.charactername.value;
			break;
		case ERogueDialogueType.PlayerDialogue:
			m_txtName.Value = m_playName;
			break;
		case ERogueDialogueType.EventDialogue:
			break;
		case ERogueDialogueType.NarrationDialogue:
			break;
		}
	}

	private void OnOpenStoryView()
	{
		m_txtContentTypewriter.SkipTyping();
		DialogueStoryOptions dialogueStoryOptions = ClassManager.Get<DialogueStoryOptions>();
		dialogueStoryOptions.OnReset();
		foreach (KeyValuePair<int, TDRogueEmergenciesGather> item in m_gathersDic)
		{
			int key = item.Key;
			TDRogueEmergenciesGather value = item.Value;
			if (dialogueStoryOptions.m_dialogueIdLst.Contains(key))
			{
				continue;
			}
			if (value.isselection == 99)
			{
				if (m_eventSelect != null && m_eventSelect.ContainsKey(key))
				{
					dialogueStoryOptions.m_dialogueIdLst.Add(key);
					dialogueStoryOptions.m_eventIndexLst.Add(m_eventSelect.get_Item(key));
				}
			}
			else
			{
				dialogueStoryOptions.m_dialogueIdLst.Add(key);
				dialogueStoryOptions.m_eventIndexLst.Add(key);
			}
		}
		m_goContent.Value = false;
		dialogueStoryOptions.m_onClose = OnStoryClose;
		UIManager.Open<PageRogueInsideStoryReview>(dialogueStoryOptions);
	}

	private void OnStoryClose()
	{
		m_goContent.Value = true;
	}

	private void LoadVirtualCamera(EntityHandle worldEntityHandle)
	{
		if (worldEntityHandle?.GetEntity<WorldEntity>() != null)
		{
			worldEntityHandle.GetEntity<WorldEntity>().data.characterControlProperty.SetLookAtControllerEnable(isEnable: false);
			CameraManager.ActivateTactics(ECameraType.Customize, CinemachineBlendDefinition.Style.EaseIn, 1000);
			CustomizeCameraTacticsManager obj = CameraManager.GetTactics(ECameraType.Customize) as CustomizeCameraTacticsManager;
			Vector3 zero = Vector3.zero;
			if (m_dialogueOptions.m_rogueCinema.m_cinemaVector.Length == 3)
			{
				zero.x = m_dialogueOptions.m_rogueCinema.m_cinemaVector[0];
				zero.y = m_dialogueOptions.m_rogueCinema.m_cinemaVector[1];
				zero.z = m_dialogueOptions.m_rogueCinema.m_cinemaVector[2];
			}
			obj?.SetNpcData(worldEntityHandle.GetEntity<WorldEntity>().GetTransform(), zero, m_dialogueOptions.m_rogueCinema.m_horizontalAxis, m_dialogueOptions.m_rogueCinema.m_verticalAxis);
			AzurWorld.Instance.SetNodeVisible("[Node-Player]", visible: false, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
			AzurWorld.Instance.SetNodeVisible("[World-PlayerPetNode]", visible: false, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
			AzurWorld.HUDMgr.SetAllVisible(visible: false, "PageRogueInsideDialogue");
		}
	}

	private void UnloadVirtualCamera(EntityHandle worldEntityHandle)
	{
		AzurWorld.Instance.SetNodeVisible("[Node-Player]", visible: true, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
		AzurWorld.Instance.SetNodeVisible("[World-PlayerPetNode]", visible: true, WorldConst.EAzurWorldNodeHideType.LuaUIControlHide);
		CameraManager.PlaySetBlend(CinemachineBlendDefinition.Style.Custom, 1000);
		CameraManager.DeactivateTactics(ECameraType.Customize);
		AzurWorld.HUDMgr.SetAllVisible(visible: true, "PageRogueInsideDialogue");
		if (worldEntityHandle?.GetEntity<WorldEntity>() != null)
		{
			worldEntityHandle.GetEntity<WorldEntity>().data.characterControlProperty.SetLookAtControllerEnable(isEnable: true);
		}
	}

	public void OnEsc()
	{
	}
}
