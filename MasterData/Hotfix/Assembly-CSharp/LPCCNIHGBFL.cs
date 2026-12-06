public class LPCCNIHGBFL : JFKCECHCMMP
{
	public JHLACOJELLB LBAEMECCGFH;

	public uint DHJGDEJOFCP;

	public MKOACACMMOJ BKOOEELFODE(NOIBENINIII OLIOHPIGCIM, NOIBENINIII DKCCIKDMMLJ, CABOLFFPIPE JJKLPBJIONI, NBMOLDKLMIA EFJNAGEOFLA)
	{
		uint num = DKCCIKDMMLJ.EFNIKCHMADF?.FNLEFMLEHNK ?? 0;
		bool flag = false;
		switch (LBAEMECCGFH)
		{
		case JHLACOJELLB.Less:
			flag = num < DHJGDEJOFCP;
			break;
		case JHLACOJELLB.LessEqual:
			flag = num <= DHJGDEJOFCP;
			break;
		case JHLACOJELLB.Greater:
			flag = num > DHJGDEJOFCP;
			break;
		case JHLACOJELLB.GreaterEqual:
			flag = num >= DHJGDEJOFCP;
			break;
		case JHLACOJELLB.Equal:
			flag = num == DHJGDEJOFCP;
			break;
		case JHLACOJELLB.NotEaual:
			flag = num != DHJGDEJOFCP;
			break;
		default:
			ICGIBJMKKJL.HCACLDKOOCC($"DutyConditition 比较类型配置错误：{LBAEMECCGFH}");
			break;
		}
		if (flag)
		{
			return MKOACACMMOJ.KPJMJDBIFAE;
		}
		return new MKOACACMMOJ(LKGCPLHEDDK.CheckAttackTimesError, null);
	}

	public LPCCNIHGBFL(JHLACOJELLB LLBGNGJDNEP, uint APJEAGOCGHJ)
	{
		LBAEMECCGFH = LLBGNGJDNEP;
		DHJGDEJOFCP = APJEAGOCGHJ;
	}
}
