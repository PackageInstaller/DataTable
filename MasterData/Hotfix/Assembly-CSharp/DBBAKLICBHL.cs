using System.Collections.Generic;
using CommonFrameWork;

public static class DBBAKLICBHL
{
	public static uint OHEMFOKMFOE(this DFPNJIOCKCC DACDPDIJGNK)
	{
		uint num = DACDPDIJGNK.KAMKEEKOFNL;
		if (Singleton<LGFPJBAJONI>.Instance.OGILLAGFNAL(FBCPBBOHEBN.SlowResistanceReduction, out var INBEPFFJIJG))
		{
			num = (uint)((double)num * (1.0 - INBEPFFJIJG * 0.009999999776482582));
		}
		return num;
	}

	public static uint OPJGNBCPCEL(this ANNJDADDKMH DACDPDIJGNK)
	{
		uint num = DACDPDIJGNK.CKDMPAEBPOJ;
		if (Singleton<LGFPJBAJONI>.Instance.OGILLAGFNAL(FBCPBBOHEBN.UltimateDurationBoost, out var INBEPFFJIJG))
		{
			num += (uint)INBEPFFJIJG;
		}
		return num;
	}

	public static uint JDGEECLDHEH(this IPBLKOIOJKI DACDPDIJGNK)
	{
		uint num = DACDPDIJGNK.JCEKLIHFICP;
		if (Singleton<LGFPJBAJONI>.Instance.OGILLAGFNAL(FBCPBBOHEBN.SlowResistanceReduction, out var INBEPFFJIJG))
		{
			num = (uint)((double)num * (1.0 - INBEPFFJIJG * 0.009999999776482582));
		}
		return num;
	}

	public static uint HEMFLFKFKJL(this HDPPKPNPPGP DACDPDIJGNK)
	{
		uint num = DACDPDIJGNK.PIJBEKCBLCP;
		if (Singleton<LGFPJBAJONI>.Instance.OGILLAGFNAL(FBCPBBOHEBN.RemoteAttackNum, out var INBEPFFJIJG))
		{
			num += (uint)INBEPFFJIJG;
		}
		return num;
	}

	public static uint FEKOKPPKOHN(this ANNJDADDKMH DACDPDIJGNK)
	{
		if (Singleton<LGFPJBAJONI>.Instance.OGILLAGFNAL(FBCPBBOHEBN.ItemAttractionBoost, out var INBEPFFJIJG))
		{
			return (uint)INBEPFFJIJG + DACDPDIJGNK.HHNMAJKIANO;
		}
		return DACDPDIJGNK.HHNMAJKIANO;
	}

	public static float LDGDOBNANCI(this ANNJDADDKMH DACDPDIJGNK)
	{
		if (Singleton<LGFPJBAJONI>.Instance.OGILLAGFNAL(FBCPBBOHEBN.UltimateRangeBoost, out var INBEPFFJIJG))
		{
			return (float)INBEPFFJIJG + (float)DACDPDIJGNK.LFMGBJBIHIL;
		}
		return DACDPDIJGNK.LFMGBJBIHIL;
	}

	public static uint NFLJKBOMDDC(this ANNJDADDKMH DACDPDIJGNK)
	{
		uint num = DACDPDIJGNK.ICNPPNNMCJI;
		if (Singleton<LGFPJBAJONI>.Instance.OGILLAGFNAL(FBCPBBOHEBN.UltimateCapacityBoost, out var INBEPFFJIJG))
		{
			num += (uint)INBEPFFJIJG;
		}
		return num;
	}

	public static List<double> MLAONHLBDOC(this ANNJDADDKMH DACDPDIJGNK)
	{
		return Singleton<LGFPJBAJONI>.Instance.OGILLAGFNAL(FBCPBBOHEBN.SpeedUp);
	}
}
