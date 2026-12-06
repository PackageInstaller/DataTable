using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using ProtoCsmsg;

public class GCBLJEDJAHC : AMIBIJIDOID
{
	[CompilerGenerated]
	private sealed class IAEFHOAAGHG
	{
		public StageOther stageOther;

		public HNOIJIAPLAD stageData;

		public IAEFHOAAGHG()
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

	[CompilerGenerated]
	private sealed class NMKEHCPKMDK
	{
		public ulong uid;

		public uint gunId;

		public uint assFormationId;

		public IAEFHOAAGHG CS_0024_003C_003E8__locals1;

		public NMKEHCPKMDK()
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

		internal void JDCENGFEFGP(int ret2)
		{
			if (Singleton<PDAFHONNGIH>.Instance.LBPHPCGLMPA(uid, gunId, assFormationId) != null)
			{
				if (CS_0024_003C_003E8__locals1.stageOther.Guild.GGOACJOHDGJ.Count == 5)
				{
					CS_0024_003C_003E8__locals1.stageOther.Guild.GGOACJOHDGJ.RemoveAt(4);
				}
			}
			else
			{
				CS_0024_003C_003E8__locals1.stageOther.Guild.HNBGDOLLJFL = 0uL;
				CS_0024_003C_003E8__locals1.stageOther.Guild.LPFLAPNIOPI = 0u;
				CS_0024_003C_003E8__locals1.stageOther.Guild.HMNNEIPFPFC = 0u;
			}
			Singleton<FBMILMFLJFI>.Instance.HAGJCHHPDOI(CS_0024_003C_003E8__locals1.stageData, null, GOLHHIBEAII: false, CS_0024_003C_003E8__locals1.stageOther);
		}
	}

	public override bool IJMABHHNHPM()
	{
		List<EOICOPLMKAL> list = Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK();
		bool flag = false;
		foreach (EOICOPLMKAL item in list)
		{
			if (!Singleton<BGOLELMCJCK>.Instance.OHIHBOAOKAO((uint)item.IHCHOJFOAAJ))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		if (Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(LKPKEOCIFAI.LLICJMKAENC.PDKOKMDGIHH, 0L) <= 0)
		{
			return false;
		}
		return base.IJMABHHNHPM();
	}

	private uint MMIAOFNNDKJ(EOICOPLMKAL DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.IHEAEIAIEAK <= 8000)
		{
			return 0u;
		}
		uint result = 0u;
		LEKPCDDJEAN dataById = LKPKEOCIFAI.ABDDMFJOGIG.GetDataById(DMLAAAJAFLL.LLHOLOLDGHL);
		bool flag = Singleton<BGOLELMCJCK>.Instance.BGBBJIBNFFM((uint)DMLAAAJAFLL.IHCHOJFOAAJ);
		bool flag2 = Singleton<BGOLELMCJCK>.Instance.NECFBNMGADN((uint)DMLAAAJAFLL.IHCHOJFOAAJ);
		if (flag)
		{
			result = dataById.PENJPKHEEKH;
		}
		if (flag2 & flag)
		{
			result = dataById.OCHPJOOGPJG;
		}
		return result;
	}

	protected override void HJLPBKBGICC()
	{
		DNMJAGKFBKD();
	}

	protected override void EFPAFAJKLJK()
	{
		Singleton<BGOLELMCJCK>.Instance.PHAJIFJJHCG((int FBALCCPOKGO) =>
		{
			IAEFHOAAGHG iAEFHOAAGHG = new IAEFHOAAGHG();
			if (FBALCCPOKGO != -1000001)
			{
				DNMJAGKFBKD();
			}
			else
			{
				List<BAIKBMBFLNB> list = Singleton<BGOLELMCJCK>.Instance.IEMBFONALKB();
				List<EOICOPLMKAL> list2 = Singleton<JPNCPBHPNLA>.Instance.ADOHHHDJEMC;
				BAIKBMBFLNB bAIKBMBFLNB = null;
				uint num = 0u;
				for (int i = 0; i < 4; i++)
				{
					uint num2 = 0u;
					if (!Singleton<BGOLELMCJCK>.Instance.DFHBDCFPNAB(list.get_Item(i).BJHIGAPDGBP))
					{
						Singleton<BGOLELMCJCK>.Instance.BEIKPEEICPA(list.get_Item(i).HNFPIKGOGBC);
						foreach (EOICOPLMKAL item in list2)
						{
							if (!Singleton<BGOLELMCJCK>.Instance.OHIHBOAOKAO((uint)item.IHCHOJFOAAJ))
							{
								num2 += MMIAOFNNDKJ(item);
							}
						}
						if (num2 >= num)
						{
							num = num2;
							bAIKBMBFLNB = list.get_Item(i);
						}
					}
				}
				Singleton<BGOLELMCJCK>.Instance.BEIKPEEICPA(bAIKBMBFLNB.HNFPIKGOGBC);
				uint num3 = Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.HMOLKMKFDOI;
				num3 = ((AMNLAPCHKLM.BKENNDJMADP == null || AMNLAPCHKLM.BKENNDJMADP.JOFKANPGNHN != 44) ? Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.NFCDDCGBLKM : Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.HMOLKMKFDOI);
				iAEFHOAAGHG.stageOther = new StageOther();
				iAEFHOAAGHG.stageOther.Guild = new ENPIKKCGFPP();
				iAEFHOAAGHG.stageOther.Guild.MCECGOJNAPA = bAIKBMBFLNB.IHCHOJFOAAJ;
				iAEFHOAAGHG.stageOther.Guild.MFLABPHCKND = num3;
				if (AMNLAPCHKLM.BKENNDJMADP == null || AMNLAPCHKLM.BKENNDJMADP.LLEGOJJGBKK)
				{
					List<JKJMBBELLHG> list3 = new List<JKJMBBELLHG>();
					foreach (RolePublicCmdData item2 in Singleton<BGOLELMCJCK>.Instance.BHGLLEALBOH)
					{
						if (item2.EAIDKDPDABO.Count > 0)
						{
							foreach (JNGHCLDEGDI item3 in item2.EAIDKDPDABO)
							{
								list3.Add(new JKJMBBELLHG(item2.FMMHLGLPKKM, item3.LKOCAJICBBD)
								{
									BOFNDDFNGMD = item3.LKOCAJICBBD.BOFNDDFNGMD
								});
							}
						}
					}
					list3.Sort((JKJMBBELLHG a, JKJMBBELLHG b) =>
					{
						bool flag = Singleton<BGOLELMCJCK>.Instance.BGBBJIBNFFM(a.GPNEDNDNELJ);
						bool flag2 = Singleton<BGOLELMCJCK>.Instance.NECFBNMGADN(a.GPNEDNDNELJ);
						bool flag3 = flag2 & flag;
						bool flag4 = Singleton<BGOLELMCJCK>.Instance.BGBBJIBNFFM(b.GPNEDNDNELJ);
						bool flag5 = Singleton<BGOLELMCJCK>.Instance.NECFBNMGADN(b.GPNEDNDNELJ);
						bool flag6 = flag5 & flag4;
						if (flag3 != flag6)
						{
							return flag6.CompareTo(flag3);
						}
						if (flag != flag4)
						{
							return flag4.CompareTo(flag);
						}
						if (flag2 != flag5)
						{
							return flag5.CompareTo(flag2);
						}
						if (a.EIBILALLMAF != b.EIBILALLMAF)
						{
							return b.EIBILALLMAF.CompareTo(a.EIBILALLMAF);
						}
						if (a.IILPPJKCLIO != b.IILPPJKCLIO)
						{
							return b.IILPPJKCLIO.CompareTo(a.IILPPJKCLIO);
						}
						if (a.CBLHHMLLKCE != b.CBLHHMLLKCE)
						{
							return b.CBLHHMLLKCE.CompareTo(a.CBLHHMLLKCE);
						}
						return (a.GPNEDNDNELJ != b.GPNEDNDNELJ) ? b.GPNEDNDNELJ.CompareTo(a.GPNEDNDNELJ) : 0;
					});
					if (list3.Count > 0)
					{
						JKJMBBELLHG jKJMBBELLHG = list3.get_Item(0);
						iAEFHOAAGHG.stageOther.Guild.LPFLAPNIOPI = jKJMBBELLHG.GPNEDNDNELJ;
						iAEFHOAAGHG.stageOther.Guild.HNBGDOLLJFL = jKJMBBELLHG.FMMHLGLPKKM;
						iAEFHOAAGHG.stageOther.Guild.HMNNEIPFPFC = jKJMBBELLHG.LNFLJEKNLOI?.DHANAGEHHOM?.BOFNDDFNGMD ?? 0;
					}
				}
				iAEFHOAAGHG.stageOther.Guild.BOFNDDFNGMD = 0u;
				num = 0u;
				List<EOICOPLMKAL> list4 = Singleton<BGOLELMCJCK>.Instance.NBFDICJILDC(Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK());
				for (int num4 = 0; num4 < list4.Count; num4++)
				{
					EOICOPLMKAL eOICOPLMKAL = list4.get_Item(num4);
					if (iAEFHOAAGHG.stageOther.Guild.GGOACJOHDGJ.Count >= 5)
					{
						break;
					}
					if (!Singleton<BGOLELMCJCK>.Instance.OHIHBOAOKAO((uint)eOICOPLMKAL.IHCHOJFOAAJ) && !Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(iAEFHOAAGHG.stageOther.Guild.LPFLAPNIOPI).Contains((uint)eOICOPLMKAL.IHCHOJFOAAJ))
					{
						iAEFHOAAGHG.stageOther.Guild.GGOACJOHDGJ.Add((uint)eOICOPLMKAL.IHCHOJFOAAJ);
						num += MMIAOFNNDKJ(eOICOPLMKAL);
					}
				}
				int num5 = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ.LNCEEEKAGBJ();
				for (uint num6 = 1u; num6 <= num5; num6++)
				{
					NDHMMAOAIGH nDHMMAOAIGH = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ.BFDCKDFPLCC((int)(num6 - 1));
					uint num7 = 0u;
					List<EOICOPLMKAL> list5 = new List<EOICOPLMKAL>();
					List<uint> list6 = new List<uint>();
					for (int num8 = 0; num8 < nDHMMAOAIGH.HKBCLHLLPBK(); num8++)
					{
						JABKANNGELA jABKANNGELA = nDHMMAOAIGH.POAEDOKBCBL(num8);
						if (jABKANNGELA.OMPKIALFHKL != 0)
						{
							list5.Add(EOICOPLMKAL.HDKOLHJFODF(jABKANNGELA));
						}
					}
					list5 = Singleton<BGOLELMCJCK>.Instance.NBFDICJILDC(list5);
					for (int num9 = 0; num9 < list5.Count; num9++)
					{
						EOICOPLMKAL eOICOPLMKAL2 = list5.get_Item(num9);
						if (list6.Count >= 5)
						{
							break;
						}
						if (!Singleton<BGOLELMCJCK>.Instance.OHIHBOAOKAO((uint)eOICOPLMKAL2.IHCHOJFOAAJ) && !Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(iAEFHOAAGHG.stageOther.Guild.LPFLAPNIOPI).Contains((uint)eOICOPLMKAL2.IHCHOJFOAAJ))
						{
							list6.Add((uint)eOICOPLMKAL2.IHCHOJFOAAJ);
							num7 += MMIAOFNNDKJ(eOICOPLMKAL2);
						}
					}
					if (num7 > num)
					{
						iAEFHOAAGHG.stageOther.Guild.BOFNDDFNGMD = num6;
						num = num7;
						iAEFHOAAGHG.stageOther.Guild.GGOACJOHDGJ.Clear();
						iAEFHOAAGHG.stageOther.Guild.GGOACJOHDGJ.AddRange(list6);
					}
				}
				if (iAEFHOAAGHG.stageOther.Guild.GGOACJOHDGJ.Count <= 0)
				{
					DNMJAGKFBKD();
				}
				else
				{
					uint num10 = LKPKEOCIFAI.CILKOPPBDIP.GetDataById(num3).IDKCAJBPGAD;
					iAEFHOAAGHG.stageData = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num10);
					if (iAEFHOAAGHG.stageOther.Guild.LPFLAPNIOPI != 0)
					{
						NMKEHCPKMDK CS_0024_003C_003E8__locals18 = new NMKEHCPKMDK();
						CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1 = iAEFHOAAGHG;
						CS_0024_003C_003E8__locals18.uid = CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.stageOther.Guild.HNBGDOLLJFL;
						CS_0024_003C_003E8__locals18.gunId = CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.stageOther.Guild.LPFLAPNIOPI;
						CS_0024_003C_003E8__locals18.assFormationId = CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.stageOther.Guild.HMNNEIPFPFC;
						Singleton<PDAFHONNGIH>.Instance.FANABCAICIM(CS_0024_003C_003E8__locals18.uid, 2, (int ret2) =>
						{
							if (Singleton<PDAFHONNGIH>.Instance.LBPHPCGLMPA(CS_0024_003C_003E8__locals18.uid, CS_0024_003C_003E8__locals18.gunId, CS_0024_003C_003E8__locals18.assFormationId) != null)
							{
								if (CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.stageOther.Guild.GGOACJOHDGJ.Count == 5)
								{
									CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.stageOther.Guild.GGOACJOHDGJ.RemoveAt(4);
								}
							}
							else
							{
								CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.stageOther.Guild.HNBGDOLLJFL = 0uL;
								CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.stageOther.Guild.LPFLAPNIOPI = 0u;
								CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.stageOther.Guild.HMNNEIPFPFC = 0u;
							}
							Singleton<FBMILMFLJFI>.Instance.HAGJCHHPDOI(CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.stageData, null, GOLHHIBEAII: false, CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.stageOther);
						});
					}
					else
					{
						Singleton<FBMILMFLJFI>.Instance.HAGJCHHPDOI(iAEFHOAAGHG.stageData, null, GOLHHIBEAII: false, iAEFHOAAGHG.stageOther);
					}
				}
			}
		});
	}

	public override bool AFFJPPPMDLD(out string NOEFMOIEJAD)
	{
		NOEFMOIEJAD = "";
		if (!base.AFFJPPPMDLD(out NOEFMOIEJAD))
		{
			return false;
		}
		uint num = Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.HMOLKMKFDOI;
		if (LKPKEOCIFAI.CILKOPPBDIP.GetDataById(num) == null)
		{
			return false;
		}
		List<BAIKBMBFLNB> list = Singleton<BGOLELMCJCK>.Instance.IEMBFONALKB();
		if (list != null)
		{
			for (int i = 0; i < 4; i++)
			{
				if (!Singleton<BGOLELMCJCK>.Instance.DFHBDCFPNAB(list.get_Item(i).BJHIGAPDGBP))
				{
					return true;
				}
			}
		}
		LoggerHelper.Error("公会战无可用buff 策划注意配置");
		return false;
	}

	[CompilerGenerated]
	private void NOJMPKCDGOI(int FBALCCPOKGO)
	{
		IAEFHOAAGHG iAEFHOAAGHG = new IAEFHOAAGHG();
		if (FBALCCPOKGO != -1000001)
		{
			DNMJAGKFBKD();
			return;
		}
		List<BAIKBMBFLNB> list = Singleton<BGOLELMCJCK>.Instance.IEMBFONALKB();
		List<EOICOPLMKAL> list2 = Singleton<JPNCPBHPNLA>.Instance.ADOHHHDJEMC;
		BAIKBMBFLNB bAIKBMBFLNB = null;
		uint num = 0u;
		for (int i = 0; i < 4; i++)
		{
			uint num2 = 0u;
			if (Singleton<BGOLELMCJCK>.Instance.DFHBDCFPNAB(list.get_Item(i).BJHIGAPDGBP))
			{
				continue;
			}
			Singleton<BGOLELMCJCK>.Instance.BEIKPEEICPA(list.get_Item(i).HNFPIKGOGBC);
			foreach (EOICOPLMKAL item in list2)
			{
				if (!Singleton<BGOLELMCJCK>.Instance.OHIHBOAOKAO((uint)item.IHCHOJFOAAJ))
				{
					num2 += MMIAOFNNDKJ(item);
				}
			}
			if (num2 >= num)
			{
				num = num2;
				bAIKBMBFLNB = list.get_Item(i);
			}
		}
		Singleton<BGOLELMCJCK>.Instance.BEIKPEEICPA(bAIKBMBFLNB.HNFPIKGOGBC);
		uint num3 = Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.HMOLKMKFDOI;
		num3 = ((AMNLAPCHKLM.BKENNDJMADP == null || AMNLAPCHKLM.BKENNDJMADP.JOFKANPGNHN != 44) ? Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.NFCDDCGBLKM : Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.HMOLKMKFDOI);
		iAEFHOAAGHG.stageOther = new StageOther();
		iAEFHOAAGHG.stageOther.Guild = new ENPIKKCGFPP();
		iAEFHOAAGHG.stageOther.Guild.MCECGOJNAPA = bAIKBMBFLNB.IHCHOJFOAAJ;
		iAEFHOAAGHG.stageOther.Guild.MFLABPHCKND = num3;
		if (AMNLAPCHKLM.BKENNDJMADP == null || AMNLAPCHKLM.BKENNDJMADP.LLEGOJJGBKK)
		{
			List<JKJMBBELLHG> list3 = new List<JKJMBBELLHG>();
			foreach (RolePublicCmdData item2 in Singleton<BGOLELMCJCK>.Instance.BHGLLEALBOH)
			{
				if (item2.EAIDKDPDABO.Count <= 0)
				{
					continue;
				}
				foreach (JNGHCLDEGDI item3 in item2.EAIDKDPDABO)
				{
					list3.Add(new JKJMBBELLHG(item2.FMMHLGLPKKM, item3.LKOCAJICBBD)
					{
						BOFNDDFNGMD = item3.LKOCAJICBBD.BOFNDDFNGMD
					});
				}
			}
			list3.Sort((JKJMBBELLHG a, JKJMBBELLHG b) =>
			{
				bool flag = Singleton<BGOLELMCJCK>.Instance.BGBBJIBNFFM(a.GPNEDNDNELJ);
				bool flag2 = Singleton<BGOLELMCJCK>.Instance.NECFBNMGADN(a.GPNEDNDNELJ);
				bool flag3 = flag2 & flag;
				bool flag4 = Singleton<BGOLELMCJCK>.Instance.BGBBJIBNFFM(b.GPNEDNDNELJ);
				bool flag5 = Singleton<BGOLELMCJCK>.Instance.NECFBNMGADN(b.GPNEDNDNELJ);
				bool flag6 = flag5 & flag4;
				if (flag3 != flag6)
				{
					return flag6.CompareTo(flag3);
				}
				if (flag != flag4)
				{
					return flag4.CompareTo(flag);
				}
				if (flag2 != flag5)
				{
					return flag5.CompareTo(flag2);
				}
				if (a.EIBILALLMAF != b.EIBILALLMAF)
				{
					return b.EIBILALLMAF.CompareTo(a.EIBILALLMAF);
				}
				if (a.IILPPJKCLIO != b.IILPPJKCLIO)
				{
					return b.IILPPJKCLIO.CompareTo(a.IILPPJKCLIO);
				}
				if (a.CBLHHMLLKCE != b.CBLHHMLLKCE)
				{
					return b.CBLHHMLLKCE.CompareTo(a.CBLHHMLLKCE);
				}
				return (a.GPNEDNDNELJ != b.GPNEDNDNELJ) ? b.GPNEDNDNELJ.CompareTo(a.GPNEDNDNELJ) : 0;
			});
			if (list3.Count > 0)
			{
				JKJMBBELLHG jKJMBBELLHG = list3.get_Item(0);
				iAEFHOAAGHG.stageOther.Guild.LPFLAPNIOPI = jKJMBBELLHG.GPNEDNDNELJ;
				iAEFHOAAGHG.stageOther.Guild.HNBGDOLLJFL = jKJMBBELLHG.FMMHLGLPKKM;
				iAEFHOAAGHG.stageOther.Guild.HMNNEIPFPFC = jKJMBBELLHG.LNFLJEKNLOI?.DHANAGEHHOM?.BOFNDDFNGMD ?? 0;
			}
		}
		iAEFHOAAGHG.stageOther.Guild.BOFNDDFNGMD = 0u;
		num = 0u;
		List<EOICOPLMKAL> list4 = Singleton<BGOLELMCJCK>.Instance.NBFDICJILDC(Singleton<JPNCPBHPNLA>.Instance.JOCJKMLDPKK());
		for (int num4 = 0; num4 < list4.Count; num4++)
		{
			EOICOPLMKAL eOICOPLMKAL = list4.get_Item(num4);
			if (iAEFHOAAGHG.stageOther.Guild.GGOACJOHDGJ.Count >= 5)
			{
				break;
			}
			if (!Singleton<BGOLELMCJCK>.Instance.OHIHBOAOKAO((uint)eOICOPLMKAL.IHCHOJFOAAJ) && !Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(iAEFHOAAGHG.stageOther.Guild.LPFLAPNIOPI).Contains((uint)eOICOPLMKAL.IHCHOJFOAAJ))
			{
				iAEFHOAAGHG.stageOther.Guild.GGOACJOHDGJ.Add((uint)eOICOPLMKAL.IHCHOJFOAAJ);
				num += MMIAOFNNDKJ(eOICOPLMKAL);
			}
		}
		int num5 = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ.LNCEEEKAGBJ();
		for (uint num6 = 1u; num6 <= num5; num6++)
		{
			NDHMMAOAIGH nDHMMAOAIGH = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ.BFDCKDFPLCC((int)(num6 - 1));
			uint num7 = 0u;
			List<EOICOPLMKAL> list5 = new List<EOICOPLMKAL>();
			List<uint> list6 = new List<uint>();
			for (int num8 = 0; num8 < nDHMMAOAIGH.HKBCLHLLPBK(); num8++)
			{
				JABKANNGELA jABKANNGELA = nDHMMAOAIGH.POAEDOKBCBL(num8);
				if (jABKANNGELA.OMPKIALFHKL != 0)
				{
					list5.Add(EOICOPLMKAL.HDKOLHJFODF(jABKANNGELA));
				}
			}
			list5 = Singleton<BGOLELMCJCK>.Instance.NBFDICJILDC(list5);
			for (int num9 = 0; num9 < list5.Count; num9++)
			{
				EOICOPLMKAL eOICOPLMKAL2 = list5.get_Item(num9);
				if (list6.Count >= 5)
				{
					break;
				}
				if (!Singleton<BGOLELMCJCK>.Instance.OHIHBOAOKAO((uint)eOICOPLMKAL2.IHCHOJFOAAJ) && !Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(iAEFHOAAGHG.stageOther.Guild.LPFLAPNIOPI).Contains((uint)eOICOPLMKAL2.IHCHOJFOAAJ))
				{
					list6.Add((uint)eOICOPLMKAL2.IHCHOJFOAAJ);
					num7 += MMIAOFNNDKJ(eOICOPLMKAL2);
				}
			}
			if (num7 > num)
			{
				iAEFHOAAGHG.stageOther.Guild.BOFNDDFNGMD = num6;
				num = num7;
				iAEFHOAAGHG.stageOther.Guild.GGOACJOHDGJ.Clear();
				iAEFHOAAGHG.stageOther.Guild.GGOACJOHDGJ.AddRange(list6);
			}
		}
		if (iAEFHOAAGHG.stageOther.Guild.GGOACJOHDGJ.Count <= 0)
		{
			DNMJAGKFBKD();
			return;
		}
		uint num10 = LKPKEOCIFAI.CILKOPPBDIP.GetDataById(num3).IDKCAJBPGAD;
		iAEFHOAAGHG.stageData = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num10);
		if (iAEFHOAAGHG.stageOther.Guild.LPFLAPNIOPI != 0)
		{
			NMKEHCPKMDK CS_0024_003C_003E8__locals18 = new NMKEHCPKMDK();
			CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1 = iAEFHOAAGHG;
			CS_0024_003C_003E8__locals18.uid = CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.stageOther.Guild.HNBGDOLLJFL;
			CS_0024_003C_003E8__locals18.gunId = CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.stageOther.Guild.LPFLAPNIOPI;
			CS_0024_003C_003E8__locals18.assFormationId = CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.stageOther.Guild.HMNNEIPFPFC;
			Singleton<PDAFHONNGIH>.Instance.FANABCAICIM(CS_0024_003C_003E8__locals18.uid, 2, (int ret2) =>
			{
				if (Singleton<PDAFHONNGIH>.Instance.LBPHPCGLMPA(CS_0024_003C_003E8__locals18.uid, CS_0024_003C_003E8__locals18.gunId, CS_0024_003C_003E8__locals18.assFormationId) != null)
				{
					if (CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.stageOther.Guild.GGOACJOHDGJ.Count == 5)
					{
						CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.stageOther.Guild.GGOACJOHDGJ.RemoveAt(4);
					}
				}
				else
				{
					CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.stageOther.Guild.HNBGDOLLJFL = 0uL;
					CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.stageOther.Guild.LPFLAPNIOPI = 0u;
					CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.stageOther.Guild.HMNNEIPFPFC = 0u;
				}
				Singleton<FBMILMFLJFI>.Instance.HAGJCHHPDOI(CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.stageData, null, GOLHHIBEAII: false, CS_0024_003C_003E8__locals18.CS_0024_003C_003E8__locals1.stageOther);
			});
		}
		else
		{
			Singleton<FBMILMFLJFI>.Instance.HAGJCHHPDOI(iAEFHOAAGHG.stageData, null, GOLHHIBEAII: false, iAEFHOAAGHG.stageOther);
		}
	}

	public override bool DDFOJMHHHLA(out string NOEFMOIEJAD)
	{
		if (!base.DDFOJMHHHLA(out NOEFMOIEJAD))
		{
			return false;
		}
		if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() == 0L)
		{
			NOEFMOIEJAD = HOMJKCMHFCE.OEFJKLGKDEC(390300);
			return false;
		}
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= Singleton<BGOLELMCJCK>.Instance.EDCBMGDOMME.OLHCEDOOEKK)
		{
			NOEFMOIEJAD = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(390293), NJLJGIPKOMP.DPNHHMCGAOC(Singleton<BGOLELMCJCK>.Instance.ALDHOFEOOPF()));
			return false;
		}
		return true;
	}
}
