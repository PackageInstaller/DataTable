using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIGirl : UIBaseWindow
{
	protected class UIB_UIGirl
	{
		public ExCanvas roleParent { get; protected set; }

		public GameObject topLeftBack { get; protected set; }

		public ExButton btn_Story { get; protected set; }

		public ExButton btn_Memary { get; protected set; }

		public ExButton btn_Skin { get; protected set; }

		public ExButton btn_Gift { get; protected set; }

		public ExButton btn_Record { get; protected set; }

		public GameObject commonSoulHead { get; protected set; }

		public ExLoopHorizontalScrollRect soulList { get; protected set; }

		public ExImage favorability_Bar { get; protected set; }

		public ExImage favorabilityBg { get; protected set; }

		public ExText lv_Num { get; protected set; }

		public ExText lv_Desc { get; protected set; }

		public ExText favorability_Num { get; protected set; }

		public ExText soulName { get; protected set; }

		public GameObject BGSetting { get; protected set; }

		public ExButton btn_Bg { get; protected set; }

		public RectTransform bG { get; protected set; }

		public GameObject gift { get; protected set; }

		public GameObject clothes { get; protected set; }

		public ExButton btn_SoulList { get; protected set; }

		public GameObject girlSoulList { get; protected set; }

		public DynamicRedDotComponent dynamicRedDot_Story { get; protected set; }

		public DynamicRedDotComponent dynamicRedDot_Memory { get; protected set; }

		public GameObject uniAnimQuestionList { get; protected set; }

		public ExButton button_Question { get; protected set; }

		public ExButton btn_Dating { get; protected set; }

		public GameObject tips { get; protected set; }

		public ExText tipsText { get; protected set; }

		public ExToggleGroup soulListContent { get; protected set; }

		public GameObject panel_Hide { get; protected set; }

		public GameObject panel_Show { get; protected set; }

		public ExButton button_HideUI { get; protected set; }

		public ExToggle uniAnimDragScaleToggle { get; protected set; }

		public GameObject panel_NormalState { get; protected set; }

		public GameObject panel_ScaleState { get; protected set; }

		public ExButton button_Selections { get; protected set; }

		public ExButtonBack button_Show { get; protected set; }

		public ExButtonBack button_Save { get; protected set; }

		public ExButton button_Reset { get; protected set; }

		public GameObject uniAnimTimer { get; protected set; }

		public ExButton btn_SMS { get; protected set; }

		public DynamicRedDotComponent dynamicRedDot_Dating { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExCanvas>("roleParent", out var value);
			roleParent = value;
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value2);
			topLeftBack = value2;
			__binding.TryGetVariableValue<ExButton>("btn_Story", out var value3);
			btn_Story = value3;
			__binding.TryGetVariableValue<ExButton>("btn_Memary", out var value4);
			btn_Memary = value4;
			__binding.TryGetVariableValue<ExButton>("btn_Skin", out var value5);
			btn_Skin = value5;
			__binding.TryGetVariableValue<ExButton>("btn_Gift", out var value6);
			btn_Gift = value6;
			__binding.TryGetVariableValue<ExButton>("btn_Record", out var value7);
			btn_Record = value7;
			__binding.TryGetVariableValue<GameObject>("commonSoulHead", out var value8);
			commonSoulHead = value8;
			__binding.TryGetVariableValue<ExLoopHorizontalScrollRect>("soulList", out var value9);
			soulList = value9;
			__binding.TryGetVariableValue<ExImage>("favorability_Bar", out var value10);
			favorability_Bar = value10;
			__binding.TryGetVariableValue<ExImage>("favorabilityBg", out var value11);
			favorabilityBg = value11;
			__binding.TryGetVariableValue<ExText>("lv_Num", out var value12);
			lv_Num = value12;
			__binding.TryGetVariableValue<ExText>("lv_Desc", out var value13);
			lv_Desc = value13;
			__binding.TryGetVariableValue<ExText>("favorability_Num", out var value14);
			favorability_Num = value14;
			__binding.TryGetVariableValue<ExText>("soulName", out var value15);
			soulName = value15;
			__binding.TryGetVariableValue<GameObject>("BGSetting", out var value16);
			BGSetting = value16;
			__binding.TryGetVariableValue<ExButton>("btn_Bg", out var value17);
			btn_Bg = value17;
			__binding.TryGetVariableValue<RectTransform>("bG", out var value18);
			bG = value18;
			__binding.TryGetVariableValue<GameObject>("gift", out var value19);
			gift = value19;
			__binding.TryGetVariableValue<GameObject>("clothes", out var value20);
			clothes = value20;
			__binding.TryGetVariableValue<ExButton>("btn_SoulList", out var value21);
			btn_SoulList = value21;
			__binding.TryGetVariableValue<GameObject>("girlSoulList", out var value22);
			girlSoulList = value22;
			__binding.TryGetVariableValue<DynamicRedDotComponent>("dynamicRedDot_Story", out var value23);
			dynamicRedDot_Story = value23;
			__binding.TryGetVariableValue<DynamicRedDotComponent>("dynamicRedDot_Memory", out var value24);
			dynamicRedDot_Memory = value24;
			__binding.TryGetVariableValue<GameObject>("uniAnimQuestionList", out var value25);
			uniAnimQuestionList = value25;
			__binding.TryGetVariableValue<ExButton>("button_Question", out var value26);
			button_Question = value26;
			__binding.TryGetVariableValue<ExButton>("btn_Dating", out var value27);
			btn_Dating = value27;
			__binding.TryGetVariableValue<GameObject>("tips", out var value28);
			tips = value28;
			__binding.TryGetVariableValue<ExText>("tipsText", out var value29);
			tipsText = value29;
			__binding.TryGetVariableValue<ExToggleGroup>("soulListContent", out var value30);
			soulListContent = value30;
			__binding.TryGetVariableValue<GameObject>("panel_Hide", out var value31);
			panel_Hide = value31;
			__binding.TryGetVariableValue<GameObject>("panel_Show", out var value32);
			panel_Show = value32;
			__binding.TryGetVariableValue<ExButton>("button_HideUI", out var value33);
			button_HideUI = value33;
			__binding.TryGetVariableValue<ExToggle>("uniAnimDragScaleToggle", out var value34);
			uniAnimDragScaleToggle = value34;
			__binding.TryGetVariableValue<GameObject>("panel_NormalState", out var value35);
			panel_NormalState = value35;
			__binding.TryGetVariableValue<GameObject>("panel_ScaleState", out var value36);
			panel_ScaleState = value36;
			__binding.TryGetVariableValue<ExButton>("button_Selections", out var value37);
			button_Selections = value37;
			__binding.TryGetVariableValue<ExButtonBack>("button_Show", out var value38);
			button_Show = value38;
			__binding.TryGetVariableValue<ExButtonBack>("button_Save", out var value39);
			button_Save = value39;
			__binding.TryGetVariableValue<ExButton>("button_Reset", out var value40);
			button_Reset = value40;
			__binding.TryGetVariableValue<GameObject>("uniAnimTimer", out var value41);
			uniAnimTimer = value41;
			__binding.TryGetVariableValue<ExButton>("btn_SMS", out var value42);
			btn_SMS = value42;
			__binding.TryGetVariableValue<DynamicRedDotComponent>("dynamicRedDot_Dating", out var value43);
			dynamicRedDot_Dating = value43;
		}
	}

	private static readonly UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIGirl",
		layer = EUILayer.Normal,
		isFullScreen = true
	};

	private LoopScrollAdapter<UIN_CommonSoulHead> _loopSoulList;

	private UIEntityViewHelper _entityHelper;

	private UIN_GirlBgSetting _girlBgSetting;

	private UIN_GirlGift _girlGift;

	private UIN_GirlSoulList _girlSoulList;

	private UIN_UnianimQuestion _uniAnimQuestion;

	private UIN_UniAnimTimer _uniAnimTimer;

	private UIBigBGAssetController _bgAsset;

	private readonly List<SoulData> _soulData = new List<SoulData>();

	private SoulData _curSoul;

	private (int, int) _curSoulFavorLv;

	private int _curUniAnim;

	private int _uniAnimLoadVersion;

	private int _uiPausedUniAnim;

	private bool _uniAnimDragScale;

	private int _previewSkinId;

	private int _uniAnimResId;

	private int _tipsVersion;

	private bool _showGirlPanel;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIGirl ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIGirl();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		_loopSoulList = InitLoopScroll<UIN_CommonSoulHead>(ui.soulList, OnSoulChanged);
		_loopSoulList.InitSelector(UnitSelectType.ByExToggle, OnSoulSelected);
		_girlGift = InitChildNode<UIN_GirlGift>(ui.gift);
		_girlSoulList = InitChildNode<UIN_GirlSoulList>(ui.girlSoulList);
		_girlBgSetting = InitChildNode<UIN_GirlBgSetting>(ui.BGSetting);
		_uniAnimQuestion = InitChildNode<UIN_UnianimQuestion>(ui.uniAnimQuestionList);
		_uniAnimTimer = InitChildNode<UIN_UniAnimTimer>(ui.uniAnimTimer);
		_uniAnimQuestion.SetOpenTimerHandler(OpenUniAnimTimer);
		_bgAsset = new UIBigBGAssetController();
		HideTips();
	}

	protected override void OnShow(UIBaseData data)
	{
		_showGirlPanel = false;
		_uniAnimDragScale = false;
		ui.uniAnimDragScaleToggle.isOn = false;
		RefreshPanelNode();
		RefreshSoulInteractionButtons();
		_uniAnimTimer?.Hide();
		_uniAnimQuestion?.Hide();
		_girlGift.HideDirectly();
		_girlSoulList.HideDirectly();
		HideTips();
		ui.soulList.gameObject.SetActive(value: true);
		SoulData selectSoul = (data as UD_Soul)?.soul;
		Refresh(selectSoul);
	}

	protected override void OnHide()
	{
		ui.dynamicRedDot_Dating.RemoveSelf();
		_uniAnimLoadVersion++;
		_uiPausedUniAnim = 0;
		_girlGift.HideDirectly();
		_girlSoulList.HideDirectly();
		HideTips();
		StopCurrentUniAnimTimer();
		_uniAnimQuestion?.Hide();
		if (_curUniAnim > 0)
		{
			Singleton<UniAnimModule>.Instance.Remove(_curUniAnim);
			_curUniAnim = 0;
		}
		_entityHelper?.Put2Pool();
		_entityHelper = null;
		_previewSkinId = 0;
		RefreshSoulInteractionButtons();
		_uniAnimDragScale = false;
		_uniAnimResId = 0;
		ui.uniAnimDragScaleToggle.isOn = false;
	}

	protected override void AddUGUIListener()
	{
		ui.btn_Story.onClick.AddListener(OnBtnStory_Clicked);
		ui.btn_Memary.onClick.AddListener(OnBtnMemery_Clicked);
		ui.btn_Skin.onClick.AddListener(OnBtnSkin_Clicked);
		ui.btn_Gift.onClick.AddListener(OnBtnGift_Clicked);
		ui.btn_Record.onClick.AddListener(OnBtnRecord_Clicked);
		ui.btn_Bg.onClick.AddListener(OnBtnBg_Clicked);
		ui.btn_Dating.onClick.AddListener(OnBtnDating_Clicked);
		ui.btn_SoulList.onClick.AddListener(OnBtnSoulList_Clicked);
		ui.button_Question.onClick.AddListener(OnBtnUniAnimQuestion);
		ui.uniAnimDragScaleToggle.onValueChanged.AddListener(OnUniAnimDragScaleValueChanged);
		ui.button_HideUI.onClick.AddListener(OnBtnHide_Clicked);
		ui.button_Show.onClick.AddListener(OnBtnShow_Clicked);
		ui.button_Selections.onClick.AddListener(OnBtnSelections_Clicked);
		ui.button_Reset.onClick.AddListener(OnBtnReset_Clicked);
		ui.button_Save.onClick.AddListener(OnBtnSave_Clicked);
		ui.btn_SMS.onClick.AddListener(OnBtnSms_Clicked);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<SoulData>(MsgEventType.SoulUpdate, OnSoulUpdate);
		uiMsgDispatcher.AddListener(MsgEventType.SoulBgChanged, OnSoulBgChanged);
	}

	protected override void OnDispose()
	{
		_uniAnimLoadVersion++;
		_bgAsset.Dispose();
		_bgAsset = null;
	}

	protected override void OnOccluded()
	{
		RefreshUniAnimPauseState();
	}

	protected override void OnRevealed()
	{
		RefreshUniAnimPauseState();
		if (_curSoul != null)
		{
			Refresh(_curSoul);
		}
	}

	protected override void OnOutOfScreen(bool isOutOfScreen)
	{
		RefreshUniAnimPauseState();
	}

	private void RefreshUniAnimPauseState()
	{
		UniAnim uniAnim = Singleton<UniAnimModule>.Instance.Get(_curUniAnim);
		if (!isVisible || isHideByFullScreen)
		{
			if (uniAnim != null && !uniAnim.IsPaused)
			{
				_uiPausedUniAnim = uniAnim.guid;
				uniAnim.Pause();
			}
			return;
		}
		int uiPausedUniAnim = _uiPausedUniAnim;
		_uiPausedUniAnim = 0;
		if (uniAnim != null && uniAnim.guid == uiPausedUniAnim && uniAnim.IsPaused)
		{
			uniAnim.Resume();
		}
	}

	public override UniTask PreloadDynamicBackground()
	{
		return RefreshBG();
	}

	private void Refresh(SoulData selectSoul)
	{
		SoulModuleData soul = GameDataCenter.PlayerData.soul;
		_soulData.Clear();
		foreach (KeyValuePair<int, SoulData> soul2 in soul.GetSouls())
		{
			if (soul2.Key != TableCenter.global.RoleSoulId)
			{
				_soulData.Add(soul2.Value);
			}
		}
		_soulData.Sort(SoulModuleUtil.SortSoulList);
		int num = 0;
		if (selectSoul != null)
		{
			num = FindSoulIndexByCid(selectSoul.cid);
			if (num < 0)
			{
				num = 0;
			}
		}
		_loopSoulList.RefillCellsToIndex(_soulData.Count, num);
	}

	private void OnSoulChanged(UIN_CommonSoulHead item, int index)
	{
		item.RefreshIcon(_soulData.get_Item(index));
		item.ShowFavor(_soulData.get_Item(index).favorLv);
		item.CheckRedPoint();
	}

	private void OnSoulSelected(int index, UIN_CommonSoulHead item, bool isOn)
	{
		if (isOn && index >= 0 && index < _soulData.Count)
		{
			SoulData soulData = _soulData.get_Item(index);
			if (_curSoul != null && _curSoul.cid != soulData.cid)
			{
				_girlGift.Close();
			}
			ShowSoul(soulData);
		}
	}

	private void OnPopupSoulSelected(int soulId)
	{
		int num = FindSoulIndexByCid(soulId);
		if (num < 0)
		{
			LogGame.LogError($"UIGirl 无法在完整灵魂列表中找到 CID={soulId}，已忽略弹出列表选择。");
			return;
		}
		int singleSelectedIndex = _loopSoulList.singleSelectedIndex;
		if (singleSelectedIndex != num)
		{
			_loopSoulList.SetSelected(num, isOn: true, needNotify: true);
			_loopSoulList.SetSelected(singleSelectedIndex, isOn: false, needNotify: true);
		}
		_loopSoulList.RefreshCells();
		_loopSoulList.ScrollToCellWithinTime(num, 0.2f);
	}

	private int FindSoulIndexByCid(int soulId)
	{
		return _soulData.FindIndex((SoulData soul) => soul.cid == soulId);
	}

	private void OnGiftCompleted(UIN_GirlGift.GiftResult result)
	{
		if (_curSoul != null && _curSoul.cid == result.SoulId && isActive)
		{
			Singleton<UniAnimModule>.Instance.Get(_curUniAnim)?.OnGiveGift(result.GiftId);
		}
	}

	private void ShowSoul(SoulData soul)
	{
		if (_curSoul == null || _curSoul.cid != soul.cid)
		{
			_previewSkinId = 0;
		}
		_curSoul = soul;
		(int, int) curSoulFavorLv = _curSoulFavorLv;
		if ((curSoulFavorLv.Item1 == 0 && curSoulFavorLv.Item2 == 0) || _curSoulFavorLv.Item1 != _curSoul.cid)
		{
			_curSoulFavorLv = (_curSoul.cid, _curSoul.favorLv);
		}
		if (_curSoulFavorLv.Item2 < _curSoul.favorLv)
		{
			_curSoulFavorLv = (_curSoul.cid, _curSoul.favorLv);
			Singleton<UniAnimModule>.Instance.Get(_curUniAnim)?.OnNewMsg(4);
		}
		int num = _curSoul.skinCid;
		if (num == 0)
		{
			num = soul.cfgSoul.DefaultSkin;
		}
		ShowSkinPreview(soul.cid, num).Forget();
		int key = ((soul.favorLv <= 0) ? 1 : soul.favorLv);
		int favor = soul.favor;
		CfgSoulFavor cfgSoulFavor = TableCenter.soulFavor.Get(key);
		SetImageSprite(ui.favorabilityBg, APIUIGirl.GetFavorabilityBackground(soul.favorLv));
		ui.lv_Num.text = key.ToString();
		ui.lv_Desc.text = APIUIGirl.GetFavorStageByStyle(cfgSoulFavor.LoveUIStyle);
		ui.favorability_Num.text = $"{favor}/{cfgSoulFavor.FavorValue}";
		ui.favorability_Bar.fillAmount = (float)favor / (float)cfgSoulFavor.FavorValue;
		CheckRedPoint();
	}

	private async UniTask ShowSkinPreview(int soulId, int skinID)
	{
		if (_curSoul == null || _curSoul.cid != soulId || skinID <= 0 || skinID == _previewSkinId)
		{
			return;
		}
		int loadVersion = ++_uniAnimLoadVersion;
		_previewSkinId = skinID;
		CfgSkin cfgSkin = TableCenter.skin.Get(Singleton<SkinModule>.Instance.GetSkinIdByGender(skinID));
		RefreshSoulInteractionButtons();
		if (cfgSkin == null)
		{
			LogGame.LogError($"UIGirl皮肤配置不存在 soulId={soulId}, skinId={skinID}");
			return;
		}
		_uniAnimResId = cfgSkin.Uni2DModelGirl;
		ui.soulName.text = cfgSkin.Name;
		int uni2DModelGirl = cfgSkin.Uni2DModelGirl;
		if (_curUniAnim > 0)
		{
			StopCurrentUniAnimTimer();
			_uniAnimQuestion?.Hide();
			Singleton<UniAnimModule>.Instance.Remove(_curUniAnim);
			_curUniAnim = 0;
		}
		_uniAnimDragScale = false;
		ui.uniAnimDragScaleToggle.isOn = false;
		if (uni2DModelGirl > 0)
		{
			int formId = 0;
			bool bRestoreDragScale = false;
			float nRestoreScale = 1f;
			Vector2 rRestorePos = Vector2.zero;
			if (UniAnimFormPosPrefs.TryLoadGirl(soulId, out var skinId, out var formId2, out var scale, out var pos))
			{
				if (skinId != skinID)
				{
					UniAnimFormPosPrefs.DiscardGirl(soulId);
				}
				else if (formId2 > 0)
				{
					CfgUniAnimForm withoutError = TableCenter.uniAnimForm.GetWithoutError(formId2);
					if (withoutError != null && withoutError.Resource == uni2DModelGirl)
					{
						formId = formId2;
						nRestoreScale = scale;
						rRestorePos = pos;
						bRestoreDragScale = true;
					}
					else
					{
						UniAnimFormPosPrefs.DiscardGirl(soulId);
					}
				}
				else
				{
					nRestoreScale = scale;
					rRestorePos = pos;
					bRestoreDragScale = true;
				}
			}
			int num = await Singleton<UniAnimModule>.Instance.CreateAsync(uni2DModelGirl, cfgSkin.Id, ui.roleParent.transform, ui.roleParent.sortingLayerName, ui.roleParent.sortingOrder, isInteractive: true, formId);
			if (loadVersion != _uniAnimLoadVersion || _curSoul == null || _curSoul.cid != soulId || _previewSkinId != skinID)
			{
				if (num > 0)
				{
					Singleton<UniAnimModule>.Instance.Remove(num);
				}
				return;
			}
			_curUniAnim = num;
			UniAnim uniAnim = Singleton<UniAnimModule>.Instance.Get(_curUniAnim);
			if (uniAnim != null)
			{
				uniAnim.FormSwitchCompleted += OnUniAnimFormSwitchCompleted;
				RefreshUniAnimPauseState();
				if (bRestoreDragScale || !isVisible)
				{
					uniAnim.ApplyDragScaleSnapshot(nRestoreScale, rRestorePos);
				}
			}
		}
		else
		{
			if (_entityHelper == null)
			{
				_entityHelper = UIEntityViewHelper.NewFromPool();
			}
			_entityHelper.ShowModel(cfgSkin.UIModel_fullPath, ui.roleParent.transform);
		}
	}

	private void OnBtnStory_Clicked()
	{
		OpenUI<UINewMemory>(UD_SoulStory.Create(_curSoul));
	}

	private void OnBtnMemery_Clicked()
	{
		if (_curSoul.cfgSoul.IsSoulMemoryOpen)
		{
			OpenUI<UIGirlMemory>(UD_Soul.Create(_curSoul));
		}
		else
		{
			ShowTips(20138);
		}
	}

	private void OnBtnSkin_Clicked()
	{
		if (_curSoul != null)
		{
			_girlGift.Close();
			_girlSoulList.Close();
			OpenUI<UIGirlClothes>(UD_Soul.Create(_curSoul));
		}
	}

	private void OnBtnGift_Clicked()
	{
		if (_curSoul != null)
		{
			_girlSoulList.Close();
			_girlGift.Open(_curSoul, OnGiftCompleted, ShowTips, ShowTips);
		}
	}

	private void OnBtnSoulList_Clicked()
	{
		_girlGift.Close();
		_girlSoulList.Open(_soulData, _curSoul?.cid ?? 0, OnPopupSoulSelected);
	}

	private void OnBtnRecord_Clicked()
	{
	}

	private void OnBtnBg_Clicked()
	{
		_girlBgSetting.Show();
	}

	private void OnBtnDating_Clicked()
	{
		if (!Singleton<FunctionModule>.Instance.CheckIsOpen(10036))
		{
			ShowTips(TableCenter.functionType.Get(10036)?.LockNotice);
		}
		else if (Singleton<DatingModule>.Instance.GetDatingPlaces(_curSoul.cid).Count == 0)
		{
			NoticeModule.ShowNotice(APIUIDating.Notice_DatingPlaces);
		}
		else
		{
			OpenUI<UIDating>(UD_Dating.Create(_curSoul.cid));
		}
	}

	private void ShowTips(int noticeId)
	{
		CfgNotice cfgNotice = TableCenter.notice.Get(noticeId);
		if (cfgNotice == null)
		{
			LogGame.LogError($"UIGirl tips notice config not found, id = {noticeId}");
		}
		else
		{
			ShowTips(cfgNotice.Describe);
		}
	}

	private void ShowTips(string content)
	{
		if (string.IsNullOrEmpty(content))
		{
			HideTips();
			return;
		}
		int tipsVersion = ++_tipsVersion;
		ui.tipsText.text = content;
		ui.tips.SetActive(value: true);
		HideTipsAfterDelay(tipsVersion).Forget();
	}

	private async UniTaskVoid HideTipsAfterDelay(int tipsVersion)
	{
		await UniTask.Delay(TimeSpan.FromSeconds(1.0), ignoreTimeScale: true);
		if (tipsVersion == _tipsVersion)
		{
			ui.tips.SetActive(value: false);
		}
	}

	private void HideTips()
	{
		_tipsVersion++;
		ui.tips.SetActive(value: false);
	}

	private void OnSoulUpdate(SoulData data)
	{
		if (!isHideByFullScreen)
		{
			Refresh(_curSoul);
		}
	}

	private void OnSoulBgChanged()
	{
		RefreshBG().Forget();
	}

	private async UniTask RefreshBG()
	{
		int num = GameDataCenter.PlayerData.soulBackground;
		if (num == 0)
		{
			num = Singleton<CustomBackgroundModule>.Instance.defaultBgCid;
		}
		CfgCustomUIBG cfgCustomUIBG = TableCenter.customUIBG.Get(num);
		await _bgAsset.ReLoad(cfgCustomUIBG.Id, cfgCustomUIBG.Background_fullPath, ui.bG);
	}

	private void OnBtnUniAnimQuestion()
	{
		OpenQuestion(1);
	}

	private void OpenQuestion(int enterPos)
	{
		if (IsVowSkin() && _curUniAnim > 0 && _uniAnimQuestion != null)
		{
			UniAnim uniAnim = Singleton<UniAnimModule>.Instance.Get(_curUniAnim);
			if (uniAnim != null && !uniAnim.IsTimerRunning)
			{
				Vector2 unianimQuestionPos = APIUIGirl.GetUnianimQuestionPos(enterPos);
				_uniAnimQuestion.ShowQuestion(_curUniAnim, unianimQuestionPos);
			}
		}
	}

	private void OnUniAnimDragScaleValueChanged(bool isOn)
	{
		_uniAnimDragScale = isOn;
		RefreshPanelShow();
		UniAnim uniAnim = Singleton<UniAnimModule>.Instance.Get(_curUniAnim);
		if (uniAnim != null)
		{
			uniAnim.SetDragScaleEnabled(_uniAnimDragScale);
			if (!_uniAnimDragScale)
			{
				RestoreLatestLocalUniAnimFormPos(uniAnim);
			}
		}
	}

	private void RestoreLatestLocalUniAnimFormPos(UniAnim uniAnim)
	{
		if (uniAnim == null)
		{
			return;
		}
		float scale = 1f;
		Vector2 pos = Vector2.zero;
		if (_curSoul != null && _curSoul.cid > 0 && _previewSkinId > 0 && _uniAnimResId > 0 && UniAnimFormPosPrefs.TryLoadGirl(_curSoul.cid, out var skinId, out var formId, out var scale2, out var pos2))
		{
			bool flag = skinId == _previewSkinId && formId >= 0;
			if (flag && formId > 0)
			{
				CfgUniAnimForm withoutError = TableCenter.uniAnimForm.GetWithoutError(formId);
				flag = withoutError != null && withoutError.Resource == _uniAnimResId;
			}
			if (flag)
			{
				scale = scale2;
				pos = pos2;
			}
			else
			{
				UniAnimFormPosPrefs.DiscardGirl(_curSoul.cid);
			}
		}
		uniAnim.ApplyDragScaleSnapshot(scale, pos);
	}

	private void SaveCurrentUniAnimFormPos()
	{
		if (_curSoul != null && _previewSkinId > 0)
		{
			UniAnim uniAnim = Singleton<UniAnimModule>.Instance.Get(_curUniAnim);
			if (uniAnim != null && uniAnim.TryGetDragScaleSnapshot(out var formId, out var scale, out var pos))
			{
				UniAnimFormPosPrefs.SaveGirl(_curSoul.cid, _previewSkinId, formId, scale, pos);
				NoticeModule.ShowNotice(APIUIGirl.Notice_SavePosAndScale);
			}
		}
	}

	private void OnUniAnimFormSwitchCompleted(UniAnim uniAnim)
	{
		if (uniAnim != null && uniAnim.guid == _curUniAnim)
		{
			SaveCurrentUniAnimFormPos();
		}
	}

	private void CheckRedPoint()
	{
		ui.dynamicRedDot_Story.Refresh(RedDotId.GirlNewMemory, _curSoul.cid);
		ui.dynamicRedDot_Memory.Refresh(RedDotId.GirlMemory, _curSoul.cid);
		ui.dynamicRedDot_Dating.RemoveSelf();
		ui.dynamicRedDot_Dating.Refresh(RedDotId.GirlDating, _curSoul.cid);
	}

	private void OnBtnSave_Clicked()
	{
		SaveCurrentUniAnimFormPos();
		if (ui.uniAnimDragScaleToggle.isOn)
		{
			ui.uniAnimDragScaleToggle.isOn = false;
		}
		else
		{
			OnUniAnimDragScaleValueChanged(isOn: false);
		}
	}

	private void OnBtnReset_Clicked()
	{
		UniAnim uniAnim = Singleton<UniAnimModule>.Instance.Get(_curUniAnim);
		if (uniAnim != null && !uniAnim.IsFormSwitching)
		{
			uniAnim.ApplyDragScaleSnapshot(1f, Vector2.zero);
		}
	}

	private void OnBtnSelections_Clicked()
	{
		OpenQuestion(2);
	}

	private bool IsVowSkin()
	{
		if (_previewSkinId <= 0)
		{
			return false;
		}
		CfgSkin cfgSkin = TableCenter.skin.Get(Singleton<SkinModule>.Instance.GetSkinIdByGender(_previewSkinId));
		if (cfgSkin != null)
		{
			return cfgSkin.Type == SkinType.Vow;
		}
		return false;
	}

	private void RefreshSoulInteractionButtons()
	{
		bool active = IsVowSkin();
		ui.button_Question.SetActive(active);
		ui.button_Selections.SetActive(active);
	}

	private void OnBtnShow_Clicked()
	{
		if (!_uniAnimDragScale)
		{
			_showGirlPanel = false;
			_uniAnimTimer?.Hide();
			_uniAnimQuestion?.Hide();
			RefreshPanelNode();
		}
	}

	private void OnBtnHide_Clicked()
	{
		_showGirlPanel = true;
		RefreshPanelNode();
	}

	private void OnBtnSms_Clicked()
	{
		UD_SMS data = UD_SMS.Create(_curSoul.cid);
		ManagerCenter.UI.ShowWindow<UISMS>(data);
	}

	private void OpenUniAnimTimer(int uniAnimGuid)
	{
		_uniAnimTimer?.ShowTimer(uniAnimGuid);
	}

	private void StopCurrentUniAnimTimer()
	{
		Singleton<UniAnimModule>.Instance.Get(_curUniAnim)?.StopTimer();
		_uniAnimTimer?.Hide();
	}

	private void RefreshPanelNode()
	{
		ui.panel_Hide.SetActive(_showGirlPanel);
		ui.panel_Show.SetActive(!_showGirlPanel);
		RefreshPanelShow();
	}

	private void RefreshPanelShow()
	{
		if (_showGirlPanel)
		{
			ui.panel_NormalState.SetActive(!_uniAnimDragScale);
			ui.panel_ScaleState.SetActive(_uniAnimDragScale);
		}
	}
}
