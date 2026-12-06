using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LitJson;
using LogEngine;
using UnityEngine;

public static class HFKAEGCLGKO
{
	[CompilerGenerated]
	private sealed class ELDIMEBCPEN
	{
		public uint activityId;

		public ELDIMEBCPEN()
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

		internal void HCFOAJMPMBB(int rtCode)
		{
			if (rtCode == -1000001)
			{
				if (Singleton<BNDNAEHHCIL>.Instance.IHMNLGKIEFI(activityId) == 0)
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWorldBossSupportSelectPanel, new LPNLALKMNIE(activityId));
				}
				else
				{
					Singleton<BNDNAEHHCIL>.Instance.FIMBEDNAPNL(activityId)?.KEBDIJLHDGD();
				}
				HKMEKBILENP(BNDNAEHHCIL.KJCDGIMEPEC(activityId), GKJLPBCKBLK.Prepare);
			}
		}
	}

	[CompilerGenerated]
	private sealed class EIHFOLHNGJC
	{
		public uint activityId;

		public Action callback;

		public Action _003C_003E9__3;

		internal void PGBGOPIKDHG()
		{
			callback?.Invoke();
		}

		public EIHFOLHNGJC()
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

		internal void AMHDKGIEIDF(int rtCode)
		{
			if (rtCode == -1000001)
			{
				NJDBLPHLCOA();
			}
		}

		internal void NJDBLPHLCOA()
		{
			NKFEGGDOPMD CS_0024_003C_003E8__locals6 = new NKFEGGDOPMD();
			CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1 = this;
			CS_0024_003C_003E8__locals6.baseId = BNDNAEHHCIL.KJCDGIMEPEC(activityId);
			if (Singleton<BNDNAEHHCIL>.Instance.IHMNLGKIEFI(activityId) == 0)
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWorldBossSupportSelectPanel, new LPNLALKMNIE(activityId));
				HKMEKBILENP(CS_0024_003C_003E8__locals6.baseId, GKJLPBCKBLK.Prepare);
				return;
			}
			Singleton<BNDNAEHHCIL>.Instance.HAPNLNJBALH(activityId, () =>
			{
				AICHMEGKDNG.LFDFFKGEFIO lCHDHKPOFMB = new AICHMEGKDNG.LFDFFKGEFIO
				{
					BBADBPKMNDA = CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1.activityId
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(30074, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, KOIOGLNOFPH: false, CEHPAIFMFEJ: false, null, DJENJBHGKFH: true, () =>
				{
					CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals1.callback?.Invoke();
				});
				HKMEKBILENP(CS_0024_003C_003E8__locals6.baseId, GKJLPBCKBLK.Battle);
			}, GHKBODMCNCP: true);
		}
	}

	[CompilerGenerated]
	private sealed class NKFEGGDOPMD
	{
		public uint baseId;

		public EIHFOLHNGJC CS_0024_003C_003E8__locals1;

		public NKFEGGDOPMD()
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

		internal void CNCBCOCCOKG()
		{
			AICHMEGKDNG.LFDFFKGEFIO lCHDHKPOFMB = new AICHMEGKDNG.LFDFFKGEFIO
			{
				BBADBPKMNDA = CS_0024_003C_003E8__locals1.activityId
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(30074, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, KOIOGLNOFPH: false, CEHPAIFMFEJ: false, null, DJENJBHGKFH: true, () =>
			{
				CS_0024_003C_003E8__locals1.callback?.Invoke();
			});
			HKMEKBILENP(baseId, GKJLPBCKBLK.Battle);
		}
	}

	[CompilerGenerated]
	private sealed class PBADEJHDHPC
	{
		public uint activityId;

		public Action _003C_003E9__1;

		internal void NBCCDBKLMGB()
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWorldBossEndPanel, new KKLNCCCJJBF.PDBBMFDNDPI(activityId));
		}

		public PBADEJHDHPC()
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

		internal void INHLODBGGFF(int rtCode)
		{
			if (rtCode != -1000001)
			{
				return;
			}
			if (Singleton<BNDNAEHHCIL>.Instance.IHMNLGKIEFI(activityId) == 0)
			{
				OPGFOPIMOPF lCHDHKPOFMB = new OPGFOPIMOPF(activityId);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWorldBossRankPanel, lCHDHKPOFMB);
			}
			else
			{
				Singleton<BNDNAEHHCIL>.Instance.HAPNLNJBALH(activityId, () =>
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWorldBossEndPanel, new KKLNCCCJJBF.PDBBMFDNDPI(activityId));
				});
			}
			HKMEKBILENP(BNDNAEHHCIL.KJCDGIMEPEC(activityId), GKJLPBCKBLK.Result);
		}
	}

	[CompilerGenerated]
	private sealed class COMDJPMMOMK
	{
		public Action onFinish;

		internal void DEPEENAPPJL(Action _, bool isSkip)
		{
			onFinish?.Invoke();
		}

		public COMDJPMMOMK()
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

		internal void JCNGMHIFONH(Action _, bool isSkip)
		{
			onFinish?.Invoke();
		}

		internal void HGEIOHGHDLA(Action _, bool isSkip)
		{
			onFinish?.Invoke();
		}
	}

	public static Color GEEIJHBILHE = new Color(248f / 255f, 0.7098039f, 0.3176471f, 1f);

	public static Color LLENMFFEFMG = new Color(1f, 1f, 1f, 1f);

	public static Sprite CNMNJOFOMOE(uint BBADBPKMNDA)
	{
		MHJLIKCPLAK mHJLIKCPLAK = HBECPFFJHJI(BBADBPKMNDA);
		if (mHJLIKCPLAK == null)
		{
			return null;
		}
		return APCFNMEIDEM.OOIALDOLBOF(mHJLIKCPLAK.BFCOHEIDIGA);
	}

	public static LIHCODLJIHA FGDKENFKNHM(uint BBADBPKMNDA, uint CFPDINLKEEA)
	{
		MHJLIKCPLAK mHJLIKCPLAK = HBECPFFJHJI(BBADBPKMNDA);
		if (mHJLIKCPLAK == null)
		{
			return null;
		}
		OJNEHPBJOMA dataById = LKPKEOCIFAI.MBNMAAKDPEP.GetDataById(mHJLIKCPLAK.PJNEHDNBLOL);
		if (dataById == null)
		{
			return null;
		}
		for (int num = dataById.BJHIGAPDGBP.Count - 1; num >= 0; num--)
		{
			LIHCODLJIHA dataById2 = LKPKEOCIFAI.HLBEBDAMFFM.GetDataById(dataById.BJHIGAPDGBP[num]);
			if (dataById2.EGPHPDPKBGL <= CFPDINLKEEA)
			{
				return dataById2;
			}
		}
		return null;
	}

	public static uint PCIEIPDLPGP(uint JGCHJNDCACB, GKJLPBCKBLK DCNCKLOKFJM)
	{
		MHJLIKCPLAK dataById = LKPKEOCIFAI.PJPGADFPBHN.GetDataById(JGCHJNDCACB);
		if (dataById == null)
		{
			LoggerHelper.Error($"查询的baseId({JGCHJNDCACB})不存在，无法转化为activityId");
			return 0u;
		}
		if (dataById.GEJIPKKLIPD.Count <= (int)DCNCKLOKFJM)
		{
			LoggerHelper.Error($"查询的baseId({JGCHJNDCACB})的module_list配置长度不满足当前阶段划分，请检查配表");
			return 0u;
		}
		uint num = dataById.GEJIPKKLIPD[(int)DCNCKLOKFJM];
		HJNJELPDPKJ dataById2 = LKPKEOCIFAI.HBFFGAMFOJC.GetDataById(26L);
		for (int i = 0; i < dataById2.BJHIGAPDGBP.Count; i++)
		{
			IONLBPFBHCB dataById3 = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(dataById2.BJHIGAPDGBP[i]);
			if (uint.TryParse(dataById3.NEFPHCKAMHC, out var result))
			{
				if (result != JGCHJNDCACB)
				{
					continue;
				}
				if (uint.TryParse(dataById3.IMIEEMKCOIF, out var result2))
				{
					if (result2 == num)
					{
						return dataById3.IHCHOJFOAAJ;
					}
				}
				else
				{
					LoggerHelper.Error($"世界boss活动(id: {dataById3.IHCHOJFOAAJ})的参数other_param3({dataById3.IMIEEMKCOIF})的值无法转换为世界boss的模块组Id，请检查配表。");
				}
			}
			else
			{
				LoggerHelper.Error($"世界boss活动(id: {dataById3.IHCHOJFOAAJ})的参数other_param3({dataById3.NEFPHCKAMHC})的值无法转换为世界boss期数，请检查配表。");
			}
		}
		return 0u;
	}

	public static void KJHNJCLDPPK(uint BBADBPKMNDA)
	{
		PBADEJHDHPC CS_0024_003C_003E8__locals8 = new PBADEJHDHPC();
		CS_0024_003C_003E8__locals8.activityId = BBADBPKMNDA;
		Singleton<BNDNAEHHCIL>.Instance.GJBDFLIKACE(CS_0024_003C_003E8__locals8.activityId, (int rtCode) =>
		{
			if (rtCode == -1000001)
			{
				if (Singleton<BNDNAEHHCIL>.Instance.IHMNLGKIEFI(CS_0024_003C_003E8__locals8.activityId) == 0)
				{
					OPGFOPIMOPF lCHDHKPOFMB = new OPGFOPIMOPF(CS_0024_003C_003E8__locals8.activityId);
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWorldBossRankPanel, lCHDHKPOFMB);
				}
				else
				{
					Singleton<BNDNAEHHCIL>.Instance.HAPNLNJBALH(CS_0024_003C_003E8__locals8.activityId, () =>
					{
						Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWorldBossEndPanel, new KKLNCCCJJBF.PDBBMFDNDPI(CS_0024_003C_003E8__locals8.activityId));
					});
				}
				HKMEKBILENP(BNDNAEHHCIL.KJCDGIMEPEC(CS_0024_003C_003E8__locals8.activityId), GKJLPBCKBLK.Result);
			}
		});
		Singleton<BNDNAEHHCIL>.Instance.GGFFHBGJAJE(CS_0024_003C_003E8__locals8.activityId)?.FFGCBKGDJDD();
	}

	public static uint ONBIKANFAGH(uint JGCHJNDCACB, uint GLMHFKJLMDP)
	{
		FFMAIBBAIHH dataById = LKPKEOCIFAI.BIECMHMBBOJ.GetDataById(JGCHJNDCACB);
		if (dataById == null)
		{
			LoggerHelper.Error($"[WorldBoss]没有配置期数为{JGCHJNDCACB}的人形助力buff");
			return 0u;
		}
		uint num = 0u;
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.ADGMEBHAHPF(GLMHFKJLMDP);
		if (eOICOPLMKAL != null)
		{
			num = eOICOPLMKAL.GNJKHHNHNDO?.IKFEJIEOGIP ?? 1;
		}
		uint num2 = 0u;
		uint result = 0u;
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			LEDGKOHOBNM dataById2 = LKPKEOCIFAI.GNKOLMILBHD.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (num >= dataById2.BGFEOLEEFFE && num2 <= dataById2.BGFEOLEEFFE)
			{
				num2 = dataById2.BGFEOLEEFFE;
				result = dataById2.MOELFJNGPDD;
			}
		}
		return result;
	}

	public static void GGIGDNCIECH(uint BBADBPKMNDA)
	{
		switch (BNDNAEHHCIL.FBGJMJOALOO(BBADBPKMNDA))
		{
		case GKJLPBCKBLK.Prepare:
			MNDOFNPDADG(BBADBPKMNDA);
			break;
		case GKJLPBCKBLK.Battle:
			CAHJPIIKEFA(BBADBPKMNDA);
			break;
		case GKJLPBCKBLK.Result:
			KJHNJCLDPPK(BBADBPKMNDA);
			break;
		default:
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(272001));
			break;
		}
	}

	public static GameObject ILEJPFDIACF(uint BBADBPKMNDA)
	{
		MHJLIKCPLAK mHJLIKCPLAK = HBECPFFJHJI(BBADBPKMNDA);
		if (mHJLIKCPLAK == null)
		{
			return null;
		}
		string lJOKKHADJFE = "Assets/_UI/WorldBoss/" + mHJLIKCPLAK.PBOOKPOCNAE + ".prefab";
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<GameObject>(lJOKKHADJFE);
	}

	public static bool DJEBABEEENL(uint JGCHJNDCACB, GKJLPBCKBLK FGFDEEDIBAO)
	{
		MHJLIKCPLAK dataById = LKPKEOCIFAI.PJPGADFPBHN.GetDataById(JGCHJNDCACB);
		if (dataById == null)
		{
			return false;
		}
		return FGFDEEDIBAO switch
		{
			GKJLPBCKBLK.Prepare => dataById.FDLMKDFFEHN != 0, 
			GKJLPBCKBLK.Battle => dataById.MMKGAHDNNPP != 0, 
			GKJLPBCKBLK.Result => dataById.EGHLKDEFNBJ != 0, 
			_ => false, 
		};
	}

	public static int CNKMMBELCCG(JsonData OFOKKEIHPNI, string JJHIEGJDPCP)
	{
		if (OFOKKEIHPNI == null)
		{
			return 0;
		}
		if (!OFOKKEIHPNI.Contains(JJHIEGJDPCP))
		{
			return 0;
		}
		JsonData jsonData = OFOKKEIHPNI.get_Item(JJHIEGJDPCP);
		if (jsonData.GetJsonType() != JsonType.Int)
		{
			return 0;
		}
		return jsonData.Int;
	}

	public static void APNLHCGAMCF(uint BBADBPKMNDA)
	{
		BDODPMIGCIG(BBADBPKMNDA, out var JGCHJNDCACB, out var FGFDEEDIBAO);
		BFHJFJAJPAC(JGCHJNDCACB, FGFDEEDIBAO);
	}

	private static string IKJLGIALEPA(uint JGCHJNDCACB, GKJLPBCKBLK FGFDEEDIBAO)
	{
		return string.Format("{0}_{1}_{2}", "TestFlag_0_IsWorldBossStateAVGChecked", JGCHJNDCACB, (int)FGFDEEDIBAO);
	}

	public static bool EKLDDJKMGFJ(uint BBADBPKMNDA, FDOMMNJMGBL.EFBIALINPME NJAHIFGJOKP)
	{
		if (BBADBPKMNDA == 0)
		{
			return false;
		}
		if (BNDNAEHHCIL.FBGJMJOALOO(BBADBPKMNDA) == GKJLPBCKBLK.Prepare && Singleton<BNDNAEHHCIL>.Instance.IHMNLGKIEFI(BBADBPKMNDA) == 0)
		{
			return false;
		}
		FDOMMNJMGBL.JGMIDKLABHE lCHDHKPOFMB = new FDOMMNJMGBL.JGMIDKLABHE(BBADBPKMNDA, NJAHIFGJOKP);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWorldBossSupportShareDialog, lCHDHKPOFMB);
		return true;
	}

	public static string CBCFCHHEGJO(uint LLHOLOLDGHL, uint AIJFCOCOIDE = 0u, bool JCCPLLOMNNM = false)
	{
		if (LLHOLOLDGHL != 0 && LLHOLOLDGHL <= BNDNAEHHCIL.ILBNLGLPMBN())
		{
			if (JCCPLLOMNNM)
			{
				return $"{LLHOLOLDGHL:D2}";
			}
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(570107), LLHOLOLDGHL.ToString());
		}
		if (AIJFCOCOIDE != 0)
		{
			return string.Format(HOMJKCMHFCE.OEFJKLGKDEC(570108), $"{AIJFCOCOIDE}");
		}
		return HOMJKCMHFCE.OEFJKLGKDEC(570131);
	}

	public static void GMMDHBMHBLH()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(AFJBEEJGGLM.OnEnterLobbyScene, null, null);
		Singleton<DMDCDBLCFBL>.Instance.MJGFGIMNBEI(1u, BMOEECKFJAJ.WorldBossLobby);
	}

	public static string LLAAGKDHEID(uint BBADBPKMNDA)
	{
		return HBECPFFJHJI(BBADBPKMNDA)?.PEGGPCFLEEN?.EFBNCCHMFCE ?? "";
	}

	public static void CAHJPIIKEFA(uint BBADBPKMNDA, bool PDNBBLKMBPK = true, Action JJKNCOLEFOO = null)
	{
		EIHFOLHNGJC CS_0024_003C_003E8__locals5 = new EIHFOLHNGJC();
		CS_0024_003C_003E8__locals5.activityId = BBADBPKMNDA;
		CS_0024_003C_003E8__locals5.callback = JJKNCOLEFOO;
		if (PDNBBLKMBPK)
		{
			Singleton<BNDNAEHHCIL>.Instance.GJBDFLIKACE(CS_0024_003C_003E8__locals5.activityId, (int rtCode) =>
			{
				if (rtCode == -1000001)
				{
					CS_0024_003C_003E8__locals5.NJDBLPHLCOA();
				}
			});
		}
		else
		{
			CS_0024_003C_003E8__locals5.NJDBLPHLCOA();
		}
	}

	public static Sprite NOBPAPHJIFE(uint BBADBPKMNDA)
	{
		MHJLIKCPLAK mHJLIKCPLAK = HBECPFFJHJI(BBADBPKMNDA);
		if (mHJLIKCPLAK == null)
		{
			return null;
		}
		return APCFNMEIDEM.OOIALDOLBOF(mHJLIKCPLAK.KNBCDLOOFGN);
	}

	public static void MOAOHJCDAOD(uint JGCHJNDCACB, UIReplaceSkin AAKDAINNPBB)
	{
		if (!(AAKDAINNPBB == null))
		{
			MHJLIKCPLAK dataById = LKPKEOCIFAI.PJPGADFPBHN.GetDataById(JGCHJNDCACB);
			if (dataById != null)
			{
				AAKDAINNPBB.OPACLMJBNOH("color1", BJELBPNBMGF.JPDCCPKBBJJ(dataById.APOEHNJKFHL));
				AAKDAINNPBB.OPACLMJBNOH("color2", BJELBPNBMGF.JPDCCPKBBJJ(dataById.HMNLFBCDDPJ));
				AAKDAINNPBB.OPACLMJBNOH("color3", BJELBPNBMGF.JPDCCPKBBJJ(dataById.EIBDODNICIF));
				AAKDAINNPBB.HIANLHCBBAF("image", dataById.HDKEKGOGKNC);
			}
		}
	}

	public static void PINLFGILIAN(uint JGCHJNDCACB, GKJLPBCKBLK FGFDEEDIBAO)
	{
		PGCDLFJOLEL.JLMFMPLFJFL(IKJLGIALEPA(JGCHJNDCACB, FGFDEEDIBAO), 1);
	}

	public static void ANBDJDCPGBG(uint BBADBPKMNDA, HGDICKICMJB.EKHKIOMNBGF BGODAFHIKFL = HGDICKICMJB.EKHKIOMNBGF.Detail)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWorldBossDetailsDialog, new HGDICKICMJB.AJFNKDPIKGL
		{
			HADLJHNHFNC = BBADBPKMNDA,
			FEFPCADDDLG = BGODAFHIKFL
		});
	}

	public static void ECGBIBIKJPB(uint BBADBPKMNDA, KGKLCFEOLPC MOCNOCHBIGD)
	{
		KLIKAKFHHHP kLIKAKFHHHP = Singleton<BNDNAEHHCIL>.Instance.GEMGHFMPHGI(BBADBPKMNDA);
		if (kLIKAKFHHHP != null && kLIKAKFHHHP.NEDHHKICCNC(MOCNOCHBIGD) != 0)
		{
			PBAGCMJFFDJ pBAGCMJFFDJ = new PBAGCMJFFDJ();
			KGMAHEHMOFI kGMAHEHMOFI = new KGMAHEHMOFI();
			kGMAHEHMOFI.KPHMIKPDGJC = KGMAHEHMOFI.GNPJCJBONKL.WorldBossAutoVote;
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(kLIKAKFHHHP.KLCKEEDOBPO.OLDNKPFDELN);
			kGMAHEHMOFI.JPCDKDEOKMG = new IMPPAIPJKPA
			{
				ENMNKBIPHDM = HOMJKCMHFCE.OEFJKLGKDEC(570194, dataById.LOFOELMBDBM.EFBNCCHMFCE),
				OFHOMFCGFON = kGMAHEHMOFI
			};
			pBAGCMJFFDJ.HNCAAGMAKBM = new List<KGMAHEHMOFI> { kGMAHEHMOFI };
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(pBAGCMJFFDJ);
			kLIKAKFHHHP.JOCAEJGINAJ(MOCNOCHBIGD);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		}
	}

	public static MPCAEBJJGFD OJFHACJPLFB(uint BBADBPKMNDA)
	{
		using (IEnumerator<KeyValuePair<uint, uint>> enumerator = HBECPFFJHJI(BBADBPKMNDA).NDAGBLJEBPL.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				KeyValuePair<uint, uint> current = enumerator.Current;
				return new MPCAEBJJGFD
				{
					IMJMMNPMIEH = (int)current.Key,
					INBEPFFJIJG = (int)current.Value
				};
			}
		}
		return null;
	}

	public static Color JHHGFFKLCLA(uint JGCHJNDCACB, uint LLHOLOLDGHL, Color LNNMEEKNGNH)
	{
		MHJLIKCPLAK dataById = LKPKEOCIFAI.PJPGADFPBHN.GetDataById(JGCHJNDCACB);
		return LLHOLOLDGHL switch
		{
			1u => BJELBPNBMGF.JPDCCPKBBJJ(dataById.HMNLFBCDDPJ), 
			2u => BJELBPNBMGF.JPDCCPKBBJJ(dataById.EIBDODNICIF), 
			3u => BJELBPNBMGF.JPDCCPKBBJJ(dataById.APOEHNJKFHL), 
			_ => LNNMEEKNGNH, 
		};
	}

	private static void BDODPMIGCIG(uint BBADBPKMNDA, out uint JGCHJNDCACB, out GKJLPBCKBLK FGFDEEDIBAO)
	{
		JGCHJNDCACB = BNDNAEHHCIL.KJCDGIMEPEC(BBADBPKMNDA);
		FGFDEEDIBAO = BNDNAEHHCIL.FBGJMJOALOO(BBADBPKMNDA);
	}

	public static void OOFHCHMOAKF(uint BBADBPKMNDA)
	{
		BDODPMIGCIG(BBADBPKMNDA, out var JGCHJNDCACB, out var FGFDEEDIBAO);
		PINLFGILIAN(JGCHJNDCACB, FGFDEEDIBAO);
	}

	public static void HKMEKBILENP(uint JGCHJNDCACB, GKJLPBCKBLK FGFDEEDIBAO, Action LBAIOLLNDDK = null)
	{
		if (CMAHHJABOGK(JGCHJNDCACB, FGFDEEDIBAO))
		{
			LBAIOLLNDDK?.Invoke();
		}
		else
		{
			BFHJFJAJPAC(JGCHJNDCACB, FGFDEEDIBAO, LBAIOLLNDDK);
		}
	}

	public static void HODENJDBHLB(uint BBADBPKMNDA, UIReplaceSkin AAKDAINNPBB)
	{
		if (!(AAKDAINNPBB == null))
		{
			MHJLIKCPLAK mHJLIKCPLAK = HBECPFFJHJI(BBADBPKMNDA);
			if (mHJLIKCPLAK != null)
			{
				AAKDAINNPBB.OPACLMJBNOH("color1", BJELBPNBMGF.JPDCCPKBBJJ(mHJLIKCPLAK.APOEHNJKFHL));
				AAKDAINNPBB.OPACLMJBNOH("color2", BJELBPNBMGF.JPDCCPKBBJJ(mHJLIKCPLAK.HMNLFBCDDPJ));
				AAKDAINNPBB.OPACLMJBNOH("color3", BJELBPNBMGF.JPDCCPKBBJJ(mHJLIKCPLAK.EIBDODNICIF));
				AAKDAINNPBB.HIANLHCBBAF("image", mHJLIKCPLAK.HDKEKGOGKNC);
			}
		}
	}

	public static MHJLIKCPLAK HBECPFFJHJI(uint BBADBPKMNDA)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		if (dataById == null)
		{
			return null;
		}
		if (uint.TryParse(dataById.NEFPHCKAMHC, out var result))
		{
			return LKPKEOCIFAI.PJPGADFPBHN.GetDataById(result);
		}
		LoggerHelper.Error($"世界boss活动(id: {BBADBPKMNDA})的参数other_param2({dataById.NEFPHCKAMHC})的值无法转换为世界boss期数，请检查配表。");
		return null;
	}

	public static void MNLJICFIPNI(uint BBADBPKMNDA)
	{
		BDODPMIGCIG(BBADBPKMNDA, out var JGCHJNDCACB, out var FGFDEEDIBAO);
		HKMEKBILENP(JGCHJNDCACB, FGFDEEDIBAO);
	}

	public static long MKEDOPKPMNJ(JsonData OFOKKEIHPNI, string JJHIEGJDPCP)
	{
		if (OFOKKEIHPNI == null)
		{
			return 0L;
		}
		if (!OFOKKEIHPNI.Contains(JJHIEGJDPCP))
		{
			return 0L;
		}
		JsonData jsonData = OFOKKEIHPNI.get_Item(JJHIEGJDPCP);
		return jsonData.GetJsonType() switch
		{
			JsonType.Int => jsonData.Int, 
			JsonType.Long => jsonData.Long, 
			_ => 0L, 
		};
	}

	public static bool CMAHHJABOGK(uint JGCHJNDCACB, GKJLPBCKBLK FGFDEEDIBAO)
	{
		return PGCDLFJOLEL.OOCOIBFDPPE(IKJLGIALEPA(JGCHJNDCACB, FGFDEEDIBAO), 0) > 0;
	}

	public static Color LBAFJMCHHHP(uint LLHOLOLDGHL)
	{
		if (LLHOLOLDGHL > LKPKEOCIFAI.OIMAKIHDIPN.PLBMDLFMEJO)
		{
			return LLENMFFEFMG;
		}
		return GEEIJHBILHE;
	}

	public static void MNDOFNPDADG(uint BBADBPKMNDA)
	{
		ELDIMEBCPEN CS_0024_003C_003E8__locals6 = new ELDIMEBCPEN();
		CS_0024_003C_003E8__locals6.activityId = BBADBPKMNDA;
		Singleton<BNDNAEHHCIL>.Instance.GJBDFLIKACE(CS_0024_003C_003E8__locals6.activityId, (int rtCode) =>
		{
			if (rtCode == -1000001)
			{
				if (Singleton<BNDNAEHHCIL>.Instance.IHMNLGKIEFI(CS_0024_003C_003E8__locals6.activityId) == 0)
				{
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIWorldBossSupportSelectPanel, new LPNLALKMNIE(CS_0024_003C_003E8__locals6.activityId));
				}
				else
				{
					Singleton<BNDNAEHHCIL>.Instance.FIMBEDNAPNL(CS_0024_003C_003E8__locals6.activityId)?.KEBDIJLHDGD();
				}
				HKMEKBILENP(BNDNAEHHCIL.KJCDGIMEPEC(CS_0024_003C_003E8__locals6.activityId), GKJLPBCKBLK.Prepare);
			}
		});
	}

	public static void BFHJFJAJPAC(uint JGCHJNDCACB, GKJLPBCKBLK FGFDEEDIBAO, Action LBAIOLLNDDK = null)
	{
		COMDJPMMOMK CS_0024_003C_003E8__locals5 = new COMDJPMMOMK();
		CS_0024_003C_003E8__locals5.onFinish = LBAIOLLNDDK;
		MHJLIKCPLAK dataById = LKPKEOCIFAI.PJPGADFPBHN.GetDataById(JGCHJNDCACB);
		if (dataById == null)
		{
			CS_0024_003C_003E8__locals5.onFinish?.Invoke();
			return;
		}
		PINLFGILIAN(JGCHJNDCACB, FGFDEEDIBAO);
		switch (FGFDEEDIBAO)
		{
		case GKJLPBCKBLK.Prepare:
			KECMOMBLHJL.CJCFMJDCPML(dataById.FDLMKDFFEHN, (Action _, bool isSkip) =>
			{
				CS_0024_003C_003E8__locals5.onFinish?.Invoke();
			});
			break;
		case GKJLPBCKBLK.Battle:
			KECMOMBLHJL.CJCFMJDCPML(dataById.MMKGAHDNNPP, (Action _, bool isSkip) =>
			{
				CS_0024_003C_003E8__locals5.onFinish?.Invoke();
			});
			break;
		case GKJLPBCKBLK.Result:
			KECMOMBLHJL.CJCFMJDCPML(dataById.EGHLKDEFNBJ, (Action _, bool isSkip) =>
			{
				CS_0024_003C_003E8__locals5.onFinish?.Invoke();
			});
			break;
		}
	}
}
