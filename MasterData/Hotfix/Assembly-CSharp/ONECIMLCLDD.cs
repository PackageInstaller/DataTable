using System;

public struct ONECIMLCLDD
{
	public OBINOKFIDEO IBAFLKEFLEH;

	public uint DOIGOCDGIPI;

	public uint PCLAANFNHBN;

	public int KGCGLABEPOH;

	public int JMBBBCHNPIM;

	public int DCGCBHHLHMB;

	public int GANAJBBEOJK;

	public bool NHABJGNJAMD;

	public int JPFJBMLKHOA;

	public int HNJJCBOJPCC;

	public static ONECIMLCLDD MBJEKCKOAJM(JGPJCNIDCEF JCHFKGHKDAF)
	{
		string[] array = JCHFKGHKDAF.PEMFHGIGLOO.Split(FOLNGIKNDAM.BMJKGGMKMKC);
		int num = array.Length;
		int num2 = 1;
		if (num < num2)
		{
			NKPCJIMOOLG.HCACLDKOOCC($" 交互物门数据 data = {JCHFKGHKDAF.PEMFHGIGLOO}  OnParseData length = {num} need {num2} ");
			throw new Exception();
		}
		ONECIMLCLDD result = new ONECIMLCLDD
		{
			IBAFLKEFLEH = (OBINOKFIDEO)JCHFKGHKDAF.IMIELNBDNDD
		};
		if (JCHFKGHKDAF.DGOEGEPCMFB.Length != 0)
		{
			result.DOIGOCDGIPI = (uint)JCHFKGHKDAF.DGOEGEPCMFB[0];
		}
		if (JCHFKGHKDAF.CNMPHLKGHHP.Length != 0)
		{
			result.PCLAANFNHBN = (uint)JCHFKGHKDAF.CNMPHLKGHHP[0];
		}
		int num3 = 4;
		if (JCHFKGHKDAF.LMBBLPAAPGG.Length < num3)
		{
			NKPCJIMOOLG.HCACLDKOOCC($" 交互物门数据错误 :Cd 数组长度错误 length = {JCHFKGHKDAF.LMBBLPAAPGG.Length} need {num3} ");
		}
		result.KGCGLABEPOH = JCHFKGHKDAF.LMBBLPAAPGG[0];
		result.JMBBBCHNPIM = JCHFKGHKDAF.LMBBLPAAPGG[1];
		result.DCGCBHHLHMB = JCHFKGHKDAF.LMBBLPAAPGG[2];
		result.GANAJBBEOJK = JCHFKGHKDAF.LMBBLPAAPGG[3];
		bool.TryParse(array[0], out result.NHABJGNJAMD);
		return result;
	}
}
