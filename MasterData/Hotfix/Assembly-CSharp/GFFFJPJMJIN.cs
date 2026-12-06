using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;

public class GFFFJPJMJIN : LHALAKNOKCJ
{
	public override uint KDGJFAHBBFC
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public override bool ADFNOFJCACP()
	{
		HNOIJIAPLAD hNOIJIAPLAD = GNICACKNPHJ();
		if (hNOIJIAPLAD == null)
		{
			return false;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		MapField<uint, uint> mapField = hNOIJIAPLAD.POADAGNMMJL;
		if (mapField.Count > 0)
		{
			foreach (KeyValuePair<uint, uint> item in mapField)
			{
				int key = (int)item.Key;
				int value = (int)item.Value;
				if (!dictionary.ContainsKey(key))
				{
					dictionary.Add(key, 0);
				}
				dictionary.get_Item(key) += value;
			}
		}
		int num = (int)(20 * MHLAAJOOLII);
		List<double> list = Singleton<FMGKANMIAHD>.Instance.NCGIPKFDEIC(41u);
		if (list.Count > 0)
		{
			float num2 = CGEMHMDNGBH.OLCCKIFEKOG(list.Count, MHLAAJOOLII);
			for (int i = 0; (float)i < num2; i++)
			{
				double num3 = list.get_Item(i);
				num += CGEMHMDNGBH.BBENFCPEDII((float)num3 * 20f);
			}
		}
		if (Singleton<KPCJJPMADCP>.Instance.LKHHJPNPPCF(dictionary, num))
		{
			return false;
		}
		return true;
	}

	public override HNOIJIAPLAD GNICACKNPHJ()
	{
		List<OBNDPEFMLBD> list = Singleton<KILGDGPEMBF>.Instance.PDDFAEPPAPA(AMNLAPCHKLM.JEACPPPFBFN.LGMKIGJKIKE);
		HNOIJIAPLAD result = null;
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				OBNDPEFMLBD oBNDPEFMLBD = list.get_Item(i);
				HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(oBNDPEFMLBD.IHCHOJFOAAJ);
				if (Singleton<KMGAMKPNMOB>.Instance.PPDCBHLDMGC(dataById))
				{
					result = dataById;
				}
			}
		}
		return result;
	}

	[CompilerGenerated]
	private void EDHBPPCNJMF(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP != -1000001)
		{
			DNMJAGKFBKD();
		}
		else
		{
			base.HEDCNIKFCDC();
		}
	}

	public override void HEDCNIKFCDC()
	{
		uint lHAOJABFECP = AMNLAPCHKLM.JEACPPPFBFN.DOHLBIOGOFE;
		HNOIJIAPLAD hNOIJIAPLAD = GNICACKNPHJ();
		Singleton<KILGDGPEMBF>.Instance.HKAKNIALLJA(hNOIJIAPLAD.IHCHOJFOAAJ, (uint)hNOIJIAPLAD.PAPJDGEPNMB, lHAOJABFECP, (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP != -1000001)
			{
				DNMJAGKFBKD();
			}
			else
			{
				base.HEDCNIKFCDC();
			}
		});
	}
}
