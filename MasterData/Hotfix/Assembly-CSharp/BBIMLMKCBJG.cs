using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BBIMLMKCBJG
{
	private class PLODLPENNBE
	{
		private Transform HOODHEPCCMM;

		private Transform LILMOJJHCFK;

		private Transform NOMAPFFBHGK;

		public void EPABFMENDJL(bool CEDIIINDDMP)
		{
			NOMAPFFBHGK.gameObject.SetActive(!CEDIIINDDMP);
			LILMOJJHCFK.gameObject.SetActive(CEDIIINDDMP);
		}

		public void FPNPPHIPMGF(bool JLDANEKNAAH)
		{
			HOODHEPCCMM.gameObject.KLCJCELOAKB(JLDANEKNAAH);
		}

		public PLODLPENNBE(Transform IIHMKDNGOAA)
		{
			HOODHEPCCMM = IIHMKDNGOAA;
			LILMOJJHCFK = HOODHEPCCMM.Find("Trans_ImgIcon_F");
			NOMAPFFBHGK = HOODHEPCCMM.Find("Trans_ImgIcon_T");
		}
	}

	private class OADOEMCBPFD
	{
		private Transform HOODHEPCCMM;

		private Image GCLAMIDCKEG;

		public void FPNPPHIPMGF(bool JMIBAFKJDJF)
		{
			HOODHEPCCMM.gameObject.KLCJCELOAKB(JMIBAFKJDJF);
		}

		public void PKBKGFGNFBL(uint IHCHOJFOAAJ, int FHHHHHIMABG)
		{
			HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(IHCHOJFOAAJ);
			if (dataById != null)
			{
				GCLAMIDCKEG.sprite = APCFNMEIDEM.FJJMIHIFIEA(dataById.OOIALDOLBOF(new HOOKCBGHHLC.EFINDNGGCDC(FHHHHHIMABG, 0)));
			}
		}

		public void MHEEICBDOEE()
		{
			Object.Destroy(HOODHEPCCMM.gameObject);
		}

		public OADOEMCBPFD(Transform IIHMKDNGOAA)
		{
			HOODHEPCCMM = IIHMKDNGOAA;
			GCLAMIDCKEG = HOODHEPCCMM.Find("Img_Skill").GetComponent<Image>();
		}
	}

	private Transform HOODHEPCCMM;

	private Transform BNLMHKEMEKC;

	private Transform PPCAIHKEIFM;

	private Transform AFDCHDAMHOB;

	private Transform DLABECIBKKA;

	private Transform IJFLMHJAEGG;

	private Transform FMOCCJKFNFA;

	private Transform ENCLCOFLFCC;

	private Text JDHONFBEKIM;

	private Text GAJLPFPHIAM;

	[CompilerGenerated]
	private GFButton PAOLDBIFFJD__BackingField;

	private Animator KNLOEPNJDIK;

	private List<PLODLPENNBE> NMADCNHILHG;

	private List<OADOEMCBPFD> PDBFBDKJPNN;

	private bool MLAEJJNBIAI;

	private int KHHLIBCGHOO;

	private JDENBPILABA AMMIMNMLBLG;

	private IILCJCLDEJN GIFBOJLAMLE;

	private HNOIJIAPLAD PLIAKPIMEOB;

	private HNOIJIAPLAD AMINBADHNAN;

	private HHJMIOFNAOC GGOAFPJADHM;

	private Transform AMBJDKCBDOI;

	public GFButton FFMKONOGMHJ
	{
		[CompilerGenerated]
		get
		{
			return PAOLDBIFFJD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PAOLDBIFFJD__BackingField = value;
		}
	}

	private static void PMNMAFLCBAH(RepeatedField<uint> FKNKDFPPNEM, IList<uint> OIOJNNCCDED, Dictionary<int, uint> LAHPDIGELNM)
	{
		if (FKNKDFPPNEM == null || OIOJNNCCDED == null || OIOJNNCCDED.Count == 0)
		{
			return;
		}
		for (int i = 0; i < OIOJNNCCDED.Count; i++)
		{
			uint num = OIOJNNCCDED.get_Item(i);
			if (num == 0)
			{
				continue;
			}
			for (int j = 0; j < FKNKDFPPNEM.Count; j++)
			{
				AGBKCNCFBLL dataById = LKPKEOCIFAI.BGDNBADELOB.GetDataById(FKNKDFPPNEM[j]);
				if (dataById != null && dataById.OBADNIKPGMD.Contains(num))
				{
					LAHPDIGELNM.set_Item(j, num);
					break;
				}
			}
		}
	}

	public void PKBKGFGNFBL(uint BEPPOPHGNEA, JDENBPILABA AMMIMNMLBLG, int JFDBEBMJNEE)
	{
		KHHLIBCGHOO = JFDBEBMJNEE;
		foreach (PLODLPENNBE item2 in NMADCNHILHG)
		{
			item2.FPNPPHIPMGF(JLDANEKNAAH: false);
		}
		this.AMMIMNMLBLG = AMMIMNMLBLG;
		IILCJCLDEJN iILCJCLDEJN = (GIFBOJLAMLE = LKPKEOCIFAI.DJHHOPIHPFD.GetDataById(BEPPOPHGNEA));
		if (iILCJCLDEJN == null)
		{
			return;
		}
		AMBJDKCBDOI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		AMBJDKCBDOI.GetComponent<Image>().sprite = APCFNMEIDEM.DJPIJMGCPPB("Unite/" + GIFBOJLAMLE.FPNLDECFPIC);
		uint num = iILCJCLDEJN.FGFDEEDIBAO;
		HNOIJIAPLAD hNOIJIAPLAD = (PLIAKPIMEOB = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num));
		FMOCCJKFNFA.gameObject.JMHGAPHAOEO(GIFBOJLAMLE.ANPOOLOPBPL);
		IJFLMHJAEGG.gameObject.JMHGAPHAOEO(!GIFBOJLAMLE.ANPOOLOPBPL);
		if (GIFBOJLAMLE.ANPOOLOPBPL)
		{
			int num2 = Singleton<KILGDGPEMBF>.Instance.KEMCBHIADKE();
			JDHONFBEKIM.text = HOMJKCMHFCE.OEFJKLGKDEC(393011);
			GAJLPFPHIAM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(393012), AMMIMNMLBLG.MDDPNHHJHFK, num2);
			int value = 1;
			if (AMMIMNMLBLG.MDDPNHHJHFK >= num2)
			{
				value = 0;
			}
			KNLOEPNJDIK.SetInteger("Switch", value);
			if (hNOIJIAPLAD != null)
			{
				GGOAFPJADHM = HOMJKCMHFCE.JPIBJONFMDH(hNOIJIAPLAD.DABMILPHGHA);
			}
			MLAEJJNBIAI = true;
		}
		else if (hNOIJIAPLAD != null)
		{
			GGOAFPJADHM = HOMJKCMHFCE.JPIBJONFMDH(hNOIJIAPLAD.DABMILPHGHA);
			JDHONFBEKIM.text = (JFDBEBMJNEE + 1).ToString("00");
			RepeatedField<uint> repeatedField = hNOIJIAPLAD.EODFAJBFABI;
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(num);
			uint aCCGGGPIHAM = oJKLJBHFLLF.ILCLKEOEEBF;
			int count = repeatedField.Count;
			int num3 = 0;
			for (int i = 0; i < count; i++)
			{
				if (i >= NMADCNHILHG.Count)
				{
					PLODLPENNBE item = new PLODLPENNBE(Object.Instantiate(DLABECIBKKA, IJFLMHJAEGG));
					NMADCNHILHG.Add(item);
				}
				if (Singleton<ANLAMDLLMCM>.Instance.GBDFBGAHJFO(aCCGGGPIHAM, 1 << i) > 0)
				{
					num3++;
				}
			}
			for (int j = 0; j < count; j++)
			{
				PLODLPENNBE pLODLPENNBE = NMADCNHILHG.get_Item(j);
				pLODLPENNBE.FPNPPHIPMGF(JLDANEKNAAH: true);
				pLODLPENNBE.EPABFMENDJL(j < num3);
			}
			uint num4 = GIFBOJLAMLE.ALIEKLKFKJL;
			MLAEJJNBIAI = num4 == 0 && GIFBOJLAMLE.DGOMADGFNEN <= Singleton<AccountNetCmdHandler>.Instance.GetLevel();
			if (num4 != 0)
			{
				uint num5 = LKPKEOCIFAI.DJHHOPIHPFD.GetDataById(num4).FGFDEEDIBAO;
				OJKLJBHFLLF oJKLJBHFLLF2 = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(num5, NOFFPLPFIDD: false);
				AMINBADHNAN = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num5);
				if (!GIFBOJLAMLE.AGCCHIDIENA && (oJKLJBHFLLF2 == null || oJKLJBHFLLF2.IGAHIEELFOG <= 0))
				{
					MLAEJJNBIAI = false;
				}
				else if (GIFBOJLAMLE.DGOMADGFNEN > Singleton<AccountNetCmdHandler>.Instance.GetLevel())
				{
					if (oJKLJBHFLLF2 == null || oJKLJBHFLLF2.IGAHIEELFOG <= 0)
					{
						MLAEJJNBIAI = false;
					}
					else
					{
						MLAEJJNBIAI = true;
					}
				}
				else
				{
					MLAEJJNBIAI = true;
				}
			}
			int value2 = 2;
			if (oJKLJBHFLLF.IGAHIEELFOG > 0)
			{
				value2 = 0;
			}
			else if (MLAEJJNBIAI)
			{
				value2 = 1;
			}
			KNLOEPNJDIK.SetInteger("Switch", value2);
		}
		DOACLDNAAAH();
	}

	private void DOACLDNAAAH()
	{
		List<uint> list = new List<uint>();
		foreach (OADOEMCBPFD item2 in PDBFBDKJPNN)
		{
			item2.FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		if (GGOAFPJADHM != null)
		{
			foreach (uint item3 in GGOAFPJADHM.PLPJIDFANEB)
			{
				AHPDGDEPHKO dataById = LKPKEOCIFAI.ECOINIOPLML.GetDataById(item3);
				if (dataById == null)
				{
					continue;
				}
				foreach (uint item4 in dataById.EDNMOGOFAGA)
				{
					if (!list.Contains(item4))
					{
						list.Add(item4);
					}
				}
			}
		}
		int count = list.Count;
		bool flag = count > 0;
		PPCAIHKEIFM.gameObject.KLCJCELOAKB(flag);
		ENCLCOFLFCC.gameObject.KLCJCELOAKB(!flag);
		if (!flag)
		{
			return;
		}
		for (int i = 0; i < count; i++)
		{
			uint iHCHOJFOAAJ = list.get_Item(i);
			if (i >= PDBFBDKJPNN.Count)
			{
				OADOEMCBPFD item = new OADOEMCBPFD(Object.Instantiate(AFDCHDAMHOB, PPCAIHKEIFM));
				PDBFBDKJPNN.Add(item);
			}
			OADOEMCBPFD oADOEMCBPFD = PDBFBDKJPNN.get_Item(i);
			oADOEMCBPFD.FPNPPHIPMGF(JMIBAFKJDJF: true);
			oADOEMCBPFD.PKBKGFGNFBL(iHCHOJFOAAJ, PLIAKPIMEOB.PAPJDGEPNMB);
		}
	}

	public void CFHIPHDPNFF(GameObject BPHHALPPCME)
	{
		if (MLAEJJNBIAI)
		{
			ACGENCJKGPO aCGENCJKGPO = new ACGENCJKGPO(AMMIMNMLBLG, PLIAKPIMEOB, GIFBOJLAMLE, KHHLIBCGHOO + 1);
			FJCGPAFIHFP dataById = LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(AMMIMNMLBLG.PHFCPKNENHD);
			if (dataById != null && AMMIMNMLBLG.AGLJALFIIIG != null)
			{
				RepeatedField<MFMNNPAKPGG> repeatedField = AMMIMNMLBLG.AGLJALFIIIG;
				if (repeatedField.Count > 0 && repeatedField[0] != null)
				{
					PMNMAFLCBAH(dataById.IKAOMALKKKF, repeatedField[0].FLAMOBEPOGN, aCGENCJKGPO.AIDFHAEOIJB);
				}
				if (repeatedField.Count > 1 && repeatedField[1] != null)
				{
					PMNMAFLCBAH(dataById.FBAPPMJNHPI, repeatedField[1].FLAMOBEPOGN, aCGENCJKGPO.FLECCDCJFMO);
				}
			}
			if (dataById != null)
			{
				if (aCGENCJKGPO.AIDFHAEOIJB.Count == 0)
				{
					PMNMAFLCBAH(dataById.IKAOMALKKKF, NKLBABKMABP.GBINKECAJAL(AMMIMNMLBLG.PFINJNBFBFG, 0), aCGENCJKGPO.AIDFHAEOIJB);
				}
				if (aCGENCJKGPO.FLECCDCJFMO.Count == 0)
				{
					PMNMAFLCBAH(dataById.FBAPPMJNHPI, NKLBABKMABP.GBINKECAJAL(AMMIMNMLBLG.PFINJNBFBFG, 1), aCGENCJKGPO.FLECCDCJFMO);
				}
			}
			string text = "";
			if (AMMIMNMLBLG.AKPDIFDDPGD != null)
			{
				for (int i = 0; i < AMMIMNMLBLG.AKPDIFDDPGD.Count; i++)
				{
					EGHEMKJJCAM eGHEMKJJCAM = AMMIMNMLBLG.AKPDIFDDPGD[i];
					text = text + $" | team{i}: guns={((eGHEMKJJCAM != null && eGHEMKJJCAM.MBKDIPHKEFF != null) ? eGHEMKJJCAM.MBKDIPHKEFF.Count : 0)}" + $" supportId={eGHEMKJJCAM?.HMLOCELPAKD ?? 0}" + $" formateId={eGHEMKJJCAM?.OOPADFOEHKM ?? 0}";
				}
			}
			Debug.Log($"[UIUniteChapterItem] OnClickItem missionId={AMMIMNMLBLG.PHFCPKNENHD} stageId={((PLIAKPIMEOB != null) ? PLIAKPIMEOB.BJHIGAPDGBP : 0u)}" + $" lineUps={((AMMIMNMLBLG.AKPDIFDDPGD != null) ? AMMIMNMLBLG.AKPDIFDDPGD.Count : 0)}{text}");
			if (AMMIMNMLBLG.AKPDIFDDPGD != null && AMMIMNMLBLG.BFNMHCFDELN == AEJILDMIJJK.FinishOne)
			{
				for (int j = 0; j < AMMIMNMLBLG.AKPDIFDDPGD.Count; j++)
				{
					List<uint> list = new List<uint>();
					EGHEMKJJCAM eGHEMKJJCAM2 = AMMIMNMLBLG.AKPDIFDDPGD[j];
					if (eGHEMKJJCAM2 != null && eGHEMKJJCAM2.MBKDIPHKEFF != null)
					{
						for (int k = 0; k < eGHEMKJJCAM2.MBKDIPHKEFF.Count; k++)
						{
							list.Add(eGHEMKJJCAM2.MBKDIPHKEFF[k]);
						}
					}
					aCGENCJKGPO.BLKFJPCJEMJ.Add(list);
				}
			}
			if (AMMIMNMLBLG.AKPDIFDDPGD != null && AMMIMNMLBLG.BFNMHCFDELN == AEJILDMIJJK.FinishOne)
			{
				for (int l = 0; l < AMMIMNMLBLG.AKPDIFDDPGD.Count && l < 2; l++)
				{
					if (AMMIMNMLBLG.AKPDIFDDPGD[l] != null)
					{
						aCGENCJKGPO.GKFGNLDMGMD.Add((int)AMMIMNMLBLG.AKPDIFDDPGD[l].HMLOCELPAKD);
						aCGENCJKGPO.OFJJPEFOPKH.Add(AMMIMNMLBLG.AKPDIFDDPGD[l].OOPADFOEHKM);
					}
				}
			}
			if (GIFBOJLAMLE.CNOGJIELIKL && dataById.KCIPJFKDOHH == 1)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUniteSeasonInfoDialog, aCGENCJKGPO);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUniteBattleDetailDialog, aCGENCJKGPO);
			}
		}
		else if (AMINBADHNAN != null)
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(310021), AMINBADHNAN.LOFOELMBDBM.EFBNCCHMFCE));
		}
	}

	public BBIMLMKCBJG(Transform IIHMKDNGOAA)
	{
		HOODHEPCCMM = IIHMKDNGOAA;
		LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BNLMHKEMEKC = component.GMBACJEEACH<Transform>("mTrans_Buff");
		PPCAIHKEIFM = component.GMBACJEEACH<Transform>("mTrans_BuffRoot");
		AFDCHDAMHOB = component.GMBACJEEACH<Transform>("mTrans_BuffItem");
		DLABECIBKKA = component.GMBACJEEACH<Transform>("mTrans_Icon");
		IJFLMHJAEGG = component.GMBACJEEACH<Transform>("mTrans_IconRoot");
		FMOCCJKFNFA = component.GMBACJEEACH<Transform>("mTrans_ExLv");
		ENCLCOFLFCC = component.GMBACJEEACH<Transform>("mTrans_NoBuff");
		JDHONFBEKIM = component.GMBACJEEACH<Text>("mText_Level");
		GAJLPFPHIAM = component.GMBACJEEACH<Text>("mText_ExLv");
		FFMKONOGMHJ = component.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLOEPNJDIK = component.GMBACJEEACH<Animator>("mAnimator_Root");
		AMBJDKCBDOI = component.GMBACJEEACH<Transform>("mTrans_ImgCard");
		NMADCNHILHG = new List<PLODLPENNBE>(3);
		PDBFBDKJPNN = new List<OADOEMCBPFD>();
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = CFHIPHDPNFF;
	}
}
