using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIStory : UIEntityWindow
{
	protected class UIB_UIStory
	{
		public GameObject textPanel { get; protected set; }

		public ExText tex_SpeakName { get; protected set; }

		public GameObject optionItem { get; protected set; }

		public ExButtonBack btn_Skip { get; protected set; }

		public ExButton btn_Review { get; protected set; }

		public ExButton btn_AutoPlay { get; protected set; }

		public ExRawImage videoPanel { get; protected set; }

		public TypewriterHrefTextVertexAlpha tex_Content { get; protected set; }

		public GameObject uIN_SpeakerItem { get; protected set; }

		public ExCanvas bGPanel { get; protected set; }

		public ExCanvas speakerPanel { get; protected set; }

		public ExCanvas frontPanel { get; protected set; }

		public GameObject centerPanel { get; protected set; }

		public TypewriterTextVertexAlpha Tex_CenterContent { get; protected set; }

		public GameObject[] SpeakerPoint { get; protected set; }

		public GameObject uIN_StoryBackground { get; protected set; }

		public ExRawImage img_Head { get; protected set; }

		public ExText tex_TimelineContent { get; protected set; }

		public ExText text_Speed { get; protected set; }

		public GameObject iconWithDesc { get; protected set; }

		public ExImage iconWithDesc_Icon { get; protected set; }

		public ExText iconWithDesc_Tex { get; protected set; }

		public ExRawImage blur_BG { get; protected set; }

		public RectTransform dialogPanel { get; protected set; }

		public GameObject controlPanel { get; protected set; }

		public ExCanvas effectPanel { get; protected set; }

		public GameObject mainPanel { get; protected set; }

		public GameObject maskPanel { get; protected set; }

		public RectTransform roleHeadL2D { get; protected set; }

		public GameObject roleHead { get; protected set; }

		public ExButton btn_bg { get; protected set; }

		public GameObject blockNext { get; protected set; }

		public ExText iconWithDesc_Title { get; protected set; }

		public ExButton btn_Terminology { get; protected set; }

		public ExImage icon_AutoPlay { get; protected set; }

		public ExImage icon_AutoPlayRotate { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("textPanel", out var value);
			textPanel = value;
			__binding.TryGetVariableValue<ExText>("tex_SpeakName", out var value2);
			tex_SpeakName = value2;
			__binding.TryGetVariableValue<GameObject>("optionItem", out var value3);
			optionItem = value3;
			__binding.TryGetVariableValue<ExButtonBack>("btn_Skip", out var value4);
			btn_Skip = value4;
			__binding.TryGetVariableValue<ExButton>("btn_Review", out var value5);
			btn_Review = value5;
			__binding.TryGetVariableValue<ExButton>("btn_AutoPlay", out var value6);
			btn_AutoPlay = value6;
			__binding.TryGetVariableValue<ExRawImage>("videoPanel", out var value7);
			videoPanel = value7;
			__binding.TryGetVariableValue<TypewriterHrefTextVertexAlpha>("tex_Content", out var value8);
			tex_Content = value8;
			__binding.TryGetVariableValue<GameObject>("uIN_SpeakerItem", out var value9);
			uIN_SpeakerItem = value9;
			__binding.TryGetVariableValue<ExCanvas>("bGPanel", out var value10);
			bGPanel = value10;
			__binding.TryGetVariableValue<ExCanvas>("speakerPanel", out var value11);
			speakerPanel = value11;
			__binding.TryGetVariableValue<ExCanvas>("frontPanel", out var value12);
			frontPanel = value12;
			__binding.TryGetVariableValue<GameObject>("centerPanel", out var value13);
			centerPanel = value13;
			__binding.TryGetVariableValue<TypewriterTextVertexAlpha>("Tex_CenterContent", out var value14);
			Tex_CenterContent = value14;
			Variable variableByName = __binding.GetVariableByName("SpeakerPoint");
			SpeakerPoint = new GameObject[variableByName?.arrayValueCount ?? 0];
			for (int i = 0; i < SpeakerPoint.Length; i++)
			{
				SpeakerPoint[i] = variableByName.variableArray.GetValue<GameObject>(i);
			}
			__binding.TryGetVariableValue<GameObject>("uIN_StoryBackground", out var value15);
			uIN_StoryBackground = value15;
			__binding.TryGetVariableValue<ExRawImage>("img_Head", out var value16);
			img_Head = value16;
			__binding.TryGetVariableValue<ExText>("tex_TimelineContent", out var value17);
			tex_TimelineContent = value17;
			__binding.TryGetVariableValue<ExText>("text_Speed", out var value18);
			text_Speed = value18;
			__binding.TryGetVariableValue<GameObject>("iconWithDesc", out var value19);
			iconWithDesc = value19;
			__binding.TryGetVariableValue<ExImage>("iconWithDesc_Icon", out var value20);
			iconWithDesc_Icon = value20;
			__binding.TryGetVariableValue<ExText>("iconWithDesc_Tex", out var value21);
			iconWithDesc_Tex = value21;
			__binding.TryGetVariableValue<ExRawImage>("blur_BG", out var value22);
			blur_BG = value22;
			__binding.TryGetVariableValue<RectTransform>("dialogPanel", out var value23);
			dialogPanel = value23;
			__binding.TryGetVariableValue<GameObject>("controlPanel", out var value24);
			controlPanel = value24;
			__binding.TryGetVariableValue<ExCanvas>("effectPanel", out var value25);
			effectPanel = value25;
			__binding.TryGetVariableValue<GameObject>("mainPanel", out var value26);
			mainPanel = value26;
			__binding.TryGetVariableValue<GameObject>("maskPanel", out var value27);
			maskPanel = value27;
			__binding.TryGetVariableValue<RectTransform>("roleHeadL2D", out var value28);
			roleHeadL2D = value28;
			__binding.TryGetVariableValue<GameObject>("roleHead", out var value29);
			roleHead = value29;
			__binding.TryGetVariableValue<ExButton>("btn_bg", out var value30);
			btn_bg = value30;
			__binding.TryGetVariableValue<GameObject>("blockNext", out var value31);
			blockNext = value31;
			__binding.TryGetVariableValue<ExText>("iconWithDesc_Title", out var value32);
			iconWithDesc_Title = value32;
			__binding.TryGetVariableValue<ExButton>("btn_Terminology", out var value33);
			btn_Terminology = value33;
			__binding.TryGetVariableValue<ExImage>("icon_AutoPlay", out var value34);
			icon_AutoPlay = value34;
			__binding.TryGetVariableValue<ExImage>("icon_AutoPlayRotate", out var value35);
			icon_AutoPlayRotate = value35;
		}
	}

	private sealed class StoryEffectRequest
	{
		public string path;

		public UIEffectEntityView entity;

		public int entityId;

		public bool loaded;

		public bool released;
	}

	private static readonly UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIStory",
		layer = EUILayer.Normal,
		blurType = UIBlurType.None,
		businessType = 3
	};

	private UIItemPool<UIN_StoryOptionItem> _poolOptionItems;

	private Action<int> _chooseOptionEvent;

	private UIItemPool<UIN_SpeakerItem> _poolSpeaker;

	private UIItemPool<UIN_StoryBackground> _poolBackGround;

	private List<StoryChooseConfig> _choose;

	private bool _auto;

	private UIN_StoryBackground _curBackGround;

	private int _displayVersion;

	private int _backgroundVersion;

	private int _clearVersion;

	private readonly (int, UIN_SpeakerItem)[] _speakerItems = new (int, UIN_SpeakerItem)[3];

	private readonly List<UniTask> _showTask = new List<UniTask>();

	private readonly List<UniTask> _speakerActionTask = new List<UniTask>();

	private readonly List<(UIN_SpeakerItem, int)> _speakerOrder = new List<(UIN_SpeakerItem, int)>();

	private readonly List<StoryAction> _actions = new List<StoryAction>();

	private readonly Dictionary<GameObject, StoryAction> _actionsMap = new Dictionary<GameObject, StoryAction>();

	private readonly Dictionary<GameObject, StoryAction> _endActionsMap = new Dictionary<GameObject, StoryAction>();

	private readonly Dictionary<GameObject, List<StoryEffectRequest>> _uiEffects = new Dictionary<GameObject, List<StoryEffectRequest>>();

	private readonly Dictionary<GameObject, float> _uiEffectsIntensity = new Dictionary<GameObject, float>();

	private readonly HashSet<(int npcId, int rendererId, int materialId, int shaderId)> _particleMaterialWarnings = new HashSet<(int, int, int, int)>();

	private int _roleHeadUniAnim;

	private string _roleHeadLive2DName;

	private bool _showSkipNotice;

	private int _autoRotate;

	private List<UIBaseWindow> _visibleWindows = new List<UIBaseWindow>();

	private bool _fullScreen = true;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIStory ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public RectTransform dialogPanel => ui.dialogPanel;

	public Transform bg => ui.btn_bg.transform;

	public override bool isFullScreenCtrlRender
	{
		get
		{
			if (base.isFullScreenCtrlRender)
			{
				return _fullScreen;
			}
			return false;
		}
	}

	protected override void BeforeInit()
	{
		ui = new UIB_UIStory();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_poolOptionItems = InitPool<UIN_StoryOptionItem>(ui.optionItem);
		_poolSpeaker = InitPool<UIN_SpeakerItem>(ui.uIN_SpeakerItem);
		_poolBackGround = InitPool<UIN_StoryBackground>(ui.uIN_StoryBackground);
		_chooseOptionEvent = OnChoseOptionItemClicked;
		ui.btn_bg.onClick.AddListener(Next);
		ui.btn_Skip.onClick.AddListener(Skip);
		ui.btn_AutoPlay.onClick.AddListener(OnAutoClicked);
		ui.btn_Review.onClick.AddListener(Review);
		ShowMask();
		ShowBlockNext(isActive: false);
		isUpdate = true;
		ui.btn_AutoPlay.durationNextClickTime = 0.1f;
	}

	protected override void OnShow(UIBaseData data)
	{
		_auto = Singleton<StoryManager>.Instance.auto;
		if (_auto)
		{
			Singleton<StoryManager>.Instance.SetSpeed(Singleton<StoryManager>.Instance.speedMultiplier);
		}
		ui.tex_Content.targetText = "";
		ui.tex_Content.SetAuto(_auto);
		RefreshAutoPlayIcon();
		ui.blur_BG.texture = Singleton<StoryManager>.Instance.blurRt;
		ui.blur_BG.SetActive(isActive: false);
		_showSkipNotice = false;
		ResetAutoRotation();
		ui.btn_Terminology.SetActive(Singleton<FunctionModule>.Instance.CheckIsOpen(10037));
		_visibleWindows.Clear();
		ManagerCenter.UI.GetWindowByBusinessType(0, _visibleWindows);
		ManagerCenter.UI.SetWindowOutOfScreen(_visibleWindows, outOfScreen: false);
		MsgDispatcher.Broadcast(MsgEventType.Story_EnterUI);
	}

	protected override void OnHide()
	{
		Singleton<StoryManager>.Instance.OnUIStoryHide(this);
		Clear();
		ManagerCenter.UI.SetWindowOutOfScreen(_visibleWindows, outOfScreen: true);
		_visibleWindows.Clear();
		MsgDispatcher.Broadcast(MsgEventType.Story_ExitUI);
	}

	protected override void AddUGUIListener()
	{
		ui.btn_Terminology.onClick.AddListener(OnClickBtnTerminology);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher?.AddListener(MsgEventType.StoryPause, OnStoryPause);
	}

	protected override void OnDispose()
	{
		Clear();
	}

	protected override void OnUpdate(float dt, float unscaledDt)
	{
		base.OnUpdate(dt, unscaledDt);
		ui.tex_Content.OnUpdate(dt);
		ui.Tex_CenterContent.OnUpdate(dt);
		List<UIN_SpeakerItem> listItems = _poolSpeaker.listItems;
		int count = _poolSpeaker.listItems.Count;
		for (int i = 0; i < count; i++)
		{
			int index = count - i - 1;
			listItems.get_Item(index).Update(dt, unscaledDt);
		}
		for (int j = 0; j < _actions.Count; j++)
		{
			_actions.get_Item(j).Update(dt);
		}
		if (_auto)
		{
			_autoRotate -= 2;
			_autoRotate %= 360;
			ui.icon_AutoPlayRotate.transform.localRotation = Quaternion.Euler(0f, 0f, _autoRotate);
		}
	}

	private void OnStoryPause()
	{
		Auto(0);
	}

	private void OnClickBtnTerminology()
	{
		if (Singleton<FunctionModule>.Instance.CheckIsOpen(10037))
		{
			OpenUI<UITerminologyArchives>();
		}
	}

	private void ShowMask()
	{
		_fullScreen = false;
		ui.mainPanel.SetActive(value: false);
		ui.maskPanel.SetActive(value: true);
	}

	private void HideMask()
	{
		ui.mainPanel.SetActive(value: true);
		ui.maskPanel.SetActive(value: false);
	}

	private void ShowBlockNext(bool isActive)
	{
		ui.blockNext.SetActive(isActive);
	}

	private void Next()
	{
		if ((bool)ui.tex_Content && !ui.tex_Content.NextStep() && Singleton<StoryManager>.Instance.playController != null && (!Singleton<StoryManager>.Instance.playController.timelineCtrl.isPlaying || !Singleton<StoryManager>.Instance.playController.timelineCtrl.stopClickToNext))
		{
			Singleton<StoryManager>.Instance.playController.Next();
		}
	}

	private void Skip()
	{
		Auto(0);
		if (!_showSkipNotice && Singleton<StoryManager>.Instance.context != null)
		{
			_showSkipNotice = true;
			string synopsis = Singleton<StoryManager>.Instance.context.config.synopsis;
			if (string.IsNullOrEmpty(synopsis))
			{
				NoticeModule.ShowNotice(20087, TrySkip, CancelSkipNotice, CancelSkipNotice);
			}
			else
			{
				NoticeModule.ShowNotice(NoticeConstant.ID_CommonConfirmBtn2, TrySkip, CancelSkipNotice, CancelSkipNotice, synopsis);
			}
		}
	}

	private void CancelSkipNotice()
	{
		_showSkipNotice = false;
	}

	private void TrySkip()
	{
		_showSkipNotice = false;
		if (Singleton<StoryManager>.Instance.playController != null && Singleton<StoryManager>.Instance.playController.CanSkip())
		{
			Singleton<StoryManager>.Instance.playController.Skip();
		}
	}

	private void OnAutoClicked()
	{
		if (!_auto)
		{
			Auto(1);
			return;
		}
		int speedMultiplier = Singleton<StoryManager>.Instance.speedMultiplier;
		int num = 2 * speedMultiplier;
		if (num > 2)
		{
			Auto(0);
		}
		else
		{
			Auto(num);
		}
	}

	private void Auto(int rate)
	{
		if (rate == 0)
		{
			_auto = Singleton<StoryManager>.Instance.Auto(auto: false);
			Singleton<StoryManager>.Instance.SetSpeed(1);
		}
		else
		{
			_auto = Singleton<StoryManager>.Instance.Auto(auto: true);
			Singleton<StoryManager>.Instance.SetSpeed(rate);
		}
		RefreshAutoPlayIcon();
		if (!_auto)
		{
			ResetAutoRotation();
		}
		ui.tex_Content.SetAuto(_auto);
	}

	private void ResetAutoRotation()
	{
		_autoRotate = 0;
		ui.icon_AutoPlayRotate.transform.localRotation = Quaternion.identity;
	}

	private void RefreshAutoPlayIcon()
	{
		ui.text_Speed.SetActive(isActive: false);
		string spriteAssetPath = "Res/05_Images/Sprite/UIStorySystem/DialogButton_AutoPlay_Play.png";
		if (_auto)
		{
			spriteAssetPath = ((Singleton<StoryManager>.Instance.speedMultiplier > 1) ? "Res/05_Images/Sprite/UIStorySystem/DialogButton_AutoPlay_Speed2.png" : "Res/05_Images/Sprite/UIStorySystem/DialogButton_AutoPlay_Speed1.png");
		}
		SetImageSprite(ui.icon_AutoPlay, spriteAssetPath);
	}

	private void Review()
	{
		Auto(0);
		ManagerCenter.UI.ShowWindow<UIStoryReview>();
	}

	public void ChooseOption(int index)
	{
		if (Singleton<StoryManager>.Instance.playController != null)
		{
			StoryChooseConfig storyChooseConfig = _choose.get_Item(index);
			Singleton<StoryManager>.Instance.playController.OnOptionChoose(index);
			if (storyChooseConfig.jumpID > 0)
			{
				Singleton<StoryManager>.Instance.playController.Jump(storyChooseConfig.jumpID);
			}
			else
			{
				Singleton<StoryManager>.Instance.playController.End().Forget();
			}
		}
	}

	public void Clear()
	{
		_displayVersion++;
		_backgroundVersion++;
		_clearVersion++;
		List<StoryAction> list = ListPool<StoryAction>.Get();
		list.AddRange(_actions);
		list.AddRange(_endActionsMap.Values);
		_actions.Clear();
		_actionsMap.Clear();
		_endActionsMap.Clear();
		try
		{
			for (int i = 0; i < list.Count; i++)
			{
				list.get_Item(i).Dispose();
			}
		}
		finally
		{
			ListPool<StoryAction>.Put(list);
		}
		for (int j = 0; j < _speakerItems.Length; j++)
		{
			_speakerItems[j] = default;
		}
		_poolOptionItems.HideAll();
		_poolSpeaker.HideAll();
		_poolBackGround.HideAll();
		_curBackGround = null;
		HideAllEffect();
		_particleMaterialWarnings.Clear();
		if (_roleHeadUniAnim > 0)
		{
			Singleton<UniAnimModule>.Instance.Remove(_roleHeadUniAnim);
			_roleHeadUniAnim = 0;
		}
	}

	public List<UniTask> ShowStory(StoryNodeConfig node)
	{
		_displayVersion++;
		ClearLastDisplay();
		_showTask.Clear();
		bool flag = false;
		foreach (KeyValuePair<EStoryNodeType, SerializeCustomConfig> item in node.customConfig)
		{
			SerializeCustomConfig value = item.Value;
			if (!(value is StoryNode_Normal storyNode_Normal))
			{
				if (!(value is StoryNode_Option storyNode_Option))
				{
					if (!(value is StoryNode_Effect storyNode_Effect))
					{
						if (!(value is StoryNode_CenterContents storyNode_CenterContents))
						{
							if (!(value is StoryNode_Speaker speaker))
							{
								if (!(value is StoryNode_BackgroundAction storyNode_BackgroundAction))
								{
									if (!(value is StoryNode_IconWithDesc storyNode_IconWithDesc))
									{
										if (!(value is StoryNode_BlockNext))
										{
											if (value is StoryNode_Video)
											{
												ui.controlPanel.SetActive(value: false);
											}
										}
										else
										{
											ShowBlockNext(isActive: true);
										}
										continue;
									}
									ui.iconWithDesc.SetActive(value: true);
									bool flag2 = !string.IsNullOrEmpty(storyNode_IconWithDesc.icon);
									ui.iconWithDesc_Icon.gameObject.SetActive(flag2);
									if (flag2)
									{
										SetImageSprite(ui.iconWithDesc_Icon, PathConstant.GetStoryIconPath(storyNode_IconWithDesc.icon));
									}
									ui.iconWithDesc_Title.text = storyNode_IconWithDesc.title;
									ui.iconWithDesc_Tex.text = storyNode_IconWithDesc.desc;
								}
								else
								{
									if (_curBackGround == null || !(_curBackGround.gameObject != null))
									{
										continue;
									}
									StoryActionConfig storyActionConfig = StoryActionGlobal.Get(storyNode_BackgroundAction.action);
									if (storyActionConfig != null)
									{
										StoryAction action = StoryFactoryClient.GetAction(this, _curBackGround.gameObject, storyActionConfig);
										if (action != null && storyActionConfig != null)
										{
											action.BindDynamic(EStoryActionDynamicKey.AlphaGetter, new Func<float>(_curBackGround.GetAlpha));
											action.BindDynamic(EStoryActionDynamicKey.AlphaSetter, new Action<float>(_curBackGround.SetAlpha));
											action.BindDynamic(EStoryActionDynamicKey.ModelRoot, _curBackGround.gameObject);
											_showTask.Add(AddAction(action));
										}
										else
										{
											LogGame.LogError($"初始化剧情Action失败,ActionID: {storyNode_BackgroundAction.action}");
										}
										_curBackGround.autoDelete = storyNode_BackgroundAction.deleteAfterAction;
									}
								}
							}
							else
							{
								flag = true;
								_showTask.Add(SetSpeaker(speaker));
							}
						}
						else
						{
							ui.centerPanel.gameObject.SetActive(value: true);
							ui.Tex_CenterContent.targetText = storyNode_CenterContents.contents;
							ui.controlPanel.SetActive(value: false);
						}
					}
					else
					{
						HideMainEffect();
						if (!string.IsNullOrEmpty(storyNode_Effect.effect))
						{
							ShowEffect(ui.effectPanel.gameObject, ui.effectPanel.transform, storyNode_Effect.effect, ui.effectPanel.sortingLayerName, ui.effectPanel.sortingOrder).Forget();
						}
					}
				}
				else
				{
					ShowChooseOption(node, storyNode_Option.choose);
				}
			}
			else
			{
				if (!string.IsNullOrEmpty(storyNode_Normal.contents))
				{
					ui.textPanel.gameObject.SetActive(value: true);
					ShowRoleHead(storyNode_Normal.speakerID, storyNode_Normal.showHead, storyNode_Normal.speaker, storyNode_Normal.speakerType).Forget();
					_showTask.Add(SetContents(storyNode_Normal.contents));
				}
				if (storyNode_Normal.backgroundType != EStoryBackGroundType.None)
				{
					ShowBackground(storyNode_Normal.backgroundType, storyNode_Normal.background, storyNode_Normal.backgroundResId).Forget();
				}
			}
		}
		if (!flag)
		{
			for (int i = 0; i < _speakerItems.Length; i++)
			{
				(int, UIN_SpeakerItem) tuple = _speakerItems[i];
				var (num, uIN_SpeakerItem) = tuple;
				if ((num != 0 || uIN_SpeakerItem != null) && tuple.Item2 != null && tuple.Item2.gameObject != null)
				{
					RemoveAction(tuple.Item2.gameObject).Forget();
				}
			}
		}
		return _showTask;
	}

	private void ClearLastDisplay()
	{
		ui.textPanel.gameObject.SetActive(value: false);
		ui.centerPanel.gameObject.SetActive(value: false);
		ui.img_Head.gameObject.SetActive(value: false);
		ui.roleHeadL2D.gameObject.SetActive(value: false);
		ui.iconWithDesc.SetActive(value: false);
		ui.controlPanel.SetActive(value: true);
		_poolOptionItems.HideAll();
		ui.tex_Content.UnRegisterOnContentComplete();
		HideTimelineContents("");
		_fullScreen = false;
		HideMask();
		ShowBlockNext(isActive: false);
		ui.btn_Skip.SetActive(Singleton<StoryManager>.Instance.playController.CanSkip());
		if (_curBackGround != null)
		{
			UIN_StoryBackground curBackGround = _curBackGround;
			if (curBackGround.autoDelete)
			{
				_curBackGround = null;
				RemoveBackground(curBackGround).Forget();
			}
			else
			{
				RemoveAction(curBackGround.gameObject).Forget();
			}
		}
	}

	private async UniTask RemoveBackground(UIN_StoryBackground rBackGround)
	{
		try
		{
			await RemoveAction(rBackGround.gameObject);
		}
		finally
		{
			_poolBackGround.HideOne(rBackGround);
		}
	}

	private async UniTask SetSpeaker(StoryNode_Speaker speaker)
	{
		int nDisplayVersion = _displayVersion;
		List<StorySpeakerConfig> rSpeakerList = speaker.speaker;
		for (int i = 0; i < _speakerItems.Length; i++)
		{
			var (num, uIN_SpeakerItem) = _speakerItems[i];
			if (num > 0 && uIN_SpeakerItem != null && (i >= rSpeakerList.Count || rSpeakerList.get_Item(i).npc == 0 || Singleton<StoryManager>.Instance.CheckMale(rSpeakerList.get_Item(i).npc) != num || uIN_SpeakerItem.speakerType != rSpeakerList.get_Item(i).speakerType))
			{
				RemoveSpeaker(uIN_SpeakerItem).Forget();
				_speakerItems[i] = default;
			}
		}
		for (int j = 0; j < _speakerItems.Length; j++)
		{
			(int, UIN_SpeakerItem) tuple2 = _speakerItems[j];
			var (num2, uIN_SpeakerItem2) = tuple2;
			if ((num2 != 0 || uIN_SpeakerItem2 != null) && tuple2.Item2 != null)
			{
				RemoveAction(tuple2.Item2.gameObject).Forget();
			}
		}
		_speakerOrder.Clear();
		for (int k = 0; k < rSpeakerList.Count; k++)
		{
			StorySpeakerConfig rConfig = rSpeakerList.get_Item(k);
			UIN_SpeakerItem rItem;
			int num3;
			(num3, rItem) = _speakerItems[k];
			if (rConfig.npc == 0)
			{
				continue;
			}
			int num4 = Singleton<StoryManager>.Instance.CheckMale(rConfig.npc);
			if (num3 != num4)
			{
				num3 = num4;
				rItem = _poolSpeaker.GetOne();
				_speakerItems[k] = (num3, rItem);
				if (rItem.gameObject == null)
				{
					return;
				}
				rItem.Refresh(rConfig.speakerType, rConfig.npc, ui.speakerPanel);
			}
			if (!(await rItem.refreshTask) || nDisplayVersion != _displayVersion)
			{
				return;
			}
			rItem.gameObject.transform.localRotation = Quaternion.identity;
			if (rConfig.orderPriority > 0)
			{
				_speakerOrder.Add((rItem, rConfig.orderPriority));
			}
			if (rConfig.active)
			{
				rItem.Active();
			}
			else
			{
				rItem.DeActive();
			}
			rItem.gameObject.transform.localPosition = GetSpeakerPoint(k).transform.localPosition;
		}
		if (_speakerOrder.Count > 0)
		{
			_speakerOrder.Sort(((UIN_SpeakerItem, int) a, (UIN_SpeakerItem, int) b) => a.Item2 - b.Item2);
			for (int num5 = 0; num5 < _speakerOrder.Count; num5++)
			{
				(UIN_SpeakerItem, int) tuple5 = _speakerOrder.get_Item(num5);
				tuple5.Item1.transform.SetAsLastSibling();
				Vector3 localPosition = tuple5.Item1.transform.localPosition;
				localPosition.z = -tuple5.Item2 * 500;
				tuple5.Item1.transform.localPosition = localPosition;
			}
		}
		_speakerActionTask.Clear();
		_speakerOrder.Clear();
		for (int num6 = 0; num6 < rSpeakerList.Count; num6++)
		{
			StorySpeakerConfig storySpeakerConfig = rSpeakerList.get_Item(num6);
			UIN_SpeakerItem item = _speakerItems[num6].Item2;
			if (Singleton<StoryManager>.Instance.playController == null)
			{
				return;
			}
			if (storySpeakerConfig.npc == 0 || storySpeakerConfig.action == 0)
			{
				continue;
			}
			StoryActionConfig storyActionConfig = StoryActionGlobal.Get(storySpeakerConfig.action);
			if (storyActionConfig != null)
			{
				StoryAction action = StoryFactoryClient.GetAction(this, item.gameObject, storyActionConfig);
				if (action != null)
				{
					action.BindDynamic(EStoryActionDynamicKey.SelfPoint, num6);
					action.BindDynamic(EStoryActionDynamicKey.AlphaGetter, new Func<float>(item.GetAlpha));
					action.BindDynamic(EStoryActionDynamicKey.AlphaSetter, new Action<float>(item.SetAlpha));
					action.BindDynamic(EStoryActionDynamicKey.Animation, new Action<string, bool>(item.PlayAnimation));
					action.BindDynamic(EStoryActionDynamicKey.L2D, item.uniAnim);
					action.BindDynamic(EStoryActionDynamicKey.ExCanvas, item.sortingCanvas);
					action.BindDynamic(EStoryActionDynamicKey.ModelRoot, item.imageModel);
					_speakerActionTask.Add(AddAction(action));
				}
				else
				{
					LogGame.LogError($"初始化剧情Action失败,ActionID: {storySpeakerConfig.action}");
				}
			}
		}
		await UniTask.WhenAll(_speakerActionTask);
	}

	private async UniTaskVoid RemoveSpeaker(UIN_SpeakerItem item)
	{
		try
		{
			await RemoveAction(item.gameObject);
		}
		finally
		{
			_poolSpeaker.HideOne(item);
		}
	}

	private async UniTask AddAction(StoryAction action)
	{
		if (action != null)
		{
			_actions.Add(action);
			if (_actionsMap.TryGetValue(action.root, out var value))
			{
				_actions.Remove(value);
				value.Dispose();
			}
			if (_endActionsMap.TryGetValue(action.root, out var value2))
			{
				_endActionsMap.Remove(action.root);
				value2.Dispose();
			}
			_actionsMap.set_Item(action.root, action);
			action.BeforeStart();
			await action.Start();
		}
	}

	private async UniTask RemoveAction(GameObject root)
	{
		if (_actionsMap.Remove(root, out var rAction))
		{
			_actions.Remove(rAction);
			_endActionsMap.set_Item(root, rAction);
			rAction.BeforeEnd();
			await rAction.End();
			if (root != null && _endActionsMap.TryGetValue(root, out var value) && value == rAction)
			{
				_endActionsMap.Remove(root);
				rAction.Dispose();
			}
		}
	}

	private void OnChoseOptionItemClicked(int index)
	{
		ChooseOption(index);
	}

	private UniTask SetContents(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			ui.tex_Content.targetText = "";
		}
		else
		{
			if (GameDataCenter.PlayerData != null)
			{
				value = value.Replace("{PlayerName}", GameDataCenter.PlayerData.playerName);
			}
			string[] targetTextList = value.Split('|');
			ui.tex_Content.SetTargetTextList(targetTextList);
		}
		return ui.tex_Content.ToUniTask();
	}

	private async UniTaskVoid ShowBackground(EStoryBackGroundType backGroundType, string imagePath, int resId)
	{
		if (resId > 0)
		{
			CfgResource cfgResource = TableCenter.resource.Get(resId);
			imagePath = cfgResource.Url;
		}
		else if (!string.IsNullOrEmpty(imagePath))
		{
			imagePath = PathConstant.GetStoryBackground(imagePath);
		}
		if (_curBackGround != null && _curBackGround.Equals(backGroundType, imagePath))
		{
			return;
		}
		int nVersion = ++_backgroundVersion;
		int nClearVersion = _clearVersion;
		UIN_StoryBackground rOldBackGround = _curBackGround;
		_curBackGround = null;
		switch (backGroundType)
		{
		case EStoryBackGroundType.BlurGenerate:
			ui.blur_BG.SetActive(isActive: true);
			_fullScreen = true;
			break;
		default:
		{
			ui.blur_BG.SetActive(isActive: false);
			_curBackGround = _poolBackGround.GetOne();
			bool fullScreen = await _curBackGround.ShowBackground(backGroundType, imagePath);
			if (nVersion != _backgroundVersion)
			{
				if (nClearVersion == _clearVersion && rOldBackGround != null)
				{
					_poolBackGround.HideOne(rOldBackGround);
				}
				return;
			}
			_fullScreen = fullScreen;
			break;
		}
		case EStoryBackGroundType.Delete:
			ui.blur_BG.SetActive(isActive: false);
			_fullScreen = false;
			break;
		}
		if (rOldBackGround != null)
		{
			_poolBackGround.HideOne(rOldBackGround);
		}
	}

	private void ShowChooseOption(StoryNodeConfig node, List<StoryChooseConfig> chooses)
	{
		if (node.customConfig.TryGetValue(EStoryNodeType.Normal, out var value) && value is StoryNode_Normal storyNode_Normal && !string.IsNullOrEmpty(storyNode_Normal.contents))
		{
			ui.tex_Content.RegisterOnContentComplete(() =>
			{
				ShowChooseOption(chooses);
			});
		}
		else
		{
			ShowChooseOption(chooses);
		}
	}

	private void ShowChooseOption(List<StoryChooseConfig> chooses)
	{
		_choose = chooses;
		if (chooses == null || chooses.Count == 0)
		{
			return;
		}
		for (int i = 0; i < chooses.Count; i++)
		{
			StoryChooseConfig storyChooseConfig = chooses.get_Item(i);
			int conditionShow = storyChooseConfig.conditionShow;
			if (conditionShow <= 0 || Singleton<StoryManager>.Instance.context.CheckCondition(conditionShow))
			{
				bool flag = true;
				if (conditionShow > 0)
				{
					conditionShow = chooses.get_Item(i).conditionSelect;
					flag = Singleton<StoryManager>.Instance.context.CheckCondition(conditionShow);
				}
				string text = storyChooseConfig.contents ?? "";
				if (GameDataCenter.PlayerData != null)
				{
					text = text.Replace("{PlayerName}", GameDataCenter.PlayerData.playerName);
				}
				_poolOptionItems.GetOne().InitOptionItem(i, text, flag ? _chooseOptionEvent : null);
			}
		}
	}

	public GameObject GetSpeakerPoint(int point)
	{
		if (point >= 0 && point < ui.SpeakerPoint.Length)
		{
			return ui.SpeakerPoint[point];
		}
		return null;
	}

	public async UniTaskVoid ShowEffect(GameObject root, Transform parent, string effectName, string sortingLayerName, int sortingOrder)
	{
		if (root == null || ContainsEffect(root, effectName))
		{
			return;
		}
		StoryEffectRequest request = new StoryEffectRequest
		{
			path = PathConstant.GetUIEffectPath(effectName)
		};
		if (!_uiEffects.TryGetValue(root, out var value))
		{
			value = new List<StoryEffectRequest>();
			_uiEffects.set_Item(root, value);
		}
		value.Add(request);
		try
		{
			UIEffectEntityView entity = (request.entity = Singleton<UIEffectManager>.Instance.CreateEntity(request.path));
			request.entityId = entity.Id;
			if (request.released || await Singleton<UIEffectManager>.Instance.LoadEntity(entity, parent) == EntityLoadState.Error || request.released || root == null || entity.Id != request.entityId)
			{
				return;
			}
			if (entity.controller != null && entity.controller.threePart && entity.controller.startDuration > 0f)
			{
				entity.controller.PlayAutoUpdate(EffectControlBehaviour.EEffectStageType.Start);
			}
			if (request.released || root == null || entity.Id != request.entityId)
			{
				return;
			}
			Renderer[] renderers = entity.renderers;
			foreach (Renderer renderer in renderers)
			{
				if (renderer != null)
				{
					renderer.sortingLayerName = sortingLayerName;
					renderer.sortingOrder = sortingOrder;
				}
			}
			if (_uiEffectsIntensity.TryGetValue(root, out var value2))
			{
				entity.SetRenderIntensity(value2, LogUnsupportedParticleMaterial);
			}
			request.loaded = true;
		}
		finally
		{
			if (!request.loaded)
			{
				if (!request.released && _uiEffects.TryGetValue(root, out var value3))
				{
					value3.Remove(request);
					if (value3.Count == 0)
					{
						_uiEffects.Remove(root);
					}
				}
				ReleaseStoryEffect(request);
			}
		}
	}

	public void HideMainEffect()
	{
		if (_uiEffects.ContainsKey(ui.effectPanel.gameObject))
		{
			HideEffect(ui.effectPanel.gameObject);
		}
	}

	public void HideEffect(GameObject root, string effectName = "")
	{
		if (root == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(effectName))
		{
			_uiEffectsIntensity.Remove(root);
			if (!_uiEffects.Remove(root, out var value))
			{
				return;
			}
			{
				foreach (StoryEffectRequest item in value)
				{
					ReleaseStoryEffect(item);
				}
				return;
			}
		}
		if (!_uiEffects.TryGetValue(root, out var value2))
		{
			return;
		}
		string uIEffectPath = PathConstant.GetUIEffectPath(effectName);
		for (int num = value2.Count - 1; num >= 0; num--)
		{
			StoryEffectRequest storyEffectRequest = value2.get_Item(num);
			if (!(storyEffectRequest.path != uIEffectPath))
			{
				value2.RemoveAt(num);
				if (value2.Count == 0)
				{
					_uiEffects.Remove(root);
				}
				ReleaseStoryEffect(storyEffectRequest);
				break;
			}
		}
	}

	public void SetEffectIntensity(GameObject root, float intensity)
	{
		if (_uiEffects.TryGetValue(root, out var value))
		{
			foreach (StoryEffectRequest item in value)
			{
				if (item.loaded && item.entity != null && item.entity.Id == item.entityId)
				{
					item.entity.SetRenderIntensity(intensity, LogUnsupportedParticleMaterial);
				}
			}
		}
		_uiEffectsIntensity.set_Item(root, intensity);
	}

	public void LogUnsupportedParticleMaterial(Renderer renderer, Material material)
	{
		int num = 0;
		(int, UIN_SpeakerItem)[] speakerItems = _speakerItems;
		for (int i = 0; i < speakerItems.Length; i++)
		{
			UIN_SpeakerItem item = speakerItems[i].Item2;
			if (item != null && item.transform != null && renderer.transform.IsChildOf(item.transform))
			{
				num = item.npcID;
				break;
			}
		}
		Shader shader = ((material != null) ? material.shader : null);
		(int, int, int, int) item2 = (num, renderer.GetInstanceID(), (material != null) ? material.GetInstanceID() : 0, (shader != null) ? shader.GetInstanceID() : 0);
		if (_particleMaterialWarnings.Add(item2))
		{
			string text = ((num > 0) ? num.ToString() : "0（无关联角色）");
			string text2 = ((material != null) ? material.name : "<null>");
			string text3 = ((shader != null) ? shader.name : "<null>");
			LogGame.LogWarning("[剧情粒子材质] 缺少 _MainColor，已跳过调暗，请检查资源。NPC=" + text + ", 节点=" + renderer.transform.GetFullPath() + ", 材质=" + text2 + ", Shader=" + text3);
		}
	}

	public void ResetEffectIntensity(GameObject root)
	{
		if (_uiEffects.TryGetValue(root, out var value))
		{
			foreach (StoryEffectRequest item in value)
			{
				if (item.loaded && item.entity != null && item.entity.Id == item.entityId)
				{
					item.entity.ResetRenderColor();
				}
			}
		}
		_uiEffectsIntensity.Remove(root);
	}

	private void HideAllEffect()
	{
		foreach (List<StoryEffectRequest> value in _uiEffects.Values)
		{
			foreach (StoryEffectRequest item in value)
			{
				ReleaseStoryEffect(item);
			}
		}
		_uiEffects.Clear();
		_uiEffectsIntensity.Clear();
	}

	private static void ReleaseStoryEffect(StoryEffectRequest request)
	{
		request.released = true;
		request.loaded = false;
		UIEffectEntityView entity = request.entity;
		int entityId = request.entityId;
		request.entity = null;
		request.entityId = 0;
		if (entity != null && entity.Id == entityId)
		{
			Singleton<UIEffectManager>.Instance.HideEntity(entity);
		}
	}

	private bool ContainsEffect(GameObject root, string effectName)
	{
		if (root != null && _uiEffects.TryGetValue(root, out var value))
		{
			if (string.IsNullOrEmpty(effectName))
			{
				return value.Count > 0;
			}
			string uIEffectPath = PathConstant.GetUIEffectPath(effectName);
			foreach (StoryEffectRequest item in value)
			{
				if (item.path == uIEffectPath)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void ShowTimelineContents(string value)
	{
		ui.tex_TimelineContent.text = value;
		ui.tex_TimelineContent.transform.parent.gameObject.SetActive(value: true);
	}

	public void HideTimelineContents(string value)
	{
		if (string.IsNullOrEmpty(value) || ui.tex_TimelineContent.text == value)
		{
			ui.tex_TimelineContent.transform.parent.gameObject.SetActive(value: false);
		}
	}

	private async UniTaskVoid ShowRoleHead(int speakerID, bool showHead, string speakerName, StorySpeakerConfig.EStorySpeakerType type)
	{
		CfgStoryNpc cfgStoryNpc = null;
		if (speakerID > 0)
		{
			speakerID = Singleton<StoryManager>.Instance.CheckMale(speakerID);
			cfgStoryNpc = TableCenter.storyNpc.Get(speakerID);
		}
		if (speakerID < 0)
		{
			speakerName = "{PlayerName}";
		}
		else if (cfgStoryNpc != null)
		{
			speakerName = cfgStoryNpc.Name;
		}
		if (GameDataCenter.PlayerData != null)
		{
			speakerName = speakerName.Replace("{PlayerName}", GameDataCenter.PlayerData.playerName);
		}
		ui.tex_SpeakName.text = speakerName;
		bool flag = (cfgStoryNpc != null) & showHead;
		ui.roleHead.SetActive(flag);
		if (!flag)
		{
			return;
		}
		switch (type)
		{
		case StorySpeakerConfig.EStorySpeakerType.Image:
		{
			if (_roleHeadUniAnim > 0)
			{
				Singleton<UniAnimModule>.Instance.Remove(_roleHeadUniAnim);
				_roleHeadUniAnim = 0;
			}
			string headImage_fullPath = cfgStoryNpc.HeadImage_fullPath;
			SetRawImageTexture(ui.img_Head, headImage_fullPath);
			ui.img_Head.gameObject.SetActive(value: true);
			break;
		}
		case StorySpeakerConfig.EStorySpeakerType.Live2D:
		case StorySpeakerConfig.EStorySpeakerType.Spine:
		{
			string text = ((type == StorySpeakerConfig.EStorySpeakerType.Live2D) ? cfgStoryNpc.Live2D : cfgStoryNpc.Spine);
			UniAnimType type2 = ((type == StorySpeakerConfig.EStorySpeakerType.Live2D) ? UniAnimType.Live2D : UniAnimType.Spine);
			if (_roleHeadUniAnim > 0 && _roleHeadLive2DName != text)
			{
				Singleton<UniAnimModule>.Instance.Remove(_roleHeadUniAnim);
				_roleHeadUniAnim = 0;
			}
			if (_roleHeadUniAnim == 0)
			{
				_roleHeadLive2DName = text;
				_roleHeadUniAnim = await Singleton<UniAnimModule>.Instance.CreateAsync(type2, text, ui.roleHeadL2D, ui.speakerPanel.sortingLayerName, ui.speakerPanel.sortingOrder, isInteractive: false);
				if (_roleHeadUniAnim == 0)
				{
					break;
				}
			}
			ui.roleHeadL2D.gameObject.SetActive(value: true);
			break;
		}
		}
	}
}
