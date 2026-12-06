using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OEDJMJNBNBA : MMHKKFIMPOO
{
	private LuaBindingNew BPANDBJGFNB;

	private Image FIEILNIJNOI;

	private Image EMHBFJNHNHC;

	private Image DOBMMGEAMGH;

	private Animator KNLOEPNJDIK;

	private AJKNCHEJGEA IGGJIGCDGHA;

	private float NIPMKFJNDAO = 1.5f;

	private float PJEKBGHMFEI = 0.4f;

	public override void BCHALHMDDGC()
	{
		base.BCHALHMDDGC();
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(NIPMKFJNDAO, AKPGFBCHOBE);
		FIEILNIJNOI.color = JPCDKDEOKMG.DEMILDDLMBN;
		EMHBFJNHNHC.color = JPCDKDEOKMG.DEMILDDLMBN;
		DOBMMGEAMGH.color = JPCDKDEOKMG.DEMILDDLMBN;
	}

	private void AKPGFBCHOBE(object BPNAMLNEDMJ)
	{
		KNLOEPNJDIK.ResetTrigger("FadeOut");
		KNLOEPNJDIK.SetTrigger("FadeOut");
	}

	protected override void FAGHHFMMNLH()
	{
		OGJIJAEAKOI = "ActivityMiniGame/Shoot/ShootModeUnlockTips.prefab";
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
		BPANDBJGFNB = HKHNLOMKDMN.GetComponent<LuaBindingNew>();
		FIEILNIJNOI = BPANDBJGFNB.GMBACJEEACH<Image>("mImg_ImgLine");
		EMHBFJNHNHC = BPANDBJGFNB.GMBACJEEACH<Image>("mImg_ImgDeco");
		DOBMMGEAMGH = BPANDBJGFNB.GMBACJEEACH<Image>("mImg_ImgBgGlow");
		KNLOEPNJDIK = BPANDBJGFNB.GMBACJEEACH<Animator>("mAnimator_Root");
		HKHNLOMKDMN.transform.SetParent(PDOCNHDPILG.NPPKNPJMJNP.transform);
		NBDCJEFOPML = HKHNLOMKDMN.transform;
		RectTransform component = HKHNLOMKDMN.GetComponent<RectTransform>();
		component.offsetMin = Vector2.zero;
		component.offsetMax = Vector2.zero;
		HKHNLOMKDMN.transform.localScale = Vector3.one;
		HKHNLOMKDMN.transform.localPosition = Vector3.zero;
	}

	public OEDJMJNBNBA(IMPPAIPJKPA DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
	}

	public override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
	}
}
