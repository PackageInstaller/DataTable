using System;
using System.Collections.Generic;
using System.Reflection;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using MiniGames.Chess;
using UnityEngine;

[DefaultMember("Item")]
public class CEPLGABIMLC : KNENPGBDCJE
{
	private class EPDABCOPHIB
	{
		public float JFDOOOPJLKG;

		public float FHDHKCANPLA;

		public EPDABCOPHIB()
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

	public const int LDDDFLLMGMC = 3;

	private float DKLLNMKDHPD;

	private float IICNFCPHAGB;

	private readonly List<EPDABCOPHIB> NBEOAOMLBED = new List<EPDABCOPHIB>();

	private bool KHDACMIJBPB = true;

	private Dictionary<OAHBCEPFCAL, MECLECLGJHN> LFFOJAKCIKJ = new Dictionary<OAHBCEPFCAL, MECLECLGJHN>();

	public Dictionary<OAHBCEPFCAL, bool> HLPBKIIHAJP = new Dictionary<OAHBCEPFCAL, bool>();

	public const float LFJOGLPIDMM = 1000f;

	public HGMNBDLHGPF DHMIJOPKNOE;

	public float NDLCNIDOGAJ => DKLLNMKDHPD;

	public float GDINNFLFIBD => IICNFCPHAGB;

	public Dictionary<OAHBCEPFCAL, MECLECLGJHN> OILJKMBDHLO => LFFOJAKCIKJ;

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public float JOKJKBCBJAG(OAHBCEPFCAL PAPJDGEPNMB)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 111;
		/*Error near IL_0004: Unknown opcode: 0xFB*/;
	}

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public float JOKJKBCBJAG(int PAPJDGEPNMB)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 111;
		/*Error near IL_0004: Unknown opcode: 0xFB*/;
	}

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public float JOKJKBCBJAG(uint PAPJDGEPNMB)
	{
		bool flag = LFFOJAKCIKJ.get_Item((OAHBCEPFCAL)PAPJDGEPNMB).JKBFIAPPDKF?.AAIBFNNFLFD ?? false;
		switch (PAPJDGEPNMB)
		{
		case 1u:
			return NDLCNIDOGAJ;
		case 17u:
			return GDINNFLFIBD;
		case 2u:
			return MGHIHCGBACM(OAHBCEPFCAL.Hpmax);
		case 5u:
			return MGHIHCGBACM(OAHBCEPFCAL.Attack);
		case 8u:
			return MGHIHCGBACM(OAHBCEPFCAL.Speed);
		case 35u:
			return MGHIHCGBACM(OAHBCEPFCAL.Shield_Max);
		case 3u:
		{
			float num = OPODKNHGLMD(OAHBCEPFCAL.Hpmax);
			float num2 = num - NDLCNIDOGAJ;
			if (!flag)
			{
				return num2;
			}
			return num2 / num;
		}
		case 32u:
			return NJEJGGCHBOD(OAHBCEPFCAL.Hpmax, flag);
		case 6u:
			return NJEJGGCHBOD(OAHBCEPFCAL.Attack, flag);
		case 9u:
			return NJEJGGCHBOD(OAHBCEPFCAL.Speed, flag);
		case 34u:
			return ADOMNAPABDD((OAHBCEPFCAL)PAPJDGEPNMB);
		default:
			return OPODKNHGLMD((OAHBCEPFCAL)PAPJDGEPNMB);
		}
	}

	public bool NNFKEAFKBIJ => LFFOJAKCIKJ.get_Item(OAHBCEPFCAL.SuperArmor).AHIHKMIMBLO() > 0f;

	public float NJEJGGCHBOD(OAHBCEPFCAL OLLFOONEOBL, bool NDOFCMHEAAF)
	{
		float num = OPODKNHGLMD(OLLFOONEOBL);
		float num2 = MGHIHCGBACM(OLLFOONEOBL);
		float num3 = num - num2;
		if (NDOFCMHEAAF)
		{
			num3 /= num2;
		}
		return num3;
	}

	public void HHMIBAAGMKF(int ODILMPPAFDN, bool EECHJBEKAJE = true, float NJHOPLELENG = -1f)
	{
		DHMIJOPKNOE = LKPKEOCIFAI.CKECPLAMPCM.GetDataById(ODILMPPAFDN, ignoreEmpty: true);
		if (DHMIJOPKNOE == null)
		{
			return;
		}
		AKAKCPNEHOM(OAHBCEPFCAL.Hpmax, (int)DHMIJOPKNOE.DFEOLOMNKLF);
		AKAKCPNEHOM(OAHBCEPFCAL.Attack, (int)DHMIJOPKNOE.AMJJCFHKBCD);
		AKAKCPNEHOM(OAHBCEPFCAL.Speed, DHMIJOPKNOE.JBJBANDMKHA);
		AKAKCPNEHOM(OAHBCEPFCAL.Crit, DHMIJOPKNOE.LOKIKBMJLHO);
		AKAKCPNEHOM(OAHBCEPFCAL.Crit_mult, DHMIJOPKNOE.NNFKEMAFNDI);
		AKAKCPNEHOM(OAHBCEPFCAL.Shield_Max, DHMIJOPKNOE.NDOGFFBIJPG);
		if (EECHJBEKAJE)
		{
			float dKLLNMKDHPD = DKLLNMKDHPD;
			float iICNFCPHAGB = IICNFCPHAGB;
			if (NJHOPLELENG < 0f)
			{
				DKLLNMKDHPD = OPODKNHGLMD(OAHBCEPFCAL.Hpmax);
			}
			else
			{
				DKLLNMKDHPD = Math.Max(0f, NJHOPLELENG * OPODKNHGLMD(OAHBCEPFCAL.Hpmax));
			}
			DKLLNMKDHPD = (float)Math.Round(DKLLNMKDHPD, 3);
			IICNFCPHAGB = 0f;
			NBEOAOMLBED.Clear();
			MDBGJPFCPEM(1, DKLLNMKDHPD - dKLLNMKDHPD);
			MDBGJPFCPEM(17, IICNFCPHAGB - iICNFCPHAGB);
			if (ChessDebug.DBGPrintAttr)
			{
				LoggerHelper.Info($"Entity[{AGFOOEIJDHF.IIHMKDNGOAA.name}] HP: => {DKLLNMKDHPD}");
			}
			foreach (MECLECLGJHN value in LFFOJAKCIKJ.Values)
			{
				value.IHDCCHPJCBH(0);
			}
			LNOECHGIPDM(0);
		}
		DLMJGBOMKKP();
	}

	public override void EPAEMFLAKDN()
	{
		float dKLLNMKDHPD = DKLLNMKDHPD;
		float iICNFCPHAGB = IICNFCPHAGB;
		DKLLNMKDHPD = 0f;
		IICNFCPHAGB = 0f;
		NBEOAOMLBED.Clear();
		KHDACMIJBPB = true;
		BHJFCALBJEI();
		MDBGJPFCPEM(1, DKLLNMKDHPD - dKLLNMKDHPD);
		MDBGJPFCPEM(17, IICNFCPHAGB - iICNFCPHAGB);
		if (ChessDebug.DBGPrintAttr)
		{
			LoggerHelper.Info($"Entity[{AGFOOEIJDHF.IIHMKDNGOAA.name}] HP: => {DKLLNMKDHPD}");
		}
	}

	public void CDDLIHCIFCE(OAHBCEPFCAL OLLFOONEOBL, float IMBDBDFDNLH)
	{
		LFFOJAKCIKJ.get_Item(OLLFOONEOBL).LANEEGDOJEP(IMBDBDFDNLH);
	}

	public bool JEOPMIBMJII(OAHBCEPFCAL OLLFOONEOBL)
	{
		return LFFOJAKCIKJ.get_Item(OLLFOONEOBL)?.JKBFIAPPDKF?.AAIBFNNFLFD ?? false;
	}

	public override void FAGHHFMMNLH()
	{
		BHJFCALBJEI();
		KHDACMIJBPB = true;
	}

	public void ALEMJDDDFAD(int PAPJDGEPNMB, bool MDLMNDHGPAN)
	{
		ALEMJDDDFAD((OAHBCEPFCAL)PAPJDGEPNMB, MDLMNDHGPAN);
	}

	public float ADOMNAPABDD(OAHBCEPFCAL OLLFOONEOBL)
	{
		float num = 0f;
		num = ((OLLFOONEOBL != OAHBCEPFCAL.Shield_AccumulateDelta) ? LFFOJAKCIKJ.get_Item(OLLFOONEOBL).IOHEKCJIHKI(0) : LFFOJAKCIKJ.get_Item(OAHBCEPFCAL.Shield).IOHEKCJIHKI(0));
		if (JEOPMIBMJII(OLLFOONEOBL))
		{
			num = ((OLLFOONEOBL != OAHBCEPFCAL.Shield_AccumulateDelta) ? (num / 1000f) : (num / OPODKNHGLMD(OAHBCEPFCAL.Shield_Max)));
		}
		return num;
	}

	public void IEPOHNAOPPK(float CJEEBPIAIHK, out float EKADGAJJJEE, out float DBPJDPLDJEA, MIDCHPOCOAJ IMJEPJKHLDA = null, uint FKOKEAEMJJB = 0u, bool KMIKDNPNNHF = false)
	{
		float dKLLNMKDHPD = DKLLNMKDHPD;
		float iICNFCPHAGB = IICNFCPHAGB;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		if (CJEEBPIAIHK > 0f)
		{
			float num = OPODKNHGLMD(OAHBCEPFCAL.Hpmax);
			if (num < DKLLNMKDHPD + CJEEBPIAIHK)
			{
				float cJEEBPIAIHK = DKLLNMKDHPD + CJEEBPIAIHK - num;
				if (OPODKNHGLMD(OAHBCEPFCAL.HP_Shield) > 0f)
				{
					ADLBGNDDGPG(cJEEBPIAIHK);
				}
				DKLLNMKDHPD = num;
			}
			else
			{
				DKLLNMKDHPD += CJEEBPIAIHK;
			}
		}
		else
		{
			flag = true;
			float num2 = 0f - CJEEBPIAIHK;
			float num3 = Math.Min(IICNFCPHAGB, num2);
			ADLBGNDDGPG(0f - num3);
			float num4 = Math.Max(0f, num2 - num3);
			if (num4 > 0f)
			{
				DKLLNMKDHPD = Math.Max(0f, DKLLNMKDHPD - num2);
			}
			flag2 = num4 > 0f;
			flag3 = iICNFCPHAGB > 0f && IICNFCPHAGB == 0f;
		}
		DKLLNMKDHPD = (float)Math.Round(DKLLNMKDHPD, 3);
		if (OPODKNHGLMD(OAHBCEPFCAL.LockHp) > 0f)
		{
			DKLLNMKDHPD = Math.Max(DKLLNMKDHPD, 1f);
		}
		bool num5 = dKLLNMKDHPD > 0f && DKLLNMKDHPD == 0f;
		if (flag)
		{
			IGGPAILHDAB(ACKOOLJKGCD.OnTakeDamage, new List<object>
			{
				flag2 ? 1 : 0,
				flag3 ? 1 : 0,
				IMJEPJKHLDA,
				FKOKEAEMJJB,
				KMIKDNPNNHF ? 1 : 0
			});
		}
		float num6 = IICNFCPHAGB - iICNFCPHAGB;
		float num7 = (EKADGAJJJEE = DKLLNMKDHPD - dKLLNMKDHPD);
		DBPJDPLDJEA = num6;
		LFFOJAKCIKJ.get_Item(OAHBCEPFCAL.Hp).KNFFBMFNIOI(num7);
		if (!Mathf.Approximately(num6, 0f))
		{
			MDBGJPFCPEM(17, num6);
		}
		if (!Mathf.Approximately(num7, 0f))
		{
			MDBGJPFCPEM(1, num7);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnHpShieldChange, AGFOOEIJDHF, new HIOHMPNOIFO(0f, num7));
		if (ChessDebug.DBGPrintAttr)
		{
			LoggerHelper.Info($"Entity[{AGFOOEIJDHF.IIHMKDNGOAA.name}] Shield: => {IICNFCPHAGB}");
		}
		if (ChessDebug.DBGPrintAttr)
		{
			LoggerHelper.Info($"Entity[{AGFOOEIJDHF.IIHMKDNGOAA.name}] HP: => {DKLLNMKDHPD}");
		}
		if (num5)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnEntityDie, AGFOOEIJDHF.OKNPJEMAEGG, null);
			IGGPAILHDAB(ACKOOLJKGCD.OnDie);
		}
	}

	public bool EECKONMGGDE(OAHBCEPFCAL PAPJDGEPNMB)
	{
		return HLPBKIIHAJP.get_Item(PAPJDGEPNMB);
	}

	public void GFFOBFOAPAN(int NDCDDHDEHGD, MIDCHPOCOAJ IMJEPJKHLDA = null)
	{
		HCLCCDNNFEN dataById = LKPKEOCIFAI.JLBNDKJDEBN.GetDataById(NDCDDHDEHGD, ignoreEmpty: true);
		if (dataById == null)
		{
			if (ChessDebug.DBGPrintAttr)
			{
				LoggerHelper.Info($"[ChessAttr-ERROR] 没有找到 AttrResultId={NDCDDHDEHGD}");
			}
			return;
		}
		if (!LFFOJAKCIKJ.TryGetValue((OAHBCEPFCAL)dataById.BAEFPGKDNNO, out var value))
		{
			if (ChessDebug.DBGPrintAttr)
			{
				LoggerHelper.Info($"[ChessAttr-ERROR] 没有在 attrList 中找到 id={(OAHBCEPFCAL)dataById.BAEFPGKDNNO}");
			}
			return;
		}
		OAHBCEPFCAL oAHBCEPFCAL = BKAINJIEEBF((OAHBCEPFCAL)dataById.BAEFPGKDNNO);
		if (!LFFOJAKCIKJ.TryGetValue(oAHBCEPFCAL, out var value2))
		{
			if (ChessDebug.DBGPrintAttr)
			{
				LoggerHelper.Info($"[ChessAttr-ERROR] 没有在 attrList 中找到 id={oAHBCEPFCAL}");
			}
			return;
		}
		bool flag = value?.JKBFIAPPDKF?.AAIBFNNFLFD ?? false;
		float[] array = MECLECLGJHN.EACJFDLIMKB();
		float num = 0f;
		if (dataById.IMBDBDFDNLH.StartsWith("#"))
		{
			uint hGDBDBCMDGF = dataById.IMBDBDFDNLH.Substring(1).KBPCOLMMOPB();
			if (!(AGFOOEIJDHF is MIDCHPOCOAJ iEELGIJIDAL))
			{
				if (ChessDebug.DBGPrintAttr)
				{
					LoggerHelper.Info("[ChessAttr-ERROR] 公式计算参数不匹配! owner 并非 AliveEntity!");
				}
				num = 0f;
			}
			else
			{
				num = (float)DLPLGNHPJKE.OBMBLPHCNOB(IMJEPJKHLDA, iEELGIJIDAL, hGDBDBCMDGF);
			}
		}
		else
		{
			num = dataById.IMBDBDFDNLH.PEJFEFKAJNC();
		}
		array[(!flag) ? 1 : 2] = num;
		value2.LJAJBPHJJLF(NDCDDHDEHGD, array);
	}

	private void BHJFCALBJEI()
	{
		if (LFFOJAKCIKJ == null || HLPBKIIHAJP == null)
		{
			LoggerHelper.Error("列表为空??? 此处列表理应不可能为空，需检查逻辑！");
			return;
		}
		LFFOJAKCIKJ.Clear();
		HLPBKIIHAJP.Clear();
		foreach (OAHBCEPFCAL value in Enum.GetValues(typeof(OAHBCEPFCAL)))
		{
			if (value != OAHBCEPFCAL.Start && value != OAHBCEPFCAL.Max)
			{
				LFFOJAKCIKJ.set_Item(value, new MECLECLGJHN(value, this));
				HLPBKIIHAJP.set_Item(value, false);
			}
		}
		DKLLNMKDHPD = 0f;
		IICNFCPHAGB = 0f;
		NBEOAOMLBED.Clear();
		if (ChessDebug.DBGPrintAttr)
		{
			LoggerHelper.Info($"Entity[{AGFOOEIJDHF?.IIHMKDNGOAA?.name}] HP: => {DKLLNMKDHPD}");
		}
	}

	public void DLMJGBOMKKP()
	{
		foreach (KeyValuePair<OAHBCEPFCAL, MECLECLGJHN> item in LFFOJAKCIKJ)
		{
			item.Value.BCFLBDAHIDM();
		}
		KHDACMIJBPB = false;
	}

	public void MDBGJPFCPEM(int KJIHJJBIAOP, float LNMBPJHDCHD)
	{
		int num = (Mathf.Approximately(LNMBPJHDCHD, 0f) ? (-1) : ((LNMBPJHDCHD > 0f) ? 1 : 2));
		IGGPAILHDAB(ACKOOLJKGCD.OnAttrChanged, new List<float> { KJIHJJBIAOP, num, LNMBPJHDCHD });
	}

	private OAHBCEPFCAL BKAINJIEEBF(OAHBCEPFCAL PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			OAHBCEPFCAL.Hp_Up => OAHBCEPFCAL.Hpmax, 
			OAHBCEPFCAL.Hpmax_Up => OAHBCEPFCAL.Hpmax, 
			OAHBCEPFCAL.Pow_Up => OAHBCEPFCAL.Attack, 
			OAHBCEPFCAL.SpeedDelta => OAHBCEPFCAL.Speed, 
			OAHBCEPFCAL.Shield_AccumulateDelta => OAHBCEPFCAL.Invalid, 
			_ => PAPJDGEPNMB, 
		};
	}

	public void ALEMJDDDFAD(OAHBCEPFCAL PAPJDGEPNMB, bool MDLMNDHGPAN)
	{
		if (HLPBKIIHAJP.ContainsKey(PAPJDGEPNMB))
		{
			HLPBKIIHAJP.set_Item(PAPJDGEPNMB, MDLMNDHGPAN);
		}
	}

	public void EFNKABBDJLN()
	{
		KHDACMIJBPB = true;
	}

	public static bool DJIECIFCEBF(OAHBCEPFCAL OLLFOONEOBL)
	{
		if (OLLFOONEOBL != OAHBCEPFCAL.Move_forbid && OLLFOONEOBL != OAHBCEPFCAL.Skill_forbid)
		{
			return OLLFOONEOBL == OAHBCEPFCAL.Prohibit_Attack;
		}
		return true;
	}

	public void IHDCCHPJCBH(OAHBCEPFCAL PAPJDGEPNMB, int OAJJGAINOHH = 0)
	{
		if (LFFOJAKCIKJ.TryGetValue(PAPJDGEPNMB, out var value))
		{
			if (PAPJDGEPNMB == OAHBCEPFCAL.Shield_AccumulateDelta)
			{
				LFFOJAKCIKJ.get_Item(OAHBCEPFCAL.Shield).IHDCCHPJCBH(OAJJGAINOHH);
			}
			else
			{
				value.IHDCCHPJCBH(OAJJGAINOHH);
			}
		}
	}

	private void ODACJGFPIMM()
	{
		if (NBEOAOMLBED.Count == 0)
		{
			return;
		}
		float num = Singleton<CCIBFPNNJGO>.Instance.DDEDNPHENIK;
		float iICNFCPHAGB = IICNFCPHAGB;
		bool flag = false;
		for (int num2 = NBEOAOMLBED.Count - 1; num2 >= 0; num2--)
		{
			EPDABCOPHIB ePDABCOPHIB = NBEOAOMLBED.get_Item(num2);
			if (ePDABCOPHIB.FHDHKCANPLA > 0f && ePDABCOPHIB.FHDHKCANPLA <= num)
			{
				NBEOAOMLBED.RemoveAt(num2);
				flag = true;
			}
		}
		if (!flag)
		{
			return;
		}
		IICNFCPHAGB = 0f;
		foreach (EPDABCOPHIB item in NBEOAOMLBED)
		{
			IICNFCPHAGB += item.JFDOOOPJLKG;
		}
		IICNFCPHAGB = (float)Math.Round(IICNFCPHAGB, 3);
		float num3 = IICNFCPHAGB - iICNFCPHAGB;
		if (!Mathf.Approximately(num3, 0f))
		{
			MDBGJPFCPEM(17, num3);
			Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnHpShieldChange, AGFOOEIJDHF, new HIOHMPNOIFO(num3, 0f));
			if (ChessDebug.DBGPrintAttr)
			{
				LoggerHelper.Info($"Entity[{AGFOOEIJDHF.IIHMKDNGOAA.name}] Shield 到期，清除已到期的持续盾: => {IICNFCPHAGB}");
			}
		}
	}

	private void AKAKCPNEHOM(OAHBCEPFCAL OLLFOONEOBL, int IMBDBDFDNLH)
	{
		if (LFFOJAKCIKJ.ContainsKey(OLLFOONEOBL))
		{
			LFFOJAKCIKJ.get_Item(OLLFOONEOBL).LANEEGDOJEP(IMBDBDFDNLH);
		}
	}

	public void ADLBGNDDGPG(float CJEEBPIAIHK, float MKLGCENPBKL = 0f)
	{
		float num = OPODKNHGLMD(OAHBCEPFCAL.Shield_Max);
		float iICNFCPHAGB = IICNFCPHAGB;
		if (CJEEBPIAIHK > 0f)
		{
			float b = Mathf.Max(0f, num - IICNFCPHAGB);
			float num2 = Mathf.Min(CJEEBPIAIHK, b);
			if (num2 > 0f)
			{
				NBEOAOMLBED.Add(new EPDABCOPHIB
				{
					JFDOOOPJLKG = num2,
					FHDHKCANPLA = ((MKLGCENPBKL > 0f) ? (Singleton<CCIBFPNNJGO>.Instance.DDEDNPHENIK + MKLGCENPBKL) : 0f)
				});
				IICNFCPHAGB += num2;
			}
		}
		else if (CJEEBPIAIHK < 0f)
		{
			IAFOBADCEPB(0f - CJEEBPIAIHK);
		}
		IICNFCPHAGB = (float)Math.Round(IICNFCPHAGB, 3);
		float num3 = IICNFCPHAGB - iICNFCPHAGB;
		float num4 = CJEEBPIAIHK - num3;
		if (num4 > 0f)
		{
			float num5 = OPODKNHGLMD(OAHBCEPFCAL.Shield_HPMax);
			if (num5 > 0f)
			{
				float[] array = MECLECLGJHN.EACJFDLIMKB();
				MECLECLGJHN mECLECLGJHN = LFFOJAKCIKJ.get_Item(OAHBCEPFCAL.Hpmax);
				bool flag = mECLECLGJHN.JKBFIAPPDKF.AAIBFNNFLFD;
				float num6 = num4 * num5;
				array[(!flag) ? 1 : 2] = num6;
				mECLECLGJHN.LJAJBPHJJLF(0, array);
			}
		}
		LFFOJAKCIKJ.get_Item(OAHBCEPFCAL.Shield).KNFFBMFNIOI(num3);
		Singleton<MessageSystemEx>.Instance.SendMessage(FAHAJLEKHAM.OnHpShieldChange, AGFOOEIJDHF, new HIOHMPNOIFO(num3, 0f));
		if (!Mathf.Approximately(num3, 0f))
		{
			MDBGJPFCPEM(17, num3);
		}
	}

	private void IAFOBADCEPB(float ADJPNLHAAGF)
	{
		if (ADJPNLHAAGF <= 0f)
		{
			return;
		}
		NBEOAOMLBED.Sort((EPDABCOPHIB a, EPDABCOPHIB b) =>
		{
			bool flag = a.FHDHKCANPLA > 0f;
			bool flag2 = b.FHDHKCANPLA > 0f;
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			return flag ? a.FHDHKCANPLA.CompareTo(b.FHDHKCANPLA) : 0;
		});
		float num = ADJPNLHAAGF;
		for (int num2 = 0; num2 < NBEOAOMLBED.Count; num2++)
		{
			if (!(num > 0f))
			{
				break;
			}
			EPDABCOPHIB ePDABCOPHIB = NBEOAOMLBED.get_Item(num2);
			if (ePDABCOPHIB.JFDOOOPJLKG <= num)
			{
				num -= ePDABCOPHIB.JFDOOOPJLKG;
				ePDABCOPHIB.JFDOOOPJLKG = 0f;
			}
			else
			{
				ePDABCOPHIB.JFDOOOPJLKG -= num;
				num = 0f;
			}
		}
		NBEOAOMLBED.RemoveAll((EPDABCOPHIB e) => e.JFDOOOPJLKG <= 0f);
		IICNFCPHAGB = 0f;
		foreach (EPDABCOPHIB item in NBEOAOMLBED)
		{
			IICNFCPHAGB += item.JFDOOOPJLKG;
		}
	}

	public override void ODMOPHHJKIN(float PHLIBECGKMO)
	{
		base.ODMOPHHJKIN(PHLIBECGKMO);
		if (KHDACMIJBPB)
		{
			DLMJGBOMKKP();
		}
		ODACJGFPIMM();
	}

	public void PLCKMNACLJN(float IMBDBDFDNLH)
	{
		DKLLNMKDHPD = Math.Max(0f, IMBDBDFDNLH);
	}

	public bool EECKONMGGDE(int PAPJDGEPNMB)
	{
		return EECKONMGGDE((OAHBCEPFCAL)PAPJDGEPNMB);
	}

	public float OPODKNHGLMD(OAHBCEPFCAL OLLFOONEOBL)
	{
		if (!LFFOJAKCIKJ.ContainsKey(OLLFOONEOBL))
		{
			if (ChessDebug.DBGPrintAttr)
			{
				LoggerHelper.Info($"[ChessAttr-ERROR] 属性不存在:[{OLLFOONEOBL}]");
			}
			return 0f;
		}
		if (DJIECIFCEBF(OLLFOONEOBL) && NNFKEAFKBIJ)
		{
			return 0f;
		}
		float num = LFFOJAKCIKJ.get_Item(OLLFOONEOBL).AHIHKMIMBLO();
		if (JEOPMIBMJII(OLLFOONEOBL))
		{
			num /= 1000f;
		}
		return num;
	}

	public float HGNGLNLFKPO(OAHBCEPFCAL PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			OAHBCEPFCAL.Hp => DKLLNMKDHPD / OPODKNHGLMD(OAHBCEPFCAL.Hpmax), 
			OAHBCEPFCAL.Shield => IICNFCPHAGB / OPODKNHGLMD(OAHBCEPFCAL.Shield_Max), 
			_ => 0f, 
		};
	}

	public float HGNGLNLFKPO(int PAPJDGEPNMB)
	{
		return HGNGLNLFKPO((OAHBCEPFCAL)PAPJDGEPNMB);
	}

	public void LNOECHGIPDM(int NDCDDHDEHGD)
	{
		if (NDCDDHDEHGD == 0)
		{
			foreach (MECLECLGJHN value2 in LFFOJAKCIKJ.Values)
			{
				value2.ABMAJFKIKKG(0);
			}
			return;
		}
		HCLCCDNNFEN dataById = LKPKEOCIFAI.JLBNDKJDEBN.GetDataById(NDCDDHDEHGD, ignoreEmpty: true);
		if (dataById == null)
		{
			if (ChessDebug.DBGPrintAttr)
			{
				LoggerHelper.Info($"[ChessAttr-ERROR] 没有找到 AttrResultId={NDCDDHDEHGD}");
			}
			return;
		}
		OAHBCEPFCAL oAHBCEPFCAL = BKAINJIEEBF((OAHBCEPFCAL)dataById.BAEFPGKDNNO);
		if (!LFFOJAKCIKJ.TryGetValue(oAHBCEPFCAL, out var value))
		{
			if (ChessDebug.DBGPrintAttr)
			{
				LoggerHelper.Info($"[ChessAttr-ERROR] 没有在 attrList 中找到 id={oAHBCEPFCAL}");
			}
		}
		else
		{
			value.ABMAJFKIKKG(NDCDDHDEHGD);
		}
	}

	public override void PPDFDNHBAIB()
	{
	}

	public float MGHIHCGBACM(OAHBCEPFCAL OLLFOONEOBL)
	{
		float num = LFFOJAKCIKJ.get_Item(OLLFOONEOBL).HKLMIDDLBAG;
		if (JEOPMIBMJII(OLLFOONEOBL))
		{
			num /= 1000f;
		}
		return num;
	}

	public bool JEOPMIBMJII(int OLLFOONEOBL)
	{
		return JEOPMIBMJII((OAHBCEPFCAL)OLLFOONEOBL);
	}

	public void IHDCCHPJCBH(int PAPJDGEPNMB, int OAJJGAINOHH = 0)
	{
		IHDCCHPJCBH((OAHBCEPFCAL)PAPJDGEPNMB, OAJJGAINOHH);
	}
}
