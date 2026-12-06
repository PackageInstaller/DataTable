using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;

public class FMAKLGJJICM : LHBAPFDOGEF
{
	protected override global::KKOINPFMOIF<uint> FCMKOPGAECE()
	{
		global::KKOINPFMOIF<uint> kKOINPFMOIF = new global::KKOINPFMOIF<uint>();
		kKOINPFMOIF.OMFFJCOCGIF(new IAOGNGJAFKH());
		kKOINPFMOIF.OMFFJCOCGIF(new CKBOGCABFCI());
		return kKOINPFMOIF;
	}

	protected override SuperGridScrollerController NOEIKDNGCCF()
	{
		return BPLLFLAGILB.AODKOJBJGEC();
	}

	protected override void GMEFNBIMCGK(LoopGridViewItem OIAPNLFMIFI)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xFC*/;
	}

	protected override void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is OMNGGJFMJCM oMNGGJFMJCM)
		{
			oMNGGJFMJCM.PKBKGFGNFBL(AEHOBKJIEPP.get_Item(JFDBEBMJNEE));
			oMNGGJFMJCM.OCJHPGDFPFE(AEHOBKJIEPP.get_Item(JFDBEBMJNEE) == LLJFBGEOGHE);
			oMNGGJFMJCM.BIAOPJMJOEO(CFHIPHDPNFF);
		}
	}

	protected override void DGJBJBDPNMD(List<uint> IMLHJMNMDNG)
	{
		BHBKBMJLPOC.Clear();
		OFKKIJKFKDA dataById = LKPKEOCIFAI.EGFIDGNJPGB.GetDataById(12L);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (dataById2 != null)
			{
				IJPAGDNBOOA dataById3 = LKPKEOCIFAI.DEHLHNGNLDD.GetDataById(PLNOKHGIEKN.HFKGKBDACPP((LGKMAACCKOO)dataById2.PAPJDGEPNMB, dataById2.IHCHOJFOAAJ));
				if (dataById3 != null && HOMJKCMHFCE.LCKCNCHCODK(dataById3.IHCHOJFOAAJ, HOMJKCMHFCE.AMIMOHLAOML.PlayerAvatarHead) && !dataById3.KOFHBELEBAE && (GGFKMNJJDLE == 0 || GGFKMNJJDLE == dataById3.PIBBACCGMAL) && (!dataById3.BDOACHPHOKE || Singleton<NHMFHBPOCJF>.Instance.IEMBEHPHOOG(12u, dataById3.IHCHOJFOAAJ)))
				{
					BHBKBMJLPOC.Add(dataById2.IHCHOJFOAAJ);
				}
			}
		}
	}
}
