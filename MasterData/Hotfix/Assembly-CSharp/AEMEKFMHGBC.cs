using System;
using System.Collections.Generic;

internal static class AEMEKFMHGBC
{
	private const int KDHMKDKBGIH = 4;

	private const int OKMNPCKFFDI = 16;

	private const ulong FBPDBJAPHLC = 65535uL;

	public static IReadOnlyList<BCHKHEDFKBF> JLMICOGNMBA(ulong ICJMOIOAEJB)
	{
		if (ICJMOIOAEJB == 0L)
		{
			return Array.Empty<BCHKHEDFKBF>();
		}
		List<BCHKHEDFKBF> list = new List<BCHKHEDFKBF>(4);
		for (int i = 0; i < 4; i++)
		{
			ushort num = (ushort)((ICJMOIOAEJB >> i * 16) & 0xFFFF);
			if (num != 0 && AJMMGNNEHJJ(num, out var MMFFNBMOIDG))
			{
				list.Add(MMFFNBMOIDG);
			}
		}
		return list;
	}

	public static bool AJMMGNNEHJJ(ushort OCMBBOHMIPN, out BCHKHEDFKBF MMFFNBMOIDG)
	{
		MMFFNBMOIDG = default;
		uint num = (uint)(OCMBBOHMIPN >> 8);
		byte b = (byte)(OCMBBOHMIPN & 0xFF);
		if (num == 0)
		{
			return false;
		}
		if (!BNGIIKOMADA.IHCJBHKJMJC(num, out var DMLAAAJAFLL))
		{
			BBPAEBCFJHG.JDBICMFCDPD("WeaponPlugin", "随机属性配置不存在。tableId={0}, segment=0x{1:X4}", num, OCMBBOHMIPN);
			return false;
		}
		if (DMLAAAJAFLL.AHJPDMPGKDO == 0 || DMLAAAJAFLL.JCAAHICMBED <= 0 || DMLAAAJAFLL.GILJCABHHDL < DMLAAAJAFLL.EPNLOMLHANN || DMLAAAJAFLL.GILJCABHHDL > int.MaxValue)
		{
			BBPAEBCFJHG.JDBICMFCDPD("WeaponPlugin", "随机属性配置非法。tableId={0}, attrId={1}, precision={2}, range=[{3},{4}]", num, DMLAAAJAFLL.AHJPDMPGKDO, DMLAAAJAFLL.JCAAHICMBED, DMLAAAJAFLL.EPNLOMLHANN, DMLAAAJAFLL.GILJCABHHDL);
			return false;
		}
		if (b > DMLAAAJAFLL.JCAAHICMBED)
		{
			BBPAEBCFJHG.JDBICMFCDPD("WeaponPlugin", "随机属性比例编码越界。tableId={0}, encodedValue={1}, precision={2}", num, b, DMLAAAJAFLL.JCAAHICMBED);
			return false;
		}
		long num2 = (long)DMLAAAJAFLL.GILJCABHHDL - (long)DMLAAAJAFLL.EPNLOMLHANN;
		long num3 = DMLAAAJAFLL.EPNLOMLHANN + num2 * b / DMLAAAJAFLL.JCAAHICMBED;
		uint iLDEBEKHMED = DMLAAAJAFLL.GILJCABHHDL;
		if (BNGIIKOMADA.BOKIGBCPCAG(DMLAAAJAFLL.AHJPDMPGKDO, out var LJNELLJDKMC))
		{
			long num4 = DMLAAAJAFLL.EPNLOMLHANN + LJNELLJDKMC * num2 / DMLAAAJAFLL.JCAAHICMBED;
			if (num4 < 0 || num4 > int.MaxValue)
			{
				BBPAEBCFJHG.JDBICMFCDPD("WeaponPlugin", "随机属性显示上限非法。tableId={0}, attrId={1}, baseMax={2}, encodedValue={3}, shownMax={4}", num, DMLAAAJAFLL.AHJPDMPGKDO, LJNELLJDKMC, b, num4);
				return false;
			}
			iLDEBEKHMED = (uint)num4;
		}
		MMFFNBMOIDG = new BCHKHEDFKBF(num, DMLAAAJAFLL.AHJPDMPGKDO, b, (int)num3, DMLAAAJAFLL.EPNLOMLHANN, iLDEBEKHMED);
		return true;
	}
}
