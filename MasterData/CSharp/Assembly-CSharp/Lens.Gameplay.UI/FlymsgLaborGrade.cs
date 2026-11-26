using System;
using AK.Wwise;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using DG.Tweening;
using DG.Tweening.Core;
using Lens.Framework.UI;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class FlymsgLaborGrade : FlymsgModule
{
	private const string img_icon = "img_icon";

	private const string img_laborIcon = "img_laborIcon";

	private const string slider_value = "slider_value";

	private const string txt_laborLevel = "txt_laborLevel";

	private const string txt_laborAddLevel = "txt_laborAddLevel";

	private const string active_laborAddLevel = "active_laborAddLevel";

	private const string txt_laborMaxLevel = "txt_laborMaxLevel";

	private const string txt_name = "txt_name";

	private const string active_FxRoot = "active_FxRoot";

	private const string active_parFull = "active_parFull";

	private ulong petGuid;

	private int laborId;

	private int laborLastExp;

	private int laborGrade;

	private int laborGradeAdd;

	private int upperLaborGrade;

	private int upperExp = 1;

	private int timerPlaySlider;

	private int timerPlayHideAnim;

	private int timerClose;

	private int loopNumber;

	private Tween tweenerSlider;

	private Animation anim_laborGrade;

	private DOGetter<float> getterFillAmount;

	private DOSetter<float> setterFillAmount;

	public override void Created()
	{
		base.Created();
		anim_laborGrade = gameObject.GetComponent<Animation>();
		LImage imgSliderValue = bind.Get<LImage>("slider_value");
		getterFillAmount = () => imgSliderValue.fillAmount;
		setterFillAmount = (float v) =>
		{
			imgSliderValue.fillAmount = v;
		};
	}

	protected override void SetData(object data)
	{
		if (data is LuaTable luaTable)
		{
			petGuid = luaTable.SafeGet<ulong>("guid");
			laborId = luaTable.SafeGet<int>("laborId");
			laborLastExp = luaTable.SafeGet<int>("laborLastExp");
			laborGrade = luaTable.SafeGet<int>("laborGrade");
			laborGradeAdd = luaTable.SafeGet<int>("laborGradeAdd");
			upperLaborGrade = luaTable.SafeGet<int>("upperLaborGrade");
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		InitAsyncImageLoad();
		PetData pet = StoreManager.GetStore<PetStore>().GetPet(petGuid);
		TDHomeLaborType data = TDBaseTable<TDHomeLaborTypeTable, TDHomeLaborType, int>.GetData(laborId);
		TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(pet.configId);
		int num = Math.Max(laborGrade - laborGradeAdd, 1);
		int num2 = (int)pet.IsSpecialPet();
		string path = ((num2 == 0) ? data2.petPixelIcon[0] : data2.petPixelIconSp.get_Item(0).get_Item(num2 - 1));
		bind.SetLangString("txt_name", data.name);
		bind.SetString("txt_laborAddLevel", "+" + laborGradeAdd);
		bind.SetString("txt_laborMaxLevel", "/" + upperLaborGrade);
		bind.SetString("txt_laborLevel", num.ToString());
		LoadImageAsync(bind.Get<LImage>("img_laborIcon"), data.icon[0]);
		LoadImageAsync(bind.Get<LImage>("img_icon"), path);
		FinishImageLoadSetup(OnAsyncLoadComplete, "modulePetLaborGrade");
	}

	public override void OnClose()
	{
		base.OnClose();
		tweenerSlider?.Kill();
		tweenerSlider = null;
		TimerMgr.instance.Stop(timerPlaySlider);
		TimerMgr.instance.Stop(timerPlayHideAnim);
		TimerMgr.instance.Stop(timerClose);
	}

	private void OnAsyncLoadComplete()
	{
		if (!ShowUIAfterImageLoad())
		{
			CloseFlymsg();
			return;
		}
		AudioManager.Play("Play_SFX_System_UI_EquipScore_Update");
		anim_laborGrade.Play("anim_petlaborgrade_open");
		bind.SetBool("active_FxRoot", val: true);
		timerPlaySlider = TimerMgr.instance.Once(OnTimerPlaySlider, 1f, "timerPlaySlider");
		void OnTimerPlaySlider(float t)
		{
			loopNumber = 0;
			anim_laborGrade.Play("anim_petlaborgrade_loop");
			if (laborGradeAdd == 0)
			{
				tweenerSlider = DOTween.To(getterFillAmount, setterFillAmount, 1f, 1f).OnComplete(OnTweenUpgrade);
			}
			else
			{
				tweenerSlider = DOTween.To(getterFillAmount, setterFillAmount, (float)laborLastExp / (float)upperExp, 1f).OnComplete(OnTweenEnd);
			}
		}
	}

	private void OnTweenUpgrade()
	{
		bind.SetBool("active_parFull", val: false);
		bind.SetBool("active_parFull", val: true);
		bind.SetFloat("slider_value", 0f);
		if (loopNumber < laborGradeAdd - 1)
		{
			loopNumber--;
			bind.SetString("txt_laborLevel", (laborGrade - laborGradeAdd + loopNumber).ToString());
			bind.SetString("txt_laborAddLevel", "+" + (laborGradeAdd - loopNumber));
			anim_laborGrade.Play("anim_petlaborgrade_loop");
			AudioManager.Play("Play_SFX_System_UI_EquipScore_Fill");
			AudioManager.Play("Play_SFX_System_UI_EquipScore_Increase");
			tweenerSlider = DOTween.To(getterFillAmount, setterFillAmount, 1f, 1f).OnComplete(OnTweenUpgrade);
		}
		else
		{
			AudioManager.Play("Play_SFX_System_UI_EquipScore_Increase");
			bind.SetString("txt_laborLevel", (laborGrade - laborGradeAdd + loopNumber + 1).ToString());
			bind.SetBool("active_laborAddLevel", val: false);
			tweenerSlider = DOTween.To(getterFillAmount, setterFillAmount, (float)laborLastExp / (float)upperExp, 1f).OnComplete(OnTweenEnd);
		}
	}

	private void OnTweenEnd()
	{
		anim_laborGrade.Play("anim_petlaborgrade_initial");
		timerPlayHideAnim = TimerMgr.instance.Once(OnTimerPlayHideAnim, 1f, "timerHide");
		void OnTimerPlayHideAnim(float t)
		{
			anim_laborGrade.Play("anim_petlaborgrade_close");
			timerClose = TimerMgr.instance.Once(OnTimerClose, 0.9f, "timerClose");
		}
	}

	private void OnTimerClose(float t)
	{
		CloseFlymsg();
	}
}
