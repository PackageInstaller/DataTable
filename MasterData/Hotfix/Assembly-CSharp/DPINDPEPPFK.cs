using CommonFrameWork;
using DG.Tweening;
using UnityEngine;

public class DPINDPEPPFK : DBNIBECPPNB
{
	private float PDKKNHPGPGE = 0.1f;

	private float IKALFBEIPAJ = 0.3f;

	private float GNHEHIPCKPI = 0.9f;

	public override void BCHALHMDDGC()
	{
		OJGKOCIAEIO oJGKOCIAEIO = (OJGKOCIAEIO)(JHCEICKGPPH = new OJGKOCIAEIO(HKHNLOMKDMN));
		oJGKOCIAEIO.ACHMCPDFFNM.text = JPCDKDEOKMG.MHOFLKEJDII;
		oJGKOCIAEIO.JNIFLDMOINM.text = JPCDKDEOKMG.GLGDPHENICM;
		oJGKOCIAEIO.MFAHPGLGMLI.gameObject.SetActive(JPCDKDEOKMG.KKNJLNOCKJM == 1);
		oJGKOCIAEIO.HIFLHOMCCEK.gameObject.SetActive(JPCDKDEOKMG.KKNJLNOCKJM == 0);
		if (JPCDKDEOKMG.KKNJLNOCKJM == 1)
		{
			oJGKOCIAEIO.JNIFLDMOINM.color = BJELBPNBMGF.JPDCCPKBBJJ("FF5E41");
		}
		else
		{
			oJGKOCIAEIO.JNIFLDMOINM.color = BJELBPNBMGF.JPDCCPKBBJJ("F0AF14");
		}
		Tween t = oJGKOCIAEIO.KPBFJPDCEGC.DOFade(0f, IKALFBEIPAJ);
		t.SetDelay(PDKKNHPGPGE);
		LCMOMCEOIIA = DOTween.Sequence();
		LCMOMCEOIIA.AppendInterval(GNHEHIPCKPI);
		LCMOMCEOIIA.Append(t);
		LCMOMCEOIIA.AppendCallback(IGMJLLLLIGG);
	}

	protected override void FAGHHFMMNLH()
	{
		OGJIJAEAKOI = "UICommonFramework/ComItemNumLimitItem.prefab";
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
		HKHNLOMKDMN.transform.SetParent(PDOCNHDPILG.LBFFOBBGKKB.transform);
		NBDCJEFOPML = HKHNLOMKDMN.transform;
		Animator component = HKHNLOMKDMN.GetComponent<Animator>();
		if (component != null)
		{
			PDKKNHPGPGE = component.GetCurrentAnimatorClipInfo(0)[0].clip.length;
		}
		RectTransform component2 = HKHNLOMKDMN.GetComponent<RectTransform>();
		component2.offsetMin = Vector2.zero;
		component2.offsetMax = Vector2.zero;
		HKHNLOMKDMN.transform.localScale = Vector3.one;
		HKHNLOMKDMN.transform.localPosition = Vector3.zero;
	}

	public DPINDPEPPFK(IMPPAIPJKPA DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
	}
}
