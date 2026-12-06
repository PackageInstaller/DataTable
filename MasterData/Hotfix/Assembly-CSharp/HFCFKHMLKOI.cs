using System.Text;

public sealed class HFCFKHMLKOI : NAKBLNOMEFH
{
	private const long NEELLMGLMCN = 15000L;

	private readonly long MICFPEBMHBO;

	private long HFFNDDAOHLA;

	protected override KJDPLLNIBGE KAFJNIDDLCP(ENDHLKKDEPG JDNMKPCKAOB)
	{
		if (JDNMKPCKAOB.KMINPCPMAPL == null)
		{
			return KJDPLLNIBGE.FAIL;
		}
		if (!JDNMKPCKAOB.KMINPCPMAPL.EJFKOLNJNDA("tls", out var IMBDBDFDNLH))
		{
			return KJDPLLNIBGE.FAIL;
		}
		if (!(IMBDBDFDNLH is long num))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] OutOfCombatCheckerAction 的 time_last_seen 类型异常，期望 long，实际={0}", IMBDBDFDNLH?.GetType().Name ?? "null");
			return KJDPLLNIBGE.FAIL;
		}
		long num2 = JDNMKPCKAOB.KFFDPKCLPJH.CNFHLMJFGAJ();
		long num3 = JDNMKPCKAOB.KFFDPKCLPJH.OGFJJJNPFAM();
		if (num3 <= 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] OutOfCombatCheckerAction 的 Clock Frequency 非法：{0}", num3);
			return KJDPLLNIBGE.FAIL;
		}
		int num4 = (((num2 - num) * 1000 / num3 >= MICFPEBMHBO) ? (-1) : 0);
		bool flag = false;
		if (num4 == -1)
		{
			flag = true;
		}
		else if (HFFNDDAOHLA <= 0)
		{
			flag = true;
			HFFNDDAOHLA = num2;
		}
		else if ((num2 - HFFNDDAOHLA) * 1000 / num3 >= 15000)
		{
			flag = true;
			HFFNDDAOHLA = num2;
		}
		if (flag)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AI);
		}
		return (KJDPLLNIBGE)num4;
	}

	public HFCFKHMLKOI(long FHOMMHMDEFF)
	{
		MICFPEBMHBO = FHOMMHMDEFF;
	}

	protected override void DBACIKCGNHB(StringBuilder NLPHAFMBOPM, ENDHLKKDEPG JDNMKPCKAOB)
	{
		NLPHAFMBOPM.Append(" | graceMs=").Append(MICFPEBMHBO).Append(" lastNonFailLog=")
			.Append(HFFNDDAOHLA);
	}
}
