using AK.Wwise;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Azur.VersionCheck;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class FlymsgMountRidingUnlock : FlymsgModule
{
	private const string icon = "icon";

	private const string txt_tip = "txt_tip";

	private ulong guid;

	private int timerNext;

	private LCustomTween customTween;

	private RectTransform rectTrans;

	private Animator anim;

	public override void Created()
	{
		base.Created();
		customTween = gameObject.GetComponent<LCustomTween>();
		rectTrans = gameObject.GetComponent<RectTransform>();
		anim = gameObject.GetComponent<Animator>();
	}

	protected override void SetData(object data)
	{
		if (data is ulong num)
		{
			guid = num;
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		PetData pet = StoreManager.GetStore<PetStore>().GetPet(guid);
		if (pet == null)
		{
			CloseFlymsg();
			return;
		}
		rectTrans.localScale = Vector3.one;
		rectTrans.anchoredPosition = new Vector2(-28f, 224f);
		InitAsyncImageLoad();
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(pet.configId);
		if (data != null)
		{
			bind.GetComponent<LTextMeshProUGUI>("txt_tip").text = TDWordsTable.Get("petsaddle_title_talent", data.name.value);
		}
		LoadImageAsync(bind.GetComponent<LImage>("icon"), data.petPixelIcon[0]);
		FinishImageLoadSetup(OnAsyncLoadComplete, "mountRidingUnlockImageLoad");
	}

	public override void OnClose()
	{
		base.OnClose();
		TimerMgr.instance.Stop(timerNext);
	}

	private void OnAsyncLoadComplete()
	{
		if (!ShowUIAfterImageLoad())
		{
			CloseFlymsg();
			return;
		}
		AudioManager.Play("Play_SFX_System_HUD_General_MountUnlock");
		anim.SetTrigger("show");
		timerNext = TimerMgr.instance.Once(OnTimerNext, 2.5f, "doNext");
	}

	private void OnTimerNext(float t)
	{
		if (LuaShitManager.GuideManager.DoFunc<bool>("isGuideOnRunning"))
		{
			timerNext = TimerMgr.instance.Once(OnTimerNext, 1f, "doNext");
		}
		else
		{
			customTween.DOFade_NoGCAlloc(m_canvasGroup, 0f, 0.5f, Close);
		}
	}

	private void Close()
	{
		if (VersionCheckHelper.IsInLineReviewState() && IsPrologueLikeScene())
		{
			CloseFlymsg();
		}
		else
		{
			OpenPageMountRidingInfo();
		}
	}

	private void OpenPageMountRidingInfo()
	{
		if (!UIManager.IsPageShowed("pageGetPet") && !UIManager.IsPageShowed("loading"))
		{
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("petId", guid);
			luaTable.Set("isUnLock", value: true);
			UIManager.Open("pageMountRidingInfo", ClassManager.Get<LuaUIOptions>().SetTable(luaTable));
		}
		CloseFlymsg();
	}

	private bool IsPrologueLikeScene()
	{
		if (!MatchCurrentWorldType(EWorldType.Prologue))
		{
			return MatchCurrentWorldType(EWorldType.Interim);
		}
		return true;
	}

	private bool MatchCurrentWorldType(EWorldType worldType)
	{
		EWorldType num = AzurWorld.proxyCenter?.curWorldType ?? EWorldType.Invalid;
		int num2 = AzurWorld.Instance?.CurWorldId ?? (-1);
		EWorldType eWorldType = ((num2 > 0) ? TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(num2).WorldType : EWorldType.Invalid);
		if (num != worldType)
		{
			return eWorldType == worldType;
		}
		return true;
	}
}
