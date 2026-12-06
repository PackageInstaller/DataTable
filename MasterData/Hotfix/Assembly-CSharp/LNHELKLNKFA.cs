using System.Collections.Generic;

public static class LNHELKLNKFA
{
	public static List<List<uint>> IGIJFCAMENK()
	{
		IKGAFMPCJGI dataById = LKPKEOCIFAI.FAANMFFIKHM.GetDataById(5L);
		if (dataById == null)
		{
			return null;
		}
		List<uint> list = new List<uint>();
		for (int i = 0; i < dataById.GMEBEJJFBAI.Count; i++)
		{
			if (!HOMJKCMHFCE.LCKCNCHCODK(dataById.GILKJABBCCK[i], HOMJKCMHFCE.AMIMOHLAOML.Chapter))
			{
				continue;
			}
			AAINJJBBNDM dataById2 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(dataById.GMEBEJJFBAI[i]);
			if (dataById2 == null)
			{
				continue;
			}
			FIIHKPPPKLA dataById3 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById2.JCBIJCJMMHJ, ignoreEmpty: true);
			if (dataById3 != null && (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() < dataById3.PJGLDKEOBNI || DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() > dataById3.DPNEGCDHJHI))
			{
				continue;
			}
			bool flag = false;
			foreach (uint item in LKPKEOCIFAI.KIMBPIEBMPM.GetDataById(dataById2.ILMHHMIHCFL).BJHIGAPDGBP)
			{
				AAINJJBBNDM dataById4 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(item);
				if (dataById4.NLCEOGLCJCH != 1)
				{
					continue;
				}
				flag = true;
				if (dataById4.PFINJNBFBFG == 0)
				{
					continue;
				}
				FIIHKPPPKLA dataById5 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById4.PFINJNBFBFG);
				if (dataById5 != null)
				{
					uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
					if (num < dataById5.INGKKACELNO || num >= dataById5.ONICPOLHFEP)
					{
						flag = false;
					}
				}
			}
			if (!flag)
			{
				list.Add(dataById2.IHCHOJFOAAJ);
			}
		}
		List<List<uint>> list2 = new List<List<uint>>();
		List<uint> list3 = new List<uint>();
		foreach (uint item2 in list)
		{
			AAINJJBBNDM dataById6 = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(item2);
			int num2 = list3.BinarySearch(dataById6.IEILGMKCPBD);
			if (num2 >= 0)
			{
				list2.get_Item(num2).Add(dataById6.IHCHOJFOAAJ);
				continue;
			}
			num2 = ~num2;
			list3.Insert(num2, dataById6.IEILGMKCPBD);
			list2.Insert(num2, new List<uint> { dataById6.IHCHOJFOAAJ });
		}
		return list2;
	}
}
