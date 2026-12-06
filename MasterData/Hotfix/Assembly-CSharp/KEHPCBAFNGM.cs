using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using UnityEngine;

public class KEHPCBAFNGM : DBNIBECPPNB
{
	private float PDKKNHPGPGE = 0.1f;

	private float IKALFBEIPAJ = 0.3f;

	private bool BOOBOKNFLPF;

	public override void BCHALHMDDGC()
	{
		if (Singleton<DAKEBNIBNDP>.Instance.PIEJBGJKCNG)
		{
			Singleton<MessageSystemEx>.Instance.AddListener(1135u, FCPNLOODNJG);
			BOOBOKNFLPF = true;
		}
		else
		{
			NEMDMEMCOFH();
		}
	}

	protected override void FAGHHFMMNLH()
	{
		OGJIJAEAKOI = "UICommonFramework/TaskCompleteTipsItemV2.prefab";
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
		HKHNLOMKDMN.transform.SetParent(PDOCNHDPILG.KHLNGIHBNPD.transform);
		HKHNLOMKDMN.transform.localPosition = new Vector3(HKHNLOMKDMN.transform.localPosition.x, HKHNLOMKDMN.transform.localPosition.y, 0f);
		NBDCJEFOPML = HKHNLOMKDMN.transform;
		Animator component = HKHNLOMKDMN.GetComponent<Animator>();
		if (component != null)
		{
			AnimatorClipInfo[] currentAnimatorClipInfo = component.GetCurrentAnimatorClipInfo(0);
			if (currentAnimatorClipInfo != null && currentAnimatorClipInfo.Length != 0)
			{
				PDKKNHPGPGE = currentAnimatorClipInfo[0].clip.length;
			}
		}
		RectTransform component2 = HKHNLOMKDMN.GetComponent<RectTransform>();
		component2.offsetMin = Vector2.zero;
		component2.offsetMax = Vector2.zero;
		HKHNLOMKDMN.transform.localScale = Vector3.one;
		HKHNLOMKDMN.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public KEHPCBAFNGM(IMPPAIPJKPA DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
	}

	private void FCPNLOODNJG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1135u, FCPNLOODNJG);
		BOOBOKNFLPF = false;
		NEMDMEMCOFH();
	}

	public override void MHEEICBDOEE()
	{
		if (BOOBOKNFLPF)
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(1135u, FCPNLOODNJG);
		}
		BOOBOKNFLPF = false;
		base.MHEEICBDOEE();
	}

	private void NEMDMEMCOFH()
	{
		HKHNLOMKDMN.KJKHOEOBEPE(JLDANEKNAAH: true);
		NFDLPDPMOLI nFDLPDPMOLI = (NFDLPDPMOLI)(JHCEICKGPPH = new NFDLPDPMOLI(HKHNLOMKDMN));
		nFDLPDPMOLI.ACHMCPDFFNM.text = JPCDKDEOKMG.MHOFLKEJDII;
		nFDLPDPMOLI.JNIFLDMOINM.text = JPCDKDEOKMG.GLGDPHENICM;
		if (JPCDKDEOKMG.HNPMAKOFEGO != 0)
		{
			nFDLPDPMOLI.KDCJNDIPCAP.KJKHOEOBEPE(JLDANEKNAAH: true);
			nFDLPDPMOLI.GCLAMIDCKEG.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (!MFOJJCADFLK.FNGCCMMKDEK(JPCDKDEOKMG.PNGCMDKCJHK))
			{
				nFDLPDPMOLI.KDCJNDIPCAP.sprite = APCFNMEIDEM.JIKIBDEHGJJ(JPCDKDEOKMG.PNGCMDKCJHK);
			}
		}
		else
		{
			nFDLPDPMOLI.KDCJNDIPCAP.KJKHOEOBEPE(JLDANEKNAAH: false);
			nFDLPDPMOLI.GCLAMIDCKEG.KJKHOEOBEPE(JLDANEKNAAH: true);
			nFDLPDPMOLI.GCLAMIDCKEG.sprite = APCFNMEIDEM.EPMBEENHLMD(JPCDKDEOKMG.PNGCMDKCJHK);
		}
		LCMOMCEOIIA = DOTween.Sequence();
		LCMOMCEOIIA.AppendInterval(PDKKNHPGPGE);
		Tween t = nFDLPDPMOLI.KPBFJPDCEGC.DOFade(0f, IKALFBEIPAJ);
		t.SetDelay(PDKKNHPGPGE);
		LCMOMCEOIIA.Append(t);
		LCMOMCEOIIA.AppendCallback(IGMJLLLLIGG);
	}
}
