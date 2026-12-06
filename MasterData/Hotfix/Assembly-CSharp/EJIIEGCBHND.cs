using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;

public class EJIIEGCBHND : global::IDMLPJNFGGC<EJIIEGCBHND>
{
	private MapField<uint, HEHAKFLNIJG> FOKGIECGNFO = new MapField<uint, HEHAKFLNIJG>();

	private AJKNCHEJGEA NNPHKLFJIOC;

	public bool IDIHIHDEHBI(uint BBADBPKMNDA)
	{
		if (FOKGIECGNFO.TryGetValue(BBADBPKMNDA, out var _))
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.PNACGJOGENA.GetDataById(BBADBPKMNDA).NCJEBBJBGDG;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				if (Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA(30u, repeatedField[i]) == 1)
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void BJGGOJDLKON(uint BBADBPKMNDA, uint HNPMAKOFEGO, int OPADFCOKLIM, List<uint> DGENDJHBAOM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IMMJAGMNKON iMMJAGMNKON = new IMMJAGMNKON
		{
			BJHIGAPDGBP = BBADBPKMNDA,
			NCJEBBJBGDG = HNPMAKOFEGO,
			JGHOMMNALCB = OPADFCOKLIM
		};
		for (int i = 0; i < DGENDJHBAOM.Count; i++)
		{
			iMMJAGMNKON.AIHNOHMJAKL.Add(DGENDJHBAOM.get_Item(i));
		}
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(iMMJAGMNKON, JJKNCOLEFOO);
	}

	private void PECEHIGFEND(BDBALELOPCM BPNAMLNEDMJ)
	{
		FOKGIECGNFO = BPNAMLNEDMJ.KPOBJBNKLJP;
		LPMJBJNIIGE();
		ODBNANPNBJD();
		Singleton<MessageSystemEx>.Instance.SendMessage(1850u, this);
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		if (FOKGIECGNFO.TryGetValue(BBADBPKMNDA, out var value))
		{
			if (!Singleton<AGGGDPHMFMI>.Instance.PHLDKILCHMB(BBADBPKMNDA, 1))
			{
				return 1u;
			}
			for (int i = 0; i < value.EGBEIKFJMBO.Count; i++)
			{
				if (value.EGBEIKFJMBO[i].BFNMHCFDELN == KFPABHOKLIB.Done)
				{
					return 1u;
				}
			}
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.PNACGJOGENA.GetDataById(BBADBPKMNDA).NCJEBBJBGDG;
			for (int j = 0; j < repeatedField.Count; j++)
			{
				if (Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA(30u, repeatedField[j]) == 1)
				{
					return 1u;
				}
			}
			return 0u;
		}
		return 0u;
	}

	private void GPGPEGBEEJH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LPMJBJNIIGE();
	}

	public int EAONIDPKABI(uint BBADBPKMNDA)
	{
		if (FOKGIECGNFO.TryGetValue(BBADBPKMNDA, out var value))
		{
			return value.DLPFEINKOFO;
		}
		return -1;
	}

	public override void FCJANODCMOJ()
	{
		AEOKFCNFBCO dKMPBDOFJNA = new AEOKFCNFBCO();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
	}

	private void DCMINICDCFB(ACOILKEAAEH BPNAMLNEDMJ)
	{
		FCJANODCMOJ();
	}

	public override void PDMONGPIPCG()
	{
		FCJANODCMOJ();
	}

	public bool ABDDEHAOMMC(uint BBADBPKMNDA)
	{
		return IOGPFPMPLGC(BBADBPKMNDA).Count <= 0;
	}

	public bool IHLIAHAAOMJ(uint BBADBPKMNDA)
	{
		RepeatedField<OMJOLDLEBEG> repeatedField = IOGPFPMPLGC(BBADBPKMNDA);
		if (repeatedField.Count <= 0)
		{
			return true;
		}
		int num = EAONIDPKABI(BBADBPKMNDA);
		bool flag = false;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			OMJOLDLEBEG oMJOLDLEBEG = repeatedField[i];
			if (oMJOLDLEBEG.BFNMHCFDELN == KFPABHOKLIB.Doing || oMJOLDLEBEG.BFNMHCFDELN == KFPABHOKLIB.Done)
			{
				flag = true;
			}
		}
		if (num == 0)
		{
			return !flag;
		}
		return false;
	}

	public void PEEIFBCHOEA(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		AEOKFCNFBCO dKMPBDOFJNA = new AEOKFCNFBCO();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/Dispatch";
	}

	[CompilerGenerated]
	private void PGEEGINIMKO(object BPHHALPPCME)
	{
		FCJANODCMOJ();
	}

	public OMJOLDLEBEG NHKAKKFEILA(uint BBADBPKMNDA, int OPADFCOKLIM)
	{
		RepeatedField<OMJOLDLEBEG> repeatedField = IOGPFPMPLGC(BBADBPKMNDA);
		if (repeatedField == null)
		{
			return null;
		}
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (repeatedField[i].JGHOMMNALCB == OPADFCOKLIM)
			{
				return repeatedField[i];
			}
		}
		return null;
	}

	public void ONABOELMJHO(uint BBADBPKMNDA)
	{
		Singleton<AGGGDPHMFMI>.Instance.CBIOEBBOBEL(BBADBPKMNDA, 1);
		LPMJBJNIIGE();
	}

	public bool GJOEHBHHGHM(uint BBADBPKMNDA, uint HIBJHKBGELE)
	{
		if (FOKGIECGNFO.TryGetValue(BBADBPKMNDA, out var value))
		{
			for (int i = 0; i < value.EGBEIKFJMBO.Count; i++)
			{
				OMJOLDLEBEG oMJOLDLEBEG = value.EGBEIKFJMBO[i];
				if (oMJOLDLEBEG.BFNMHCFDELN == KFPABHOKLIB.None && HIBJHKBGELE == oMJOLDLEBEG.JGHOMMNALCB)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool MDMPIKODAEI(uint BBADBPKMNDA)
	{
		if (FOKGIECGNFO.TryGetValue(BBADBPKMNDA, out var value))
		{
			for (int i = 0; i < value.EGBEIKFJMBO.Count; i++)
			{
				if (value.EGBEIKFJMBO[i].BFNMHCFDELN == KFPABHOKLIB.Doing)
				{
					return true;
				}
			}
		}
		return false;
	}

	public override void HIEEPMPIBJD()
	{
	}

	public int GJGOLBJHEBA(uint BBADBPKMNDA, uint GLMHFKJLMDP)
	{
		if (FOKGIECGNFO.TryGetValue(BBADBPKMNDA, out var value))
		{
			for (int i = 0; i < value.EGBEIKFJMBO.Count; i++)
			{
				OMJOLDLEBEG oMJOLDLEBEG = value.EGBEIKFJMBO[i];
				for (int j = 0; j < oMJOLDLEBEG.AIHNOHMJAKL.Count; j++)
				{
					if (GLMHFKJLMDP == oMJOLDLEBEG.AIHNOHMJAKL[j])
					{
						return 1;
					}
				}
			}
			return -1;
		}
		return -1;
	}

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BDBALELOPCM>(AFKDMDMGOAJ.MsgScGetDispatchInfo, PECEHIGFEND);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ACOILKEAAEH>(AFKDMDMGOAJ.MsgScGetDispatchReward, DCMINICDCFB);
		Singleton<MessageSystemEx>.Instance.AddListener(6003u, GPGPEGBEEJH);
		Singleton<MessageSystemEx>.Instance.AddListener(6004u, GPGPEGBEEJH);
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public OMJOLDLEBEG DHACFFAHHDC(uint BBADBPKMNDA, uint HNPMAKOFEGO, int OPADFCOKLIM)
	{
		RepeatedField<OMJOLDLEBEG> repeatedField = IOGPFPMPLGC(BBADBPKMNDA);
		if (repeatedField == null)
		{
			return null;
		}
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (repeatedField[i].NCJEBBJBGDG == HNPMAKOFEGO && repeatedField[i].JGHOMMNALCB == OPADFCOKLIM)
			{
				return repeatedField[i];
			}
		}
		return null;
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BDBALELOPCM>(AFKDMDMGOAJ.MsgScGetDispatchInfo, PECEHIGFEND);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ACOILKEAAEH>(AFKDMDMGOAJ.MsgScGetDispatchReward, DCMINICDCFB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6003u, GPGPEGBEEJH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6004u, GPGPEGBEEJH);
	}

	private void ODBNANPNBJD()
	{
		if (NNPHKLFJIOC != null)
		{
			NNPHKLFJIOC.OFCHJEBIIKP();
			NNPHKLFJIOC = null;
		}
		long num = long.MaxValue;
		bool flag = false;
		foreach (KeyValuePair<uint, HEHAKFLNIJG> item in FOKGIECGNFO)
		{
			HEHAKFLNIJG value = item.Value;
			for (int i = 0; i < value.EGBEIKFJMBO.Count; i++)
			{
				OMJOLDLEBEG oMJOLDLEBEG = value.EGBEIKFJMBO[i];
				if (oMJOLDLEBEG.BFNMHCFDELN == KFPABHOKLIB.Doing)
				{
					long num2 = oMJOLDLEBEG.OLFFCCHBKAN + oMJOLDLEBEG.DCHHBJBFKKI;
					if (num2 < num)
					{
						num = num2;
						flag = true;
					}
				}
			}
		}
		if (flag)
		{
			uint num3 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			NNPHKLFJIOC = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(num - num3, (object BPHHALPPCME) =>
			{
				FCJANODCMOJ();
			});
		}
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		if (FOKGIECGNFO.TryGetValue(BBADBPKMNDA, out var _))
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.PNACGJOGENA.GetDataById(BBADBPKMNDA).NCJEBBJBGDG;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				uint hDBFGMFFHOE = repeatedField[i];
				if (Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA(30u, hDBFGMFFHOE) != 2)
				{
					return false;
				}
			}
			if (!ABDDEHAOMMC(BBADBPKMNDA))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public void DLLKDBKNEBA(uint BBADBPKMNDA, uint HNPMAKOFEGO, int OPADFCOKLIM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		DIPAEHFGCFK dKMPBDOFJNA = new DIPAEHFGCFK
		{
			BJHIGAPDGBP = BBADBPKMNDA,
			NCJEBBJBGDG = HNPMAKOFEGO,
			JGHOMMNALCB = OPADFCOKLIM
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public int DKGNJLLKCHP(uint HNPMAKOFEGO, uint GLMHFKJLMDP)
	{
		if (LKPKEOCIFAI.GFAEJELGCMH.GetDataById(HNPMAKOFEGO).MLJPPGGOMCA.TryGetValue(GLMHFKJLMDP, out var _))
		{
			return 1;
		}
		return -1;
	}

	public bool GJOKJFIDEND(uint BBADBPKMNDA)
	{
		if (FOKGIECGNFO.TryGetValue(BBADBPKMNDA, out var value))
		{
			for (int i = 0; i < value.EGBEIKFJMBO.Count; i++)
			{
				if (value.EGBEIKFJMBO[i].BFNMHCFDELN == KFPABHOKLIB.None)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void LFFMKDKJBHD(uint BBADBPKMNDA, uint HNPMAKOFEGO, int OPADFCOKLIM, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		IGDPLKGLAIN dKMPBDOFJNA = new IGDPLKGLAIN
		{
			BJHIGAPDGBP = BBADBPKMNDA,
			NCJEBBJBGDG = HNPMAKOFEGO,
			JGHOMMNALCB = OPADFCOKLIM
		};
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	public RepeatedField<OMJOLDLEBEG> IOGPFPMPLGC(uint BBADBPKMNDA)
	{
		if (FOKGIECGNFO.TryGetValue(BBADBPKMNDA, out var value))
		{
			return value.EGBEIKFJMBO;
		}
		return null;
	}
}
