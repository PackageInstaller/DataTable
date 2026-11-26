using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using DG.Tweening.Core;
using Gameplay.Manager.UIManager;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.Guide;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class FlymsgPetGeneMutation : FlymsgModule
{
	private const string txt_name = "txt_name";

	private const string module_pixelIcon = "module_pixelIcon";

	private const string toggle_isGeneMutation = "toggle_isGeneMutation";

	private const string toggle_isAddMutation = "toggle_isAddMutation";

	private const string img_bg = "img_bg";

	private const string img_FillAmount = "img_FillAmount";

	private const string img_mutation_add = "img_mutation_add";

	private const string txt_key = "txt_key";

	private const string FillAmount = "FillAmount";

	private const string anim_playAnimation = "anim_playAnimation";

	private const string onClick_details = "onClick_details";

	private const string onAnimEnd = "onAnimEnd";

	private DOGetter<float> getterFillAmount;

	private DOSetter<float> setterFillAmount;

	private RectTransform rectOffset;

	private ModulePixelIcon modulePixelIcon;

	private RectTransform rectKeyboardKey;

	private RectTransform rectGamepadKey;

	private Tween tweener;

	private ulong petGuid;

	private bool isNew;

	private bool eventsRegistered;

	private bool isHiding;

	private int timerTick = -1;

	private int mutationNum = 1;

	public override void Created()
	{
		base.Created();
		modulePixelIcon = AddModule<ModulePixelIcon, GameObject>(this, bind.Get<UIBinding>("module_pixelIcon").gameObject);
		LImage imgFillAmount = bind.Get<LImage>("FillAmount");
		getterFillAmount = () => imgFillAmount?.fillAmount ?? 0f;
		setterFillAmount = (float v) =>
		{
			if (imgFillAmount != null)
			{
				imgFillAmount.fillAmount = v;
			}
		};
		bind.SetAction("onClick_details", Jump);
		bind.SetActionString("onAnimEnd", OnPlayAnimationEnd);
		rectKeyboardKey = bind.GetComponent<RectTransform>("rect_keyboardKey");
		rectGamepadKey = bind.GetComponent<RectTransform>("rect_gamepadKey");
		rectOffset = bind.GetComponent<RectTransform>("rect_offset");
	}

	protected override void SetData(object data)
	{
		if (data is LuaTable luaTable)
		{
			petGuid = luaTable.SafeGet<ulong>("guid");
			isNew = luaTable.SafeGet<bool>("isNew");
			mutationNum = luaTable.SafeGet<int>("mutationNum");
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		isHiding = false;
		bind.SetString("txt_key", TDWordsTable.Get("notice_kibo_dna_toread"));
		PetData pet = StoreManager.GetStore<PetStore>().GetPet(petGuid);
		if (pet == null)
		{
			CloseFlymsg();
			return;
		}
		bind.SetString("txt_name", $"Lv.{pet.lv} {pet.petName}");
		bind.SetBool("toggle_isGeneMutation", !isNew);
		bind.SetBool("toggle_isAddMutation", isNew);
		setterFillAmount?.Invoke(1f);
		InitAsyncImageLoad();
		string path;
		string path2;
		string path3;
		if (isNew)
		{
			path = "UI/Texture/PetGene/tex_common_dec_left_kibo_1.png";
			path2 = "UI/Texture/PetGene/tex_common_bar_left_white_2.png";
			path3 = "UI/Atlas/PetGene/tex_common_word_left_kibo_1.png";
		}
		else
		{
			path = "UI/Texture/PetGene/tex_common_dec_left_kibo_2.png";
			path2 = "UI/Texture/PetGene/tex_common_bar_left_white_3.png";
			path3 = "UI/Atlas/PetGene/tex_common_word_left_kibo_2.png";
		}
		LoadImageAsync(bind.Get<LImage>("img_bg"), path, isAtlas: false);
		LoadImageAsync(bind.Get<LImage>("img_FillAmount"), path2, isAtlas: false);
		LoadImageAsync(bind.Get<LImage>("img_mutation_add"), path3);
		FinishImageLoadSetup(OnAsyncLoadComplete, "modulePetGeneMutation");
	}

	public override void OnClose()
	{
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		base.OnClose();
		tweener?.Kill();
		tweener = null;
		if (timerTick != -1)
		{
			TimerMgr.instance.Stop(timerTick);
			timerTick = -1;
		}
		if (eventsRegistered)
		{
			UIManager.UnregisterEvent(EUIStatus.Showed, OnUIShowed);
			InputManager.RemoveLeftInsertKeyListener(EInputKeyType.ELeftMsgKeyI, OnLeftMsgKeyI);
			eventsRegistered = false;
		}
	}

	private void OnAsyncLoadComplete()
	{
		if (!ShowUIAfterImageLoad())
		{
			CloseFlymsg();
			return;
		}
		modulePixelIcon.SetGuid(petGuid);
		bind.SetString("anim_playAnimation", "anim_cellicon_commonlefttips_show");
		AudioManager.Play("Play_SFX_System_HUD_General_Hint_L");
		if (!eventsRegistered)
		{
			UIManager.RegisterEvent(EUIStatus.Showed, OnUIShowed);
			ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
			InputManager.AddLeftInsertKeyListener(EInputKeyType.ELeftMsgKeyI, OnLeftMsgKeyI);
			eventsRegistered = true;
		}
		OnControlSchemeChange(null);
		if (timerTick == -1)
		{
			timerTick = TimerMgr.instance.Once(OnTimerTick, 1f, "openTickTimer");
		}
	}

	private void OnUIShowed(EUIStatus status, VarList args)
	{
		if (!(args.GetString(0) == UIPageName.pageMainCity))
		{
			PlayHideAnimation();
		}
	}

	private void OnControlSchemeChange(BaseEventArgs args)
	{
		bool isEnableGamePad = InputManager.IsEnableGamePad;
		rectKeyboardKey?.gameObject.SetActive(AppConfigManager.IsPcPlatformForUI && !isEnableGamePad);
		rectGamepadKey?.gameObject.SetActive(isEnableGamePad);
		if (isEnableGamePad && rectGamepadKey != null && GuideConst.InputKey2ActionMap.TryGetValue(EInputKeyType.ELeftMsgKeyI, out var value))
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, value, 5, rectGamepadKey, LuaCallMode.Self);
		}
		if (rectOffset != null && AppConfigManager.IsMobilePlatformForUI)
		{
			rectOffset.gameObject.SetActive(isEnableGamePad);
		}
	}

	private void OnLeftMsgKeyI(bool isPress)
	{
		if ((isPress || !InputManager.IfRequireKeyIsPressed(EInputKeyType.ELeftMsgKeyI)) && LuaShitManager.ShortCutManager.DoFunc<bool>("getIsShortCutAllow"))
		{
			Jump();
		}
	}

	private void Jump()
	{
		if (AzurWorld.PriorityQueueManager.JumpEnabled() && !(UIManager.GetGroup(EUIGroup.Stack).top.name != UIPageName.pageMainCity))
		{
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("defaultPetGuid", petGuid);
			UIManager.Open("pagePetBox", ClassManager.Get<LuaUIOptions>().SetTable(luaTable));
			PlayHideAnimation();
		}
	}

	private void PlayHideAnimation()
	{
		if (!isHiding)
		{
			isHiding = true;
			bind.SetString("anim_playAnimation", "anim_cellicon_commonlefttips_hide");
		}
	}

	private void OnTimerTick(float t)
	{
		float duration = TDGameTable.QueryFloat(ConstType.UI_KIBO_DNA_MUTATION_PLAYTIME, 3f);
		tweener?.Kill();
		tweener = DOTween.To(getterFillAmount, setterFillAmount, 0f, duration).SetEase(Ease.Linear).OnComplete(PlayHideAnimation);
	}

	private void OnPlayAnimationEnd(string animName)
	{
		if (animName == "anim_cellicon_commonlefttips_hide")
		{
			CloseFlymsg();
		}
	}
}
