using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;

public class LPGDJILDBNK : PBBCFNKALNM
{
	private List<uint> BHBKBMJLPOC;

	private List<uint> AEHOBKJIEPP;

	private uint LLJFBGEOGHE;

	private SuperGridScrollerController GOOGACEHMBD;

	private ScrollListChild FGNCEMMHOBD;

	private global::LGNCCELJDJA<uint> OIPDCCINAEA;

	private global::KKOINPFMOIF<uint> LDKFAALMELB;

	private global::MBKFJEICOHH<uint> HHGJGKPMJKE;

	private void DGJBJBDPNMD()
	{
		BHBKBMJLPOC.Clear();
		OFKKIJKFKDA dataById = LKPKEOCIFAI.EGFIDGNJPGB.GetDataById(39L);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (dataById2 != null)
			{
				ILEOMOLBNLL dataById3 = LKPKEOCIFAI.IGOODPMMKDI.GetDataById(PLNOKHGIEKN.HFKGKBDACPP((LGKMAACCKOO)dataById2.PAPJDGEPNMB, dataById2.IHCHOJFOAAJ));
				if (dataById3 != null && HOMJKCMHFCE.LCKCNCHCODK(dataById3.IHCHOJFOAAJ, HOMJKCMHFCE.AMIMOHLAOML.PlayerAvatarHeadFrame) && !dataById3.KOFHBELEBAE && (GGFKMNJJDLE == 0 || GGFKMNJJDLE == dataById3.PIBBACCGMAL) && (!dataById3.BDOACHPHOKE || Singleton<NHMFHBPOCJF>.Instance.IEMBEHPHOOG((uint)dataById2.PAPJDGEPNMB, dataById3.IHCHOJFOAAJ)))
				{
					BHBKBMJLPOC.Add(dataById2.IHCHOJFOAAJ);
				}
			}
		}
		int num = 0;
		for (int j = 0; j < BHBKBMJLPOC.Count; j++)
		{
			if (Singleton<NHMFHBPOCJF>.Instance.IEMBEHPHOOG(BHBKBMJLPOC.get_Item(j)))
			{
				num++;
			}
		}
		BPLLFLAGILB.IAFAKCGDJNO(num);
	}

	private void GMEFNBIMCGK(LoopGridViewItem OIAPNLFMIFI)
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

	private void CFHIPHDPNFF(uint KOKKEMABOMA)
	{
		HIJJIMEACLD(KOKKEMABOMA);
		OJJOGEKAMEK();
	}

	private void OJJOGEKAMEK()
	{
		List<LoopGridViewItem> list = GOOGACEHMBD.MPMPDFCPKKC();
		for (int i = 0; i < list.Count; i++)
		{
			LoopGridViewItem loopGridViewItem = list.get_Item(i);
			if (loopGridViewItem.GHBBPPICJHA)
			{
				LONFKADMIAH(loopGridViewItem.CKBCDPFIMLH, loopGridViewItem);
			}
		}
	}

	protected override void CBNHIAGIGNK()
	{
		GIJKHKOKNJF();
		OIPDCCINAEA.MHEEICBDOEE();
		OIPDCCINAEA = null;
		FGNCEMMHOBD.PNIJEOPHBEE();
		LDKFAALMELB.JLJGBFMEMMH(0, JOOGCPECIOF: false);
		HHGJGKPMJKE.KEBILAJFAKG();
		LLJFBGEOGHE = 0u;
		GOOGACEHMBD.FHFAPLPACHG(0);
		GOOGACEHMBD.KJKHOEOBEPE(JLDANEKNAAH: false);
		GOOGACEHMBD = null;
	}

	private void GIJKHKOKNJF()
	{
		GOOGACEHMBD.FNDPOPNPFMI = null;
		GOOGACEHMBD.PLPAJEHLGFB = null;
		OIPDCCINAEA.NKLIGFJCJCC(null);
	}

	private void BAPLPIKFMKH()
	{
		GOOGACEHMBD.FNDPOPNPFMI = GMEFNBIMCGK;
		GOOGACEHMBD.PLPAJEHLGFB = LONFKADMIAH;
		OIPDCCINAEA.NKLIGFJCJCC(DJJFHDEKPOL);
	}

	protected override void EHDECDJMEMJ()
	{
		DGJBJBDPNMD();
		CNOJEBGJKCK();
		OOBMAFNFHCM();
	}

	protected override void CGECMKLPJAO()
	{
		BPLLFLAGILB.CNKLBGJDCPN(AEHOBKJIEPP.Count <= 0);
		GOOGACEHMBD.KJKHOEOBEPE(AEHOBKJIEPP.Count > 0);
		if (AEHOBKJIEPP.Count > 0)
		{
			GOOGACEHMBD.FHFAPLPACHG(AEHOBKJIEPP.Count);
			GOOGACEHMBD.OOBMAFNFHCM();
			GOOGACEHMBD.HCGEOCMKBIB();
		}
	}

	protected override void OHFINPJHGHO()
	{
		GOOGACEHMBD = BPLLFLAGILB.AODKOJBJGEC();
		FGNCEMMHOBD = BPLLFLAGILB.AAECOBLFBOL();
		GOOGACEHMBD.KJKHOEOBEPE(JLDANEKNAAH: true);
		OIPDCCINAEA = new global::LGNCCELJDJA<uint>(FGNCEMMHOBD.JBJILGPFMHJ());
		OIPDCCINAEA.NAFGAOGMPCM(HHGJGKPMJKE);
		OIPDCCINAEA.PJPEGLDDFMD(LDKFAALMELB);
		OIPDCCINAEA.EFJIODBJOIO(ENKHOOOFNMP: true);
		BAPLPIKFMKH();
		DGJBJBDPNMD();
		CNOJEBGJKCK();
		OOBMAFNFHCM();
		LFPKAMKDNLC?.Invoke(LLJFBGEOGHE);
	}

	private void CNOJEBGJKCK()
	{
		HHGJGKPMJKE.GMFJBJADNIP(BHBKBMJLPOC, AEHOBKJIEPP);
		LDKFAALMELB.JDFJOKBIIHK(AEHOBKJIEPP);
		uint kOKKEMABOMA = 0u;
		if (AEHOBKJIEPP.Count > 0)
		{
			kOKKEMABOMA = AEHOBKJIEPP.get_Item(0);
		}
		HIJJIMEACLD(kOKKEMABOMA);
		GOOGACEHMBD.CHMBEHKCGJE(0);
	}

	protected override void FAGHHFMMNLH()
	{
		BHBKBMJLPOC = new List<uint>();
		AEHOBKJIEPP = new List<uint>();
		HHGJGKPMJKE = new global::MBKFJEICOHH<uint>();
		HHGJGKPMJKE.HMPMAJCDNJF(new global::PBICOGFMMKG<uint>
		{
			MHCLLDKNEPE = HOMJKCMHFCE.OEFJKLGKDEC(590034),
			KDNAHLLNEFB = new List<global::ACIGHLFFJGI<uint>>
			{
				new OGEKOPLKDGG(),
				new HOFLLAJDIBE()
			}
		});
		LDKFAALMELB = new global::KKOINPFMOIF<uint>();
		LDKFAALMELB.OMFFJCOCGIF(new MBLFCBDCAGL());
		LDKFAALMELB.OMFFJCOCGIF(new PFMEPKKFBNI());
	}

	protected override void MHEEICBDOEE()
	{
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is OMNGGJFMJCM oMNGGJFMJCM)
		{
			oMNGGJFMJCM.PKBKGFGNFBL(AEHOBKJIEPP.get_Item(JFDBEBMJNEE));
			oMNGGJFMJCM.OCJHPGDFPFE(AEHOBKJIEPP.get_Item(JFDBEBMJNEE) == LLJFBGEOGHE);
			oMNGGJFMJCM.BIAOPJMJOEO(CFHIPHDPNFF);
		}
	}

	private void DJJFHDEKPOL()
	{
		CNOJEBGJKCK();
		OOBMAFNFHCM();
	}

	private void HIJJIMEACLD(uint KOKKEMABOMA)
	{
		if (LLJFBGEOGHE != KOKKEMABOMA)
		{
			LLJFBGEOGHE = KOKKEMABOMA;
			LFPKAMKDNLC?.Invoke(LLJFBGEOGHE);
		}
	}
}
