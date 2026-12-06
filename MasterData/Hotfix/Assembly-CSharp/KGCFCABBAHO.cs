using UnityEngine;

internal sealed class KGCFCABBAHO
{
	public bool HLMHHOBIKNH(GPJAEDPFLBP IMJEPJKHLDA, HIHIFAFGBPG OEDJAIAEONJ, out float DOKALDJOPDF)
	{
		DOKALDJOPDF = 0f;
		if (!KGGCJOHAICL(IMJEPJKHLDA, OEDJAIAEONJ))
		{
			return false;
		}
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(OEDJAIAEONJ.KOKKEMABOMA);
		if (dataById == null)
		{
			return false;
		}
		float num = ALMJMCHMEGB.FCGCAEFJEJL(dataById) * (float)Mathf.Max(1, OEDJAIAEONJ.INBEPFFJIJG);
		if (OEDJAIAEONJ.MLMJINPDLGI != 0)
		{
			CMEANPILAEG dataById2 = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(OEDJAIAEONJ.MLMJINPDLGI);
			if (dataById2 != null)
			{
				num += ALMJMCHMEGB.FCGCAEFJEJL(dataById2);
			}
		}
		DOKALDJOPDF = num / 1000f;
		return true;
	}

	internal static bool ABKCJCGDDJG(AEMMAGNNCEO IMJEPJKHLDA)
	{
		if (IMJEPJKHLDA != AEMMAGNNCEO.MainBag && IMJEPJKHLDA != AEMMAGNNCEO.SafeBox && IMJEPJKHLDA != AEMMAGNNCEO.Equipment && IMJEPJKHLDA != AEMMAGNNCEO.QuickBar && IMJEPJKHLDA != AEMMAGNNCEO.Weapon)
		{
			return IMJEPJKHLDA == AEMMAGNNCEO.WeaponPlugin;
		}
		return true;
	}

	public KGCFCABBAHO()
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

	public bool KGGCJOHAICL(GPJAEDPFLBP IMJEPJKHLDA, HIHIFAFGBPG OEDJAIAEONJ)
	{
		OIJFLKHENML oIJFLKHENML = (OEDJAIAEONJ.AFFJPPPMDLD ? HOMJKCMHFCE.OMFPOKKFHHO(OEDJAIAEONJ.KOKKEMABOMA) : null);
		bool flag = oIJFLKHENML != null && oIJFLKHENML.PAPJDGEPNMB == 323;
		if (OEDJAIAEONJ.AFFJPPPMDLD && OEDJAIAEONJ.FJLPDJOIEAI > 0 && ABKCJCGDDJG(IMJEPJKHLDA.FOGGPDJOKBP) && !OOJHJOOEOGN.HLJCNGGINLH(OEDJAIAEONJ))
		{
			return !flag;
		}
		return false;
	}
}
