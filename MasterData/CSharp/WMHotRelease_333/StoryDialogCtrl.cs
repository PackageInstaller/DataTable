using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;
using UnityEngine.Video;

public class StoryDialogCtrl : HotBehaviour
{
	public GameObject NormalDialog;

	public GameObject BranchDialog;

	public GameObject ItemDialog;

	public GameObject TextAside;

	public GameObject TypeWriter1;

	public GameObject TypeWriter2;

	public TextMeshProUGUI TypeWriter2Text;

	public GameObject TextCenterAnchor;

	public GameObject[] bts = new GameObject[2];

	public RawImage[] Icon = new RawImage[2];

	public GameObject[] HeadNoise = new GameObject[2];

	public Transform BranchSelectParent;

	public CanvasGroup[] talkerFades;

	public RawImage BG;

	public RawImage LeftTalkerImage;

	public RawImage RightTalkerImage;

	public RawImage MidTalkerImage;

	public RectTransform leftTalkerNoise;

	public RectTransform rightTalkerNoise;

	public RectTransform midTalkerNoise;

	public Vector2 LeftTalkerPosition;

	public Vector2 RightTalkerPosition;

	public Vector2 MidTalkerPosition;

	public Text AutoPlayBtnText;

	public GameObject AutoPlayBtn;

	public GameObject AutoPlayEffect;

	public Image HideBtn;

	public GameObject StoryTextParent;

	public TextMeshProUGUI StoryText;

	public float StoryTextSpeed;

	public Text IsNotTalk;

	public TextMeshProUGUI TalkerNameL;

	public TextMeshProUGUI TalkerNameRight;

	public RawImage TransferImage;

	public CanvasGroup TransferCanvasGroup;

	public MeshTransition meshTransition;

	public GhostTransition ghostTransition;

	public ShakeAndFlash shakeAndFlash;

	public GameObject halfMask;

	public Transform bgEffectAnchor;

	public AudioSource BGMAudio;

	public AudioSource EffectAudio;

	public AudioSource ContentAudio;

	public RawImage ReviewPanel;

	public GameObject ReviewGroup;

	public GameObject ReviewBtn;

	public GameObject DontNeedPostProcess;

	public UIButtonLongPress AutoButton;

	public RectTransform SpeedMenue;

	public GameObject Buttons;

	public Material impluseForHeadMat;

	public CanvasGroup CanvasSelf;

	public GameObject StoryDialogSkipGuideBtn;

	public Transform transferInAnchor;

	public GameObject Mask;

	private Color[] _talkerImageColor = new Color[2]
	{
		new Color(0.2264f, 0.2264f, 0.2264f),
		Color.white
	};

	private int _pageMaxCharCount = 110;

	private const float DISTORTION_STRENGTH = 0.4f;

	private string _nextContentId = "0";

	private ScriptContent _data;

	private Queue<string> _contentStrQueue = new Queue<string>();

	private string _pageText = string.Empty;

	private StoryContent _currentContent;

	private StoryContent.ContentType _currentContentType = StoryContent.ContentType.None;

	private Dictionary<StoryContent.ContentType, CallBackVoid> _showContentDic = new Dictionary<StoryContent.ContentType, CallBackVoid>();

	private Dictionary<StoryContent.ContentType, CallBackVoid> _hideContentDic = new Dictionary<StoryContent.ContentType, CallBackVoid>();

	private List<StoryBranchSelectCtrl> _currentBranchSelect = new List<StoryBranchSelectCtrl>();

	private Queue<StoryBranchSelectCtrl> _hideBranchSelect = new Queue<StoryBranchSelectCtrl>();

	private Transform[] _talkerParents = new Transform[3];

	private RawImage[] _talkerArr = new RawImage[3];

	private RectTransform[] _talkerNoiseArr = new RectTransform[3];

	private TextMeshProUGUI[] _talkerNameArr = new TextMeshProUGUI[3];

	private float _noTick = -10f;

	private Vector2 _leftNameTextPostion;

	private bool _hideUI;

	private WMTimer _autoTimer;

	private string _autoSpriteName = HotBehaviour.LANG("830");

	private string _manualSpriteName = HotBehaviour.LANG("831");

	private Transform _shakeAnchor;

	private Vector2 _canvasSize;

	public CallBackVoid _onStoryFinish;

	private ImpluseForRole _impluseForRole;

	private GameObject _bgEffect;

	private List<string> _talkerName = new List<string>();

	private List<string> _talkText = new List<string>();

	private List<int> _selectBranch = new List<int>();

	private int _branchCount;

	private string _branchId;

	private int storyLineID;

	private int storyType;

	private string mapName;

	private string _mapId;

	private GameObject _tempCanvasGO;

	private PostProcessLayer _post;

	private PaletteCtrl _paletteCtrl;

	private Vignette _vignette;

	private bool _isActive;

	private bool _bgmFadeOut;

	private float _bgmVolume = -1f;

	private int _typeIdGet;

	private int _chapterIdGet;

	private int _selectStoryIdGet;

	private bool _autoPlay;

	private bool _isSkip;

	private bool _isOnClickAfterWait;

	private float _noHeadTextPosX;

	private float _headTextPosX;

	private float _noHeadNamePosX = 10f;

	private Dictionary<string, string> _guideLogId = new Dictionary<string, string>
	{
		{ "10001", "1_2" },
		{ "10002", "1_8" },
		{ "10003", "1_10" },
		{ "10004", "1_15" },
		{ "10005", "1_17" },
		{ "10006", "1_19" },
		{ "10007", "1_21" },
		{ "10008", "1_23" },
		{ "10069", "1_25" },
		{ "10043", "1_29" },
		{ "10045", "1_32" },
		{ "10063", "3_0" }
	};

	private Dictionary<string, string> _guideLogName = new Dictionary<string, string>
	{
		{ "10001", "0-1关卡外剧情播放(开始播放0-1战斗前剧情)" },
		{ "10002", "战斗完毕剧情播放" },
		{ "10003", "0-2关卡外剧情播放" },
		{ "10004", "0-2战斗完毕剧情播放" },
		{ "10005", "0-3关卡外剧情播放" },
		{ "10006", "0-3战斗完毕剧情播放" },
		{ "10007", "0-4关卡外剧情播放" },
		{ "10008", "0-4战斗结束剧情播放" },
		{ "10069", "序章故事" },
		{ "10043", "播放路军线前剧情" },
		{ "10045", "陆军线1-1战斗前剧情播放" },
		{ "10063", "商城剧情" }
	};

	private string _beforePlayerId = "10067";

	private long _startTime;

	private Canvas _copyCanvas;

	public bool _isOnlyStory;

	private RectTransform _bgRectTransform;

	private RectTransform _bgEffectAnchorRect;

	private string _curNormalBgImage = string.Empty;

	private bool _isWaitForShowTalk;

	private WMTimer _delayForShowTalk;

	private bool _talkerInFinished = true;

	private bool _talkerOutFinished = true;

	private bool _talkerMoving;

	private bool _calcNoiseScale;

	private float _noiseScale = 1f;

	private bool _waitForDieDissove;

	private float _waitForDieDissoveDuration = 2.5f;

	private bool _waitForImpluseClose;

	private float _waitForimpluseCloseDuration = 0.6f;

	private List<GameObject> _curTalker = new List<GameObject>();

	private bool _branchisload;

	private Text aside;

	private TextMeshProUGUI TypeWriter1Text;

	private bool _isWriting;

	private string _msg;

	private Tween TypeWriterTweenr;

	private bool _isType7Writing;

	private float _type8AutoWait = 2f;

	private Text _textCenter;

	public RawImage videoImg;

	public VideoPlayer videoPlayer;

	public GameObject[] hideGOWhenVideoPlaying;

	private RenderTexture _rt;

	private bool _isVideoPlaying;

	private List<int> _splitIndexList = new List<int>();

	private WMTimer _autoContinue;

	private TweenerCore<string, string, StringOptions> _storyContentTween;

	private int frequence = 30;

	private int shakeRange = 15;

	private Vector2 _talkerShakePos = Vector2.zero;

	private Tweener tweener;

	private bool _talkerShaking;

	private float _autoSpeedTime = 2f;

	private bool _isMenueShow;

	private float _tweenrSpeed = 1f;

	private Ease _ease = Ease.OutCubic;

	private bool _cameraVirtualMoving;

	private Tween _bgMoveTween;

	private Tween _bgScaleTween;

	private Tween _bgMoveWhenScaleTween;

	private bool _inTransition;

	private Tween _fadeinTween;

	private Dictionary<string, AudioClip> _audioClipDic = new Dictionary<string, AudioClip>();

	private string _currentBGM = string.Empty;

	private float _xRange = 5f;

	private float _yRange = 3f;

	private Vector3 _tempPos = Vector3.zero;

	private static bool lastIsSkip;

	private static bool lastAutoPlay;

	private bool isBeforeAuto;

	public GameObject btnSkinPosModify;

	private int safeCount;

	private int _normalOriginSiblingIndex;

	private Transform _normalOldParent;

	private Transform _normalTs;

	public ScriptContent data
	{
		[CompilerGenerated]
		get
		{
			return _data;
		}
	}

	public StoryContent currentContent
	{
		[CompilerGenerated]
		get
		{
			return _currentContent;
		}
	}

	public bool isActive
	{
		[CompilerGenerated]
		get
		{
			return _isActive;
		}
	}

	public Canvas storyCanvas
	{
		[CompilerGenerated]
		get
		{
			return _copyCanvas;
		}
	}

	public event Action OnStoryBegin;

	public event Action OnStoryEnd;

	public static StoryDialogCtrl GetDialog(Transform parent)
	{
		StoryDialogCtrl storyDialogCtrl = LogicUtils.AddChild<StoryDialogCtrl>(parent, "ScenePrefabs/Story/StoryDialog", -1, string.Empty);
		storyDialogCtrl.Init();
		return storyDialogCtrl;
	}

	private void Init()
	{
		if (GameCtrl.IsTestModel())
		{
			TestSettingBase testSettingBase = Activator.CreateInstance(Type.GetType("StoryDialogSkipGuide")) as TestSettingBase;
			StoryDialogSkipGuideBtn = testSettingBase.Show(DontNeedPostProcess.transform, this, Clear);
			StoryDialogSkipGuideBtn.SetActive(value: true);
		}
		if (WMClientLanguage.CurrentLanguage == Language.jp)
		{
			StoryText.lineSpacing = -5f;
			StoryText.characterSpacing = 1f;
		}
		ChangeAutoPlayBtnImage(_autoSpriteName);
		_showContentDic.Add(StoryContent.ContentType.Normal, ShowNormal);
		_showContentDic.Add(StoryContent.ContentType.Branch, ShowBranch);
		_showContentDic.Add(StoryContent.ContentType.Item, ShowItem);
		_showContentDic.Add(StoryContent.ContentType.Move, ShowMove);
		_showContentDic.Add(StoryContent.ContentType.TextAside, ShowTextAside);
		_showContentDic.Add(StoryContent.ContentType.TypeWriter1, ShowTypeWriter1);
		_showContentDic.Add(StoryContent.ContentType.Video, ShowVideo);
		_showContentDic.Add(StoryContent.ContentType.TypeWriter2, ShowTypeWriter2);
		_showContentDic.Add(StoryContent.ContentType.TextCenter, ShowTextCenter);
		_hideContentDic.Add(StoryContent.ContentType.Normal, HideNormal);
		_hideContentDic.Add(StoryContent.ContentType.Branch, HideBranch);
		_hideContentDic.Add(StoryContent.ContentType.Item, HideItem);
		_hideContentDic.Add(StoryContent.ContentType.Move, HideMove);
		_hideContentDic.Add(StoryContent.ContentType.TextAside, HideTextAside);
		_hideContentDic.Add(StoryContent.ContentType.TypeWriter1, HideTypeWriter1);
		_hideContentDic.Add(StoryContent.ContentType.Video, HideVideo);
		_hideContentDic.Add(StoryContent.ContentType.TypeWriter2, HideTypeWriter2);
		_hideContentDic.Add(StoryContent.ContentType.TextCenter, HideTextCenter);
		_talkerArr[0] = LeftTalkerImage;
		_talkerArr[1] = RightTalkerImage;
		_talkerArr[2] = MidTalkerImage;
		_talkerNoiseArr[0] = leftTalkerNoise;
		_talkerNoiseArr[1] = rightTalkerNoise;
		_talkerNoiseArr[2] = midTalkerNoise;
		_talkerParents[0] = LeftTalkerImage.transform.parent;
		_talkerParents[1] = RightTalkerImage.transform.parent;
		_talkerParents[2] = MidTalkerImage.transform.parent;
		_talkerNameArr[0] = TalkerNameL;
		_talkerNameArr[1] = TalkerNameRight;
		_talkerNameArr[2] = TalkerNameL;
		LeftTalkerImage.rectTransform.localPosition = LeftTalkerPosition;
		RightTalkerImage.rectTransform.localPosition = RightTalkerPosition;
		MidTalkerImage.rectTransform.localPosition = MidTalkerPosition;
		_canvasSize = gameObject.GetComponentInParent<Canvas>().GetComponent<RectTransform>().sizeDelta;
		_bgRectTransform = (RectTransform)BG.transform;
		_bgEffectAnchorRect = (RectTransform)bgEffectAnchor;
		_shakeAnchor = transform.Find("ShakeUI");
		_impluseForRole = new ImpluseForRole();
		_paletteCtrl = gameObject.GetHotComponent<PaletteCtrl>();
		AutoButton.LongPressed = OnClickShowAutoSpeedMenue;
		AutoButton.LongPressedUpCB = OnClickShowAutoSpeedMenueUP;
		CreateTempCanvas();
		_leftNameTextPostion = TalkerNameL.transform.localPosition;
		_headTextPosX = StoryText.transform.localPosition.x;
		InitVignette();
		RecordNormalAnchorInfo();
	}

	private void CreateTempCanvas()
	{
		_tempCanvasGO = new GameObject("DontNeedPostprocess");
		_post = UIRootCtrl.inst.uiCamera.GetComponent<PostProcessLayer>();
		Transform tempCanvasGo = _tempCanvasGO.transform;
		tempCanvasGo.parent = UIRootCtrl.inst.transform;
		Camera camera = UnityEngine.Object.Instantiate(UIRootCtrl.inst.uiCamera);
		camera.transform.parent = tempCanvasGo;
		camera.depth++;
		camera.DestroyComponent<PostProcessLayer>();
		camera.DestroyComponent<PostProcessVolume>();
		GameObject gameObject = new GameObject("copyCanvas");
		_copyCanvas = gameObject.AddComponent<Canvas>();
		Canvas defaultCanvas = UIRootCtrl.inst.defaultCanvas;
		_copyCanvas.transform.SetParent(tempCanvasGo);
		_copyCanvas.planeDistance = defaultCanvas.planeDistance;
		_copyCanvas.renderMode = RenderMode.ScreenSpaceCamera;
		_copyCanvas.worldCamera = camera;
		CanvasScaler canvasScaler = gameObject.AddComponent<CanvasScaler>();
		CanvasScaler component = defaultCanvas.GetComponent<CanvasScaler>();
		canvasScaler.uiScaleMode = component.uiScaleMode;
		canvasScaler.referenceResolution = component.referenceResolution;
		canvasScaler.screenMatchMode = component.screenMatchMode;
		canvasScaler.matchWidthOrHeight = component.matchWidthOrHeight;
		canvasScaler.dynamicPixelsPerUnit = component.dynamicPixelsPerUnit;
		gameObject.AddComponent<GraphicRaycaster>();
		WMTimer.WaitForSeveralFrame(1, () =>
		{
			Common.SetParent(DontNeedPostProcess.transform, _copyCanvas.transform);
			SetUIAdaptation();
			Common.ChangeLayer(tempCanvasGo, LayerDefine.LayerUI);
		});
	}

	private void SetUIAdaptation()
	{
		float num = float.Parse(Cookie.GetPublic("UIAdaptation", "0"));
		RectTransform rectTransform = DontNeedPostProcess.transform as RectTransform;
		rectTransform.offsetMin = new Vector2(num * 100f, 0f);
		rectTransform.offsetMax = new Vector2((0f - num) * 100f, 0f);
	}

	public void InitAndShow(string tableName, string scriptId, int _storyLineID, int _storyType, string _mapName, string mapId, CallBackVoid onStoryFinish, bool isOnlyStory = false)
	{
		if ((object)AutoPlayEffect != null)
		{
			AutoPlayEffect.SetActive(_autoPlay);
		}
		UIRootCtrl.inst.HideUIPanel();
		UIRootCtrl.inst.canvas_top.worldCamera = _copyCanvas.worldCamera;
		InitSkinPosModifyUI();
		_isOnlyStory = isOnlyStory;
		SetUIAdaptation();
		if (BattleEventSystem.Inst != null)
		{
			BattleEventSystem.Inst.DispatchEvent(92, null);
		}
		if (OnStoryBegin != null)
		{
			OnStoryBegin();
		}
		_startTime = RpcClient.inst.ServerTime;
		CanvasSelf.alpha = 1f;
		_isActive = true;
		storyLineID = _storyLineID;
		storyType = _storyType;
		mapName = _mapName;
		_mapId = mapId;
		_tempCanvasGO.SetActive(value: true);
		_post.enabled = HotQualitySetting.CurQualityLevel == QualityLevel.High;
		_bgmVolume = float.Parse(Cookie.GetPublic("MusicVolume", "1"));
		BGMAudio.volume = _bgmVolume;
		EffectAudio.volume = float.Parse(Cookie.GetPublic("AudioVolume", "1"));
		ContentAudio.volume = float.Parse(Cookie.GetPublic("VoiceVolume", "1"));
		if (!bool.Parse(Cookie.GetPublic("MusicSet", "true")))
		{
			_bgmVolume = 0f;
			BGMAudio.volume = _bgmVolume;
		}
		if (!bool.Parse(Cookie.GetPublic("AudioSet", "true")))
		{
			EffectAudio.volume = 0f;
		}
		if (!bool.Parse(Cookie.GetPublic("VoiceSet", "true")))
		{
			ContentAudio.volume = 0f;
		}
		_selectBranch.Clear();
		_onStoryFinish = onStoryFinish;
		gameObject.SetActive(value: true);
		if (scriptId == _beforePlayerId)
		{
			tableName = "SP1";
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (LocalPlayer.inst.model.playerID == null)
		{
			_data = StoryManager.Inst.GetOneScriptContent(tableName, scriptId);
			ResolveStory();
			return;
		}
		Mask.SetActive(value: true);
		string storyTable = "t_story_content";
		if (tableName != "1")
		{
			storyTable = storyTable + "_" + tableName;
		}
		dictionary.set_Item("tableName", (object)storyTable);
		dictionary.set_Item("scriptId", (object)scriptId);
		RpcClient.inst.RpcWait("main.logic_story.on_getStoryInfo", dictionary, (object rst) =>
		{
			Mask.SetActive(value: false);
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			List<object> list = dictionary2.get_Item("storyInfo") as List<object>;
			List<IReadOnlyDictionary<string, string>> list2 = new List<IReadOnlyDictionary<string, string>>();
			foreach (object item in list)
			{
				Dictionary<string, object> dictionary3 = item as Dictionary<string, object>;
				Dictionary<string, string> dictionary4 = new Dictionary<string, string>();
				foreach (KeyValuePair<string, object> item2 in dictionary3)
				{
					dictionary4.Add(item2.Key, item2.Value.ToString());
				}
				list2.Add(dictionary4);
			}
			Dictionary<string, StoryContent> dictionary5 = new Dictionary<string, StoryContent>();
			int num = 1;
			for (int i = 0; i < list2.Count; i++)
			{
				StoryContent storyContent = new StoryContent(list2.get_Item(i));
				dictionary5.Add(storyContent.sortId, storyContent);
				if (StoryManager.Inst._prologueStory.Contains(scriptId) && storyContent.type == StoryContent.ContentType.Branch)
				{
					StoryManager.Inst._branchSortLogDic.Add(scriptId + ";" + storyContent.sortId + ";0_" + num + ";" + StoryManager.Inst.descList.get_Item((num < StoryManager.Inst.descList.Count) ? (num - 1) : (StoryManager.Inst.descList.Count - 1)));
					num++;
				}
			}
			_data = new ScriptContent(storyTable, scriptId, dictionary5);
			ResolveStory();
		}, (string err) =>
		{
			Debug.LogError("StoryDialog.InitAndShow error: " + err);
		});
	}

	private void ResolveStory()
	{
		if (data.ScriptId != "10022" && data.ScriptId != "10023" && data.ScriptId != "10064" && data.ScriptId != "10068")
		{
			GameAudioManger.Inst.StopBGM();
		}
		PrepareNextContent(() =>
		{
			PrepareNextRes(() =>
			{
				ShowTransferInAnim(_currentContent, ShowContentText);
			});
		});
		if (_data != null && _data.ScriptId == "10063")
		{
			NeteaseLog.SendTutorialMessage("3_0", "商城剧情", _startTime, 0L, TutorialStepType.Beginning, TutorialType.NewMapGuide);
		}
		if (_data != null && !LocalPlayer.inst.model.new_player_guide_finish && _guideLogId.ContainsKey(_data.ScriptId) && LocalPlayer.inst.model.playerID != null)
		{
			NeteaseLog.SendTutorialMessage(_guideLogId.get_Item(_data.ScriptId), _guideLogName.get_Item(_data.ScriptId), _startTime, 0L, TutorialStepType.Beginning, TutorialType.NewMapGuide);
		}
	}

	private void PrepareNextContent(CallbackVoid fadeoutFinish)
	{
		if (_selectBranch.Count != 0 && _selectBranch.Count == _branchCount && _nextContentId == _branchId)
		{
			StoryContent storyContent = _data.StoryContentDic.get_Item(_nextContentId);
			if (!string.IsNullOrEmpty(storyContent.branchJumpId))
			{
				_nextContentId = storyContent.branchJumpId;
			}
			_selectBranch.Clear();
			_branchCount = 0;
			_branchId = string.Empty;
		}
		_currentContent = _data.StoryContentDic.get_Item(_nextContentId);
		if (_currentContent.type != StoryContent.ContentType.Branch)
		{
			_nextContentId = _currentContent.nextId;
		}
		if (_currentContentType != StoryContent.ContentType.None)
		{
			_hideContentDic.get_Item(_currentContentType)();
			fadeoutFinish?.Invoke();
		}
		else
		{
			_talkerInFinished = true;
			fadeoutFinish?.Invoke();
		}
	}

	private void PrepareNextRes(CallbackVoid prepareFinished)
	{
		if (!string.IsNullOrEmpty(_currentContent.bgImage))
		{
			if (_cameraVirtualMoving)
			{
				BG_MoveAndScaleEnd();
			}
			_bgRectTransform.anchoredPosition3D = _currentContent.bgPosBeforeMove;
			_bgRectTransform.localScale = _currentContent.bgScaleOrigin * Vector3.one;
			if (!string.IsNullOrEmpty(_currentContent.bgImage))
			{
				_curNormalBgImage = _currentContent.bgImage;
				BG.color = Color.white;
				WMResourcesHelper.LoadTextureToRawImage(BG, "Textures/StoryDialog/BG/" + _curNormalBgImage + ".jpg", (Texture tex) =>
				{
					SetBGSafeSize();
					PrepareFinish(prepareFinished);
				});
			}
			else
			{
				BG.texture = null;
				BG.color = Color.black;
				PrepareFinish(prepareFinished);
			}
		}
		else if (_currentContentType == StoryContent.ContentType.TypeWriter2)
		{
			BG.color = Color.white;
			WMResourcesHelper.LoadTextureToRawImage(BG, "Textures/StoryDialog/BG/" + _curNormalBgImage + ".jpg", (Texture tex) =>
			{
				SetBGSafeSize();
				PrepareFinish(prepareFinished);
			});
			_curNormalBgImage = string.Empty;
		}
		else
		{
			PrepareFinish(prepareFinished);
		}
		if (_currentContent.bgEffectName == "0")
		{
			if (_bgEffect != null)
			{
				_bgEffect.SetActive(value: false);
			}
		}
		else
		{
			if (_bgEffect == null || _bgEffect.name != _currentContent.bgEffectName)
			{
				HotBehaviour.Destroy(_bgEffect);
				try
				{
					_bgEffect = Common.CreateObj<GameObject>(_currentContent.bgEffectPath);
					_bgEffect.transform.SetParent(bgEffectAnchor);
					_bgEffect.transform.localPosition = Vector3.zero;
					_bgEffect.transform.localScale = Vector3.one;
					_bgEffect.name = _currentContent.bgEffectName;
					_bgEffectAnchorRect.anchoredPosition3D = _currentContent.bgPosBeforeMove;
					_bgEffectAnchorRect.localScale = _currentContent.bgScaleOrigin * Vector3.one;
					if (_bgEffect.name.Contains("ILLUSION"))
					{
						Transform transform = _bgEffect.transform.Find("Top");
						IllusionBugHelper illusionBugHelper = transform.gameObject.RequireHotComponent<IllusionBugHelper>();
						WMTimer.WaitForSeveralFrame(1, () =>
						{
							illusionBugHelper.LoadShader();
						});
					}
					else if (_bgEffect.name.Contains("memory"))
					{
						Transform transform2 = _bgEffect.transform.Find("Top");
						OldMovieBugHelper oldMovieBugHelper = transform2.gameObject.RequireHotComponent<OldMovieBugHelper>();
						WMTimer.WaitForSeveralFrame(1, () =>
						{
							oldMovieBugHelper.LoadShader();
						});
					}
				}
				catch
				{
					Debug.LogError($"剧情背景特效配置错误,scriptId:{_currentContent.scriptId}, sortId:{_currentContent.sortId}, bg_effect:{_currentContent.bgEffectName}");
				}
			}
			if (_bgEffect != null)
			{
				_bgEffect.SetActive(value: true);
				if (_currentContent.bgEffectLayer != null)
				{
					Transform transform3 = _bgEffect.transform;
					int childCount = transform3.childCount;
					for (int num = 0; num < childCount; num++)
					{
						Transform child = transform3.GetChild(num);
						if (child.name == "always")
						{
							child.gameObject.SetActive(value: true);
						}
						else
						{
							child.gameObject.SetActive(_currentContent.bgEffectLayer.Contains(child.name));
						}
					}
				}
			}
		}
		BG.material.SetFloat("_DistortionStrength", (!_bgEffect || !_bgEffect.activeSelf || !_bgEffect.name.Contains("huoyan")) ? 0f : 0.4f);
		if (_bgEffect == null || !_bgEffect.name.Contains("memory"))
		{
			_paletteCtrl.SetPalleteType(_currentContent.paletteType);
			if (_vignette != null)
			{
				_vignette.enabled.value = _currentContent.type == StoryContent.ContentType.TypeWriter2;
			}
		}
	}

	private void PrepareFinish(CallbackVoid prepareFinished)
	{
		CheckShowBGRes();
		_currentContentType = _currentContent.type;
		prepareFinished?.Invoke();
	}

	private Vector2 GetSafeBgSize(Vector3 pos, float scale)
	{
		float num = 30f;
		float x = (_canvasSize.x + Mathf.Abs(pos.x) * 2f) / scale + num;
		float y = (_canvasSize.y + Mathf.Abs(pos.y) * 2f) / scale + num;
		return new Vector2(x, y);
	}

	private void SetBGSafeSize()
	{
		Vector2 zero = Vector2.zero;
		Vector2 safeBgSize = GetSafeBgSize(_currentContent.bgPosBeforeMove, _currentContent.bgScaleOrigin);
		Vector2 safeBgSize2 = GetSafeBgSize(_currentContent.bgPosAfterMove, _currentContent.bgScaleEnd);
		zero.x = Mathf.Max(safeBgSize.x, safeBgSize2.x);
		zero.y = Mathf.Max(safeBgSize.y, safeBgSize2.y);
		float x = _currentContent.bgSize.x;
		float y = _currentContent.bgSize.y;
		if (x >= zero.x && y >= zero.y)
		{
			BG.GetComponent<RectTransform>().sizeDelta = _currentContent.bgSize;
			return;
		}
		float a = zero.x / x;
		float b = zero.y / y;
		float num = Mathf.Max(a, b);
		Vector2 sizeDelta = _currentContent.bgSize * num;
		BG.GetComponent<RectTransform>().sizeDelta = sizeDelta;
	}

	private void ShowContentText()
	{
		if (_currentContent.delayForShowTalk > 0f)
		{
			_isWaitForShowTalk = true;
			_delayForShowTalk = WMTimer.Delay(_currentContent.delayForShowTalk, () =>
			{
				_isWaitForShowTalk = false;
				_showContentDic.get_Item(_currentContentType)();
			});
		}
		else
		{
			_showContentDic.get_Item(_currentContentType)();
		}
	}

	public void CheckShowBGRes()
	{
		AkBankManager.LoadBank("avg", decodeBank: false, saveDecodedBank: false);
		if ((string.IsNullOrEmpty(_currentContent.bgMusic) || !string.IsNullOrEmpty(_currentContent.bgAction)) && _currentContent.bGMFadeOutType == StoryContent.BGMFadeOutType.None)
		{
			if (_currentContent.bgAction == "stop")
			{
				float num = float.Parse(_currentContent.bgmOutTime);
				StopStoryBGM(_currentContent.bgMusic, 2f);
			}
			else
			{
				PlayStoryBGM(_currentContent.bgAction, _currentContent.bgMusic);
			}
		}
		shakeAndFlash.Shake(_currentContent.shakeType);
		halfMask.SetActive(_currentContent.halfMask);
		if (!string.IsNullOrEmpty(_currentContent.effectAudio))
		{
			string seAction = ((!string.IsNullOrEmpty(_currentContent.seAction)) ? _currentContent.seAction : "play");
			PlayEffectAudio(seAction, _currentContent.effectAudio);
		}
		if (!string.IsNullOrEmpty(_currentContent.effectAudioB))
		{
			string seAction2 = ((!string.IsNullOrEmpty(_currentContent.seActionB)) ? _currentContent.seActionB : "play");
			PlayEffectAudio(seAction2, _currentContent.effectAudioB);
		}
		if (!string.IsNullOrEmpty(_currentContent.effectAudioC))
		{
			string seAction3 = ((!string.IsNullOrEmpty(_currentContent.seActionC)) ? _currentContent.seActionC : "play");
			PlayEffectAudio(seAction3, _currentContent.effectAudioC);
		}
		ContentAudio.Stop();
	}

	private void ShowNormal()
	{
		SetTextPage(_currentContent.content);
		BGMFadeoutFirst();
		ShowTalkerImage();
		NormalDialog.SetActive(value: true);
		TalkerInProcess(ShowContent);
		TalkerMove();
	}

	private void TalkerInProcess(CallbackVoid finish)
	{
		_talkerInFinished = false;
		float num = _currentContent.maxFadeinDuration;
		for (int i = 0; i < talkerFades.Length; i++)
		{
			if (_currentContent.fadein[i])
			{
				talkerFades[i].DOFade(1f, _currentContent.fadeinDuration[i]);
				num = Mathf.Max(num, _currentContent.fadeinDuration[i]);
			}
			else if (_currentContent.talkerInOffsetInfo[i].offset != Vector2.zero)
			{
				Vector2 offset = _currentContent.talkerInOffsetInfo[i].offset;
				float duration = _currentContent.talkerInOffsetInfo[i].duration;
				StoryContent.FadeType fadeType = _currentContent.talkerInOffsetInfo[i].fadeType;
				num = Mathf.Max(num, duration);
				Transform transform = _talkerArr[i].transform;
				Vector3 localPosition = transform.localPosition;
				transform.localPosition += new Vector3(offset.x, offset.y, 0f);
				transform.DOLocalMove(localPosition, duration).SetEase(_ease);
				if (fadeType == StoryContent.FadeType.Fadein)
				{
					talkerFades[i].DOFade(1f, duration);
				}
			}
			else
			{
				talkerFades[i].alpha = 1f;
			}
		}
		if (num == 0f)
		{
			_talkerInFinished = true;
			finish?.Invoke();
			return;
		}
		WMTimer.Delay(num, () =>
		{
			_talkerInFinished = true;
			finish?.Invoke();
		});
	}

	private void TalkerOutProcess(CallbackVoid finish)
	{
		_talkerOutFinished = false;
		float num = 0f;
		for (int i = 0; i < talkerFades.Length; i++)
		{
			if (_currentContent.fadeout[i])
			{
				talkerFades[i].DOFade(0f, _currentContent.fadeoutDuration[i]);
				num = Mathf.Max(_currentContent.fadeoutDuration[i], num);
			}
			if (_currentContent.talkerOutOffsetInfo[i].offset != Vector2.zero)
			{
				Vector2 offset = _currentContent.talkerOutOffsetInfo[i].offset;
				float duration = _currentContent.talkerOutOffsetInfo[i].duration;
				StoryContent.FadeType fadeType = _currentContent.talkerOutOffsetInfo[i].fadeType;
				num = Mathf.Max(num, duration);
				Transform transform = _talkerArr[i].transform;
				transform.DOLocalMove(transform.localPosition + new Vector3(offset.x, offset.y, 0f), duration).SetEase(_ease);
				if (fadeType == StoryContent.FadeType.Fadeout)
				{
					talkerFades[i].DOFade(0f, duration);
				}
			}
			if (_currentContent.roleDie[i] != DissoveType.none)
			{
				DissoveEffectCtrl.Play(_talkerArr[i], _currentContent.roleDie[i]);
				num = Mathf.Max(_waitForDieDissoveDuration, num);
			}
			if (_currentContent.impluse.ContainsKey(i) && _currentContent.impluse.get_Item(i) == ImpluseForRole.ImpulseType.OnlyClose)
			{
				_impluseForRole.ShowImpluseClose(_talkerArr[i], _talkerNoiseArr[i].gameObject);
				num = Mathf.Max(_waitForimpluseCloseDuration, num);
			}
		}
		WMTimer.Delay(num, () =>
		{
			_talkerOutFinished = true;
			finish?.Invoke();
		});
	}

	private void TalkerMove()
	{
		for (int i = 0; i < _currentContent.talkerPos.Length; i++)
		{
			int posIndex = _currentContent.talkerPos[i];
			StoryContent.TalkerMoveInfo moveInfo = _currentContent.talkerMoveTo[posIndex];
			StoryContent.RoleMoveTo moveTo = moveInfo.moveTo;
			StoryContent.FadeType fadeType = moveInfo.fadeType;
			if (moveTo == StoryContent.RoleMoveTo.None)
			{
				continue;
			}
			string[] array = _currentContent.talkerImage[i].Split('_');
			SkinInfo skinInfo = SkinInfoCache.inst.Get(array[0], array[1]);
			Vector2 pos = Vector2.zero;
			Transform tempParent = null;
			switch (moveTo)
			{
			case StoryContent.RoleMoveTo.Left:
				pos = skinInfo.TalkPosLeft;
				tempParent = _talkerParents[0];
				break;
			case StoryContent.RoleMoveTo.Middle:
				pos = skinInfo.TalkPosMiddle;
				tempParent = _talkerParents[2];
				break;
			default:
				pos = skinInfo.TalkPosRight;
				tempParent = _talkerParents[1];
				break;
			}
			Transform talkerTs = _talkerArr[posIndex].transform;
			Transform originParent = _talkerParents[posIndex];
			_talkerMoving = true;
			WMTimer.WaitForSeveralFrame(1, () =>
			{
				talkerTs.SetParent(tempParent);
				Tweener t = talkerTs.DOLocalMoveX(pos.x, moveInfo.duration).OnComplete(() =>
				{
					talkerTs.SetParent(originParent);
					_talkerMoving = false;
					if (_currentContent.type != StoryContent.ContentType.Normal)
					{
						OnClickClose();
					}
				}).SetEase(_ease);
				if (fadeType == StoryContent.FadeType.Fadeout)
				{
					talkerFades[posIndex].DOFade(0f, moveInfo.duration);
				}
				t.SetEase(Ease.OutCubic);
			});
		}
	}

	private void ShowTalkerImage()
	{
		for (int i = 0; i < _currentContent.talkerImage.Length; i++)
		{
			int pos = _currentContent.talkerPos[i];
			int num = i;
			string[] array = _currentContent.talkerImage[num].Split('_');
			string text = array[0];
			RawImage talkerImg = _talkerArr[pos];
			if (!string.IsNullOrEmpty(_currentContent.talkerImage[i]))
			{
				if (_talkerMoving)
				{
					talkerImg.transform.DOKill();
					int num2 = _currentContent.talkerPos[i];
					Transform transform = _talkerArr[num2].transform;
					Transform parent = _talkerParents[num2];
					_talkerMoving = false;
					transform.SetParent(parent);
					_talkerMoving = false;
					if (_currentContent.type != StoryContent.ContentType.Normal)
					{
						OnClickClose();
					}
				}
				SkinInfo skinInfo = SkinInfoCache.inst.Get(array[0], array[1]);
				if (pos == 0)
				{
					talkerImg.transform.localPosition = skinInfo.TalkPosLeft;
					talkerImg.transform.localScale = skinInfo.TalkScaleLeft;
				}
				else if (pos == 1)
				{
					talkerImg.transform.localPosition = skinInfo.TalkPosRight;
					talkerImg.transform.localScale = skinInfo.TalkScaleRight;
				}
				else if (pos == 2)
				{
					talkerImg.transform.localPosition = skinInfo.TalkPosMiddle;
					talkerImg.transform.localScale = skinInfo.TalkScaleMiddle;
				}
				string text2 = LogicUtils.SexSelect(_currentContent.talkerImage[num]);
				WMResourcesHelper.LoadTextureToRawImage(talkerImg, RawImageLoader.CardPaint + "/" + text2.Substring(0, 4) + "/rw-demo-" + text2, (Texture tex) =>
				{
					talkerImg.SetNativeSize();
					if (!_calcNoiseScale)
					{
						Material material = _talkerNoiseArr[pos].GetComponent<RawImage>().material;
						float num4 = material.GetFloat("_Edge");
						_noiseScale = 1f + num4;
						_calcNoiseScale = true;
					}
					_talkerNoiseArr[pos].sizeDelta = talkerImg.rectTransform.sizeDelta * _noiseScale;
					if (_currentContent.impluse.ContainsKey(pos))
					{
						_impluseForRole.AddImpluseForRole(talkerImg, _talkerNoiseArr[pos].gameObject, _currentContent.impluse.get_Item(pos));
					}
					else
					{
						_impluseForRole.RemoveImpluse(talkerImg, _talkerNoiseArr[pos].gameObject);
					}
				});
			}
			int num3 = _currentContent.lightness[i];
			if (num3 == 0)
			{
				talkerImg.transform.parent.SetAsFirstSibling();
			}
			else
			{
				talkerImg.transform.parent.SetAsLastSibling();
			}
			talkerImg.color = _talkerImageColor[num3];
		}
	}

	private void HideAllTalkerRightNow()
	{
		for (int i = 0; i < talkerFades.Length; i++)
		{
			talkerFades[i].alpha = 0f;
		}
	}

	private void HideNormal()
	{
		if (_currentContent.type != StoryContent.ContentType.Branch)
		{
			HideOldInfo();
		}
	}

	private void HideOldInfo()
	{
		HideAllTalkerRightNow();
		HideText();
		NormalDialog.SetActive(value: false);
		for (int i = 0; i < _talkerArr.Length; i++)
		{
			_talkerArr[i].gameObject.SetActive(value: false);
		}
	}

	private void ShowBranch()
	{
		if (_branchisload)
		{
			return;
		}
		_branchisload = true;
		_branchCount = _currentContent.branchContentArr.Count;
		if (_branchId != _currentContent.sortId)
		{
			_selectBranch.Clear();
		}
		_branchId = _currentContent.sortId;
		for (int i = 0; i < _currentContent.branchContentArr.Count; i++)
		{
			if (!_selectBranch.Contains(i))
			{
				StoryBranchSelectCtrl branchSelect = GetBranchSelect();
				branchSelect.Init(i, _currentContent.branchContentArr.get_Item(i), ClickBranch);
				branchSelect.gameObject.SetActive(value: true);
				_currentBranchSelect.Add(branchSelect);
			}
		}
		BranchDialog.SetActive(value: true);
	}

	private StoryBranchSelectCtrl GetBranchSelect()
	{
		if (_hideBranchSelect.Count == 0)
		{
			_hideBranchSelect.Enqueue(StoryBranchSelectCtrl.GetBranchSelect(BranchSelectParent));
		}
		return _hideBranchSelect.Dequeue();
	}

	private void HideBranch()
	{
		for (int i = 0; i < _currentBranchSelect.Count; i++)
		{
			_currentBranchSelect.get_Item(i).gameObject.SetActive(value: false);
			_hideBranchSelect.Enqueue(_currentBranchSelect.get_Item(i));
		}
		_currentBranchSelect.Clear();
		BranchDialog.SetActive(value: false);
		HideNormal();
		_branchisload = false;
	}

	private void ClickBranch(int index)
	{
		InitBranchNeteaseLog();
		_selectBranch.Add(index);
		_nextContentId = _currentContent.branchNextIdArr.get_Item(index);
		OnClickClose();
	}

	private void InitBranchNeteaseLog()
	{
		List<string> branchSortLogDic = StoryManager.Inst._branchSortLogDic;
		for (int i = 0; i < branchSortLogDic.Count; i++)
		{
			string[] array = branchSortLogDic.get_Item(i).Split(';');
			string text = array[0];
			string text2 = array[1];
			string text3 = array[2];
			string text4 = array[3];
			if (_currentContent.scriptId == text && _currentContent.sortId == text2)
			{
				break;
			}
		}
	}

	private void ShowItem()
	{
		SetTextPage(_currentContent.content);
		ItemDialog.SetActive(value: true);
		ShowContent();
	}

	private void HideItem()
	{
		ItemDialog.SetActive(value: false);
		HideText();
	}

	private void ShowMove()
	{
		ShowTalkerImage();
		NormalDialog.SetActive(value: true);
		TalkerInProcess(null);
		TalkerMove();
	}

	private void HideMove()
	{
		HideNormal();
	}

	private void ShowTextAside()
	{
		TextAside.transform.parent.gameObject.SetActive(value: true);
		ShowTextAsideText();
	}

	private void HideTextAside()
	{
		tweener.Kill();
		tweener = null;
		TextAside.transform.localPosition = new Vector3(TextAside.transform.localPosition.x, -831.18f, 0f);
		TextAside.GetComponent<Text>().text = string.Empty;
		TextAside.transform.parent.gameObject.SetActive(value: false);
		HideNormal();
	}

	private void ShowTypeWriter1()
	{
		_pageMaxCharCount = 200;
		SetTextPage(_currentContent.content);
		TypeWriter1.transform.parent.gameObject.SetActive(value: true);
		TypeWriter1Text = TypeWriter1.GetComponent<TextMeshProUGUI>();
		StartTypeWriter1();
	}

	private void StartTypeWriter1()
	{
		_isWriting = true;
		TypeWriter1Text.text = string.Empty;
		_msg = _contentStrQueue.Dequeue();
		_talkerName.Add((_currentContent.name != null) ? string.Empty : _currentContent.name);
		_talkText.Add(_msg);
		TypeWriterTweenr = DOTween.To(() => string.Empty, (string value) =>
		{
			TypeWriter1Text.text = value;
		}, _msg, _currentContent.duration).SetEase(Ease.Linear).OnComplete(() =>
		{
			_isWriting = false;
			if (_autoPlay)
			{
				OnClickClose();
			}
			if (_autoContinue != null)
			{
				WMTimer.Cancel(_autoContinue);
				_autoContinue = null;
			}
			if (_currentContent.isAutoWait)
			{
				_autoContinue = WMTimer.Delay(float.Parse(_currentContent.autoWaitTime), () =>
				{
					if (_currentContent.autoWaitNotJump && !_autoPlay)
					{
						_isOnClickAfterWait = true;
					}
					else
					{
						OnClickClose();
					}
				});
			}
		});
		TypeWriterTweenr.timeScale = _tweenrSpeed;
	}

	private void ShowAllTypeWriterContent()
	{
		if (_currentContentType == StoryContent.ContentType.TypeWriter1)
		{
			TypeWriter1Text.text = _msg;
		}
		else
		{
			string text = _msg.Replace("\\t", string.Empty);
			TypeWriter2Text.text = text;
		}
		_isWriting = false;
		TypeWriterTweenr.Kill();
		if (_autoContinue != null)
		{
			WMTimer.Cancel(_autoContinue);
			_autoContinue = null;
		}
		if (!_currentContent.isAutoWait)
		{
			return;
		}
		_autoContinue = WMTimer.Delay(float.Parse(_currentContent.autoWaitTime), () =>
		{
			if (_currentContent.autoWaitNotJump && !_autoPlay)
			{
				_isOnClickAfterWait = true;
			}
			else
			{
				OnClickClose();
			}
		});
	}

	private void HideTypeWriter1()
	{
		_pageMaxCharCount = 110;
		TypeWriter1Text.text = string.Empty;
		TypeWriterTweenr.Kill();
		TypeWriterTweenr = null;
		TypeWriter1.transform.parent.gameObject.SetActive(value: false);
		HideNormal();
	}

	private void ShowTypeWriter2()
	{
		_contentStrQueue.Enqueue(_currentContent.content);
		TypeWriter2.SetActive(value: true);
		StartTypeWriter2();
	}

	private void HideTypeWriter2()
	{
		TypeWriter2Text.text = string.Empty;
		TypeWriterTweenr.Kill();
		TypeWriterTweenr = null;
		TypeWriter2.SetActive(value: false);
		HideNormal();
	}

	private void StartTypeWriter2()
	{
		_isType7Writing = true;
		TypeWriter2Text.text = string.Empty;
		_msg = _contentStrQueue.Dequeue();
		string text = _msg.Replace("\\t", string.Empty);
		_talkerName.Add((_currentContent.name != null) ? string.Empty : _currentContent.name);
		_talkText.Add(text);
		TypeWriterTweenr = DOTween.To(() => string.Empty, (string value) =>
		{
			TypeWriter2Text.text = value;
		}, text, _currentContent.duration).SetEase(Ease.Linear).OnComplete(() =>
		{
			_isType7Writing = false;
			if (_autoPlay)
			{
				OnClickClose();
			}
			if (_autoContinue != null)
			{
				WMTimer.Cancel(_autoContinue);
				_autoContinue = null;
			}
			if (_currentContent.isAutoWait)
			{
				_autoContinue = WMTimer.Delay(float.Parse(_currentContent.autoWaitTime), () =>
				{
					if (_currentContent.autoWaitNotJump && !_autoPlay)
					{
						_isOnClickAfterWait = true;
					}
					else
					{
						OnClickClose();
					}
				});
			}
		});
		TypeWriterTweenr.timeScale = _tweenrSpeed;
	}

	private void ShowTextCenter()
	{
		if (_textCenter == null)
		{
			_textCenter = TextCenterAnchor.GetComponentInChildren<Text>();
		}
		_textCenter.text = _currentContent.content;
		TextCenterAnchor.SetActive(value: true);
		if (_autoPlay)
		{
			WMTimer.Delay(_type8AutoWait, () =>
			{
				OnClickClose();
			});
			return;
		}
		if (_autoContinue != null)
		{
			WMTimer.Cancel(_autoContinue);
			_autoContinue = null;
		}
		if (!_currentContent.isAutoWait)
		{
			return;
		}
		_autoContinue = WMTimer.Delay(float.Parse(_currentContent.autoWaitTime), () =>
		{
			if (_currentContent.autoWaitNotJump && !_autoPlay)
			{
				_isOnClickAfterWait = true;
			}
			else
			{
				OnClickClose();
			}
		});
	}

	private void HideTextCenter()
	{
		TextCenterAnchor.SetActive(value: false);
	}

	private void ShowVideo()
	{
		_isVideoPlaying = true;
		HideOtherWhenPlayVideo(hide: true);
		videoPlayer.gameObject.SetActive(value: true);
		_rt = RenderTexture.GetTemporary(1920, 1080, 0);
		videoPlayer.targetTexture = _rt;
		videoImg.texture = _rt;
		videoPlayer.url = WMResources.GetMP4LocalUrl(_currentContent.videoName);
		videoPlayer.frame = 0L;
		videoPlayer.Play();
		videoPlayer.loopPointReached += VideoFinished;
	}

	private void VideoFinished(VideoPlayer video)
	{
		OnClickClose();
	}

	private void HideVideo()
	{
		videoPlayer.loopPointReached -= VideoFinished;
		_isVideoPlaying = false;
		HideOtherWhenPlayVideo(hide: false);
		videoPlayer.gameObject.SetActive(value: false);
		RenderTexture.ReleaseTemporary(_rt);
	}

	private void HideOtherWhenPlayVideo(bool hide)
	{
		if (hideGOWhenVideoPlaying != null)
		{
			for (int i = 0; i < hideGOWhenVideoPlaying.Length; i++)
			{
				hideGOWhenVideoPlaying[i].SetActive(!hide);
			}
		}
	}

	private void SetTextPage(string content)
	{
		if (string.IsNullOrEmpty(content))
		{
			return;
		}
		if (content.Length <= _pageMaxCharCount)
		{
			_contentStrQueue.Enqueue(content);
		}
		else if (WMClientLanguage.CurrentLanguage == Language.en)
		{
			_splitIndexList.Clear();
			_splitIndexList.Add(-1);
			int item = 0;
			for (int i = 0; i < content.Length; i++)
			{
				if (content.get_Chars(i) == ' ')
				{
					item = i;
				}
				if (i != content.Length - 1 && i > 0 && i % _pageMaxCharCount == 0)
				{
					_splitIndexList.Add(item);
				}
			}
			for (int j = 0; j < _splitIndexList.Count - 1; j++)
			{
				int num = _splitIndexList.get_Item(j);
				int length = _splitIndexList.get_Item(j + 1) - num - 1;
				_contentStrQueue.Enqueue(content.Substring(num + 1, length));
			}
			_contentStrQueue.Enqueue(content.Substring(_splitIndexList.get_Item(_splitIndexList.Count - 1)));
		}
		else
		{
			int num2 = content.Length / _pageMaxCharCount;
			for (int k = 0; k < num2; k++)
			{
				_contentStrQueue.Enqueue(content.Substring(k * _pageMaxCharCount, _pageMaxCharCount));
			}
			_contentStrQueue.Enqueue(content.Substring(num2 * _pageMaxCharCount));
		}
	}

	private void ShowContent()
	{
		if (!string.IsNullOrEmpty(_currentContent.contentAudio))
		{
			PlayContentAudio(_currentContent.contentAudio);
		}
		ShowText();
	}

	private void ShowText()
	{
		HshakeAndShake();
		if (_contentStrQueue.Count == 0)
		{
			ShowNextPageBtn();
		}
		else
		{
			ShowItemAndNormalText();
		}
	}

	private void ShowItemAndNormalText()
	{
		StoryTextParent.SetActive(value: true);
		_pageText = _contentStrQueue.Dequeue();
		_pageText = WMUtils.ProcessSuperscript(_pageText);
		_pageText = _pageText.Replace("#self", LocalPlayer.inst.model.nickname);
		ShowTalkerName();
		if (_currentContent.isNotTalk)
		{
			StoryTextParent.GetComponent<Graphic>().enabled = false;
			IsNotTalk.text = _pageText;
			StoryText.gameObject.SetActive(value: false);
			IsNotTalk.gameObject.SetActive(value: true);
		}
		else
		{
			StoryTextParent.GetComponent<Graphic>().enabled = true;
			IsNotTalk.gameObject.SetActive(value: false);
			StoryText.gameObject.SetActive(value: true);
			StoryText.alignment = TextAlignmentOptions.TopLeft;
			Regex regex = new Regex("[\\r\\n]");
			if (_currentContent.IsHead)
			{
				if (_currentContent.HeadSetting[0] == "0" || (StoryText.GetTextInfo(StoryText.text).lineCount > 1 && regex.Match(StoryText.text) == Match.Empty))
				{
					StoryText.alignment = TextAlignmentOptions.TopLeft;
				}
				else
				{
					StoryText.alignment = TextAlignmentOptions.TopRight;
				}
			}
			StoryText.text = string.Empty;
			if (_storyContentTween != null)
			{
				_storyContentTween.Kill();
			}
			string text = "<line-height=100%><voffset=1em>" + _pageText;
			Regex regex2 = new Regex("<.*?>");
			int length = regex2.Replace(text, string.Empty).Length;
			string tempText = string.Empty;
			_storyContentTween = DOTween.To(() => tempText, (string x) =>
			{
				tempText = x;
			}, text, StoryTextSpeed * (float)length).OnUpdate(() =>
			{
				StoryText.text = tempText;
			}).SetEase(Ease.Linear);
			_storyContentTween.SetOptions(richTextEnabled: true);
		}
		_talkText.Add(_pageText);
		ShowNextPageBtn();
	}

	private void HshakeAndShake()
	{
		for (int i = 0; i < talkerFades.Length; i++)
		{
			if (_currentContent.hShake[i])
			{
				_talkerShaking = true;
				Transform transform = _talkerArr[i].transform;
				XShake xShake = transform.gameObject.RequireHotComponent<XShake>();
				xShake.Play(15f, 0.25f, 2, () =>
				{
					_talkerShaking = false;
				});
			}
			else if (_currentContent.shake[i])
			{
				Transform ts = _talkerArr[i].transform;
				_talkerShaking = true;
				StartCoroutine(YieldShake(ts));
			}
		}
	}

	private IEnumerator YieldShake(Transform ts)
	{
		Vector3 originPos = ts.localPosition;
		for (int i = 0; i < frequence; i++)
		{
			float factor = (float)(frequence - i) / (float)frequence;
			float radomRadius = UnityEngine.Random.Range(0f, (float)Math.PI * 2f);
			_talkerShakePos.x = originPos.x + (float)shakeRange * factor * Mathf.Cos(radomRadius);
			_talkerShakePos.y = originPos.y + (float)shakeRange * factor * Mathf.Sin(radomRadius);
			ts.localPosition = _talkerShakePos;
			yield return 0;
		}
		ts.localPosition = originPos;
		_talkerShaking = false;
	}

	private void ShowTextAsideText()
	{
		aside = TextAside.GetComponentInChildren<Text>();
		aside.text = _currentContent.content;
		float preferredHeight = aside.preferredHeight;
		tweener = TextAside.transform.DOLocalMoveY(preferredHeight, _currentContent.duration).SetEase(Ease.Linear).OnComplete(() =>
		{
			_talkerName.Add((_currentContent.name != null) ? string.Empty : _currentContent.name);
			_talkText.Add(_currentContent.content);
			OnClickClose();
		})
			.SetEase(_ease);
		tweener.timeScale = _tweenrSpeed;
	}

	private void ShowTalkerName()
	{
		int talkerPos = int.Parse((!string.IsNullOrEmpty(_currentContent.HeadSetting[0])) ? _currentContent.HeadSetting[0] : "0");
		for (int i = 0; i < bts.Length; i++)
		{
			bts[i].SetActive(value: false);
		}
		for (int j = 0; j < Icon.Length; j++)
		{
			Icon[j].gameObject.SetActive(value: false);
			HeadNoise[j].gameObject.SetActive(value: false);
		}
		for (int k = 0; k < _currentContent.lightness.Length && _currentContent.lightness[k] != 1; k++)
		{
		}
		if (_currentContent.name == "#self")
		{
			_talkerNameArr[talkerPos].text = "<line-height=100%>" + LocalPlayer.inst.model.nickname;
			_talkerName.Add(LocalPlayer.inst.model.nickname);
			TalkerNameL.transform.localPosition = _leftNameTextPostion + new Vector2(0f, _noTick);
		}
		else
		{
			_talkerNameArr[talkerPos].text = "<line-height=100%>" + _currentContent.name;
			_talkerName.Add(_currentContent.name);
			if (_currentContent.name.Contains("<sup>"))
			{
				TalkerNameL.transform.localPosition = _leftNameTextPostion;
			}
			else
			{
				TalkerNameL.transform.localPosition = _leftNameTextPostion + new Vector2(0f, _noTick);
			}
		}
		bts[talkerPos].SetActive(value: true);
		if (_currentContent.IsHead)
		{
			StoryText.transform.localPosition = new Vector2(_headTextPosX, StoryText.transform.localPosition.y);
			TalkerNameL.transform.localPosition = new Vector2(_leftNameTextPostion.x, TalkerNameL.transform.localPosition.y);
		}
		else
		{
			StoryText.transform.localPosition = new Vector2(_noHeadTextPosX, StoryText.transform.localPosition.y);
			TalkerNameL.transform.localPosition = new Vector2(_noHeadNamePosX, TalkerNameL.transform.localPosition.y);
		}
		if (string.IsNullOrEmpty(_currentContent.name))
		{
			return;
		}
		Transform parent = _talkerNameArr[talkerPos].transform.parent;
		parent.gameObject.SetActive(value: true);
		if (_currentContent.IsHead)
		{
			Icon[talkerPos].gameObject.SetActive(value: true);
			string text = LogicUtils.SexSelect(_currentContent.HeadSetting[1]);
			WMResourcesHelper.LoadTextureToRawImage(Icon[talkerPos], "CardFace/zqbd-tx-fg/zqbd-tx-fg_" + text, (Texture tex) =>
			{
				Icon[talkerPos].SetNativeSize();
			});
			if (CurTalkerHasImpluse())
			{
				Icon[talkerPos].material = impluseForHeadMat;
				HeadNoise[talkerPos].SetActive(value: true);
			}
			else
			{
				Icon[talkerPos].material = null;
			}
		}
	}

	private bool CurTalkerHasImpluse()
	{
		return _currentContent.IsHeadEffects;
	}

	private void HideText()
	{
		for (int i = 0; i < _talkerNameArr.Length; i++)
		{
			_talkerNameArr[i].transform.parent.gameObject.SetActive(value: false);
		}
		StoryTextParent.SetActive(value: false);
	}

	private bool OnSkipOneByOne()
	{
		return false;
	}

	private void ShowNextPageBtn()
	{
		OnAutoPlay();
		if (_autoContinue != null)
		{
			WMTimer.Cancel(_autoContinue);
			_autoContinue = null;
		}
		if (!_currentContent.isAutoWait)
		{
			return;
		}
		_autoContinue = WMTimer.Delay(float.Parse(_currentContent.autoWaitTime), () =>
		{
			if (_currentContent.autoWaitNotJump && !_autoPlay)
			{
				_isOnClickAfterWait = true;
			}
			else
			{
				OnClickClose();
			}
		});
	}

	private void OnClickShowAutoSpeedMenue(float pressTime = 0f)
	{
		if (!_autoPlay && !_isMenueShow)
		{
			AutoPlayBtn.SetActive(value: false);
			SpeedMenue.gameObject.SetActive(value: true);
			SpeedMenue.gameObject.GetComponent<Image>().SetNativeSize();
			SpeedMenue.DOSizeDelta(new Vector2(SpeedMenue.sizeDelta.x, SpeedMenue.sizeDelta.y), 0.2f).OnComplete(() =>
			{
				_isMenueShow = true;
			});
		}
	}

	private void OnClickShowAutoSpeedMenueUP()
	{
	}

	public void OnClickSpeed2()
	{
		_tweenrSpeed = 1f;
		SetTweenerSpeed();
		_autoSpeedTime = 2f;
		OnClickAuto();
	}

	public void OnClickSpeed4()
	{
		_tweenrSpeed = 2f;
		SetTweenerSpeed();
		_autoSpeedTime = 1f;
		OnClickAuto();
	}

	public void HideAutoSpeedMenue()
	{
		if (_isMenueShow)
		{
			if (!_autoPlay)
			{
				_autoSpeedTime = 2f;
			}
			_isMenueShow = false;
			AutoPlayBtn.SetActive(value: true);
			SpeedMenue.DOSizeDelta(new Vector2(SpeedMenue.sizeDelta.x, 0f), 0.2f).OnComplete(() =>
			{
				SpeedMenue.gameObject.SetActive(value: false);
			});
		}
	}

	private void OnAutoPlay()
	{
		if ((_currentContent.isAutoWait && !_isOnClickAfterWait) || !_autoPlay || _currentContentType == StoryContent.ContentType.Branch)
		{
			return;
		}
		WMTimer.Cancel(_autoTimer);
		_autoTimer = WMTimer.Delay(_autoSpeedTime, () =>
		{
			if (!ContentAudio.isPlaying && !_bgmFadeOut)
			{
				OnClickClose();
			}
			else
			{
				StartCoroutine(WaitContent());
			}
		});
	}

	private IEnumerator WaitContent()
	{
		while (ContentAudio.isPlaying)
		{
			yield return new WaitForEndOfFrame();
		}
		while (_bgmFadeOut)
		{
			yield return new WaitForEndOfFrame();
		}
		OnClickClose();
	}

	public void OnClickSkip()
	{
		HideAutoSpeedMenue();
		if (_isVideoPlaying)
		{
			videoPlayer.Pause();
			GameAudioManger.Inst.PlayAudioByName("avg_mp4sound_Pause");
			Synopsis.GetDialog(DontNeedPostProcess.transform, "Synopsis_OnlyStory").Show_OnlySkipMV(() =>
			{
				OnClickClose();
			}, () =>
			{
				videoPlayer.Play();
				GameAudioManger.Inst.PlayAudioByName("avg_mp4sound_Resume");
			});
		}
		else if (storyType == 0)
		{
			Synopsis.GetDialog(DontNeedPostProcess.transform, "Synopsis_OnlyStory").Show_OnlyStory(() =>
			{
				_isSkip = true;
				Clear();
			});
		}
		else
		{
			Synopsis.GetDialog(DontNeedPostProcess.transform, "Synopsis").Show(storyLineID, storyType, mapName, _data.ScriptId, _data.StoryTableName, () =>
			{
				_isSkip = true;
				Clear();
			}, _mapId);
		}
	}

	public void OnClickAuto()
	{
		_autoPlay = !_autoPlay;
		HideAutoSpeedMenue();
		string name = ((!_autoPlay) ? _autoSpriteName : _manualSpriteName);
		ChangeAutoPlayBtnImage(name);
		if (_autoPlay && !_isWriting && tweener == null)
		{
			OnAutoPlay();
		}
		if (!_autoPlay)
		{
			_tweenrSpeed = 1f;
			SetTweenerSpeed();
			_autoSpeedTime = 2f;
			WMTimer.Cancel(_autoTimer);
		}
		ChangeHideBtnImage();
		if ((object)AutoPlayEffect != null)
		{
			AutoPlayEffect.SetActive(_autoPlay);
		}
	}

	private void SetTweenerSpeed()
	{
		if (tweener != null)
		{
			tweener.timeScale = _tweenrSpeed;
		}
		if (TypeWriterTweenr != null)
		{
			TypeWriterTweenr.timeScale = _tweenrSpeed;
		}
	}

	private void ChangeAutoPlayBtnImage(string name)
	{
		AutoPlayBtnText.text = name;
		AutoPlayBtn.SetActive(value: true);
	}

	private void ChangeHideBtnImage()
	{
		Color color = new Color(HideBtn.color.r, HideBtn.color.g, HideBtn.color.b, (!_autoPlay) ? 1f : 0.5f);
		HideBtn.color = color;
	}

	public void OnClickHideUI()
	{
		if (!_autoPlay && (_currentContentType != StoryContent.ContentType.Normal || _talkerInFinished))
		{
			_hideUI = true;
			if (_currentContentType == StoryContent.ContentType.Branch)
			{
				BranchDialog.SetActive(value: false);
				StoryTextParent.SetActive(value: false);
			}
			else if (!string.IsNullOrEmpty(_currentContent.content))
			{
				StoryTextParent.SetActive(value: false);
			}
			HideAutoSpeedMenue();
			HideBtn.gameObject.SetActive(value: false);
			ReviewBtn.SetActive(value: false);
			Buttons.SetActive(value: false);
		}
	}

	private void ShowUI()
	{
		if (_currentContentType == StoryContent.ContentType.Branch)
		{
			BranchDialog.SetActive(value: true);
		}
		CheckNeedShowStoryTextParent();
		HideBtn.gameObject.SetActive(value: true);
		ReviewBtn.SetActive(value: true);
		Buttons.SetActive(value: true);
		_hideUI = false;
	}

	private void CheckNeedShowStoryTextParent()
	{
		if (_currentContentType == StoryContent.ContentType.Branch)
		{
			StoryTextParent.SetActive(value: true);
		}
		else if (!string.IsNullOrEmpty(_currentContent.content) && !_currentContent.isNotTalk && _currentContentType != StoryContent.ContentType.TextAside && _currentContentType != StoryContent.ContentType.TypeWriter1 && _currentContentType != StoryContent.ContentType.TypeWriter2 && _currentContentType != StoryContent.ContentType.TextCenter)
		{
			StoryTextParent.SetActive(value: true);
		}
	}

	private void BgMove()
	{
		_cameraVirtualMoving = true;
		Vector2 bgPosAfterMove = _currentContent.bgPosAfterMove;
		_bgMoveTween = BG.transform.DOLocalMove(bgPosAfterMove, _currentContent.bgMoveDuration).OnComplete(() =>
		{
			_cameraVirtualMoving = false;
		}).SetEase(_currentContent.bgEase);
		bgEffectAnchor.transform.DOLocalMove(bgPosAfterMove, _currentContent.bgMoveDuration).SetEase(_currentContent.bgEase);
	}

	private void BG_MoveAndScaleEnd()
	{
		if (_bgMoveTween != null)
		{
			_bgMoveTween.Kill();
			BG.transform.localPosition = _currentContent.bgPosAfterMove;
			bgEffectAnchor.localPosition = _currentContent.bgPosAfterMove;
			_cameraVirtualMoving = false;
			_bgMoveTween = null;
		}
		if (_bgScaleTween != null)
		{
			_bgMoveWhenScaleTween.Kill();
			_cameraVirtualMoving = false;
			BG.transform.localScale = _currentContent.bgScaleEnd * Vector3.one;
			BG.transform.localPosition = _currentContent.bgPosAfterMove;
			bgEffectAnchor.localScale = _currentContent.bgScaleEnd * Vector3.one;
			bgEffectAnchor.localPosition = _currentContent.bgPosAfterMove;
			_bgScaleTween = null;
		}
	}

	private void BgScale()
	{
		_cameraVirtualMoving = true;
		float bgScaleEnd = _currentContent.bgScaleEnd;
		_bgScaleTween = BG.transform.DOScale(bgScaleEnd, _currentContent.bgScaleDuration).OnComplete(() =>
		{
			_cameraVirtualMoving = false;
		}).SetEase(_currentContent.bgEase);
		Vector2 bgPosAfterMove = _currentContent.bgPosAfterMove;
		_bgMoveWhenScaleTween = BG.transform.DOLocalMove(bgPosAfterMove, _currentContent.bgScaleDuration).SetEase(_currentContent.bgEase);
		bgEffectAnchor.DOScale(bgScaleEnd, _currentContent.bgScaleDuration).SetEase(_currentContent.bgEase);
		bgEffectAnchor.DOLocalMove(bgPosAfterMove, _currentContent.bgScaleDuration).SetEase(_currentContent.bgEase);
	}

	private void TransitionFinished(CallbackVoid onFinish, bool hideTransfer)
	{
		_inTransition = false;
		onFinish?.Invoke();
		if (hideTransfer)
		{
			HideTransfer();
		}
	}

	private void ShowTransferInAnim(StoryContent content, CallbackVoid onFinish)
	{
		_inTransition = true;
		float num = ((!(content.transferIn == "0")) ? float.Parse(content.transferInParam) : 0f);
		if (content.bgMove && !content.bgScale)
		{
			BgMove();
		}
		if (content.bgScale)
		{
			BgScale();
		}
		HideTransfer();
		string transferIn = content.transferIn;
		switch (transferIn)
		{
		case "0":
			TransitionFinished(onFinish, hideTransfer: true);
			break;
		case "1":
			if (_fadeinTween != null)
			{
				_fadeinTween.Kill();
			}
			TransferImage.color = Color.black;
			TransferCanvasGroup.alpha = 1f;
			TransferImage.gameObject.SetActive(value: true);
			_fadeinTween = TransferCanvasGroup.DOFade(0f, num).OnComplete(() =>
			{
				TransitionFinished(onFinish, hideTransfer: true);
			});
			break;
		case "2":
			TransferImage.color = Color.white;
			TransferCanvasGroup.alpha = 1f;
			TransferImage.gameObject.SetActive(value: true);
			TransferCanvasGroup.DOFade(0f, num).OnComplete(() =>
			{
				TransitionFinished(onFinish, hideTransfer: true);
			});
			break;
		case "3":
			StoryTextParent.SetActive(value: false);
			meshTransition.Play(isTransferIn: true, num, () =>
			{
				TransitionFinished(onFinish, hideTransfer: true);
			});
			break;
		case "4":
		{
			StoryTextParent.SetActive(value: false);
			Transform tunnelTs = Common.AddChild(transferInAnchor, "Effect/UIEffect/ui_effect_tunnel");
			float originTimeScale = WMAntiCheat.timeScale;
			WMAntiCheat.timeScale = 1.8f / num;
			WMTimer.Delay(1.8f, () =>
			{
				WMAntiCheat.timeScale = originTimeScale;
				TransitionFinished(onFinish, hideTransfer: true);
				UnityEngine.Object.Destroy(tunnelTs.gameObject);
			});
			break;
		}
		default:
			Debug.LogError("配置错误,没有这个入场形式,id:" + content.transferIn + " sortId: " + content.sortId);
			WMTimer.Delay(num, () =>
			{
				TransitionFinished(onFinish, hideTransfer: true);
			});
			break;
		}
	}

	private void ShowTransferOutAnim(StoryContent content, CallbackVoid onFinish)
	{
		_inTransition = true;
		StoryTextParent.SetActive(value: false);
		float num = float.Parse(content.transferOutParam);
		bool flag = content.bGMFadeOutType == StoryContent.BGMFadeOutType.WithBG;
		string transferOut = content.transferOut;
		switch (transferOut)
		{
		case "0":
			TransitionFinished(onFinish, hideTransfer: false);
			break;
		case "1":
			TransferImage.color = Color.black;
			TransferCanvasGroup.alpha = 0f;
			TransferImage.gameObject.SetActive(value: true);
			if (flag)
			{
				float num5 = float.Parse(_currentContent.bgmOutTime);
				bool isFinish3 = false;
				TransferCanvasGroup.DOFade(1f, num).OnComplete(() =>
				{
					if (!isFinish3)
					{
						isFinish3 = true;
					}
					else
					{
						TransitionFinished(onFinish, hideTransfer: false);
					}
				});
				StartCoroutine(BgmFadeOutAVG(_currentContent.bgMusic, float.Parse(_currentContent.bgmOutTime), () =>
				{
					if (!isFinish3)
					{
						isFinish3 = true;
					}
					else
					{
						TransitionFinished(onFinish, hideTransfer: false);
					}
				}));
			}
			else
			{
				TransferCanvasGroup.DOFade(1f, num).OnComplete(() =>
				{
					TransitionFinished(onFinish, hideTransfer: false);
				});
			}
			break;
		case "2":
			TransferImage.color = Color.white;
			TransferCanvasGroup.alpha = 0f;
			TransferImage.gameObject.SetActive(value: true);
			if (flag)
			{
				float num6 = float.Parse(_currentContent.bgmOutTime);
				bool isFinish4 = false;
				TransferCanvasGroup.DOFade(1f, num).OnComplete(() =>
				{
					if (!isFinish4)
					{
						isFinish4 = true;
					}
					else
					{
						TransitionFinished(onFinish, hideTransfer: false);
					}
				});
				StartCoroutine(BgmFadeOutAVG(_currentContent.bgMusic, float.Parse(_currentContent.bgmOutTime), () =>
				{
					if (!isFinish4)
					{
						isFinish4 = true;
					}
					else
					{
						TransitionFinished(onFinish, hideTransfer: false);
					}
				}));
			}
			else
			{
				TransferCanvasGroup.DOFade(1f, num).OnComplete(() =>
				{
					TransitionFinished(onFinish, hideTransfer: false);
				});
			}
			break;
		case "3":
			if (flag)
			{
				float num4 = float.Parse(_currentContent.bgmOutTime);
				bool isFinish2 = false;
				meshTransition.Play(isTransferIn: false, num, () =>
				{
					if (!isFinish2)
					{
						isFinish2 = true;
					}
					else
					{
						TransitionFinished(onFinish, hideTransfer: false);
					}
				});
				StartCoroutine(BgmFadeOutAVG(_currentContent.bgMusic, float.Parse(_currentContent.bgmOutTime), () =>
				{
					if (!isFinish2)
					{
						isFinish2 = true;
					}
					else
					{
						TransitionFinished(onFinish, hideTransfer: false);
					}
				}));
			}
			else
			{
				meshTransition.Play(isTransferIn: false, num, () =>
				{
					TransitionFinished(onFinish, hideTransfer: false);
				});
			}
			break;
		case "4":
		{
			_curTalker.Clear();
			for (int num2 = 0; num2 < _talkerArr.Length; num2++)
			{
				if (_talkerArr[num2].gameObject.activeSelf)
				{
					_curTalker.Add(_talkerArr[num2].gameObject);
				}
			}
			if (flag)
			{
				float num3 = float.Parse(_currentContent.bgmOutTime);
				bool isFinish = false;
				ghostTransition.Play(num, _curTalker, () =>
				{
					if (!isFinish)
					{
						isFinish = true;
					}
					else
					{
						TransitionFinished(onFinish, hideTransfer: false);
					}
				});
				StartCoroutine(BgmFadeOutAVG(_currentContent.bgMusic, float.Parse(_currentContent.bgmOutTime), () =>
				{
					if (!isFinish)
					{
						isFinish = true;
					}
					else
					{
						TransitionFinished(onFinish, hideTransfer: false);
					}
				}));
			}
			else
			{
				ghostTransition.Play(num, _curTalker, () =>
				{
					TransitionFinished(onFinish, hideTransfer: false);
				});
			}
			break;
		}
		case "5":
		{
			StoryTextParent.SetActive(value: false);
			Transform tunnelTs = Common.AddChild(transferInAnchor, "Effect/UIEffect/ui_effect_tunnel");
			float originTimeScale = WMAntiCheat.timeScale;
			WMAntiCheat.timeScale = 1.8f / num;
			WMTimer.Delay(1.8f, () =>
			{
				WMAntiCheat.timeScale = originTimeScale;
				TransitionFinished(onFinish, hideTransfer: false);
				UnityEngine.Object.Destroy(tunnelTs.gameObject);
			});
			break;
		}
		default:
			Debug.LogError("配置错误,没有这个出场形式,id:" + content.transferIn + " sortId: " + content.sortId);
			TransitionFinished(onFinish, hideTransfer: false);
			break;
		}
	}

	private void HideTransfer()
	{
		TransferImage.gameObject.SetActive(value: false);
		meshTransition.gameObject.SetActive(value: false);
		ghostTransition.gameObject.SetActive(value: false);
	}

	private void PlayBGM(string name)
	{
		string text = name.Replace(".mp3", string.Empty);
		text = text.Replace("Story", "story");
		GameAudioManger.Inst.PlayBGM(text);
	}

	private void PlayStoryBGM(string bgAction, string bgMusic)
	{
		string text = bgMusic.Replace(".mp3", string.Empty);
		text = text.Replace("Story", "story");
		GameAudioManger.Inst.PlayStoryMusicEventByAction(bgAction, text);
	}

	private void StopStoryBGM(string bgMusic, float bgm_out_time)
	{
		string text = bgMusic.Replace(".mp3", string.Empty);
		text = text.Replace("Story", "story");
		GameAudioManger.Inst.StopStoryMusic(bgMusic, bgm_out_time);
	}

	private void PlayEffectAudio(string seAction, string effectAudio)
	{
		string text = effectAudio.Replace(".mp3", string.Empty);
		GameAudioManger.Inst.PlayStorySound(seAction, effectAudio);
	}

	private void PlayContentAudio(string name)
	{
		string text = name.Replace(".mp3", string.Empty);
		GameAudioManger.Inst.PlayAudioByName(text + "_Play");
	}

	private void Shake()
	{
		StartCoroutine(YieldShake());
	}

	private IEnumerator YieldShake()
	{
		for (int i = 0; i < 10; i++)
		{
			_tempPos.x = UnityEngine.Random.Range(_xRange * -1f, _xRange);
			_tempPos.y = UnityEngine.Random.Range(_yRange * -1f, _yRange);
			_shakeAnchor.localPosition = _tempPos;
			yield return new WaitForEndOfFrame();
		}
		_shakeAnchor.localPosition = Vector3.zero;
	}

	public void OnClick()
	{
		if (_inTransition || _autoPlay)
		{
			return;
		}
		HideAutoSpeedMenue();
		if (_hideUI)
		{
			ShowUI();
		}
		else if (_isWriting)
		{
			ShowAllTypeWriterContent();
		}
		else if (!_isType7Writing && _talkerOutFinished && _talkerInFinished && !_talkerMoving && !_talkerShaking && !_isWaitForShowTalk && _currentContentType != StoryContent.ContentType.Branch && (!_currentContent.isAutoWait || _isOnClickAfterWait) && !_bgmFadeOut && !_isVideoPlaying)
		{
			GameAudioManger.Inst.PlayUIAudioByName("g_ui_tag_Play");
			if (_storyContentTween != null && _storyContentTween.IsPlaying())
			{
				_storyContentTween.Kill();
				StoryText.text = _pageText;
			}
			else
			{
				OnClickClose();
			}
		}
	}

	private IEnumerator BgmFadeOut(float outTime, CallbackVoid callback)
	{
		float subCount = BGMAudio.volume / 20f;
		while (BGMAudio.volume > 0f)
		{
			BGMAudio.volume -= subCount;
			yield return new WaitForSeconds(1f);
		}
		callback?.Invoke();
	}

	private IEnumerator BgmFadeOutAVG(string eventName, float outTime, CallbackVoid callback)
	{
		if (_currentContent.bgAction == "stop")
		{
			StopStoryBGM(eventName, outTime);
			if (_currentContent.bGMFadeOutType == StoryContent.BGMFadeOutType.Last)
			{
				yield return new WaitForSeconds(0f);
			}
			else
			{
				yield return new WaitForSeconds(outTime);
			}
		}
		callback?.Invoke();
	}

	private void OnClickClose()
	{
		if (_currentContent.bGMFadeOutType == StoryContent.BGMFadeOutType.Last)
		{
			_bgmFadeOut = true;
			StartCoroutine(BgmFadeOutAVG(_currentContent.bgMusic, float.Parse(_currentContent.bgmOutTime), () =>
			{
				_bgmFadeOut = false;
				OnClickContinue();
			}));
		}
		else
		{
			OnClickContinue();
		}
	}

	private void OnClickContinue()
	{
		_isOnClickAfterWait = false;
		if (_contentStrQueue.Count == 0)
		{
			if (_nextContentId == "-1")
			{
				ShowTransferOutAnim(_currentContent, Clear);
				return;
			}
			TalkerOutProcess(() =>
			{
				StoryContent content = _currentContent;
				ShowTransferOutAnim(content, () =>
				{
					if (!string.IsNullOrEmpty(_currentContent.content))
					{
						CheckNeedShowStoryTextParent();
					}
					PrepareNextContent(() =>
					{
						PrepareNextRes(() =>
						{
							ShowTransferInAnim(_currentContent, ShowContentText);
						});
					});
				});
			});
		}
		else if (_currentContentType == StoryContent.ContentType.TypeWriter1)
		{
			StartTypeWriter1();
		}
		else
		{
			ShowText();
		}
	}

	public static bool GetLastIsSkip()
	{
		return lastIsSkip;
	}

	public static bool GetLastAutoPlay()
	{
		return lastAutoPlay;
	}

	public void ForceClear()
	{
		_onStoryFinish = null;
		Clear();
	}

	private void BGMFadeoutFirst()
	{
		if (_currentContent.bgAction == "stop" && _currentContent.bGMFadeOutType == StoryContent.BGMFadeOutType.First)
		{
			StopStoryBGM(_currentContent.bgMusic, float.Parse(_currentContent.bgmOutTime));
		}
	}

	private void Clear()
	{
		RevertNormalAnchor();
		UIRootCtrl.inst.ShowUIPanel();
		UIRootCtrl.inst.canvas_top.worldCamera = UIRootCtrl.inst.uiCamera;
		if (BattleEventSystem.Inst != null)
		{
			BattleEventSystem.Inst.DispatchEvent(93, null);
		}
		if (_data != null && _data.ScriptId == "10063")
		{
			NeteaseLog.SendTutorialMessage("3_0", "商城剧情", _startTime, 0L, TutorialStepType.Finished, TutorialType.NewMapGuide);
		}
		if (_data != null && !LocalPlayer.inst.model.new_player_guide_finish && _guideLogId.ContainsKey(_data.ScriptId) && LocalPlayer.inst.model.playerID != null)
		{
			NeteaseLog.SendTutorialMessage(_guideLogId.get_Item(_data.ScriptId), _guideLogName.get_Item(_data.ScriptId), _startTime, RpcClient.inst.ServerTime, TutorialStepType.Finished, TutorialType.NewMapGuide, needSkipAndAuto: true, _isSkip, _autoPlay);
		}
		TalkerNameL.transform.localPosition = _leftNameTextPostion;
		lastIsSkip = _isSkip;
		lastAutoPlay = _autoPlay;
		_isSkip = false;
		if (OnStoryEnd != null)
		{
			OnStoryEnd();
		}
		CanvasSelf.DOFade(1f, 0.1f);
		_isActive = false;
		_data = null;
		_isWaitForShowTalk = false;
		_nextContentId = "0";
		_contentStrQueue.Clear();
		OnClickCloseReview();
		HideAutoSpeedMenue();
		_autoSpeedTime = 2f;
		WMTimer.Cancel(_autoTimer);
		_autoTimer = null;
		_autoPlay = false;
		_autoContinue = null;
		_talkerName.Clear();
		_talkText.Clear();
		ReviewGroup.transform.DestroyAllChildren();
		gameObject.SetActive(value: false);
		StoryText.alignment = TextAlignmentOptions.TopLeft;
		StoryText.text = string.Empty;
		StoryText.gameObject.SetActive(value: true);
		IsNotTalk.text = string.Empty;
		IsNotTalk.gameObject.SetActive(value: false);
		HideAllTalkerRightNow();
		for (int i = 0; i < _talkerArr.Length; i++)
		{
			_talkerArr[i].gameObject.SetActive(value: false);
		}
		HideText();
		ChangeAutoPlayBtnImage(_autoSpriteName);
		TransferImage.gameObject.SetActive(value: false);
		ghostTransition.gameObject.SetActive(value: false);
		meshTransition.gameObject.SetActive(value: false);
		BG.gameObject.SetActive(value: false);
		_currentBGM = string.Empty;
		BGMAudio.Stop();
		AkSoundEngine.PostEvent("avg_Stop", GameObject.Find("BattleSoundEffectPlayer"));
		GameAudioManger.Inst.StopBGM();
		GameAudioManger.Inst.ClearStoryAll();
		_bgmVolume = -1f;
		_bgmFadeOut = false;
		EffectAudio.Stop();
		ContentAudio.Stop();
		StopAllCoroutines();
		if (_onStoryFinish != null)
		{
			_onStoryFinish();
		}
		_onStoryFinish = null;
		if (BaseBattleScene.IsInBattle)
		{
			BaseBattleScene.inst.GameBattleAudioManger.PlayBGM();
		}
		else if (!string.IsNullOrEmpty(ChapterStoryLineSceneCtrl._curChapterMusic))
		{
			GameAudioManger.Inst.PlayBGM(ChapterStoryLineSceneCtrl._curChapterMusic);
		}
		_paletteCtrl.Close();
		if (_vignette != null)
		{
			_vignette.enabled.value = false;
		}
		RemoveTextureRef();
		RemoveAudioRef();
		_selectBranch.Clear();
		_tempCanvasGO.SetActive(value: false);
		_post.enabled = false;
		if (_fadeinTween != null)
		{
			_fadeinTween.Kill();
			_fadeinTween = null;
		}
		if (_bgMoveTween != null)
		{
			_bgMoveTween.Kill();
			_bgMoveTween = null;
		}
		if (_bgScaleTween != null)
		{
			_bgScaleTween.Kill();
			_bgScaleTween = null;
		}
		if (_bgMoveWhenScaleTween != null)
		{
			_bgMoveWhenScaleTween.Kill();
			_bgMoveWhenScaleTween = null;
		}
		Mask.SetActive(value: false);
		Common.ClearChilds(bgEffectAnchor);
		_bgEffect = null;
		if (_isVideoPlaying)
		{
			HideVideo();
		}
		WMTimer.Cancel(_delayForShowTalk);
		Debug.Log("AVG EXIT");
	}

	private void RemoveTextureRef()
	{
		BG.texture = null;
		LeftTalkerImage.texture = null;
		MidTalkerImage.texture = null;
		RightTalkerImage.texture = null;
	}

	private void RemoveAudioRef()
	{
		BGMAudio.clip = null;
		EffectAudio.clip = null;
		ContentAudio.clip = null;
		_audioClipDic.Clear();
	}

	public void OnClickReview()
	{
		isBeforeAuto = _autoPlay;
		HideAutoSpeedMenue();
		WMTimer.Delay(0.2f, () =>
		{
			EffectUtils.ShowBlurEffect(ReviewPanel.gameObject, ReviewPanel, () =>
			{
				if (_autoPlay)
				{
					OnClickAuto();
				}
			});
			for (int num = 0; num < _talkerName.Count; num++)
			{
				StoryReviewItemCtrl storyReviewItemCtrl = StoryReviewItemCtrl.Show(ReviewGroup);
				storyReviewItemCtrl.Init(_talkerName.get_Item(num), _talkText.get_Item(num));
				if (num == _talkerName.Count - 1)
				{
					storyReviewItemCtrl.ShowTarget();
				}
			}
		});
	}

	public void OnClickCloseReview()
	{
		if (isBeforeAuto)
		{
			OnClickAuto();
		}
		ReviewPanel.gameObject.SetActive(value: false);
		ReviewGroup.transform.DestroyAllChildren();
	}

	private void InitVignette()
	{
		PostProcessVolume component = UIRootCtrl.inst.uiCamera.GetComponent<PostProcessVolume>();
		_vignette = component.profile.GetSetting<Vignette>();
		if (_vignette == null)
		{
			_vignette = component.profile.AddSettings<Vignette>();
		}
		_vignette.enabled.value = false;
		_vignette.intensity.overrideState = true;
		_vignette.intensity.value = 0.5f;
		_vignette.smoothness.overrideState = true;
		_vignette.smoothness.value = 1f;
	}

	private void InitSkinPosModifyUI()
	{
		btnSkinPosModify.SetActive(TestSettingBase.isOpen);
	}

	public void OnClickLeft()
	{
		OnClickModifyPosAndScale(0, "talk_pos_left", "talk_scale_left");
	}

	public void OnClickRight()
	{
		OnClickModifyPosAndScale(1, "talk_pos_right", "talk_scale_right");
	}

	public void OnClickMid()
	{
		OnClickModifyPosAndScale(2, "talk_pos_middle", "talk_scale_middle");
	}

	public void OnClickModifyPosAndScale(int index, string posStr, string scaleStr)
	{
		int num = -1;
		for (int i = 0; i < _currentContent.talkerPos.Length; i++)
		{
			if (index == _currentContent.talkerPos[i])
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			AlertManager.ShowMini("此位置上没有立绘");
			return;
		}
		string key = _currentContent.talkerImage[num];
		RectTransform component = _talkerArr[index].GetComponent<RectTransform>();
		if (GameCtrl.IsTestModel())
		{
			TestSettingBase testSettingBase = Activator.CreateInstance(Type.GetType("SkinPosAndScaleModify")) as TestSettingBase;
			testSettingBase.Show(DontNeedPostProcess.transform, component, component, key, posStr, scaleStr);
		}
	}

	public void OnClickJump(string id)
	{
		_nextContentId = id;
		OnClickClose();
		ReloadBg(FindLastNotEmptyBG(id));
	}

	private string FindLastNotEmptyBG(string curId)
	{
		if (safeCount++ > 1000)
		{
			Debug.LogError("死循环");
			return string.Empty;
		}
		StoryContent storyContent = _data.StoryContentDic.get_Item(curId);
		if (storyContent == null)
		{
			return string.Empty;
		}
		string bgImage = storyContent.bgImage;
		if (!string.IsNullOrEmpty(bgImage))
		{
			return bgImage;
		}
		Dictionary<string, StoryContent> storyContentDic = _data.StoryContentDic;
		foreach (KeyValuePair<string, StoryContent> item in storyContentDic)
		{
			if (item.Value.nextId == curId)
			{
				return FindLastNotEmptyBG(item.Value.sortId);
			}
		}
		return string.Empty;
	}

	private void ReloadBg(string bgName)
	{
		if (_cameraVirtualMoving)
		{
			BG_MoveAndScaleEnd();
		}
		_bgRectTransform.anchoredPosition3D = _currentContent.bgPosBeforeMove;
		_bgRectTransform.localScale = _currentContent.bgScaleOrigin * Vector3.one;
		if (!string.IsNullOrEmpty(bgName))
		{
			_curNormalBgImage = bgName;
			BG.color = Color.white;
			WMResourcesHelper.LoadTextureToRawImage(BG, "Textures/StoryDialog/BG/" + _curNormalBgImage + ".jpg", (Texture tex) =>
			{
				SetBGSafeSize();
			});
		}
	}

	private void RecordNormalAnchorInfo()
	{
		_normalTs = NormalDialog.transform;
		_normalOriginSiblingIndex = _normalTs.GetSiblingIndex();
		_normalOldParent = _normalTs.parent;
	}

	public void MoveNormalAnchorToDontPost()
	{
		_normalTs.SetParent(DontNeedPostProcess.transform);
		_normalTs.SetAsFirstSibling();
	}

	public void RevertNormalAnchor()
	{
		if (gameObject.activeInHierarchy)
		{
			_normalTs.SetParent(_normalOldParent);
			_normalTs.SetSiblingIndex(_normalOriginSiblingIndex);
		}
	}
}
