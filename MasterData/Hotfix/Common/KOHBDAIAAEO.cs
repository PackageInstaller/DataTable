using System.Collections.Generic;
using System.Linq;

public static class KOHBDAIAAEO
{
	private static uint BBPKMPEEFGL = 15u;

	private static List<int> EJJMPLHNKFN = new List<int> { 0, 4, 8, 12, 16, 20, 24, 28 };

	private static Dictionary<uint, uint> DKAJKLAENIE = new Dictionary<uint, uint>();

	private static Dictionary<uint, uint> FFKAMGNFPCK(OOEDOMCFFAM OKOHJMONMDH, uint GMJLBIPHPEE)
	{
		DKAJKLAENIE.Clear();
		if (OKOHJMONMDH == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("ReplaceableModelNetCmdData Deserialization clothesData is null.");
			return DKAJKLAENIE;
		}
		EHNKCJFKNHE dataById = LKPKEOCIFAI.GDBEAAGJCAJ.GetDataById(OKOHJMONMDH.BJHIGAPDGBP);
		if (dataById == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"ReplaceableModelNetCmdData Deserialization partData is null. clothesId:{OKOHJMONMDH.BJHIGAPDGBP}");
			return null;
		}
		foreach (uint item in dataById.LGEEEPBGCFA.ToList())
		{
			BEKIHEFNAOA dataById2 = LKPKEOCIFAI.DCCJMOKCKND.GetDataById(item);
			if (dataById2 == null)
			{
				NKPCJIMOOLG.HCACLDKOOCC("ReplaceableModelNetCmdData listPartsGroupDatas: " + item + " is Null");
				continue;
			}
			if (dataById2.FJBHLDKGPEO > EJJMPLHNKFN.Count)
			{
				NKPCJIMOOLG.HCACLDKOOCC("ReplaceableModelNetCmdData IndexId: " + dataById2.FJBHLDKGPEO + " >= partsTypeMaskList.Count, partsTypeId: " + item);
				continue;
			}
			uint num = BBPKMPEEFGL << EJJMPLHNKFN.get_Item((int)(dataById2.FJBHLDKGPEO - 1));
			uint num2 = GMJLBIPHPEE & num;
			num2 >>= EJJMPLHNKFN.get_Item((int)(dataById2.FJBHLDKGPEO - 1));
			uint value = 0u;
			foreach (uint item2 in dataById2.OFHDNCKBNJE)
			{
				HPFJCIFGOAF dataById3 = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(item2);
				if (num2 == 0 && dataById3.HPIFEMHEEMJ == 1)
				{
					value = dataById3.FEFAFNNJBJD;
					break;
				}
				if (dataById3.FJBHLDKGPEO == num2)
				{
					value = dataById3.FEFAFNNJBJD;
					break;
				}
			}
			DKAJKLAENIE.set_Item(dataById2.BJHIGAPDGBP, value);
		}
		return DKAJKLAENIE;
	}

	public static uint HFIOGCOCBPK(IDictionary<uint, uint> JHCHFDONPAK, uint GLMELCHINHI)
	{
		if (JHCHFDONPAK == null || JHCHFDONPAK.Count <= 0)
		{
			return 0u;
		}
		return DLMFJBLCNEF(LKPKEOCIFAI.CJPJOENAHLN.GetDataById(GLMELCHINHI, ignoreEmpty: true), JHCHFDONPAK);
	}

	private static uint DLMFJBLCNEF(OOEDOMCFFAM OCECPOGDBJC, IDictionary<uint, uint> BODNFJMNNFB)
	{
		if (OCECPOGDBJC == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("ReplaceableModelNetCmdData Serialization clothesData is null.");
			return 0u;
		}
		if (BODNFJMNNFB == null)
		{
			return 0u;
		}
		uint num = 0u;
		foreach (uint item in LKPKEOCIFAI.GDBEAAGJCAJ.GetDataById(OCECPOGDBJC.BJHIGAPDGBP).LGEEEPBGCFA.ToList())
		{
			BEKIHEFNAOA dataById = LKPKEOCIFAI.DCCJMOKCKND.GetDataById(item);
			if (dataById == null)
			{
				NKPCJIMOOLG.HCACLDKOOCC("ReplaceableModelNetCmdData Serialization listPartsGroupDatas: " + item + " is Null");
				continue;
			}
			if (dataById.FJBHLDKGPEO >= EJJMPLHNKFN.Count)
			{
				NKPCJIMOOLG.HCACLDKOOCC("ReplaceableModelNetCmdData Serialization IndexId: " + dataById.FJBHLDKGPEO + " >= partsTypeMaskList.Count, partsTypeId: " + item);
				continue;
			}
			uint num2 = 0u;
			uint num3 = 0u;
			if (BODNFJMNNFB.ContainsKey(dataById.BJHIGAPDGBP))
			{
				num2 = BODNFJMNNFB.get_Item(dataById.BJHIGAPDGBP);
			}
			foreach (uint item2 in dataById.OFHDNCKBNJE)
			{
				if (num2 == 0)
				{
					break;
				}
				if (num2 == item2)
				{
					num3 = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(item2).FJBHLDKGPEO;
					break;
				}
			}
			uint num4 = num3 << EJJMPLHNKFN.get_Item((int)(dataById.FJBHLDKGPEO - 1));
			num += num4;
		}
		return num;
	}

	public static Dictionary<uint, uint> CLNBDIDKEEM(OOEDOMCFFAM OKOHJMONMDH, uint GMJLBIPHPEE)
	{
		if (OKOHJMONMDH == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("ReplaceableModelNetCmdData SetData clothesData is null.");
			return new Dictionary<uint, uint>();
		}
		if (OKOHJMONMDH.NINIOLIDBLO == 0)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"Cloth {OKOHJMONMDH.IHCHOJFOAAJ} has no replaceable parts");
			return new Dictionary<uint, uint>();
		}
		return FFKAMGNFPCK(OKOHJMONMDH, GMJLBIPHPEE);
	}
}
