using System;
using System.Collections.Generic;

public struct GGKKAGALENO
{
	public List<AKJIOJFGFDE> CAAFFJJMOFA;

	public int EBIIFENCKDE;

	public int KGCGLABEPOH;

	public int JMBBBCHNPIM;

	public int DCGCBHHLHMB;

	public int HNJJCBOJPCC;

	public int KDHPNLFJIHC;

	public int JPFJBMLKHOA;

	public static GGKKAGALENO MBJEKCKOAJM(JGPJCNIDCEF JCHFKGHKDAF)
	{
		string[] array = JCHFKGHKDAF.PEMFHGIGLOO.Split(FOLNGIKNDAM.BMJKGGMKMKC);
		int num = array.Length;
		int num2 = 1;
		if (num < num2)
		{
			NKPCJIMOOLG.HCACLDKOOCC($" 交互物制作台数据错误 data = {JCHFKGHKDAF.PEMFHGIGLOO}  OnParseData length = {num} need {num2} ");
			throw new Exception();
		}
		GGKKAGALENO result = default;
		string[] array2 = array[0].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
		if (array2 != null && array2.Length != 0)
		{
			string[] array3 = array2;
			for (int i = 0; i < array3.Length; i++)
			{
				if (!uint.TryParse(array3[i], out var result2))
				{
					NKPCJIMOOLG.HCACLDKOOCC($"id = {result2}  不是制作台的产品ID  请检查配置 dz_ingame_factory");
					continue;
				}
				if (result.CAAFFJJMOFA == null)
				{
					result.CAAFFJJMOFA = new List<AKJIOJFGFDE>();
				}
				KHBKEKOODOE dataById = LKPKEOCIFAI.MMLIAECABEP.GetDataById(result2);
				if (dataById != null)
				{
					AKJIOJFGFDE item = AKJIOJFGFDE.MBJEKCKOAJM(dataById);
					result.CAAFFJJMOFA.Add(item);
				}
			}
		}
		result.EBIIFENCKDE = JCHFKGHKDAF.MEPIDPKEKLH;
		int num3 = 3;
		if (JCHFKGHKDAF.LMBBLPAAPGG.Length < num3)
		{
			NKPCJIMOOLG.HCACLDKOOCC($" 交互物制作台数据错误 :Cd 数组长度错误 length = {JCHFKGHKDAF.LMBBLPAAPGG.Length} need {num3} ");
		}
		result.KGCGLABEPOH = JCHFKGHKDAF.LMBBLPAAPGG[0];
		result.JMBBBCHNPIM = JCHFKGHKDAF.LMBBLPAAPGG[1];
		result.DCGCBHHLHMB = JCHFKGHKDAF.LMBBLPAAPGG[2];
		return result;
	}
}
