using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;

public abstract class LHBAPFDOGEF : PBBCFNKALNM
{
	protected List<uint> BHBKBMJLPOC;

	protected List<uint> AEHOBKJIEPP;

	protected uint LLJFBGEOGHE;

	private SuperGridScrollerController GOOGACEHMBD;

	private ScrollListChild FGNCEMMHOBD;

	private global::LGNCCELJDJA<uint> OIPDCCINAEA;

	private global::KKOINPFMOIF<uint> LDKFAALMELB;

	private global::MBKFJEICOHH<uint> HHGJGKPMJKE;

	protected abstract void GMEFNBIMCGK(LoopGridViewItem OIAPNLFMIFI);

	protected abstract void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI);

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

	protected override void OHFINPJHGHO()
	{
		GOOGACEHMBD = NOEIKDNGCCF();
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

	protected abstract void DGJBJBDPNMD(List<uint> IMLHJMNMDNG);

	protected override void FAGHHFMMNLH()
	{
		BHBKBMJLPOC = new List<uint>();
		AEHOBKJIEPP = new List<uint>();
		HHGJGKPMJKE = OPBCNPOJIDL.NEIMAIGGBMD();
		LDKFAALMELB = FCMKOPGAECE();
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

	private void BAPLPIKFMKH()
	{
		GOOGACEHMBD.FNDPOPNPFMI = GMEFNBIMCGK;
		GOOGACEHMBD.PLPAJEHLGFB = LONFKADMIAH;
		OIPDCCINAEA.NKLIGFJCJCC(DJJFHDEKPOL);
	}

	private void DGJBJBDPNMD()
	{
		BHBKBMJLPOC.Clear();
		DGJBJBDPNMD(BHBKBMJLPOC);
		int num = 0;
		for (int i = 0; i < BHBKBMJLPOC.Count; i++)
		{
			if (Singleton<NHMFHBPOCJF>.Instance.IEMBEHPHOOG(BHBKBMJLPOC.get_Item(i)))
			{
				num++;
			}
		}
		BPLLFLAGILB.IAFAKCGDJNO(num);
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

	private void DJJFHDEKPOL()
	{
		CNOJEBGJKCK();
		OOBMAFNFHCM();
	}

	protected abstract SuperGridScrollerController NOEIKDNGCCF();

	private void GIJKHKOKNJF()
	{
		GOOGACEHMBD.FNDPOPNPFMI = null;
		GOOGACEHMBD.PLPAJEHLGFB = null;
		OIPDCCINAEA.NKLIGFJCJCC(null);
	}

	protected override void CGECMKLPJAO()
	{
		BPLLFLAGILB.CNKLBGJDCPN(AEHOBKJIEPP.Count <= 0);
		GOOGACEHMBD.KJKHOEOBEPE(AEHOBKJIEPP.Count > 0);
		if (AEHOBKJIEPP.Count > 0)
		{
			GOOGACEHMBD.HCGEOCMKBIB();
			GOOGACEHMBD.FHFAPLPACHG(AEHOBKJIEPP.Count);
			GOOGACEHMBD.OOBMAFNFHCM();
		}
	}

	protected abstract global::KKOINPFMOIF<uint> FCMKOPGAECE();

	protected override void EHDECDJMEMJ()
	{
		DGJBJBDPNMD();
		CNOJEBGJKCK();
		OOBMAFNFHCM();
	}

	protected void CFHIPHDPNFF(uint KOKKEMABOMA)
	{
		HIJJIMEACLD(KOKKEMABOMA);
		OJJOGEKAMEK();
	}

	protected void HIJJIMEACLD(uint KOKKEMABOMA)
	{
		if (LLJFBGEOGHE != KOKKEMABOMA)
		{
			LLJFBGEOGHE = KOKKEMABOMA;
			LFPKAMKDNLC?.Invoke(LLJFBGEOGHE);
		}
	}

	protected override void MHEEICBDOEE()
	{
	}
}
