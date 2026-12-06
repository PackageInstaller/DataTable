using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_GrowUp : UIBase
{
	public enum PageLabel
	{
		Character,
		Growup,
		Equip,
		Suit
	}

	private static readonly Vector3 SWITCH_BUDDY_CAMERA_OFFSET_L2R = new Vector3(-0.18f, 0f, 0f);

	private static readonly Vector3 SWITCH_BUDDY_CAMERA_OFFSET_R2L = new Vector3(0.18f, 0f, 0f);

	private static readonly string GROWUP_TRAIT_BG_PATH = "GrowupTraitBg";

	private static readonly string TRAIT_BG_PREFIX = "board_";

	private static readonly string GROWUP_USAGE_LABEL = "Growup";

	private static readonly string ANIM_BUDDY_SWITCH = "BuddySwitch";

	private static readonly string ANIMLAYER_BUDDY_VIEW = "LayerBuddyView";

	private static readonly float _TIME_MM_AWAKEN = 2f;

	private static readonly string _PATH_MM_AWAKEN_1 = "MatModifier/MM2/MatChange_PlayerRole_Awaken_add";

	private static readonly string _PATH_MM_AWAKEN_2 = "MatModifier/Common/ShaderCurve_PlayerRole_Awaken";

	private bool[] OWN_BUDDY_SYSTEM = new bool[4];

	private static readonly bool[] LOCK_BUDDY_SYSTEM = new bool[4] { false, true, true, true };

	[Header("角色模型")]
	public UITexture uiTexture_character;

	public UITexture uiTexture_characterAnim;

	[Header("角色特质背景")]
	public UITexture uiTexture_traitBg;

	[Header("角色列表")]
	public DList_Buddy dList_buddy;

	[Header("底部按钮动效")]
	public DEffect_Toggle dEffect_Toggle;

	[Header("界面Tween动效")]
	public UIWidget uiWidget_buddy;

	public UIWidget uiWidget_buddyAnim;

	[Header("角色基础信息")]
	public UILabel uilabel_level;

	public UILabel uILabel_levelText;

	public UILabel uilabel_name;

	public UILabel uilabel_subName;

	public UI2DSprite sprite_trait;

	public UILabel uilabel_trait;

	public UI2DSprite sprite_element;

	public Transform[] trans_starList = new Transform[5];

	public UILabel label_nobuddy;

	[Header("红点相关节点")]
	public Transform trans_Core;

	public Transform trans_CoreStrengh;

	public Transform trans_archive;

	public Transform trans_like;

	[Header("左侧按钮栏")]
	public Transform trans_btnArchive;

	public Transform trans_btnLike;

	public UILabel uiLabel_like;

	[Header("排序")]
	public UIInst_Sort _uiInst_sort;

	[Header("未拥有角色锁定")]
	public Transform[] _noOwnBuddyLock = new Transform[4];

	private Ctrl_Growup _ctrl_growup;

	private ModelImageMgr.ModelRoot _mr;

	private UIPage_Character _uiPage_character;

	private UIPage_GrowUp _uiPage_growup;

	private UIPage_Equip _uiPage_equip;

	private UIPage_EquipSuit _uiPage_suit;

	private bool _isMiddle;

	private bool _freezed;

	public bool IsWear => GLMisc.GetActive(_uiPage_suit.arrNode_suit[0].uiObj_wear);

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_GrowUp_InitModel>(CallBack_InitModel);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_GrowUp_RefreshModel>(CallBack_RefreshModel);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_GrowUp_InitTrait>(CallBack_RefreshTrait);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_GrowUp_RefreshTrait>(CallBack_RefreshTrait);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_GrowUp_RefreshTitle>(CallBack_RefreshBaseInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_GrowUp_RefreshPower>(CallBack_RefreshPower);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_GrowUp_RefreshAwaken>(CallBack_RefreshPlayerAwaken);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_GrowUp_RefreshList>(CallBack_RefreshList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_GrowUp_PlayStageAction>(CallBack_PlayAction);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_GrowUp_PlayModelEffect>(CallBack_PlayModelEffect);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_GrowUp_SwitchPage>(CallBack_SwitchPage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_GrowUp_ShowCharacterMiddle>(CallBack_ShowCharacterMiddle);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PageCharacter_RefreshDetail>(CallBack_RefreshPageCharacterDetail);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PageCharacter_RefreshAttr>(CallBack_RefreshPageCharacterAttr);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PageGrowUp_RefreshUI>(CallBack_RefreshPageGrowUp);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PageEquip_UpdateCoreInfo>(CallBack_UpdateCoreInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Suit_UpdateOperate>(CallBack_EnableOperate);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Suit_UpdateWearData>(CallBack_UpdateSuitWearData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Suit_UpdateActiveEffect>(CallBack_UpdateActiveEffect);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Suit_UpdateAttr>(CallBack_UpdateSuitAttr);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Suit_UpdateGroupEffect>(CallBack_UpdateSuitGroup);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Suit_UpdateSeat>(CallBack_UpdateSuitSeat);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_UI_GrowUP_GoldRed>(CallBack_RefreshGoldChangeRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Character_LevelUpRed>(CallBack_RefreshCharacterLvRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Character_LevelBreakRed>(CallBack_RefreshCharacterLvRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Character_SkillLvUpRed>(CallBack_RefreshCharacterSkillLvRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Character_TalentRed>(CallBack_RefreshCharacterTalentRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Character_AwakenRed>(CallBack_RefreshCharacterAwakenRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Character_ArchiveRed>(CallBack_RefreshCharacterArchiveRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Character_LikeRed>(CallBack_RefreshCharacterLikeRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Character_CoreWearRed>(CallBack_RefreshCoreWearRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Character_CoreAwakenRed>(CallBack_RefreshCoreAwakenRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Character_CoreLevelUpRed>(CallBack_RefreshCoreAwakenRed);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Character_SuitReplaceRed>(CallBack_RefreshSuitReplaceRed);
		_uiPage_character = arrUIPage[0] as UIPage_Character;
		_uiPage_growup = arrUIPage[1] as UIPage_GrowUp;
		_uiPage_equip = arrUIPage[2] as UIPage_Equip;
		_uiPage_suit = arrUIPage[3] as UIPage_EquipSuit;
		_ctrl_growup = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Growup>();
		_uiInst_sort.Init(new List<SortType>
		{
			SortType.Level,
			SortType.Star
		}, new List<string>
		{
			GLMisc.GetSortTypeText(SortType.Level),
			Localization.Get("CS_AutoExportText139")
		}, CallBack_SelectSortType, SortOrder.Descend);
		OWN_BUDDY_SYSTEM = new bool[4]
		{
			false,
			!Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.GrowUP_Train),
			!Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.GrowUp_Core),
			!Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.GrowUP_Suit)
		};
	}

	protected override void OnInitPage()
	{
		base.OnInitPage();
		lockEvent = () =>
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				"UI_NoBuddy",
				string.Empty
			});
		};
		dEffect_Toggle.SwitchTo(CurrentPage);
	}

	public override void ParseOptions(string[] options)
	{
		base.ParseOptions(options);
		if (options != null && options.Length >= 1 && int.TryParse(options[0], out var result))
		{
			_ctrl_growup.RP_InitModel(result);
		}
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl_growup.RP_RequestData();
		dList_buddy.SetBuddyListType(DList_Buddy.BuddyListType.Growup);
		dList_buddy.InitList();
		CutInPage(0);
	}

	protected override void OnCutPage(int ori, int aft)
	{
		base.OnCutPage(ori, aft);
		GLMisc.SetActive(uiTexture_character.gameObject, in_enable: true);
		GLMisc.SetActive(uiTexture_characterAnim.gameObject, in_enable: true);
		SetAnimState("Page", aft);
	}

	public override void BackRefreshUI()
	{
		base.BackRefreshUI();
		Buddy item = _ctrl_growup.GetCurrentBuddy().Item2;
		if (item != null)
		{
			GLMisc.SetText(uiLabel_like, item.Archive.Like.ToString());
		}
	}

	public override void Term()
	{
		UIOverlay_Title.GrowUpSessionActive = false;
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_RefreshShare>()?.Invoke();
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_GrowUp_InitModel>(CallBack_InitModel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_GrowUp_RefreshModel>(CallBack_RefreshModel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_GrowUp_InitTrait>(CallBack_RefreshTrait);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_GrowUp_RefreshTrait>(CallBack_RefreshTrait);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_GrowUp_RefreshTitle>(CallBack_RefreshBaseInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_GrowUp_RefreshPower>(CallBack_RefreshPower);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_GrowUp_RefreshAwaken>(CallBack_RefreshPlayerAwaken);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_GrowUp_RefreshList>(CallBack_RefreshList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_GrowUp_PlayStageAction>(CallBack_PlayAction);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_GrowUp_PlayModelEffect>(CallBack_PlayModelEffect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_GrowUp_SwitchPage>(CallBack_SwitchPage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_GrowUp_ShowCharacterMiddle>(CallBack_ShowCharacterMiddle);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PageCharacter_RefreshDetail>(CallBack_RefreshPageCharacterDetail);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PageCharacter_RefreshAttr>(CallBack_RefreshPageCharacterAttr);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PageGrowUp_RefreshUI>(CallBack_RefreshPageGrowUp);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PageEquip_UpdateCoreInfo>(CallBack_UpdateCoreInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Suit_UpdateOperate>(CallBack_EnableOperate);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Suit_UpdateWearData>(CallBack_UpdateSuitWearData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Suit_UpdateActiveEffect>(CallBack_UpdateActiveEffect);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Suit_UpdateAttr>(CallBack_UpdateSuitAttr);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Suit_UpdateGroupEffect>(CallBack_UpdateSuitGroup);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Suit_UpdateSeat>(CallBack_UpdateSuitSeat);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_UI_GrowUP_GoldRed>(CallBack_RefreshGoldChangeRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Character_LevelUpRed>(CallBack_RefreshCharacterLvRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Character_LevelBreakRed>(CallBack_RefreshCharacterLvRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Character_SkillLvUpRed>(CallBack_RefreshCharacterSkillLvRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Character_TalentRed>(CallBack_RefreshCharacterTalentRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Character_AwakenRed>(CallBack_RefreshCharacterAwakenRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Character_ArchiveRed>(CallBack_RefreshCharacterArchiveRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Character_LikeRed>(CallBack_RefreshCharacterLikeRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Character_CoreWearRed>(CallBack_RefreshCoreWearRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Character_CoreAwakenRed>(CallBack_RefreshCoreAwakenRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Character_CoreLevelUpRed>(CallBack_RefreshCoreAwakenRed);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Character_SuitReplaceRed>(CallBack_RefreshSuitReplaceRed);
		MonoSingleton<ModelImageMgr>.Get()?.Release(_mr);
		_ctrl_growup.RP_Reset();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		UIOverlay_Title.GrowUpSessionActive = true;
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_FunctionNameText21", PrefabName);
	}

	protected override void UIUpdate()
	{
		base.UIUpdate();
		if (gameObject.layer == 8 && _freezed)
		{
			MonoSingleton<ModelImageMgr>.Get().Record(_mr);
			_freezed = false;
		}
		else if (gameObject.layer != 8 && !_freezed)
		{
			MonoSingleton<ModelImageMgr>.Get().Freeze(_mr);
			_freezed = true;
		}
	}

	public override void HideUIContent()
	{
		base.HideUIContent();
		Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_GrowUp>()?.Invoke();
		Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_Fate>()?.Invoke();
	}

	public void CB_OpenRecord()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Archive });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Archive_RefreshPage>()?.Invoke(1);
	}

	public void CB_OpenLike()
	{
		_ctrl_growup.RP_OpenLike();
	}

	public void CB_OpenCharacterView()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CharacterView });
		var (id, buddy) = _ctrl_growup.GetCurrentBuddy();
		if (buddy != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_UIPop_Character__ViweInitPanel>()?.Invoke(buddy.Data);
			return;
		}
		GameData_CharacterPlayer data = Singleton<DataHub>.Get().GetData<GameData_CharacterPlayer>(id);
		if (data != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_UIPop_Character__ViweInitPanel>()?.Invoke(data);
		}
	}

	public void CB_SwitchDim()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
		{
			Name_FloatText.SystemNotOpen,
			string.Empty
		});
	}

	public void CB_GotoAwaken()
	{
		if (_ctrl_growup.GetCurrentBuddy().Item2 != null)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_CharacterAwaken });
		}
		else
		{
			CommonUI.ShowFloatText(GLMisc.StringText("UI_NoBuddy"));
		}
	}

	public void Anim_SwitchBuddy(AnimDir dir)
	{
		switch (dir)
		{
		case AnimDir.L2R:
			if (MonoSingleton<ModelImageMgr>.Valid())
			{
				MonoSingleton<ModelImageMgr>.Get().SwipeCamera(SWITCH_BUDDY_CAMERA_OFFSET_L2R, 0.33f);
			}
			break;
		case AnimDir.R2L:
			if (MonoSingleton<ModelImageMgr>.Valid())
			{
				MonoSingleton<ModelImageMgr>.Get().SwipeCamera(SWITCH_BUDDY_CAMERA_OFFSET_R2L, 0.33f);
			}
			break;
		}
		TweenAlpha.Begin(uiWidget_buddy.gameObject, 0.33f, 1f);
		TweenAlpha.Begin(uiWidget_buddyAnim.gameObject, 0.33f, 0f);
	}

	public void Anim_SwitchBuddyComplete()
	{
		_ctrl_growup.RP_PlayStageAction();
	}

	public void CallBack_SelectSortType(SortType type, SortOrder order)
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_GrowUp_SetSortType>()?.Invoke(type, order);
	}

	public void CallBack_SelectBtn1()
	{
		SwitchUIPage(0);
	}

	public void CallBack_SelectBtn2()
	{
		SwitchUIPage(1);
	}

	public void CallBack_SelectBtn3()
	{
		SwitchUIPage(2);
	}

	public void CallBack_SelectBtn4()
	{
		SwitchUIPage(3);
	}

	private void SwitchUIPage(int page)
	{
		if (arrUIPage != null && page < arrUIPage.Length && arrUIPage[page] != null && page < arrObj_unlock.Length && (arrObj_unlock[page] == null || GLMisc.GetActive(arrObj_unlock[page])))
		{
			CutInPage((byte)page);
			dEffect_Toggle.SwitchTo(page);
		}
		else if (page < arrObj_unlock.Length && arrObj_unlock[page] != null)
		{
			if (lockEvent != null)
			{
				lockEvent?.Invoke();
				return;
			}
			CutInPage((byte)page);
			dEffect_Toggle.SwitchTo(page);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				"UI_FloatText_NotOpen",
				string.Empty
			});
		}
	}

	private void CallBack_InitModel(GameData_Model modelData, GameData_Item itemData, GameData_Equip equipData, AnimDir dir, bool own, bool unlock)
	{
		RefreshModel(modelData, itemData, equipData, dir, own, unlock, isInit: true);
	}

	private void CallBack_RefreshModel(GameData_Model modelData, GameData_Item itemData, GameData_Equip equipData, AnimDir dir, bool own, bool unlock)
	{
		RefreshModel(modelData, itemData, equipData, dir, own, unlock, isInit: false);
	}

	private void RefreshModel(GameData_Model modelData, GameData_Item itemData, GameData_Equip equipData, AnimDir dir, bool own, bool unlock, bool isInit)
	{
		if (modelData != null)
		{
			(int, int) pixelDimension = MonoSingleton<GUIRoot>.Get().GetPixelDimension(uiTexture_character.width, uiTexture_character.height);
			int item = pixelDimension.Item1;
			int item2 = pixelDimension.Item2;
			int modelImageGrowup = modelData.modelImageGrowup;
			GameData_ModelImage data = Singleton<DataHub>.Get().GetData<GameData_ModelImage>(modelImageGrowup);
			_mr = MonoSingleton<ModelImageMgr>.Get().RefreshMI(data, modelData.ID, PrefabName, GROWUP_USAGE_LABEL, ModelType.Show, item, item2, (bool stage) =>
			{
				if (!stage)
				{
					MonoSingleton<ModelImageMgr>.Get().SetModelImageConvert2SRGB(active: true);
				}
			});
		}
		if (_mr != null && _mr.mi != null)
		{
			uiTexture_characterAnim.mainTexture = uiTexture_character.mainTexture;
			uiTexture_characterAnim.color = uiTexture_character.color;
			uiTexture_character.mainTexture = _mr.mi.tex;
			uiTexture_character.color = (unlock ? Color.white : CommonColor.C_959595);
		}
		else
		{
			uiTexture_characterAnim.mainTexture = uiTexture_character.mainTexture;
			uiTexture_characterAnim.color = uiTexture_character.color;
			uiTexture_character.mainTexture = null;
		}
		uiWidget_buddyAnim.alpha = 1f;
		uiWidget_buddy.alpha = 0f;
		AnimEvent_CameraMove(0f);
		Anim_SwitchBuddy(dir);
		PlayAnim("BuddySwitchBg", "LayerSwitch");
		CallBack_Switch_RefreshRed(isInit);
		RefreshExtraBtnShow(own);
		if (unlock)
		{
			RefreshBtnPageLock(OWN_BUDDY_SYSTEM);
			RefreshNoOwnBuddyLock(new bool[4]);
		}
		else
		{
			RefreshBtnPageLock(LOCK_BUDDY_SYSTEM);
			RefreshNoOwnBuddyLock(LOCK_BUDDY_SYSTEM);
			CallBack_SelectBtn1();
		}
	}

	private void RefreshExtraBtnShow(bool isOwn)
	{
		GLMisc.SetActive(trans_btnArchive, isOwn);
		GLMisc.SetActive(trans_btnLike, isOwn);
	}

	private void RefreshNoOwnBuddyLock(bool[] isLock)
	{
		for (int i = 0; i < _noOwnBuddyLock.Length; i++)
		{
			if (i < isLock.Length && _noOwnBuddyLock[i] != null)
			{
				GLMisc.SetActive(_noOwnBuddyLock[i], isLock[i]);
			}
		}
	}

	public void ClickNoOwnBuddySystemBtn()
	{
		lockEvent?.Invoke();
	}

	private void CallBack_Switch_RefreshRed(bool isInit)
	{
		RefreshStatusRed();
		RefreshTrainRed();
		RefreshWeaponRed();
		RefreshSuitRed();
		RefreshCharacterArchiveRed();
		RefreshCharacterLikeRed();
		RefreshCoreWearRed();
		if ((CurrentPage == 1) | isInit)
		{
			RefreshAllTrainRed();
		}
	}

	private void CallBack_RefreshTrait(int trait)
	{
		uiTexture_traitBg.mainTexture = GLMisc.LoadUITexture(TRAIT_BG_PREFIX + trait, GROWUP_TRAIT_BG_PATH);
	}

	private void CallBack_RefreshList()
	{
		dList_buddy.ResetDList();
	}

	private void CallBack_PlayAction(string actionName)
	{
		_mr.PlayAction(actionName);
	}

	public void ModelPlayAwakenMatModifier()
	{
		if (_mr != null && _mr.mi != null && _mr.mi.model != null)
		{
			_mr.mi.model.EventReceive(new AnimationEvent
			{
				stringParameter = "MatModifier:-:" + _PATH_MM_AWAKEN_1
			});
			_mr.mi.model.EventReceive(new AnimationEvent
			{
				stringParameter = "MatModifier:-:" + _PATH_MM_AWAKEN_2
			});
			CommonModel model = _mr.mi.model;
			AnimationEvent animationEvent = new AnimationEvent();
			string pATH_MM_AWAKEN_ = _PATH_MM_AWAKEN_1;
			float tIME_MM_AWAKEN = _TIME_MM_AWAKEN;
			animationEvent.stringParameter = "MatModifier:+:" + pATH_MM_AWAKEN_ + ":" + tIME_MM_AWAKEN;
			model.EventReceive(animationEvent);
			CommonModel model2 = _mr.mi.model;
			AnimationEvent animationEvent2 = new AnimationEvent();
			string pATH_MM_AWAKEN_2 = _PATH_MM_AWAKEN_2;
			tIME_MM_AWAKEN = _TIME_MM_AWAKEN;
			animationEvent2.stringParameter = "MatModifier:+:" + pATH_MM_AWAKEN_2 + ":" + tIME_MM_AWAKEN;
			model2.EventReceive(animationEvent2);
		}
	}

	private void CallBack_PlayModelEffect(string effectName, Vector3 pos, Vector3 rotate, Vector3 scale)
	{
		if (_mr != null)
		{
			CommonEffect commonEffect = MonoSingleton<ModelImageMgr>.Get()?.PlayModelEffect(effectName, null);
			if (commonEffect != null)
			{
				commonEffect.transform.localPosition = pos;
				commonEffect.transform.localEulerAngles = rotate;
				commonEffect.transform.localScale = scale;
			}
		}
	}

	private void CallBack_ShowCharacterMiddle(bool isMiddle)
	{
		_isMiddle = isMiddle;
		SetAnimState("CharacterMiddle", isMiddle);
		AnimEvent_CameraMove(0.17f);
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_FunctionNameText21", PrefabName);
	}

	public void AnimEvent_CameraMove(float duration)
	{
		if (_mr != null)
		{
			GameData_ModelImage data = _mr.mi.data;
			Vector3 target = (_isMiddle ? new Vector3(data.scaleMoveX, data.scaleMoveY, data.scaleMoveZ) : Vector3.zero);
			MonoSingleton<ModelImageMgr>.Get().MoveCamera(target, duration);
		}
	}

	private void CallBack_SwitchPage(int page)
	{
		switch (page)
		{
		case 1:
			CallBack_SelectBtn1();
			break;
		case 2:
			if (!Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.GrowUP_Train))
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_FloatText_NotOpen"));
			}
			else
			{
				CallBack_SelectBtn2();
			}
			break;
		case 3:
			if (!Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.GrowUp_Core))
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_FloatText_NotOpen"));
			}
			else
			{
				CallBack_SelectBtn3();
			}
			break;
		case 4:
			if (!Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.GrowUP_Suit))
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_FloatText_NotOpen"));
			}
			else
			{
				CallBack_SelectBtn4();
			}
			break;
		}
	}

	private void CallBack_RefreshPlayerAwaken()
	{
	}

	private void CallBack_RefreshPower()
	{
	}

	private void CallBack_RefreshBaseInfo()
	{
		var (num, buddy) = _ctrl_growup.GetCurrentBuddy();
		if (buddy != null)
		{
			int type = GLMisc.ParseStringToInt(buddy.BindChar.Data.element_type);
			Color elementColor = CommonColor.GetElementColor(type);
			GLMisc.SetText(uilabel_name, buddy.BindChar.Name);
			GLMisc.SetUI2DSprite(sprite_element, MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite("element" + type));
			GLMisc.SetColor(sprite_element, elementColor);
			int attackType = buddy.BindChar.Data.attackType;
			Sprite sprite = MonoSingleton<UIAtlasMgr>.Get().Common.GetSprite("Trait" + attackType);
			GLMisc.SetUI2DSprite(sprite_trait, sprite);
			GLMisc.SetText(uilabel_trait, GLMisc.GetCareerName(attackType));
			int buddyLvEdge = DataMisc.GetBuddyLvEdge(num, buddy.LevelBreak);
			if (buddyLvEdge > 1)
			{
				GLMisc.SetText(uilabel_level, buddy.Level + "/ " + buddyLvEdge);
			}
			else
			{
				GLMisc.SetText(uilabel_level, buddy.Level + "/ " + buddy.Level);
			}
			GLMisc.SetActive(label_nobuddy, in_enable: false);
			GLMisc.SetActive(uilabel_level, in_enable: true);
			GLMisc.SetActive(uILabel_levelText, in_enable: true);
			for (int i = 0; i < trans_starList.Length; i++)
			{
				GLMisc.SetActive(trans_starList[i], i < buddy.Stars);
			}
			GLMisc.SetText(uiLabel_like, buddy.Archive.Like.ToString());
			return;
		}
		GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(num);
		if (data == null)
		{
			return;
		}
		int type2 = GLMisc.ParseStringToInt(data.element_type);
		Color elementColor2 = CommonColor.GetElementColor(type2);
		GLMisc.SetText(uilabel_name, data.name);
		GLMisc.SetText(uilabel_subName, data.nameSub, elementColor2);
		GLMisc.SetUI2DSprite(sprite_element, MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite("element" + type2));
		GLMisc.SetColor(sprite_element, elementColor2);
		int attackType2 = data.attackType;
		Sprite sprite2 = MonoSingleton<UIAtlasMgr>.Get().Common.GetSprite("Trait" + data.attackType);
		GLMisc.SetUI2DSprite(sprite_trait, sprite2);
		GLMisc.SetText(uilabel_trait, GLMisc.GetCareerName(attackType2));
		GLMisc.SetActive(label_nobuddy, in_enable: true);
		GLMisc.SetActive(uilabel_level, in_enable: false);
		GLMisc.SetActive(uILabel_levelText, in_enable: false);
		GameData_CharacterPlayer data2 = Singleton<DataHub>.Get().GetData<GameData_CharacterPlayer>(num);
		if (data2 != null)
		{
			for (int j = 0; j < trans_starList.Length; j++)
			{
				GLMisc.SetActive(trans_starList[j], j < data2.buddyStar);
			}
		}
	}

	public void CallBack_ClickTraitBtn()
	{
		var (id, buddy) = _ctrl_growup.GetCurrentBuddy();
		if (buddy == null)
		{
			buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetVirtualBuddy(id, isMax: true);
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_AttributeDetails });
		Singleton<SignalManager>.Get().Find<Signal_UIPop_AttributeDetails_InitPanel>()?.Invoke(0, buddy);
	}

	public void CallBack_ClickElementBtn()
	{
		var (id, buddy) = _ctrl_growup.GetCurrentBuddy();
		if (buddy == null)
		{
			buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetVirtualBuddy(id, isMax: true);
		}
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_AttributeDetails });
		Singleton<SignalManager>.Get().Find<Signal_UIPop_AttributeDetails_InitPanel>()?.Invoke(1, buddy);
	}

	private void CallBack_RefreshPageCharacterDetail(int buddyId, AnimDir dir)
	{
		_uiPage_character.RefreshUI(buddyId, dir);
	}

	private void CallBack_RefreshPageCharacterAttr()
	{
		_uiPage_character.RefreshAttrPanel();
	}

	private void CallBack_RefreshPageGrowUp(int buddyId, AnimDir dir)
	{
		_uiPage_growup.RefreshUI(buddyId, dir);
	}

	private void CallBack_UpdateCoreInfo(CompWeaponData coreData)
	{
		_uiPage_equip.RefreshCoreInfo(coreData);
	}

	private void CallBack_EnableOperate(bool enabled)
	{
		_uiPage_suit.EnableOperate(enabled);
	}

	private void CallBack_UpdateSuitWearData(CompSuitData[] suitsData)
	{
		_uiPage_suit.RefreshSuitSlot(suitsData);
	}

	private void CallBack_UpdateActiveEffect(List<int> activeSlots)
	{
		_uiPage_suit.ShowActiveEffect(activeSlots);
	}

	private void CallBack_UpdateSuitSeat(bool[] seats)
	{
		int seat = 0;
		if (seats != null)
		{
			for (int i = 0; i < seats.Length; i++)
			{
				if (seats[i])
				{
					seat = i + 1;
					break;
				}
			}
		}
		_uiPage_suit.RefreshSelect(seat);
	}

	private void CallBack_UpdateSuitAttr(CompSuitData[] suitsData, Buddy buddy, AnimDir dir)
	{
		_uiPage_suit.RefreshAttr(suitsData, buddy, dir);
	}

	private void CallBack_UpdateSuitGroup(List<VecInt2> groups)
	{
		_uiPage_suit.RefreshGroupEffect(groups);
	}

	private void CallBack_RefreshGoldChangeRed()
	{
		RefreshAllTrainRed();
		RefreshTrainRed();
		RefreshWeaponRed();
	}

	private void RefreshStatusRed()
	{
		int item = _ctrl_growup.GetCurrentBuddy().Item1;
		bool active = Singleton<RedManager>.Get().CheckCharacterCanGetBreakReward(item) || Singleton<RedManager>.Get().CheckCharacterArchiveVoiceRed(item) || Singleton<RedManager>.Get().CheckCharacterCanGetLikeReward(item);
		GLMisc.SetRedPoint(arrObj_unlock[0].transform, active, 158, 60);
	}

	private void RefreshTrainRed()
	{
		int item = _ctrl_growup.GetCurrentBuddy().Item1;
		bool flag = Singleton<RedManager>.Get().CheckCharacterCanAwaken(item);
		bool flag2 = Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.GrowUP_Train);
		flag &= flag2;
		GLMisc.SetRedPoint(arrObj_unlock[1].transform, flag, 158, 60);
	}

	private void RefreshAllTrainRed()
	{
		RefreshCharacterLvRed();
		RefreshCharacterSkillLvRed();
		RefreshCharacterAwakenRed();
		RefreshCharacterTalentRed();
	}

	private void RefreshCharacterLvRed()
	{
		_uiPage_growup.RefreshLevelUpRed();
	}

	private void CallBack_RefreshCharacterLvRed()
	{
		RefreshStatusRed();
		RefreshCharacterLvRed();
		RefreshTrainRed();
	}

	private void RefreshCharacterSkillLvRed()
	{
		_uiPage_growup.RefreshSkillRed();
	}

	private void CallBack_RefreshCharacterSkillLvRed()
	{
		RefreshCharacterSkillLvRed();
		RefreshTrainRed();
	}

	private void RefreshCharacterTalentRed()
	{
		_uiPage_growup.RefreshTalentRed();
	}

	private void CallBack_RefreshCharacterTalentRed()
	{
		RefreshCharacterTalentRed();
		RefreshTrainRed();
	}

	private void RefreshCharacterAwakenRed()
	{
		_uiPage_growup.RefreshAwakenRed();
	}

	private void CallBack_RefreshCharacterAwakenRed()
	{
		RefreshCharacterAwakenRed();
		RefreshTrainRed();
		CallBack_RefreshList();
	}

	private void RefreshCharacterArchiveRed()
	{
		int item = _ctrl_growup.GetCurrentBuddy().Item1;
		bool active = Singleton<RedManager>.Get().CheckCharacterCanGetBreakReward(item) || Singleton<RedManager>.Get().CheckCharacterArchiveVoiceRed(item);
		GLMisc.SetRedPoint(trans_archive, active);
	}

	private void RefreshCharacterLikeRed()
	{
		int item = _ctrl_growup.GetCurrentBuddy().Item1;
		bool active = Singleton<RedManager>.Get().CheckCharacterCanGetLikeReward(item);
		GLMisc.SetRedPoint(trans_like, active);
	}

	private void CallBack_RefreshCharacterArchiveRed()
	{
		RefreshCharacterArchiveRed();
		RefreshStatusRed();
		CallBack_RefreshList();
	}

	private void CallBack_RefreshCharacterLikeRed()
	{
		RefreshCharacterLikeRed();
		RefreshStatusRed();
		CallBack_RefreshList();
	}

	private void RefreshWeaponRed()
	{
		int item = _ctrl_growup.GetCurrentBuddy().Item1;
		bool flag = Singleton<RedManager>.Get().CheckCharacterWeaponCanLevelUp(item) || Singleton<RedManager>.Get().CheckCharacterWeaponCanLevelBreak(item) || Singleton<RedManager>.Get().CheckCharacterCoreCanWear(item) || Singleton<RedManager>.Get().CheckCharacterCoreCanAwaken(item);
		bool flag2 = Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.GrowUp_Core);
		flag &= flag2;
		GLMisc.SetRedPoint(arrObj_unlock[2].transform, flag, 158, 60);
	}

	private void CallBack_RefreshCoreWearRed()
	{
		RefreshCoreWearRed();
	}

	private void RefreshCoreWearRed()
	{
		int item = _ctrl_growup.GetCurrentBuddy().Item1;
		bool active = Singleton<RedManager>.Get().CheckCharacterCoreCanWear(item);
		GLMisc.SetRedPoint(trans_Core, active, 169, 84);
	}

	private void CallBack_RefreshCoreAwakenRed()
	{
		RefreshCoreAwakenRed();
		RefreshWeaponRed();
	}

	private void RefreshCoreAwakenRed()
	{
		int item = _ctrl_growup.GetCurrentBuddy().Item1;
		bool active = Singleton<RedManager>.Get().CheckCharacterCoreCanAwaken(item) || Singleton<RedManager>.Get().CheckCharacterWeaponCanLevelUp(item) || Singleton<RedManager>.Get().CheckCharacterWeaponCanLevelBreak(item);
		GLMisc.SetRedPoint(trans_CoreStrengh, active, 110, 60);
	}

	private void CallBack_RefreshSuitReplaceRed(int pos)
	{
		RefreshSuitRed();
	}

	private void RefreshSuitRed()
	{
		int item = _ctrl_growup.GetCurrentBuddy().Item1;
		bool flag = Singleton<RedManager>.Get().CheckCharacterSuitCanReplaceRed(item) || Singleton<RedManager>.Get().CheckCharacterSuitCanWearRed(item);
		bool flag2 = Singleton<SystemOpenManager>.Get().IsSystemOpen(EnumSystemOpen.GrowUP_Suit);
		flag &= flag2;
		GLMisc.SetRedPoint(arrObj_unlock[3]?.transform, flag, 120, 60);
		_uiPage_suit.RefreshSuitSlotRed();
	}
}
