using System.Collections.Generic;

internal static class NEHPGKONFEM
{
	internal static bool CBHOOKFFKBE(MNIPMAJMEDJ OOBAGENFGBB, HIHIFAFGBPG HCHHAPOMAHK, AEMMAGNNCEO NAALIKDNMLM, int PLDMCHLBBHH, int DJDEKGCGJNN = -1, bool KOOFAGKDIBA = false)
	{
		if (OOBAGENFGBB == null || !HCHHAPOMAHK.AFFJPPPMDLD || PLDMCHLBBHH <= 0)
		{
			return false;
		}
		long num = 0L;
		switch (NAALIKDNMLM)
		{
		case AEMMAGNNCEO.MainBag:
		{
			IFKGKJIPCAB iFKGKJIPCAB = OOBAGENFGBB.NIPCPBBNHPI();
			if (iFKGKJIPCAB == null)
			{
				return false;
			}
			for (int j = 0; j < iFKGKJIPCAB.EDCLJKGNOLE.Count; j++)
			{
				if (j == DJDEKGCGJNN)
				{
					continue;
				}
				HIHIFAFGBPG hLBEMDFFEFE = iFKGKJIPCAB.EDCLJKGNOLE.get_Item(j).HLBEMDFFEFE;
				if (!hLBEMDFFEFE.AFFJPPPMDLD & KOOFAGKDIBA)
				{
					KOOFAGKDIBA = false;
					continue;
				}
				num += LEGPJAFPOPP(hLBEMDFFEFE, HCHHAPOMAHK);
				if (num >= PLDMCHLBBHH)
				{
					return true;
				}
			}
			return false;
		}
		case AEMMAGNNCEO.TempBag:
		{
			List<HIHIFAFGBPG> list = OOBAGENFGBB.JBDADLICLPB();
			if (list == null)
			{
				return false;
			}
			for (int i = 0; i < list.Count; i++)
			{
				HIHIFAFGBPG oICOHDOLLEI = list.get_Item(i);
				num += ((!oICOHDOLLEI.AFFJPPPMDLD || oICOHDOLLEI.DCNCKLOKFJM == JCGNEDCDKPI.Empty) ? HHGHJJBICJI(HCHHAPOMAHK) : LEGPJAFPOPP(oICOHDOLLEI, HCHHAPOMAHK));
				if (num >= PLDMCHLBBHH)
				{
					return true;
				}
			}
			return false;
		}
		default:
			return false;
		}
	}

	private static int HHGHJJBICJI(HIHIFAFGBPG OEDJAIAEONJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA8*/;
	}

	private static int LEGPJAFPOPP(HIHIFAFGBPG OICOHDOLLEI, HIHIFAFGBPG HCHHAPOMAHK)
	{
		if (!OICOHDOLLEI.AFFJPPPMDLD)
		{
			return HHGHJJBICJI(HCHHAPOMAHK);
		}
		if (!ANDMLCOMPKK(OICOHDOLLEI, HCHHAPOMAHK))
		{
			return 0;
		}
		return HHGHJJBICJI(OICOHDOLLEI) - OICOHDOLLEI.INBEPFFJIJG;
	}

	internal static bool ANDMLCOMPKK(HIHIFAFGBPG OICOHDOLLEI, HIHIFAFGBPG HCHHAPOMAHK)
	{
		if (OICOHDOLLEI.AFFJPPPMDLD && HCHHAPOMAHK.AFFJPPPMDLD && OICOHDOLLEI.KOKKEMABOMA == HCHHAPOMAHK.KOKKEMABOMA)
		{
			return OICOHDOLLEI.INBEPFFJIJG < HHGHJJBICJI(OICOHDOLLEI);
		}
		return false;
	}
}
