using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Unity.Mathematics;
using UnityEngine;

public class GNFEOOODKEA : Singleton<GNFEOOODKEA>, CLPLMGMNIEC
{
	[CompilerGenerated]
	private sealed class BECAHFBINIB
	{
		public uint skillLevel;

		public ALFOOBAFOFO supportFormation;

		public bool hasActiveSupport;

		public int totalPower;

		internal void BCHFGFCDBDJ(uint supportTeamId)
		{
			JGBCBIELGPC dataById = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(supportTeamId);
			if (dataById == null)
			{
				return;
			}
			uint num = dataById.AALAACBPIGA;
			JOMGLNKKGBO dataById2 = LKPKEOCIFAI.FGBNGJIAPDI.GetDataById(num);
			long num2 = math.min(dataById2.BJHIGAPDGBP.Count, skillLevel);
			uint num3 = 0u;
			uint iMBDBDFDNLH = 0u;
			uint num4 = 0u;
			foreach (uint item2 in dataById2.BJHIGAPDGBP)
			{
				BGEEAGJOFJG dataById3 = LKPKEOCIFAI.DAEENJKOEEM.GetDataById(item2);
				if (num3 < dataById3.GMKDHNNCNDB && num2 >= dataById3.GMKDHNNCNDB)
				{
					num3 = dataById3.GMKDHNNCNDB;
					iMBDBDFDNLH = dataById3.IHCHOJFOAAJ;
					num4 = dataById3.OBFANBEOBHM;
				}
			}
			EIMCGCHFEJM item = new EIMCGCHFEJM
			{
				CFJOMFNGNMJ = iMBDBDFDNLH,
				HMLOCELPAKD = supportTeamId
			};
			if (dataById.MHKODMDMAPH == 1)
			{
				supportFormation.OABOLLJOILE.Insert(0, item);
				hasActiveSupport = true;
			}
			else
			{
				supportFormation.OABOLLJOILE.Add(item);
			}
			totalPower += (int)num4;
		}

		public BECAHFBINIB()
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

	private FCOIAOFJDBA ANCEIBFJKLD;

	[CompilerGenerated]
	private int BMAMLLGHGHF__BackingField;

	[CompilerGenerated]
	private int NGOCOKBGNGC__BackingField;

	private int CECJHNFPEKF;

	[CompilerGenerated]
	private bool KHEAEFKFHND__BackingField;

	[CompilerGenerated]
	private bool MDOEOIEHBDK__BackingField;

	[CompilerGenerated]
	private bool BCNCBHJEIPA__BackingField;

	[CompilerGenerated]
	private bool AOIMDMCAPAI__BackingField;

	[CompilerGenerated]
	private bool OGAHEANGLDA__BackingField;

	[CompilerGenerated]
	private bool OFENNIDMAKM__BackingField;

	[CompilerGenerated]
	private bool CDFKLOKEFDF__BackingField;

	public List<KLFLJLFKEHA> HOABIFCHGBK = new List<KLFLJLFKEHA>();

	[CompilerGenerated]
	private KLFLJLFKEHA EPGKDMAADIK__BackingField;

	[CompilerGenerated]
	private uint BBKCIEKJCJB__BackingField;

	public NECOJIHKCEA JPFDABOIMFF => ANCEIBFJKLD;

	public int JOIJGKFKFPE
	{
		[CompilerGenerated]
		get
		{
			return BMAMLLGHGHF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BMAMLLGHGHF__BackingField = value;
		}
	}

	public int MJDDAKONNKO
	{
		[CompilerGenerated]
		get
		{
			return NGOCOKBGNGC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NGOCOKBGNGC__BackingField = value;
		}
	}

	public int JOFKANPGNHN => CECJHNFPEKF;

	public bool AAKMPIEMAKB
	{
		[CompilerGenerated]
		get
		{
			return KHEAEFKFHND__BackingField;
		}
		[CompilerGenerated]
		set
		{
			KHEAEFKFHND__BackingField = value;
		}
	}

	public bool PHNMAENJAJD
	{
		[CompilerGenerated]
		get
		{
			return MDOEOIEHBDK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MDOEOIEHBDK__BackingField = value;
		}
	}

	public bool EMLMHKLDGCM
	{
		[CompilerGenerated]
		get
		{
			return BCNCBHJEIPA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BCNCBHJEIPA__BackingField = value;
		}
	}

	public bool FPJKCIBFKMI
	{
		[CompilerGenerated]
		get
		{
			return AOIMDMCAPAI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AOIMDMCAPAI__BackingField = value;
		}
	}

	public bool PNGIKCMDCGL
	{
		[CompilerGenerated]
		get
		{
			return OGAHEANGLDA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OGAHEANGLDA__BackingField = value;
		}
	}

	public bool HDFLMGHODHI
	{
		[CompilerGenerated]
		get
		{
			return OFENNIDMAKM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OFENNIDMAKM__BackingField = value;
		}
	}

	public bool HDMHBCMFFHN
	{
		[CompilerGenerated]
		get
		{
			return CDFKLOKEFDF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			CDFKLOKEFDF__BackingField = value;
		}
	}

	public KLFLJLFKEHA PLMNOHIAGJH
	{
		[CompilerGenerated]
		get
		{
			return EPGKDMAADIK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EPGKDMAADIK__BackingField = value;
		}
	}

	public uint CLDMBMPLOFD
	{
		[CompilerGenerated]
		get
		{
			return BBKCIEKJCJB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BBKCIEKJCJB__BackingField = value;
		}
	}

	public void DCKAONOJICC(int JFDBEBMJNEE)
	{
		if (JOIJGKFKFPE != JFDBEBMJNEE)
		{
			JOIJGKFKFPE = JFDBEBMJNEE;
			PPODOGCNKAD();
		}
	}

	public List<uint> CPDNHLANAJA()
	{
		if (PLMNOHIAGJH == null)
		{
			return null;
		}
		List<uint> list = new List<uint>();
		PLMNOHIAGJH.IHADKAGBEBF(list);
		return list;
	}

	public void FANFFLFCFKB()
	{
		JPFDABOIMFF jPFDABOIMFF = KFIMLLJOJML();
		foreach (KLFLJLFKEHA item in HOABIFCHGBK)
		{
			if (item.LBPJFICJPJO != CAJHINBCBEJ.GuildWar && item.IMPMINEBNEM == jPFDABOIMFF.NDHMMAOAIGH.GKFKBKOLDIF)
			{
				PLMNOHIAGJH = item;
				break;
			}
		}
	}

	public bool HJJBOHCIDIO()
	{
		JPFDABOIMFF jPFDABOIMFF = KFIMLLJOJML();
		if (jPFDABOIMFF == null)
		{
			return false;
		}
		if (JOIJGKFKFPE != 0 && jPFDABOIMFF.NDHMMAOAIGH.GKFKBKOLDIF != jPFDABOIMFF.DPCKILMDLDD.GKFKBKOLDIF)
		{
			return true;
		}
		foreach (GGABKPMIJAH item in jPFDABOIMFF.PEMGGLMMMJE)
		{
			if (item.MKBACBHADCP)
			{
				return true;
			}
		}
		return false;
	}

	public void HIFNGBAFKHI()
	{
		JPFDABOIMFF jPFDABOIMFF = KFIMLLJOJML();
		int num = jPFDABOIMFF.NDHMMAOAIGH.HKBCLHLLPBK();
		for (int i = 0; i < num; i++)
		{
			JABKANNGELA jABKANNGELA = jPFDABOIMFF.NDHMMAOAIGH.POAEDOKBCBL(i);
			if (jABKANNGELA.OMPKIALFHKL != 0)
			{
				GIBGOLGIEGL(jABKANNGELA);
			}
		}
	}

	private void HHPBMLAINHJ()
	{
		HNOIJIAPLAD hNOIJIAPLAD = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB;
		uint num = Singleton<DJPFBGFCPHG>.Instance.IOANCMCDCJG();
		if (hNOIJIAPLAD.NLCEOGLCJCH == 71 || hNOIJIAPLAD.NLCEOGLCJCH == 72)
		{
			if (num != 0)
			{
				BECAHFBINIB CS_0024_003C_003E8__locals18 = new BECAHFBINIB();
				KCLHJMIBIGJ dataById = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(num);
				List<(uint, string)> pECHCGIGDGI = Singleton<DJPFBGFCPHG>.Instance.KKEHPNCAJLE(num);
				List<BIHDMNOFBBL> list = Singleton<EJNANJKMKOA>.Instance.KJOPJOIFAJB();
				CS_0024_003C_003E8__locals18.skillLevel = 1u;
				uint num2 = dataById.OENGDAINOHJ;
				if (hNOIJIAPLAD.NLCEOGLCJCH == 71)
				{
					if (list != null)
					{
						foreach (BIHDMNOFBBL item2 in list)
						{
							if (item2.GIJACPNFDLI == 41)
							{
								num2 += (uint)item2.JENGONLLMDN.DNKINNAGKKE;
							}
							else if (item2.GIJACPNFDLI == 40)
							{
								CS_0024_003C_003E8__locals18.skillLevel = math.max(CS_0024_003C_003E8__locals18.skillLevel, (uint)item2.JENGONLLMDN.DNKINNAGKKE);
							}
						}
					}
				}
				else
				{
					DJPFBGFCPHG.GLFENGBPAEA gLFENGBPAEA = Singleton<DJPFBGFCPHG>.Instance.AJBJKDJKELC(DJPFBGFCPHG.EILEBCMJJEJ.SupportIntensity);
					num2 += (uint)Math.Round(gLFENGBPAEA.KOHENAGFNJB);
					CS_0024_003C_003E8__locals18.skillLevel = Singleton<DJPFBGFCPHG>.Instance.LPGBDALHFJJ(pECHCGIGDGI);
				}
				CS_0024_003C_003E8__locals18.supportFormation = new ALFOOBAFOFO();
				CS_0024_003C_003E8__locals18.totalPower = 0;
				CS_0024_003C_003E8__locals18.hasActiveSupport = false;
				Action<uint> action = (uint supportTeamId) =>
				{
					JGBCBIELGPC dataById5 = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(supportTeamId);
					if (dataById5 != null)
					{
						uint num8 = dataById5.AALAACBPIGA;
						JOMGLNKKGBO dataById6 = LKPKEOCIFAI.FGBNGJIAPDI.GetDataById(num8);
						long num9 = math.min(dataById6.BJHIGAPDGBP.Count, CS_0024_003C_003E8__locals18.skillLevel);
						uint num10 = 0u;
						uint iMBDBDFDNLH = 0u;
						uint num11 = 0u;
						foreach (uint item3 in dataById6.BJHIGAPDGBP)
						{
							BGEEAGJOFJG dataById7 = LKPKEOCIFAI.DAEENJKOEEM.GetDataById(item3);
							if (num10 < dataById7.GMKDHNNCNDB && num9 >= dataById7.GMKDHNNCNDB)
							{
								num10 = dataById7.GMKDHNNCNDB;
								iMBDBDFDNLH = dataById7.IHCHOJFOAAJ;
								num11 = dataById7.OBFANBEOBHM;
							}
						}
						EIMCGCHFEJM item = new EIMCGCHFEJM
						{
							CFJOMFNGNMJ = iMBDBDFDNLH,
							HMLOCELPAKD = supportTeamId
						};
						if (dataById5.MHKODMDMAPH == 1)
						{
							CS_0024_003C_003E8__locals18.supportFormation.OABOLLJOILE.Insert(0, item);
							CS_0024_003C_003E8__locals18.hasActiveSupport = true;
						}
						else
						{
							CS_0024_003C_003E8__locals18.supportFormation.OABOLLJOILE.Add(item);
						}
						CS_0024_003C_003E8__locals18.totalPower += (int)num11;
					}
				};
				action(dataById.KBHGPEKAJLM);
				if (dataById.FLEEGPEBJDI != 0)
				{
					action(dataById.FLEEGPEBJDI);
				}
				if (!CS_0024_003C_003E8__locals18.hasActiveSupport)
				{
					CS_0024_003C_003E8__locals18.supportFormation.OABOLLJOILE.Insert(0, null);
				}
				JGBCBIELGPC dataById2 = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(dataById.KBHGPEKAJLM);
				CS_0024_003C_003E8__locals18.supportFormation.MOLMKCBPIAH = dataById2.DJALINLLLHN.EFBNCCHMFCE;
				CS_0024_003C_003E8__locals18.supportFormation.OPPJLAANDMD.Add(99, (int)num2);
				KLFLJLFKEHA kLFLJLFKEHA = new KLFLJLFKEHA(CS_0024_003C_003E8__locals18.supportFormation, CAJHINBCBEJ.GuildWar, (int)num);
				kLFLJLFKEHA.PAPEEJMPLBN = CS_0024_003C_003E8__locals18.totalPower;
				kLFLJLFKEHA.OLMIGEJJBNM = dataById.KBHGPEKAJLM;
				HOABIFCHGBK.Add(kLFLJLFKEHA);
				PLMNOHIAGJH = kLFLJLFKEHA;
			}
			else
			{
				if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB == null || !Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.JJPFELPADHE)
				{
					return;
				}
				KDBDIANCMJB dataById3 = LKPKEOCIFAI.MFHLKAEDNLE.GetDataById(1L);
				if (dataById3 == null)
				{
					return;
				}
				ALFOOBAFOFO aLFOOBAFOFO = new ALFOOBAFOFO();
				for (int num3 = 1; num3 <= dataById3.EFKLPICPEEE.Count; num3++)
				{
					aLFOOBAFOFO.OPPJLAANDMD[num3] = (int)dataById3.EFKLPICPEEE[num3 - 1];
				}
				for (int num4 = 0; num4 < dataById3.MHLDOJEEPEP.Count; num4++)
				{
					EIMCGCHFEJM eIMCGCHFEJM = new EIMCGCHFEJM();
					foreach (uint item4 in dataById3.LDLBEBOLIDH)
					{
						aLFOOBAFOFO.FIIBMIKDFLK.Add(item4);
					}
					eIMCGCHFEJM.HMLOCELPAKD = dataById3.MHLDOJEEPEP[num4];
					eIMCGCHFEJM.BBMCDCFNJII.Add((dataById3.GFPOIPFEHIG.Length > num4) ? dataById3.GFPOIPFEHIG[num4] : 0u);
					BGEEAGJOFJG bGEEAGJOFJG = aLFOOBAFOFO.OIFPOFOGNOK(eIMCGCHFEJM.HMLOCELPAKD, GEKEBBMFKJH: true);
					if (bGEEAGJOFJG != null)
					{
						eIMCGCHFEJM.CFJOMFNGNMJ = bGEEAGJOFJG.BJHIGAPDGBP;
					}
					aLFOOBAFOFO.OABOLLJOILE.Add(eIMCGCHFEJM);
				}
				aLFOOBAFOFO.MOLMKCBPIAH = dataById3.MOLMKCBPIAH.EFBNCCHMFCE;
				KLFLJLFKEHA kLFLJLFKEHA2 = new KLFLJLFKEHA(aLFOOBAFOFO, CAJHINBCBEJ.Normal);
				HOABIFCHGBK.Add(kLFLJLFKEHA2);
				PLMNOHIAGJH = kLFLJLFKEHA2;
			}
			return;
		}
		if (hNOIJIAPLAD.JGIFIEKGKOG > 0 && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Supportteam))
		{
			int num5 = 1;
			foreach (ALFOOBAFOFO item5 in Singleton<CHBCOICEBKF>.Instance.GDGPGPFDLCE)
			{
				ALFOOBAFOFO aLFOOBAFOFO2 = item5.Clone();
				aLFOOBAFOFO2.BBCCJFLDOBB();
				foreach (EIMCGCHFEJM item6 in aLFOOBAFOFO2.OABOLLJOILE)
				{
					if (item6.HMLOCELPAKD != 0)
					{
						BGEEAGJOFJG bGEEAGJOFJG2 = aLFOOBAFOFO2.OIFPOFOGNOK(item6.HMLOCELPAKD);
						if (bGEEAGJOFJG2 == null)
						{
							Debug.LogError($"无法获取支援小队技能 {item6.HMLOCELPAKD}   {num5}");
						}
						else
						{
							item6.CFJOMFNGNMJ = bGEEAGJOFJG2.BJHIGAPDGBP;
						}
					}
				}
				KLFLJLFKEHA kLFLJLFKEHA3 = new KLFLJLFKEHA(aLFOOBAFOFO2);
				kLFLJLFKEHA3.IMPMINEBNEM = num5;
				HOABIFCHGBK.Add(kLFLJLFKEHA3);
				num5++;
			}
			if (HOABIFCHGBK.Count > 0)
			{
				PLMNOHIAGJH = HOABIFCHGBK.get_Item(0);
			}
		}
		if (hNOIJIAPLAD.CAJHINBCBEJ == 0)
		{
			return;
		}
		KDBDIANCMJB dataById4 = LKPKEOCIFAI.MFHLKAEDNLE.GetDataById(hNOIJIAPLAD.CAJHINBCBEJ);
		if (dataById4 == null)
		{
			return;
		}
		ALFOOBAFOFO aLFOOBAFOFO3 = new ALFOOBAFOFO();
		for (int num6 = 1; num6 <= dataById4.EFKLPICPEEE.Count; num6++)
		{
			aLFOOBAFOFO3.OPPJLAANDMD[num6] = (int)dataById4.EFKLPICPEEE[num6 - 1];
		}
		foreach (uint item7 in dataById4.LDLBEBOLIDH)
		{
			aLFOOBAFOFO3.FIIBMIKDFLK.Add(item7);
		}
		for (int num7 = 0; num7 < dataById4.MHLDOJEEPEP.Count; num7++)
		{
			EIMCGCHFEJM eIMCGCHFEJM2 = new EIMCGCHFEJM();
			eIMCGCHFEJM2.HMLOCELPAKD = dataById4.MHLDOJEEPEP[num7];
			eIMCGCHFEJM2.BBMCDCFNJII.Add((dataById4.GFPOIPFEHIG.Length > num7) ? dataById4.GFPOIPFEHIG[num7] : 0u);
			BGEEAGJOFJG bGEEAGJOFJG3 = aLFOOBAFOFO3.OIFPOFOGNOK(eIMCGCHFEJM2.HMLOCELPAKD, GEKEBBMFKJH: true);
			if (bGEEAGJOFJG3 != null)
			{
				eIMCGCHFEJM2.CFJOMFNGNMJ = bGEEAGJOFJG3.BJHIGAPDGBP;
			}
			aLFOOBAFOFO3.OABOLLJOILE.Add(eIMCGCHFEJM2);
		}
		aLFOOBAFOFO3.MOLMKCBPIAH = dataById4.MOLMKCBPIAH.EFBNCCHMFCE;
		KLFLJLFKEHA kLFLJLFKEHA4 = new KLFLJLFKEHA(aLFOOBAFOFO3, CAJHINBCBEJ.Normal);
		HOABIFCHGBK.Add(kLFLJLFKEHA4);
		PLMNOHIAGJH = kLFLJLFKEHA4;
	}

	public void GCOIBHGFMOC()
	{
		FPJKCIBFKMI = false;
		ANCEIBFJKLD = null;
		JOIJGKFKFPE = 0;
		AAKMPIEMAKB = false;
		HDFLMGHODHI = false;
		PNGIKCMDCGL = false;
		MJDDAKONNKO = 0;
		HOABIFCHGBK.Clear();
		PLMNOHIAGJH = null;
		CLDMBMPLOFD = 0u;
	}

	public void PPODOGCNKAD()
	{
		if (JOIJGKFKFPE == 0)
		{
			if (ANCEIBFJKLD.DCNLCJAEFAN.PEMGGLMMMJE.Count == 0)
			{
				IHBAPNCJCMC(ANCEIBFJKLD.DCNLCJAEFAN);
			}
		}
		else
		{
			if (ANCEIBFJKLD.GIHOEOLGGNG.ContainsKey(JOIJGKFKFPE))
			{
				return;
			}
			NDHMMAOAIGH nDHMMAOAIGH = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ.BFDCKDFPLCC(JOIJGKFKFPE - 1);
			if (nDHMMAOAIGH == null)
			{
				Debug.LogError("预设编队队伍信息失败 队伍编号" + JOIJGKFKFPE);
				return;
			}
			ANCEIBFJKLD.GIHOEOLGGNG.set_Item(JOIJGKFKFPE, new JPFDABOIMFF());
			if (!PNGIKCMDCGL)
			{
				JPFDABOIMFF jPFDABOIMFF = ANCEIBFJKLD.GIHOEOLGGNG.get_Item(JOIJGKFKFPE);
				int cECJHNFPEKF = CECJHNFPEKF;
				CNAKHGBIELG cNAKHGBIELG = Singleton<JPNCPBHPNLA>.Instance.CELAEDBEPDJ(cECJHNFPEKF);
				if (cNAKHGBIELG == null)
				{
					Debug.LogError("获取队伍信息失败 " + cECJHNFPEKF);
					return;
				}
				foreach (KeyValuePair<uint, PMLJBCEJODO> item3 in cNAKHGBIELG.BOPFNDEBJNI)
				{
					GGABKPMIJAH item = GGABKPMIJAH.CFNAOEAFCEB(item3.Value);
					jPFDABOIMFF.PEMGGLMMMJE.Add(item);
				}
				jPFDABOIMFF.NDHMMAOAIGH = NDHMMAOAIGH.CFNAOEAFCEB(nDHMMAOAIGH);
				jPFDABOIMFF.DPCKILMDLDD = NDHMMAOAIGH.CFNAOEAFCEB(jPFDABOIMFF.NDHMMAOAIGH);
				return;
			}
			JPFDABOIMFF jPFDABOIMFF2 = ANCEIBFJKLD.GIHOEOLGGNG.get_Item(JOIJGKFKFPE);
			int num = nDHMMAOAIGH.HKBCLHLLPBK();
			for (int i = 0; i < num; i++)
			{
				JABKANNGELA jABKANNGELA = nDHMMAOAIGH.POAEDOKBCBL(i);
				if (jABKANNGELA.OMPKIALFHKL != 0)
				{
					GGABKPMIJAH item2 = GGABKPMIJAH.HDKOLHJFODF(jABKANNGELA);
					jPFDABOIMFF2.PEMGGLMMMJE.Add(item2);
				}
			}
			jPFDABOIMFF2.NDHMMAOAIGH = NDHMMAOAIGH.CFNAOEAFCEB(nDHMMAOAIGH);
			jPFDABOIMFF2.DPCKILMDLDD = NDHMMAOAIGH.CFNAOEAFCEB(jPFDABOIMFF2.NDHMMAOAIGH);
		}
	}

	public void FLGPMIAJKBD()
	{
		JPFDABOIMFF jPFDABOIMFF = KFIMLLJOJML();
		jPFDABOIMFF.NDHMMAOAIGH = NDHMMAOAIGH.CFNAOEAFCEB(jPFDABOIMFF.DPCKILMDLDD);
		if (JOIJGKFKFPE > 0 && HOABIFCHGBK != null)
		{
			foreach (KLFLJLFKEHA item in HOABIFCHGBK)
			{
				if (item.IMPMINEBNEM == jPFDABOIMFF.NDHMMAOAIGH.GKFKBKOLDIF)
				{
					PLMNOHIAGJH = item;
					break;
				}
			}
		}
		HIFNGBAFKHI();
	}

	public void IHBAPNCJCMC(JPFDABOIMFF PCCJGCNHLLI)
	{
		int cECJHNFPEKF = CECJHNFPEKF;
		CNAKHGBIELG cNAKHGBIELG = Singleton<JPNCPBHPNLA>.Instance.CELAEDBEPDJ(cECJHNFPEKF);
		if (cNAKHGBIELG == null)
		{
			Debug.LogError("获取队伍信息失败 " + cECJHNFPEKF);
			return;
		}
		foreach (KeyValuePair<uint, PMLJBCEJODO> item3 in cNAKHGBIELG.BOPFNDEBJNI)
		{
			GGABKPMIJAH item = GGABKPMIJAH.CFNAOEAFCEB(item3.Value);
			PCCJGCNHLLI.PEMGGLMMMJE.Add(item);
		}
		if (cNAKHGBIELG.KHLBCBKGFBP.Count == 0 && Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.OECMNJCCHKC != 10)
		{
			Debug.LogError("获取整备室数据错误");
		}
		Dictionary<uint, PMLJBCEJODO> dictionary = cNAKHGBIELG.KHLBCBKGFBP;
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is BOMIGPKFMMI { BLKFJPCJEMJ: not null } bOMIGPKFMMI && bOMIGPKFMMI.BLKFJPCJEMJ.Count > 0)
		{
			dictionary = cNAKHGBIELG.BOPFNDEBJNI;
		}
		List<GGABKPMIJAH> list = new List<GGABKPMIJAH>();
		foreach (KeyValuePair<uint, PMLJBCEJODO> item4 in dictionary)
		{
			GGABKPMIJAH item2 = GGABKPMIJAH.CFNAOEAFCEB(item4.Value);
			list.Add(item2);
		}
		PCCJGCNHLLI.NDHMMAOAIGH = new NDHMMAOAIGH(list, 0);
		for (int i = 0; i < list.Count; i++)
		{
			if (i < PCCJGCNHLLI.NDHMMAOAIGH.HKBCLHLLPBK())
			{
				PCCJGCNHLLI.NDHMMAOAIGH.POAEDOKBCBL(i).ILDOJOJCLAJ(i);
			}
		}
		PCCJGCNHLLI.DPCKILMDLDD = NDHMMAOAIGH.CFNAOEAFCEB(PCCJGCNHLLI.NDHMMAOAIGH);
	}

	public JPFDABOIMFF KFIMLLJOJML()
	{
		if (JOIJGKFKFPE == 0)
		{
			return ANCEIBFJKLD.DCNLCJAEFAN;
		}
		if (ANCEIBFJKLD.GIHOEOLGGNG.TryGetValue(JOIJGKFKFPE, out var value))
		{
			return value;
		}
		Debug.LogError("编队阵容缺少阵容编号 " + JOIJGKFKFPE);
		return null;
	}

	public void MMJCBGPENLF()
	{
		CNAKHGBIELG cNAKHGBIELG = Singleton<JPNCPBHPNLA>.Instance.CELAEDBEPDJ(CECJHNFPEKF);
		if (cNAKHGBIELG == null)
		{
			Debug.LogError("获取队伍信息失败 " + CECJHNFPEKF);
			return;
		}
		CLDMBMPLOFD = cNAKHGBIELG.CLDMBMPLOFD;
		if (!AAKMPIEMAKB)
		{
			JOIJGKFKFPE = 0;
		}
		else
		{
			JOIJGKFKFPE = (int)cNAKHGBIELG.BLHGACKNOOK;
		}
		if (PLMNOHIAGJH == null || PLMNOHIAGJH.LBPJFICJPJO == CAJHINBCBEJ.None)
		{
			if (JOIJGKFKFPE == 0)
			{
				foreach (KLFLJLFKEHA item3 in HOABIFCHGBK)
				{
					if (item3.IMPMINEBNEM == Singleton<CHBCOICEBKF>.Instance.LKMOLMMJKFB)
					{
						PLMNOHIAGJH = item3;
						break;
					}
				}
			}
			else
			{
				NDHMMAOAIGH nDHMMAOAIGH = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ.BFDCKDFPLCC(JOIJGKFKFPE - 1);
				if (nDHMMAOAIGH != null)
				{
					foreach (KLFLJLFKEHA item4 in HOABIFCHGBK)
					{
						if (item4.IMPMINEBNEM == nDHMMAOAIGH.GKFKBKOLDIF)
						{
							PLMNOHIAGJH = item4;
							break;
						}
					}
				}
			}
		}
		if (CLDMBMPLOFD != 0)
		{
			foreach (KLFLJLFKEHA item5 in HOABIFCHGBK)
			{
				if (item5.IMPMINEBNEM == CLDMBMPLOFD)
				{
					PLMNOHIAGJH = item5;
					break;
				}
			}
		}
		MJDDAKONNKO = JOIJGKFKFPE;
		ANCEIBFJKLD.JDAJFKMCOCL.Clear();
		foreach (uint item6 in cNAKHGBIELG.NJBFHPBJMMG)
		{
			uint item = HGNANBPOLMB(item6);
			ANCEIBFJKLD.JDAJFKMCOCL.Add(item);
		}
		ANCEIBFJKLD.FCKMCFMJIDI.Clear();
		ANCEIBFJKLD.LEENPPGJLDJ = cNAKHGBIELG.LEENPPGJLDJ;
		if (cNAKHGBIELG.FCKMCFMJIDI != null)
		{
			foreach (uint item7 in cNAKHGBIELG.FCKMCFMJIDI)
			{
				uint item2 = HGNANBPOLMB(item7);
				ANCEIBFJKLD.FCKMCFMJIDI.Add(item2);
			}
		}
		ANCEIBFJKLD.LDDAKEMGNJN = cNAKHGBIELG.LDDAKEMGNJN;
	}

	public uint HGNANBPOLMB(uint GLMHFKJLMDP)
	{
		if (HDFLMGHODHI && Singleton<JPNCPBHPNLA>.Instance.NNBPKAJMANJ(GLMHFKJLMDP))
		{
			if (JOIJGKFKFPE == 0)
			{
				return Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(GLMHFKJLMDP);
			}
			NDHMMAOAIGH nDHMMAOAIGH = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ.BFDCKDFPLCC(JOIJGKFKFPE - 1);
			if (nDHMMAOAIGH != null)
			{
				int num = nDHMMAOAIGH.HKBCLHLLPBK();
				for (int i = 0; i < num; i++)
				{
					JABKANNGELA jABKANNGELA = nDHMMAOAIGH.POAEDOKBCBL(i);
					if (jABKANNGELA.OMPKIALFHKL == GLMHFKJLMDP || Singleton<JPNCPBHPNLA>.Instance.AGPMGLLMNCA(GLMHFKJLMDP) == jABKANNGELA.OMPKIALFHKL)
					{
						return jABKANNGELA.OMPKIALFHKL;
					}
				}
			}
		}
		return GLMHFKJLMDP;
	}

	public void GIBGOLGIEGL(JABKANNGELA HDKMDADIIDE)
	{
		bool BLJGNDIKEHK2;
		JPFDABOIMFF value;
		if (JOIJGKFKFPE == 0)
		{
			if (ANCEIBFJKLD.DCNLCJAEFAN.PEMGGLMMMJE.Count == 0)
			{
				Debug.LogError("设置整备室数据错误");
				return;
			}
			JPFDABOIMFF jPFDABOIMFF = ANCEIBFJKLD.DCNLCJAEFAN;
			bool flag = false;
			for (int i = 0; i < jPFDABOIMFF.PEMGGLMMMJE.Count; i++)
			{
				GGABKPMIJAH gGABKPMIJAH = jPFDABOIMFF.PEMGGLMMMJE.get_Item(i);
				if (gGABKPMIJAH.NNKKAGJBKLN == 0L && gGABKPMIJAH.OMPKIALFHKL == HDKMDADIIDE.OMPKIALFHKL && HDKMDADIIDE.OMPKIALFHKL != 0 && !gGABKPMIJAH.HAAPOGICEAL(HDKMDADIIDE, out var BLJGNDIKEHK))
				{
					JABKANNGELA jABKANNGELA = jPFDABOIMFF.DPCKILMDLDD.DEHPDKDDMCN(gGABKPMIJAH.OMPKIALFHKL);
					GGABKPMIJAH gGABKPMIJAH2 = GGABKPMIJAH.HDKOLHJFODF(HDKMDADIIDE);
					gGABKPMIJAH2.MKBACBHADCP = jABKANNGELA != null && !gGABKPMIJAH2.HAAPOGICEAL(jABKANNGELA, out BLJGNDIKEHK2);
					HDKMDADIIDE.BOKBCDPJFLL(gGABKPMIJAH2.MKBACBHADCP);
					gGABKPMIJAH2.JAPEOKKOPLK = BLJGNDIKEHK;
					jPFDABOIMFF.PEMGGLMMMJE.set_Item(i, gGABKPMIJAH2);
				}
				if (gGABKPMIJAH.NNKKAGJBKLN == 0L && gGABKPMIJAH.OMPKIALFHKL == HDKMDADIIDE.OMPKIALFHKL && HDKMDADIIDE.OMPKIALFHKL != 0)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				JABKANNGELA jABKANNGELA2 = jPFDABOIMFF.DPCKILMDLDD.DEHPDKDDMCN(HDKMDADIIDE.OMPKIALFHKL);
				if (jABKANNGELA2 != null)
				{
					HDKMDADIIDE.BOKBCDPJFLL(JABKANNGELA.FBDFGMAKAOK(HDKMDADIIDE, jABKANNGELA2));
				}
			}
		}
		else if (ANCEIBFJKLD.GIHOEOLGGNG.TryGetValue(JOIJGKFKFPE, out value))
		{
			for (int j = 0; j < value.PEMGGLMMMJE.Count; j++)
			{
				GGABKPMIJAH gGABKPMIJAH3 = value.PEMGGLMMMJE.get_Item(j);
				if (gGABKPMIJAH3.NNKKAGJBKLN == 0L && gGABKPMIJAH3.OMPKIALFHKL == HDKMDADIIDE.OMPKIALFHKL && HDKMDADIIDE.OMPKIALFHKL != 0 && !value.PEMGGLMMMJE.get_Item(j).HAAPOGICEAL(HDKMDADIIDE, out var BLJGNDIKEHK3))
				{
					JABKANNGELA jABKANNGELA3 = value.DPCKILMDLDD.DEHPDKDDMCN(gGABKPMIJAH3.OMPKIALFHKL);
					GGABKPMIJAH gGABKPMIJAH4 = GGABKPMIJAH.HDKOLHJFODF(HDKMDADIIDE);
					gGABKPMIJAH4.JAPEOKKOPLK = BLJGNDIKEHK3;
					gGABKPMIJAH4.MKBACBHADCP = jABKANNGELA3 != null && !gGABKPMIJAH4.HAAPOGICEAL(jABKANNGELA3, out BLJGNDIKEHK2);
					value.PEMGGLMMMJE.set_Item(j, gGABKPMIJAH4);
					HDKMDADIIDE.BOKBCDPJFLL(gGABKPMIJAH4.MKBACBHADCP);
				}
			}
		}
		else
		{
			Debug.LogError("设置编队数据错误 " + JOIJGKFKFPE);
		}
	}

	public void CMGNJCLFAIK(uint JFDBEBMJNEE)
	{
		JPFDABOIMFF jPFDABOIMFF = KFIMLLJOJML();
		if (jPFDABOIMFF != null)
		{
			jPFDABOIMFF.NDHMMAOAIGH.GKFKBKOLDIF = JFDBEBMJNEE;
		}
	}

	public void LPGHBBNLIFA(int FHHHHHIMABG)
	{
		CECJHNFPEKF = FHHHHHIMABG;
		ANCEIBFJKLD = new FCOIAOFJDBA();
		AAKMPIEMAKB = LKPKEOCIFAI.NFHGNKKDPII.OMKMEFEFCGA.Contains((uint)FHHHHHIMABG) && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Formation);
		PNGIKCMDCGL = !LKPKEOCIFAI.NFHGNKKDPII.LJEILJKMDDN.Contains((uint)FHHHHHIMABG);
		HDFLMGHODHI = !LKPKEOCIFAI.NFHGNKKDPII.NCDBCLPIEAB.Contains((uint)FHHHHHIMABG);
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is BOMIGPKFMMI { BLKFJPCJEMJ: not null } bOMIGPKFMMI && bOMIGPKFMMI.BLKFJPCJEMJ.Count > 0)
		{
			AAKMPIEMAKB = false;
			HDFLMGHODHI = false;
		}
		PHNMAENJAJD = true;
		EMLMHKLDGCM = true;
		FPJKCIBFKMI = true;
		HDMHBCMFFHN = false;
		CLDMBMPLOFD = 0u;
		HHPBMLAINHJ();
	}
}
