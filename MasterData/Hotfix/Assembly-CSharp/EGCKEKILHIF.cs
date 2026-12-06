using System;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;

public class EGCKEKILHIF : DBNIBECPPNB
{
	[CompilerGenerated]
	private sealed class CIHPCKJKANE
	{
		public EGCKEKILHIF _003C_003E4__this;

		public NAJOOAELIGJ mNewView;

		public Action<object> _003C_003E9__1;

		public CIHPCKJKANE()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void ENIIMKHADLE(object o)
		{
			if (_003C_003E4__this.HKHNLOMKDMN != null)
			{
				mNewView.BOEHHJNMLAE.SetTrigger("FadeOut");
			}
			_003C_003E4__this.OPGNFJILAEI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.4f, (object mObj) =>
			{
				_003C_003E4__this.MHEEICBDOEE();
			});
		}

		internal void JKGIENFBGPH(object mObj)
		{
			_003C_003E4__this.MHEEICBDOEE();
		}
	}

	private AJKNCHEJGEA LHOHBODNCDL;

	private AJKNCHEJGEA OPGNFJILAEI;

	private AJKNCHEJGEA MDGPODGNAPE;

	private bool AGJGNLMMCBP;

	private IPBMGBAOIHH.GKEKIPEOKAJ CFDGCPLPGOM;

	protected override void FAGHHFMMNLH()
	{
		OGJIJAEAKOI = "Lobby/LobbyChrLoveTipsItem.prefab";
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
		HKHNLOMKDMN.transform.SetParent(PDOCNHDPILG.CHFKOMJBFCL.transform);
		NBDCJEFOPML = HKHNLOMKDMN.transform;
		RectTransform component = HKHNLOMKDMN.GetComponent<RectTransform>();
		component.offsetMin = Vector2.zero;
		component.offsetMax = Vector2.zero;
		HKHNLOMKDMN.transform.localScale = Vector3.one;
		HKHNLOMKDMN.transform.localPosition = Vector3.zero;
	}

	public EGCKEKILHIF(IMPPAIPJKPA DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
		CFDGCPLPGOM = DMLAAAJAFLL.APBNHMNJAFL;
	}

	public override void MHEEICBDOEE()
	{
		if (!AGJGNLMMCBP)
		{
			AGJGNLMMCBP = true;
			if (PDOCNHDPILG.APMGDPHJIKB.Count > 0)
			{
				PDOCNHDPILG.APMGDPHJIKB.Dequeue();
			}
			base.MHEEICBDOEE();
			if (LHOHBODNCDL != null)
			{
				LHOHBODNCDL.OFCHJEBIIKP();
			}
			if (OPGNFJILAEI != null)
			{
				OPGNFJILAEI.OFCHJEBIIKP();
			}
			if (MDGPODGNAPE != null)
			{
				MDGPODGNAPE.OFCHJEBIIKP();
			}
			if (PDOCNHDPILG.HDHBEAGJJGA.Count > 0)
			{
				KGMAHEHMOFI kGMAHEHMOFI = PDOCNHDPILG.HDHBEAGJJGA.Dequeue();
				kGMAHEHMOFI.BCHALHMDDGC();
				PDOCNHDPILG.APMGDPHJIKB.Enqueue(kGMAHEHMOFI);
			}
		}
	}

	public override void BCHALHMDDGC()
	{
		CIHPCKJKANE CS_0024_003C_003E8__locals12 = new CIHPCKJKANE();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		NAJOOAELIGJ jHCEICKGPPH = new NAJOOAELIGJ(HKHNLOMKDMN);
		JHCEICKGPPH = jHCEICKGPPH;
		CS_0024_003C_003E8__locals12.mNewView = JHCEICKGPPH as NAJOOAELIGJ;
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(CFDGCPLPGOM.OMPKIALFHKL);
		CS_0024_003C_003E8__locals12.mNewView.JLAOPHIJGLJ.sprite = APCFNMEIDEM.MGDHICNJGFG("Avatar", dataById.CLPIBAHMDDP);
		CS_0024_003C_003E8__locals12.mNewView.GEJDEBKKECA.color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById.LLHOLOLDGHL);
		CS_0024_003C_003E8__locals12.mNewView.DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.MOLMKCBPIAH);
		if (CFDGCPLPGOM.BGEPPJKBMOK)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < CFDGCPLPGOM.NBGJBKAKGMN.Count; i++)
			{
				BBIPLPPPFFN bBIPLPPPFFN = CFDGCPLPGOM.NBGJBKAKGMN.get_Item(i);
				OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(bBIPLPPPFFN.CICBJAGANKJ);
				stringBuilder.Append(JPKBLHJDOAI.MEKONCAOKFG(dataById2.MOLMKCBPIAH));
				stringBuilder.Append(" +" + bBIPLPPPFFN.KPLBBCMGMKJ);
			}
			CS_0024_003C_003E8__locals12.mNewView.BALPIFAECBK.text = stringBuilder.ToString();
		}
		else
		{
			CS_0024_003C_003E8__locals12.mNewView.BALPIFAECBK.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(800816), CFDGCPLPGOM.ONAHILOCLMM - CFDGCPLPGOM.DALKKPFGNAM);
		}
		new HEGCPBKNPCI(CS_0024_003C_003E8__locals12.mNewView.HBBDFHFLGKA.GHHMGPGKEBD()).PKBKGFGNFBL(Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(CFDGCPLPGOM.OMPKIALFHKL));
		LCMOMCEOIIA = DOTween.Sequence();
		LHOHBODNCDL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object o) =>
		{
			if (CS_0024_003C_003E8__locals12._003C_003E4__this.HKHNLOMKDMN != null)
			{
				CS_0024_003C_003E8__locals12.mNewView.BOEHHJNMLAE.SetTrigger("FadeOut");
			}
			CS_0024_003C_003E8__locals12._003C_003E4__this.OPGNFJILAEI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.4f, (object mObj) =>
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.MHEEICBDOEE();
			});
		});
	}
}
