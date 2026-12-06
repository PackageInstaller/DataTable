using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class MFIJGMLDAOH : Singleton<MFIJGMLDAOH>
{
	private List<KMPFLAKLOMF> IMLKFMNDFDP = new List<KMPFLAKLOMF>();

	private Dictionary<HIKBIPGBMCJ, KMPFLAKLOMF> MFDCKNEFPKK = new Dictionary<HIKBIPGBMCJ, KMPFLAKLOMF>(5);

	private List<KMPFLAKLOMF> IOPJNPDIKKA = new List<KMPFLAKLOMF>(5);

	private GameObject CIPIPKOLACB;

	private RectTransform CIKOMNEDFOD;

	private void ILGACFCBJFH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		_ = (ulong)DKMPBDOFJNA.PGLIFEADPLM;
		HIKBIPGBMCJ hIKBIPGBMCJ = Singleton<HAPJHGJPHMA>.Instance.PLLACMJHICP();
		if (hIKBIPGBMCJ != null)
		{
			KHHMJAMMEOI(hIKBIPGBMCJ)?.KKIKJGGMGHL(KMPFLAKLOMF.GALMBLKPHGP.MainPlayer);
		}
	}

	private void CMCAAEGLLPG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BOHBKDONCFL();
	}

	private void HJLEKNHJEMA()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.ShowActorHudTip, NEBHNCJDLGG);
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.HideActorHudAllTip, LDACHECGJLO);
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.ShowActorHudBubble, MGCHKPCMEIL);
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.HideActorHudBubble, MOKMGJJDNDM);
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnScoreUpdate, CBODAPHODKI);
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnAIEventUpdate, JLMNOEAOCBH);
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnActorMoveStart, FNHIDONLKKF);
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnActorMoveEnterGrid, HHOPBEEECOE);
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnActorMoveEnd, HLBKJKGGNAL);
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnActorFade, OKMBKKFCLMD);
	}

	private void MBFCHGPDCIA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		_ = (ulong)DKMPBDOFJNA.PGLIFEADPLM;
		HIKBIPGBMCJ hIKBIPGBMCJ = Singleton<HAPJHGJPHMA>.Instance.PLLACMJHICP();
		if (hIKBIPGBMCJ != null)
		{
			KHHMJAMMEOI(hIKBIPGBMCJ)?.KKIKJGGMGHL(KMPFLAKLOMF.GALMBLKPHGP.CanSelect);
		}
	}

	private void KBIEPEIGKDF(float PHLIBECGKMO)
	{
		for (int i = 0; i < IOPJNPDIKKA.Count; i++)
		{
			IOPJNPDIKKA.get_Item(i).PKCIKMMAODB();
		}
	}

	private void BAPFGDDLEIC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		for (int i = 0; i < IOPJNPDIKKA.Count; i++)
		{
			IOPJNPDIKKA.get_Item(i).KKIKJGGMGHL(KMPFLAKLOMF.GALMBLKPHGP.MainPlayer);
		}
	}

	private void LDACHECGJLO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(DKMPBDOFJNA.PGLIFEADPLM is HIKBIPGBMCJ pLDLLCKINOO))
		{
			JPEAOPCAEDK.MLMGJKIELBH("显示提示参数不正确，请检查");
			return;
		}
		KMPFLAKLOMF kMPFLAKLOMF = KHHMJAMMEOI(pLDLLCKINOO);
		if (kMPFLAKLOMF != null)
		{
			bool gJNONNLBMBE = DKMPBDOFJNA.NGKDJOAJPGD.OEBLPCEKBCC(IEMBGKKIHJK: false);
			kMPFLAKLOMF.AMKAHIJEOOK(gJNONNLBMBE);
		}
	}

	private void PMOACNDOENI()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.ShowActorHudTip, NEBHNCJDLGG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.HideActorHudAllTip, LDACHECGJLO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.ShowActorHudBubble, MGCHKPCMEIL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.HideActorHudBubble, MOKMGJJDNDM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnScoreUpdate, CBODAPHODKI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnAIEventUpdate, JLMNOEAOCBH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnActorMoveStart, FNHIDONLKKF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnActorMoveEnterGrid, HHOPBEEECOE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnActorMoveEnd, HLBKJKGGNAL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnActorFade, OKMBKKFCLMD);
	}

	private void HLBKJKGGNAL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ != checked((int)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000e: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/)
		{
			/*Error near IL_000e: Invalid branch target*/;
		}
		/*Error near IL_0028: Unknown opcode: 0xCC*/;
	}

	private void NFIFBAAMDBH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HIKBIPGBMCJ pLDLLCKINOO = DKMPBDOFJNA.PGLIFEADPLM as HIKBIPGBMCJ;
		IOOEPIHMDFP(pLDLLCKINOO);
	}

	private void FAPFGIKJIAM(HIKBIPGBMCJ GEHABJAHJEA)
	{
		if (MFDCKNEFPKK.TryGetValue(GEHABJAHJEA, out var value))
		{
			MFDCKNEFPKK.Remove(GEHABJAHJEA);
			IOPJNPDIKKA.EBPGEEGBHOF(value);
			value.NALMLFBHNBK();
			value.JHPBPHNNDNB(NMBFAHLNFFF: false);
			IMLKFMNDFDP.Add(value);
		}
	}

	private void GJAGDADEEOE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.PGLIFEADPLM is HIKBIPGBMCJ gEHABJAHJEA)
		{
			FAPFGIKJIAM(gEHABJAHJEA);
		}
	}

	private void MOKMGJJDNDM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ != checked((int)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000e: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/)
		{
			/*Error near IL_000e: Invalid branch target*/;
		}
		/*Error near IL_0028: Unknown opcode: 0xCC*/;
	}

	private void CBODAPHODKI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		HIKBIPGBMCJ hIKBIPGBMCJ = Singleton<HAPJHGJPHMA>.Instance.PJOPLFMLOPC(num);
		if (hIKBIPGBMCJ == null)
		{
			return;
		}
		int num2 = 0;
		if (DKMPBDOFJNA.NGKDJOAJPGD != null)
		{
			num2 = (int)DKMPBDOFJNA.NGKDJOAJPGD;
		}
		else
		{
			num2 = Singleton<HNODGCDADKL>.Instance.NHOBGLPKAJC;
			Singleton<HNODGCDADKL>.Instance.NHOBGLPKAJC = 0;
		}
		if (num2 == 0)
		{
			return;
		}
		KMPFLAKLOMF kMPFLAKLOMF = KHHMJAMMEOI(hIKBIPGBMCJ);
		if (kMPFLAKLOMF != null)
		{
			int num3 = 0;
			uint[] array = Singleton<HNODGCDADKL>.Instance.HKGOOCJPDHD();
			if (num2 < array[0])
			{
				num3 = 0;
			}
			else if (num2 < array[1])
			{
				num3 = 1;
			}
			else
			{
				num3 = 2;
				Singleton<MessageSystemEx>.Instance.SendMessage(LNMNGHLKAMN.OnActorReactionChat, num, KNEIEALBCIK.LECPLDOLIBO.GetScoreMax);
			}
			string mMDKNPEHOJJ = "FFFFFF";
			if (num2 < 0)
			{
				mMDKNPEHOJJ = "EA6351";
			}
			Sprite hJANMMINPGN = APCFNMEIDEM.IIJIOGDLGDF(Singleton<HNODGCDADKL>.Instance.GGPFGKMLBBL.NHGOHHCNHMK);
			kMPFLAKLOMF.AJEODGCDBDF(KMPFLAKLOMF.FBFOMFLBAKJ.Resource, (num2 > 0) ? $"+{num2}" : num2.ToString(), num3, mMDKNPEHOJJ, hJANMMINPGN);
		}
	}

	private void MFCPALMODFH(HIKBIPGBMCJ HLENOEFFOKD, DGALNBLAHJG BLBAOLKJKLI)
	{
		if (HLENOEFFOKD == null)
		{
			return;
		}
		KMPFLAKLOMF kMPFLAKLOMF = KHHMJAMMEOI(HLENOEFFOKD);
		if (kMPFLAKLOMF != null)
		{
			if (BLBAOLKJKLI.BOGGAFBDAMH)
			{
				kMPFLAKLOMF.FMHIONDHBMO(BLBAOLKJKLI.FPOPELPHALP, BLBAOLKJKLI.LMLPEJLOBKN, BLBAOLKJKLI.NJFJAFGJMBC, BLBAOLKJKLI.MMDKNPEHOJJ, BLBAOLKJKLI.HJANMMINPGN, BLBAOLKJKLI.LCHDHKPOFMB);
			}
			else
			{
				kMPFLAKLOMF.AJEODGCDBDF(BLBAOLKJKLI.FPOPELPHALP, BLBAOLKJKLI.LMLPEJLOBKN, BLBAOLKJKLI.NJFJAFGJMBC, BLBAOLKJKLI.MMDKNPEHOJJ, BLBAOLKJKLI.HJANMMINPGN, BLBAOLKJKLI.LCHDHKPOFMB);
			}
		}
	}

	private void LDICIANKONK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		_ = (ulong)DKMPBDOFJNA.PGLIFEADPLM;
		HIKBIPGBMCJ hIKBIPGBMCJ = Singleton<HAPJHGJPHMA>.Instance.PLLACMJHICP();
		if (hIKBIPGBMCJ != null)
		{
			KHHMJAMMEOI(hIKBIPGBMCJ)?.KKIKJGGMGHL(KMPFLAKLOMF.GALMBLKPHGP.Selected);
		}
	}

	private void PEFEECLIDJG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnActorReady, NFIFBAAMDBH);
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnActorDestroy, GJAGDADEEOE);
		Singleton<MessageSystemEx>.Instance.AddListener(LNMNGHLKAMN.OnActorGridChange, CMCAAEGLLPG);
		HJLEKNHJEMA();
	}

	private void IOOEPIHMDFP(HIKBIPGBMCJ PLDLLCKINOO)
	{
		if (PLDLLCKINOO != null)
		{
			KMPFLAKLOMF kMPFLAKLOMF = LOOKIBOIGLP(PLDLLCKINOO);
			if (PLDLLCKINOO.IHCHOJFOAAJ == 0)
			{
				kMPFLAKLOMF.KKIKJGGMGHL(KMPFLAKLOMF.GALMBLKPHGP.MainPlayer);
			}
			else
			{
				kMPFLAKLOMF.KKIKJGGMGHL(KMPFLAKLOMF.GALMBLKPHGP.Hide);
			}
			BOHBKDONCFL();
		}
	}

	public KMPFLAKLOMF KHHMJAMMEOI(HIKBIPGBMCJ PLDLLCKINOO)
	{
		if (PLDLLCKINOO == null)
		{
			return null;
		}
		if (!MFDCKNEFPKK.TryGetValue(PLDLLCKINOO, out var value))
		{
			return null;
		}
		return value;
	}

	private unsafe void HHOPBEEECOE(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0003: Invalid comparison between Unknown and I8
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I8
		//IL_0017: Invalid comparison between Unknown and I8
		//IL_001a: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ <= checked((long)/*Error near IL_0003: Stack underflow*/))
		{
			if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ > /*Error near IL_000c: Stack underflow*/)
			{
				if (/*Error near IL_000e: Stack underflow*/ >= /*Error near IL_000e: Stack underflow*/)
				{
					if (/*Error near IL_0013: Stack underflow*/ >= /*Error near IL_0013: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = *(sbyte*)(nint)/*Error near IL_0014: Stack underflow*/;
					/*Error near IL_0014: starg 4 (out-of-bounds)*/;
					if ((long)/*Error near IL_0019: Stack underflow*/ <= (long)(ulong)/*Error near IL_0017: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_001c: Stack underflow*/ != 8)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error near IL_001d: Unknown opcode: 0xEE*/;
				}
				if (/*Error near IL_002c: Stack underflow*/ <= /*Error near IL_002c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((long)/*Error near IL_0037: Stack underflow*/ > 2536429393194508062L)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0037: Unknown opcode: 0xF0*/;
			}
		}
		else if (/*Error near IL_003f: Stack underflow*/ >= /*Error near IL_003f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0042: Stack underflow*/ <= /*Error near IL_0040: Stack underflow*/* /*Error near IL_0040: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	private void JLMNOEAOCBH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint dKBAHJHEPDI = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		HIKBIPGBMCJ hIKBIPGBMCJ = Singleton<HAPJHGJPHMA>.Instance.PJOPLFMLOPC(dKBAHJHEPDI);
		if (hIKBIPGBMCJ != null)
		{
			KMPFLAKLOMF kMPFLAKLOMF = KHHMJAMMEOI(hIKBIPGBMCJ);
			if (kMPFLAKLOMF != null)
			{
				string eFAOABPGIJN = DKMPBDOFJNA.NGKDJOAJPGD.ToString();
				kMPFLAKLOMF.AJEODGCDBDF(KMPFLAKLOMF.FBFOMFLBAKJ.Resource, eFAOABPGIJN, 0, "FFFFFF");
			}
		}
	}

	public void BIPHEMFGAFD(GameObject JBPEBPJPEMC, RectTransform KAKNOHHMOEL)
	{
		CIPIPKOLACB = JBPEBPJPEMC;
		CIKOMNEDFOD = KAKNOHHMOEL;
		NamePlateUpdateHelper namePlateUpdateHelper = CIKOMNEDFOD.gameObject.GetComponent<NamePlateUpdateHelper>();
		if (namePlateUpdateHelper == null)
		{
			namePlateUpdateHelper = CIKOMNEDFOD.gameObject.AddComponent<NamePlateUpdateHelper>();
		}
		namePlateUpdateHelper.lateUpdate = KBIEPEIGKDF;
		PEFEECLIDJG();
		foreach (HIKBIPGBMCJ item in Singleton<HAPJHGJPHMA>.Instance.PNFIFMJGEMJ())
		{
			IOOEPIHMDFP(item);
		}
	}

	private void BOHBKDONCFL()
	{
		IOPJNPDIKKA.Sort(MKNEJHBDLGB);
		for (int i = 0; i < IOPJNPDIKKA.Count; i++)
		{
			KMPFLAKLOMF kMPFLAKLOMF = IOPJNPDIKKA.get_Item(i);
			if (kMPFLAKLOMF != null)
			{
				kMPFLAKLOMF.PPJGFEAOAKE.SetAsLastSibling();
				if (kMPFLAKLOMF.HLENOEFFOKD != null)
				{
					kMPFLAKLOMF.HLENOEFFOKD.HEBKNOICEHN.FEEKDCBABFF(i);
				}
			}
		}
	}

	public void GCOIBHGFMOC()
	{
		PHJCPMLFECH();
		for (int i = 0; i < IOPJNPDIKKA.Count; i++)
		{
			KMPFLAKLOMF kMPFLAKLOMF = IOPJNPDIKKA.get_Item(i);
			if (kMPFLAKLOMF.LLJMDMEOLKJ != null)
			{
				kMPFLAKLOMF.MHEEICBDOEE();
				Object.Destroy(kMPFLAKLOMF.LLJMDMEOLKJ);
			}
		}
		for (int j = 0; j < IMLKFMNDFDP.Count; j++)
		{
			KMPFLAKLOMF kMPFLAKLOMF2 = IMLKFMNDFDP.get_Item(j);
			if (kMPFLAKLOMF2.LLJMDMEOLKJ != null)
			{
				kMPFLAKLOMF2.MHEEICBDOEE();
				Object.Destroy(kMPFLAKLOMF2.LLJMDMEOLKJ);
			}
		}
		MFDCKNEFPKK.Clear();
		IOPJNPDIKKA.Clear();
		IMLKFMNDFDP.Clear();
		CIPIPKOLACB = null;
		CIKOMNEDFOD = null;
	}

	private KMPFLAKLOMF LOOKIBOIGLP(HIKBIPGBMCJ GEHABJAHJEA)
	{
		KMPFLAKLOMF kMPFLAKLOMF = null;
		if (IMLKFMNDFDP.Count > 0)
		{
			using List<KMPFLAKLOMF>.Enumerator enumerator = IMLKFMNDFDP.GetEnumerator();
			if (enumerator.MoveNext())
			{
				kMPFLAKLOMF = enumerator.Current;
				IMLKFMNDFDP.Remove(kMPFLAKLOMF);
			}
		}
		else
		{
			kMPFLAKLOMF = new KMPFLAKLOMF();
			GameObject pJIBLJBPEAO = Object.Instantiate(CIPIPKOLACB, CIKOMNEDFOD, worldPositionStays: false);
			kMPFLAKLOMF.OCMILCBCJEP(pJIBLJBPEAO, CIKOMNEDFOD);
		}
		kMPFLAKLOMF.BGFJCDBAAID(GEHABJAHJEA);
		kMPFLAKLOMF.JHPBPHNNDNB(NMBFAHLNFFF: true);
		IOPJNPDIKKA.Add(kMPFLAKLOMF);
		MFDCKNEFPKK.set_Item(GEHABJAHJEA, kMPFLAKLOMF);
		return kMPFLAKLOMF;
	}

	private unsafe void FNHIDONLKKF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0003: Invalid comparison between Unknown and I8
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I8
		//IL_0017: Invalid comparison between Unknown and I8
		//IL_001a: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0005: Stack underflow*/ <= checked((long)/*Error near IL_0003: Stack underflow*/))
		{
			if (/*Error near IL_000a: Stack underflow*/ > /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ > /*Error near IL_000c: Stack underflow*/)
			{
				if (/*Error near IL_000e: Stack underflow*/ >= /*Error near IL_000e: Stack underflow*/)
				{
					if (/*Error near IL_0013: Stack underflow*/ >= /*Error near IL_0013: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = *(sbyte*)(nint)/*Error near IL_0014: Stack underflow*/;
					/*Error near IL_0014: starg 4 (out-of-bounds)*/;
					if ((long)/*Error near IL_0019: Stack underflow*/ <= (long)(ulong)/*Error near IL_0017: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_001c: Stack underflow*/ != 8)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 4;
					/*Error near IL_001d: Unknown opcode: 0xEE*/;
				}
				if (/*Error near IL_002c: Stack underflow*/ <= /*Error near IL_002c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((long)/*Error near IL_0037: Stack underflow*/ > 2536429393194508062L)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0037: Unknown opcode: 0xF0*/;
			}
		}
		else if (/*Error near IL_003f: Stack underflow*/ >= /*Error near IL_003f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0042: Stack underflow*/ <= /*Error near IL_0040: Stack underflow*/* /*Error near IL_0040: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	private void OKMBKKFCLMD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(DKMPBDOFJNA.PGLIFEADPLM is HIKBIPGBMCJ pLDLLCKINOO))
		{
			JPEAOPCAEDK.MLMGJKIELBH("显示提示参数不正确，请检查");
			return;
		}
		KMPFLAKLOMF kMPFLAKLOMF = KHHMJAMMEOI(pLDLLCKINOO);
		if (kMPFLAKLOMF != null)
		{
			bool dODIOJALIDM = DKMPBDOFJNA.NGKDJOAJPGD.OEBLPCEKBCC(IEMBGKKIHJK: false);
			kMPFLAKLOMF.OIEGKCNALMB(dODIOJALIDM);
		}
	}

	private void MGCHKPCMEIL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(DKMPBDOFJNA.PGLIFEADPLM is HIKBIPGBMCJ pLDLLCKINOO))
		{
			JPEAOPCAEDK.MLMGJKIELBH("显示提示参数不正确，请检查");
			return;
		}
		KMPFLAKLOMF kMPFLAKLOMF = KHHMJAMMEOI(pLDLLCKINOO);
		if (kMPFLAKLOMF != null)
		{
			if (DKMPBDOFJNA.NGKDJOAJPGD is NJJGJMCLEPJ nJJGJMCLEPJ)
			{
				kMPFLAKLOMF.MELDENGCGGA(nJJGJMCLEPJ.GNKHAJGJEML, nJJGJMCLEPJ.FGKEHEMECAP, nJJGJMCLEPJ.PDFHJFAEDGE);
			}
			else
			{
				JPEAOPCAEDK.MLMGJKIELBH("显示提示参数不正确，请检查");
			}
		}
	}

	private int MKNEJHBDLGB(KMPFLAKLOMF NNOKFFAGFFM, KMPFLAKLOMF CLBGADEPDOL)
	{
		if (NNOKFFAGFFM.HLENOEFFOKD == null || CLBGADEPDOL.HLENOEFFOKD == null || NNOKFFAGFFM.HLENOEFFOKD.OCGEABOCHDJ == null || CLBGADEPDOL.HLENOEFFOKD.OCGEABOCHDJ == null)
		{
			return 0;
		}
		Vector3 position = Singleton<GAHOKFNCHNN>.Instance.NKAPEHMHMDB.transform.position;
		float sqrMagnitude = (NNOKFFAGFFM.HLENOEFFOKD.OCGEABOCHDJ.PKGABAEELAA - position).sqrMagnitude;
		return (CLBGADEPDOL.HLENOEFFOKD.OCGEABOCHDJ.PKGABAEELAA - position).sqrMagnitude.CompareTo(sqrMagnitude);
	}

	private void PHJCPMLFECH()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnActorReady, NFIFBAAMDBH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnActorDestroy, GJAGDADEEOE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(LNMNGHLKAMN.OnActorGridChange, CMCAAEGLLPG);
		PMOACNDOENI();
	}

	private void NEBHNCJDLGG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(DKMPBDOFJNA.PGLIFEADPLM is HIKBIPGBMCJ hLENOEFFOKD) || !(DKMPBDOFJNA.NGKDJOAJPGD is DGALNBLAHJG bLBAOLKJKLI))
		{
			JPEAOPCAEDK.MLMGJKIELBH("显示提示参数不正确，请检查");
		}
		else
		{
			MFCPALMODFH(hLENOEFFOKD, bLBAOLKJKLI);
		}
	}
}
