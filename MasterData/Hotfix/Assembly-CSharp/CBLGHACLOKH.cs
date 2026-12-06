using System;
using System.Collections.Generic;
using CommonFrameWork;

public class CBLGHACLOKH
{
	public static string JLPMLPHJHHO = "EnterBpPromotionKey_";

	public static List<GFBBFMPFIAP> PDLHKCHCCJC = new List<GFBBFMPFIAP>();

	public static List<string> EAHJEPJENHG = new List<string>
	{
		LKPKEOCIFAI.HJEOEEHIBHG.MHANAHDLGFJ,
		LKPKEOCIFAI.HJEOEEHIBHG.KLOALEJFBNF,
		LKPKEOCIFAI.HJEOEEHIBHG.JHJGJKDAAFG,
		LKPKEOCIFAI.HJEOEEHIBHG.HLHBPPKPHFA
	};

	public static List<int> CGNOCBAOAAE = new List<int> { 192000, 192001, 192002, 192003 };

	public static List<uint> JANFBAJHINJ = new List<uint> { 71u, 72u, 73u, 74u };

	public static GGNNICINCMJ BMAHNMEKGJN = GGNNICINCMJ.None;

	public static int JKIJIJEMHLO = 0;

	public static bool HNNIIOCAMJI = false;

	public static PNNKLEKEGNE BIKEAGGNKOO = PNNKLEKEGNE.None;

	public static int DFOKDAMPGLB = 0;

	public static int IEHPBGPBNPG = 0;

	public static uint PMJOOFNCDFA;

	public static Action<int> DBMDCIKAPHH;

	public static void MGEDNPPIFKA(bool MMGDLJMGAPJ, bool PGOIOALLLPC, bool BPBGIODKKJJ)
	{
		PDLHKCHCCJC.Clear();
		if (MMGDLJMGAPJ)
		{
			PDLHKCHCCJC.Add(GFBBFMPFIAP.TaskDaily);
		}
		if (PGOIOALLLPC)
		{
			PDLHKCHCCJC.Add(GFBBFMPFIAP.TaskWeekly);
		}
		if (BPBGIODKKJJ)
		{
			PDLHKCHCCJC.Add(GFBBFMPFIAP.TaskSeason);
		}
	}

	public static void KFOOOLHCLCN(uint ODOGPPHDGBA, Action<int> EKKHGACDHMG)
	{
		BIKEAGGNKOO = PNNKLEKEGNE.MailSingle;
		PMJOOFNCDFA = ODOGPPHDGBA;
		DBMDCIKAPHH = EKKHGACDHMG;
	}

	public CBLGHACLOKH()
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

	public static HOEEDENLMHN GFFPJINGBPH(uint ACOMAGONNML)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xEF*/;
	}

	public static void EJJLNKCOOKD(Dictionary<int, uint> DIFJEDCCLJP, Dictionary<int, uint> MNOHMJFLONP)
	{
		for (int num = Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB; num >= 1; num--)
		{
			HOEEDENLMHN dataById = LKPKEOCIFAI.JHLNAJNPAEG.GetDataById(Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.LDEGPPKONFJ * 1000 + num, ignoreEmpty: true);
			if (dataById != null)
			{
				if (!Singleton<AFAFONNFOPA>.Instance.IEEBNAPNGMO(BPLAIKECKJD: true, (uint)num))
				{
					foreach (KeyValuePair<uint, uint> item in dataById.ODOGJLIGNNF)
					{
						if (HOMJKCMHFCE.OMFPOKKFHHO(item.Key).PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode())
						{
							DIFJEDCCLJP.set_Item(num, item.Key);
						}
					}
				}
				if (!Singleton<AFAFONNFOPA>.Instance.IEEBNAPNGMO(BPLAIKECKJD: false, (uint)num))
				{
					foreach (KeyValuePair<uint, uint> item2 in dataById.AGJIEINGDGJ)
					{
						if (HOMJKCMHFCE.OMFPOKKFHHO(item2.Key).PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode())
						{
							MNOHMJFLONP.set_Item(num, item2.Key);
						}
					}
				}
			}
		}
	}
}
