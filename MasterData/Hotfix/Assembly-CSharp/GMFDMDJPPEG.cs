using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class GMFDMDJPPEG : LBANGBHCMHN
{
	[CompilerGenerated]
	private sealed class EHOGMIBBBLB
	{
		public GMFDMDJPPEG _003C_003E4__this;

		public KKLFNLOPMHB skillCastInfo;

		internal void BNLEHKCAMLL(object o)
		{
			_003C_003E4__this.OBOONDNMPED<NFFHCJLDBBI>(skillCastInfo);
		}

		public EHOGMIBBBLB()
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
	}

	private List<GEDOJPFMCMG> GHLOLLPAJBG = new List<GEDOJPFMCMG>();

	private AJKNCHEJGEA DEPDHNIBCJB;

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		EHOGMIBBBLB CS_0024_003C_003E8__locals4 = new EHOGMIBBBLB();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		if (LCHDHKPOFMB != null)
		{
			PIHGHGCMMEA = (KKLFNLOPMHB)LCHDHKPOFMB;
		}
		OGNDAJIEOHA oGNDAJIEOHA = IMGJCKONECM;
		OBLFJLMNIND(ABMFGNDBCDL.NamePlate, ABMFGNDBCDL.UnitInfo);
		BACPBJAAMDE bACPBJAAMDE = Singleton<BACPBJAAMDE>.Instance;
		bACPBJAAMDE.KGLBMNBHBCE();
		bACPBJAAMDE.FEGJJICOOGI(KKBEGBNPCPP.Highlight, DKEGFJLECIO.HIPMAIDPKOC(oGNDAJIEOHA.MPENGFBMNJI));
		bACPBJAAMDE.FOCODIFONDK();
		GHLOLLPAJBG.Clear();
		GHLOLLPAJBG.Add(oGNDAJIEOHA.MPENGFBMNJI);
		Singleton<MessageSystemEx>.Instance.SendMessage(619u, null);
		float pBJNMIALFIJ = (float)LKPKEOCIFAI.CAHFMCNKGKL.PHLPAEPEGOA;
		OGAHJJLDFAI.GHJINGEHKHC.APKGNOEACAI();
		GameRoot.Instance.ICHKGJAMJHP(LHAKAMMMCHM: false);
		CS_0024_003C_003E8__locals4.skillCastInfo = PIHGHGCMMEA;
		DEPDHNIBCJB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(pBJNMIALFIJ, (object o) =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.OBOONDNMPED<NFFHCJLDBBI>(CS_0024_003C_003E8__locals4.skillCastInfo);
		});
	}

	protected override bool ENKPPBOPDPI(Vector2 CDNBFBNDOAL, int CBGFDCIAHJH)
	{
		return true;
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, global::LKIEDBJHDOG<IMACBEIAMOK> PPDCFMMNJGJ)
	{
		GameRoot.Instance.ICHKGJAMJHP(LHAKAMMMCHM: true);
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
	}
}
