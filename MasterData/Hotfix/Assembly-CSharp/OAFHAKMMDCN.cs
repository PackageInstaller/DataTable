using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;

public class OAFHAKMMDCN : global::IDMLPJNFGGC<OAFHAKMMDCN>
{
	private MapField<uint, LAONMGCHOKP> HGGOKMHCPGA = new MapField<uint, LAONMGCHOKP>();

	public int KGJJGCJAIEM;

	private const uint NHNKMBPDIMJ = 5u;

	private AJKNCHEJGEA DKMMIGFOINO;

	public void ECJIMCMOBGN(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FJNINPGBBAN dKMPBDOFJNA = new FJNINPGBBAN();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public override void PDMONGPIPCG()
	{
	}

	public void DDJABLEIAOO(uint FFKOCPJABGH, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
	}

	public override void PLHFJANIKPL()
	{
		if (DKMMIGFOINO != null)
		{
			DKMMIGFOINO.OFCHJEBIIKP();
			DKMMIGFOINO = null;
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		uint num2 = NJLJGIPKOMP.CMICHFAEINJ();
		num2 += 18002;
		if (num <= num2)
		{
			uint num3 = num2 - num;
			DKMMIGFOINO = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num3, (object BPHHALPPCME) =>
			{
				FCJANODCMOJ();
			});
		}
	}

	private void JFPHEJJEHDI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LPMJBJNIIGE();
	}

	[CompilerGenerated]
	private void BGEGFHFCHBC(object BPHHALPPCME)
	{
		FCJANODCMOJ();
	}

	private void PEJOALFAGOB(CEGCCCFBJDG FJIJPJEHALB)
	{
		HGGOKMHCPGA = FJIJPJEHALB.NKOAIOIFDGG;
	}

	public void CLINNMFEKDI(uint FJGOPDGHPHJ, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		JJKNCOLEFOO = (FPMEMJGMAJF)Delegate.Combine(JJKNCOLEFOO, (FPMEMJGMAJF)((int errorCode) =>
		{
			if (errorCode == -1000001)
			{
				OHACBPLNIHN oHACBPLNIHN = new OHACBPLNIHN(0u, 0u, 3u);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.WishLog, null, oHACBPLNIHN);
			}
		}));
		Singleton<JIOGEJPBIEP>.Instance.IGLNNJHPFNJ(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Amo, FJGOPDGHPHJ, JJKNCOLEFOO);
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<CEGCCCFBJDG>(AFKDMDMGOAJ.MsgScGetActivityAmo, PEJOALFAGOB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6003u, GPGPEGBEEJH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1422u, JFPHEJJEHDI);
	}

	public int GFGAJJLNEGP(uint KLJKMAEPHNN, uint FJGOPDGHPHJ)
	{
		int num = 0;
		if (HGGOKMHCPGA.TryGetValue(KLJKMAEPHNN, out var value))
		{
			foreach (LMNMOFMDKGN item in value.LGGHKAONLII)
			{
				AODKIODEIAG dataById = LKPKEOCIFAI.BHIBDCJKCIO.GetDataById(item.FHIJJKLFAHG);
				if (dataById != null)
				{
					num = Mathf.Max(num, int.Parse(dataById.AONOBFFFPFK));
				}
			}
		}
		AODKIODEIAG dataById2 = LKPKEOCIFAI.BHIBDCJKCIO.GetDataById(FJGOPDGHPHJ);
		if (dataById2 != null)
		{
			return int.Parse(dataById2.AONOBFFFPFK) - num;
		}
		return 0;
	}

	public override void NNMHNLKPCHP()
	{
		BCFPBHNMAOC();
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		if (HGGOKMHCPGA.TryGetValue(BBADBPKMNDA, out var _))
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.LONBGCLCHFM.GetDataById(BBADBPKMNDA).NEFEJDJNENA;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				uint jKOMLNGMAKK = repeatedField[i];
				if (!PDMMNBBILFB(jKOMLNGMAKK))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	private void GPGPEGBEEJH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA != null && DKMPBDOFJNA.PGLIFEADPLM.OEBLPCEKBCC(0u) == 19)
		{
			LPMJBJNIIGE();
		}
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		/*Error: Invalid branch target*/;
	}

	public void LJJGBDOMKJG(uint BBADBPKMNDA, uint BGDLOFGKLPM)
	{
		if (!NFDJDLKHJMA(BBADBPKMNDA, BGDLOFGKLPM) && NFIENMKLBKK(BBADBPKMNDA, BGDLOFGKLPM))
		{
			Singleton<AGGGDPHMFMI>.Instance.OFPCPLKAOGN(BBADBPKMNDA, BGDLOFGKLPM);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(JCMFDADMGFG());
		}
	}

	public MapField<uint, LAONMGCHOKP> LMCCLMMPCHF()
	{
		return HGGOKMHCPGA;
	}

	public uint CFGCPCKAMNN(uint FJGOPDGHPHJ)
	{
		return Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Amo, FJGOPDGHPHJ);
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		ALNLMMKGLIL dataById = LKPKEOCIFAI.LONBGCLCHFM.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return 0u;
		}
		RepeatedField<uint> repeatedField = dataById.HLCMLKBLLOM;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint num = repeatedField[i];
			AODKIODEIAG dataById2 = LKPKEOCIFAI.BHIBDCJKCIO.GetDataById(num);
			bool flag = PDMMNBBILFB(dataById2.IHCHOJFOAAJ);
			if ((DLCODAEPGOI(dataById2.IHCHOJFOAAJ) && !flag) || NFIENMKLBKK(BBADBPKMNDA, dataById2.IHCHOJFOAAJ))
			{
				return 1u;
			}
		}
		return 0u;
	}

	public bool PDMMNBBILFB(uint JKOMLNGMAKK)
	{
		return Singleton<JIOGEJPBIEP>.Instance.CLLAIBHOJJE(19u, JKOMLNGMAKK);
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		if (!Singleton<AGGGDPHMFMI>.Instance.JOOBFFIAAOM(BBADBPKMNDA))
		{
			ECJIMCMOBGN();
		}
		return false;
	}

	public bool NFIENMKLBKK(uint BBADBPKMNDA, uint BGDLOFGKLPM)
	{
		if (NFDJDLKHJMA(BBADBPKMNDA, BGDLOFGKLPM))
		{
			return false;
		}
		return !Singleton<AGGGDPHMFMI>.Instance.KKGKDMGANIP(BBADBPKMNDA, BGDLOFGKLPM);
	}

	public override void AFKBACPDFDO()
	{
		LPGHBBNLIFA();
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<CEGCCCFBJDG>(AFKDMDMGOAJ.MsgScGetActivityAmo, PEJOALFAGOB);
		Singleton<MessageSystemEx>.Instance.AddListener(1422u, JFPHEJJEHDI);
		Singleton<MessageSystemEx>.Instance.AddListener(6003u, GPGPEGBEEJH);
	}

	public LMNMOFMDKGN JFHJAAEECGK(uint KLJKMAEPHNN, uint JIIPEPEMJPO)
	{
		if (HGGOKMHCPGA.TryGetValue(KLJKMAEPHNN, out var value))
		{
			foreach (LMNMOFMDKGN item in value.LGGHKAONLII)
			{
				if (item.FHIJJKLFAHG == JIIPEPEMJPO)
				{
					return item;
				}
			}
		}
		return null;
	}

	public int NJCNKICMBLO(uint FJGOPDGHPHJ)
	{
		return Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA(19u, FJGOPDGHPHJ);
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/Amo";
	}

	public bool NFDJDLKHJMA(uint KLJKMAEPHNN, uint JIIPEPEMJPO)
	{
		if (HGGOKMHCPGA.TryGetValue(KLJKMAEPHNN, out var value))
		{
			foreach (LMNMOFMDKGN item in value.LGGHKAONLII)
			{
				if (item.FHIJJKLFAHG == JIIPEPEMJPO)
				{
					return false;
				}
			}
		}
		return true;
	}

	public override void FCJANODCMOJ()
	{
		DPGHENEPGGC dKMPBDOFJNA = new DPGHENEPGGC();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
	}

	public void KHHNFJKCLJB(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DPGHENEPGGC dKMPBDOFJNA = new DPGHENEPGGC();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public bool DLCODAEPGOI(uint JKOMLNGMAKK)
	{
		foreach (uint item in LKPKEOCIFAI.BHIBDCJKCIO.GetDataById(JKOMLNGMAKK).PBBLNJONGKH)
		{
			if (Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA(19u, item) == 0)
			{
				return false;
			}
		}
		return true;
	}

	public override void HIEEPMPIBJD()
	{
		if (DKMMIGFOINO != null)
		{
			DKMMIGFOINO.OFCHJEBIIKP();
			DKMMIGFOINO = null;
		}
	}
}
