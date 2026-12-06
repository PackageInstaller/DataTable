using System.Collections.Generic;
using GF2.BattleRecorder;
using Google.Protobuf;

public class LDJMAJOEPBM
{
	public LDJMAJOEPBM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}

	public static void AFJGCLCBDNO(NBCRecorder BGJCLEHHLPN)
	{
		BGJCLEHHLPN.StageStart = null;
		BGJCLEHHLPN.StageInto = null;
		BGJCLEHHLPN.Stage = null;
		foreach (NBCOP nBCOP in BGJCLEHHLPN.NBCOPs)
		{
			if (nBCOP.FieldCase == NBCOP.FieldOneofCase.AIRoleAction)
			{
				nBCOP.AIRoleAction.MDOEPDEILIN = ByteString.Empty;
			}
			else if (nBCOP.FieldCase == NBCOP.FieldOneofCase.RoleAutoEndRound)
			{
				nBCOP.RoleAutoEndRound.CNLDLBNDOJO = 0;
			}
		}
		if (BGJCLEHHLPN.CalculateSize() > 655360)
		{
			KBCDENIKFKK(BGJCLEHHLPN, JILLGENDCBI: true);
		}
		if (BGJCLEHHLPN.CalculateSize() > 655360)
		{
			KBCDENIKFKK(BGJCLEHHLPN, JILLGENDCBI: false);
		}
		if (BGJCLEHHLPN.CalculateSize() > 655360)
		{
			BGJCLEHHLPN.BVOPs.Clear();
		}
		if (BGJCLEHHLPN.CalculateSize() > 655360)
		{
			EKKNIOFPKFA(BGJCLEHHLPN);
		}
	}

	private static void KBCDENIKFKK(NBCRecorder BGJCLEHHLPN, bool JILLGENDCBI)
	{
		List<BFNINMDGFLE> list = global::CBJBMMNFNCJ<List<BFNINMDGFLE>>.BPNNBLKPKGL();
		try
		{
			list.Clear();
			ushort num = FKFGFFHPNGD.MDBNBJCKOIL(typeof(KCBJIGJALOC));
			foreach (BFNINMDGFLE bVOP in BGJCLEHHLPN.BVOPs)
			{
				if (bVOP.OCBKOKIHDOB != BFNINMDGFLE.BNKOOOGNKIE.BattleCommand || (JILLGENDCBI && bVOP.HHAMDAPJONP.BJHIGAPDGBP != num))
				{
					list.Add(bVOP);
				}
			}
			BGJCLEHHLPN.BVOPs.Clear();
			BGJCLEHHLPN.BVOPs.AddRange(list);
		}
		finally
		{
			list.Clear();
			global::CBJBMMNFNCJ<List<BFNINMDGFLE>>.ReleaseGlobal(list);
		}
	}

	private static void EKKNIOFPKFA(NBCRecorder BGJCLEHHLPN)
	{
		List<NBCOP> list = global::CBJBMMNFNCJ<List<NBCOP>>.BPNNBLKPKGL();
		try
		{
			list.Clear();
			foreach (NBCOP nBCOP in BGJCLEHHLPN.NBCOPs)
			{
				if (!nBCOP.Derivative)
				{
					list.Add(nBCOP);
				}
			}
			BGJCLEHHLPN.NBCOPs.Clear();
			BGJCLEHHLPN.NBCOPs.AddRange(list);
		}
		finally
		{
			list.Clear();
			global::CBJBMMNFNCJ<List<NBCOP>>.ReleaseGlobal(list);
		}
	}
}
