public class MOECEOKBGNL : FMABEJIKOKB
{
	public (int, int) DNPJFLMCHPM()
	{
		if (GIHKAGKCKEL == null)
		{
			return (1450, 1500);
		}
		int num = 0;
		int num2 = 0;
		DCOPJKFLJHO dataById = LKPKEOCIFAI.NFIFMGAHMGD.GetDataById(FPBFKNMHPJF.HJDOGMMOIGF.NJPHIOHJBJJ);
		if (GIHKAGKCKEL.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Aiming))
		{
			num = (int)FPBFKNMHPJF.HJDOGMMOIGF.JMJGDAGECHD(NIHDAEAFJCK.DzAimCameraLength);
			num2 = (int)FPBFKNMHPJF.HJDOGMMOIGF.JMJGDAGECHD(NIHDAEAFJCK.DzAimCameraRange);
			if (num == 0)
			{
				num = (int)dataById.HFPNGJFOMIB;
			}
			if (num2 == 0)
			{
				num2 = (int)dataById.OIBIGIIJMID;
			}
		}
		else
		{
			num = (int)FPBFKNMHPJF.HJDOGMMOIGF.JMJGDAGECHD(NIHDAEAFJCK.DzCameraLength);
			num2 = (int)FPBFKNMHPJF.HJDOGMMOIGF.JMJGDAGECHD(NIHDAEAFJCK.DzCameraRange);
			if (num == 0)
			{
				num = (int)dataById.HFPNGJFOMIB;
			}
			if (num2 == 0)
			{
				num2 = (int)dataById.OIBIGIIJMID;
			}
		}
		return (num, num2);
	}

	public MOECEOKBGNL(BDMBBEEBBJP AGFOOEIJDHF)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((/*Error near IL_0005: Stack underflow*/ ^ 0x1A) == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public virtual void NPDMGKJOMDO()
	{
	}

	public override void Init()
	{
		NPDMGKJOMDO();
	}

	public override void Destroy()
	{
		GIHKAGKCKEL = null;
	}
}
