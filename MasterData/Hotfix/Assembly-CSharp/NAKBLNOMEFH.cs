using System.Diagnostics;
using System.Text;

public abstract class NAKBLNOMEFH : CHPPMNAMGBC
{
	public sealed override KJDPLLNIBGE LNKGGAMBIDN(ENDHLKKDEPG JDNMKPCKAOB)
	{
		try
		{
			if (!HIIGJCANFIE.JEKKLONAJKK || !HIIGJCANFIE.GGIBHGKOILK(GetType(), IOFFDOCJKBK(JDNMKPCKAOB)))
			{
				return KAFJNIDDLCP(JDNMKPCKAOB);
			}
			long timestamp = Stopwatch.GetTimestamp();
			KJDPLLNIBGE kJDPLLNIBGE = KAFJNIDDLCP(JDNMKPCKAOB);
			double num = (double)(Stopwatch.GetTimestamp() - timestamp) * 1000000.0 / (double)Stopwatch.Frequency;
			StringBuilder stringBuilder = new StringBuilder(128);
			stringBuilder.Append('[').Append(GetType().Name).Append("]，结果=")
				.Append(NOAABHHEIHG(kJDPLLNIBGE))
				.Append("，耗时=")
				.Append(num.ToString("F1"))
				.Append("微秒");
			DBACIKCGNHB(stringBuilder, JDNMKPCKAOB);
			HIIGJCANFIE.CFAGEAGKLIM(IOFFDOCJKBK(JDNMKPCKAOB), stringBuilder.ToString());
			return kJDPLLNIBGE;
		}
		finally
		{
		}
	}

	protected abstract KJDPLLNIBGE KAFJNIDDLCP(ENDHLKKDEPG JDNMKPCKAOB);

	protected virtual void DBACIKCGNHB(StringBuilder NLPHAFMBOPM, ENDHLKKDEPG JDNMKPCKAOB)
	{
	}

	protected virtual uint IOFFDOCJKBK(ENDHLKKDEPG JDNMKPCKAOB)
	{
		uint num = JDNMKPCKAOB?.OKNPJEMAEGG ?? 0;
		if (num == 0)
		{
			return PCLKIPPKHDH.DDDCGBPHHKN;
		}
		return num;
	}

	private static string NOAABHHEIHG(KJDPLLNIBGE PKLHLHFFCLD)
	{
		return PKLHLHFFCLD switch
		{
			KJDPLLNIBGE.SUCC => "成功", 
			KJDPLLNIBGE.FAIL => "失败", 
			KJDPLLNIBGE.RUNNING => "运行中", 
			_ => PKLHLHFFCLD.ToString(), 
		};
	}
}
