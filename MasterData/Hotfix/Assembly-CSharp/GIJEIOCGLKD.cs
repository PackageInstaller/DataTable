using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GIJEIOCGLKD
{
	private GameObject BPNAMLNEDMJ;

	private string LJOKKHADJFE = "LobbyRoomNameItem";

	private IDisposable MKHGBFABOCO;

	private IDisposable CDEMFJAJEGC;

	private Text ALECGJNLLNK;

	private Image FOBCCEGPHCE;

	private Animator KNLOEPNJDIK;

	[CompilerGenerated]
	private void KKEJNMKICIG(long EPKAPFGDHLC)
	{
		BPNAMLNEDMJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		INDNGCLJBCG.COBJLKLGGDL = false;
	}

	public void GCOIBHGFMOC()
	{
		if (MKHGBFABOCO != null)
		{
			MKHGBFABOCO.Dispose();
		}
		if (KNLOEPNJDIK != null)
		{
			KNLOEPNJDIK.ResetTrigger("FadeIn");
			KNLOEPNJDIK.ResetTrigger("FadeOut");
		}
		if (BPNAMLNEDMJ != null)
		{
			BPNAMLNEDMJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void HPADNELDOON(bool JMIBAFKJDJF)
	{
		if (KNLOEPNJDIK == null)
		{
			return;
		}
		KNLOEPNJDIK.ResetTrigger("FadeIn");
		KNLOEPNJDIK.ResetTrigger("FadeOut");
		if (JMIBAFKJDJF)
		{
			BPNAMLNEDMJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			KNLOEPNJDIK.SetTrigger("FadeIn");
			return;
		}
		KNLOEPNJDIK.SetTrigger("FadeOut");
		CDEMFJAJEGC = Observable.Timer(TimeSpan.FromSeconds(0.3330000042915344)).Subscribe((long EPKAPFGDHLC) =>
		{
			BPNAMLNEDMJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			INDNGCLJBCG.COBJLKLGGDL = false;
		}).AddTo(BPNAMLNEDMJ);
	}

	public GIJEIOCGLKD()
	{
		MCHBGCOHCEH();
	}

	[CompilerGenerated]
	private void EEGPLNOPHEK(long EPKAPFGDHLC)
	{
		HPADNELDOON(JMIBAFKJDJF: false);
	}

	public void LOGBAKNKMNM(uint FGGOFDJBDKM)
	{
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(FGGOFDJBDKM);
		if (dataById != null)
		{
			MCHBGCOHCEH();
			if (MKHGBFABOCO != null)
			{
				MKHGBFABOCO.Dispose();
			}
			if (CDEMFJAJEGC != null)
			{
				CDEMFJAJEGC.Dispose();
			}
			HPADNELDOON(JMIBAFKJDJF: true);
			ALECGJNLLNK.text = dataById.NAIMIILIFKG.EFBNCCHMFCE;
			FOBCCEGPHCE.sprite = APCFNMEIDEM.PCCIIJLMPLK(dataById.FDKMFJFIDEI);
			INDNGCLJBCG.COBJLKLGGDL = true;
			MKHGBFABOCO = Observable.Timer(TimeSpan.FromSeconds(2.6670000553131104)).Subscribe((long EPKAPFGDHLC) =>
			{
				HPADNELDOON(JMIBAFKJDJF: false);
			}).AddTo(BPNAMLNEDMJ);
		}
	}

	private void MCHBGCOHCEH()
	{
		if (!(BPNAMLNEDMJ != null))
		{
			BPNAMLNEDMJ = Singleton<JIHMNDGPNMF>.Instance.EIAEHMJLNOC(LJOKKHADJFE);
			Canvas canvas = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.SystemPopMessage).FCAFBHNFJAB;
			BPNAMLNEDMJ.transform.SetParent(canvas.transform, worldPositionStays: false);
			LuaBindingNew component = BPNAMLNEDMJ.GetComponent<LuaBindingNew>();
			ALECGJNLLNK = component.GMBACJEEACH<Text>("mText_Num");
			FOBCCEGPHCE = component.GMBACJEEACH<Image>("mImg_Pic");
			KNLOEPNJDIK = component.GMBACJEEACH<Animator>("mAnimator_Root");
			KNLOEPNJDIK.keepAnimatorControllerStateOnDisable = true;
		}
	}
}
