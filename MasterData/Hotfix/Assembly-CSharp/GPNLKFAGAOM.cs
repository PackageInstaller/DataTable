public struct GPNLKFAGAOM
{
	public float GGONEAPEKKN;

	internal static GPNLKFAGAOM MBJEKCKOAJM(JGPJCNIDCEF JCHFKGHKDAF)
	{
		GPNLKFAGAOM result = default;
		if (JCHFKGHKDAF.LMBBLPAAPGG.Length < 2)
		{
			ICGIBJMKKJL.HCACLDKOOCC("定时炸药箱的倒计时cd配置错误");
			result.GGONEAPEKKN = 5f;
		}
		else
		{
			result.GGONEAPEKKN = (float)JCHFKGHKDAF.LMBBLPAAPGG[1] * 0.001f;
		}
		return result;
	}
}
