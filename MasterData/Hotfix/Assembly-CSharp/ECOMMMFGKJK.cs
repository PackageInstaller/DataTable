using System;
using Google.Protobuf.Collections;
using UnityEngine;

public class ECOMMMFGKJK : EJPIMCCPBIG
{
	internal enum BCBIHMDFMLC
	{
		None,
		UndefinedDeathType,
		ExtraIds
	}

	private const uint IDACDOLDIKN = 1096u;

	protected override bool IAEAODFINFO(OMBAEBPLJPG OHLLHOPBMBI, bool LDIKKALICGJ)
	{
		if (!FLKBHLLJJNI(OHLLHOPBMBI.JBHJOJIKJHI, out var MKCJOCBBDMM, out var EPHBINBEBOO, out var CHNCFNAFEKI))
		{
			return false;
		}
		if (CHNCFNAFEKI != BCBIHMDFMLC.None)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Entity);
		}
		PEMFKELGDOC pEMFKELGDOC = PMOPOAMOAHO.KKEFBKJAOGA<PEMFKELGDOC>();
		NLEHJLIEKHI(MKCJOCBBDMM);
		DMAIBPDOCDD.DDIEJIKCEEN.ICNDDAOJPIE(MKCJOCBBDMM, EPHBINBEBOO);
		pEMFKELGDOC?.JPJBKJECOLO(MKCJOCBBDMM);
		return true;
	}

	internal static bool FLKBHLLJJNI(JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM FJOHFBDLKDH, out uint MKCJOCBBDMM, out FJHMJGIKANJ EPHBINBEBOO, out BCBIHMDFMLC CHNCFNAFEKI)
	{
		MKCJOCBBDMM = 0u;
		EPHBINBEBOO = FJHMJGIKANJ.None;
		CHNCFNAFEKI = BCBIHMDFMLC.None;
		RepeatedField<uint> repeatedField = FJOHFBDLKDH?.BJHIGAPDGBP;
		if (repeatedField == null || repeatedField.Count == 0)
		{
			return false;
		}
		MKCJOCBBDMM = repeatedField[0];
		if (repeatedField.Count > 2)
		{
			CHNCFNAFEKI = BCBIHMDFMLC.ExtraIds;
			return true;
		}
		if (repeatedField.Count == 2)
		{
			uint num = repeatedField[1];
			if (num >= 1 && num <= 3)
			{
				EPHBINBEBOO = (FJHMJGIKANJ)num;
			}
			else
			{
				CHNCFNAFEKI = BCBIHMDFMLC.UndefinedDeathType;
			}
		}
		return true;
	}

	private static void NLEHJLIEKHI(uint MKCJOCBBDMM)
	{
		if (MKCJOCBBDMM != 0 && DMAIBPDOCDD.DDIEJIKCEEN.NJNAICOMIBM(MKCJOCBBDMM, out var DKCCIKDMMLJ) && DKCCIKDMMLJ != null)
		{
			NLEHJLIEKHI(DKCCIKDMMLJ);
		}
	}

	public static void NLEHJLIEKHI(NOIBENINIII DKCCIKDMMLJ)
	{
		bool flag = false;
		switch (DKCCIKDMMLJ.EOOGFICNNAN)
		{
		case GAOIAFMJJNA.InterationEntity:
			flag = DKCCIKDMMLJ.EECLMFDFDOC?.AKFBPHIKGDJ?.NOHEIIFHFIL ?? false;
			break;
		case GAOIAFMJJNA.EnemyEntity:
			flag = false;
			break;
		case GAOIAFMJJNA.NpcEntity:
		{
			uint num = DKCCIKDMMLJ.ABFIBOMEJBN?.ONACGFGNJJF ?? 0;
			flag = LKPKEOCIFAI.KBIPJHOOKDL.GetDataById(num)?.NOHEIIFHFIL ?? false;
			break;
		}
		}
		if (flag)
		{
			OCPKMAPNEAI eFKLPICPEEE = OCPKMAPNEAI.CPHAJOBJLKL(1096u);
			eFKLPICPEEE.IMJEPJKHLDA = OMJJHMKPEPB.Gameplay;
			eFKLPICPEEE.OPADFCOKLIM = DKCCIKDMMLJ.FGFGFDDKLPC;
			eFKLPICPEEE.LLKOLAIIBDB = Quaternion.identity;
			DMAIBPDOCDD.DFEEPCCOFGG?.PADJHECFOCO(eFKLPICPEEE);
		}
	}

	public ECOMMMFGKJK()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (IntPtr)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xF1*/;
	}

	protected override OMBAEBPLJPG.BPLPGODEKHO FPKOKNHAMMA()
	{
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
