using System.Collections.Generic;
using CommonFrameWork;

public class LGFPJBAJONI : Singleton<LGFPJBAJONI>
{
	private List<CFAMMAHNJOO> AMFFBEFFJDH = new List<CFAMMAHNJOO>();

	private Dictionary<FBCPBBOHEBN, double> JCHEFIFPFGK = new Dictionary<FBCPBBOHEBN, double>();

	public void FAGHHFMMNLH()
	{
		AMFFBEFFJDH.Clear();
		JCHEFIFPFGK.Clear();
		List<uint> list = Singleton<GAIMAAJAEGN>.Instance.BMEIAICENEO();
		if (list == null)
		{
			return;
		}
		foreach (uint item2 in list)
		{
			CFAMMAHNJOO item = new CFAMMAHNJOO(item2);
			AMFFBEFFJDH.Add(item);
		}
	}

	public void LNKAFLPHIKA(FBCPBBOHEBN BDGFOHHAONG, double DMPPOHIHHBJ)
	{
		if (JCHEFIFPFGK.ContainsKey(BDGFOHHAONG))
		{
			JCHEFIFPFGK.get_Item(BDGFOHHAONG) += DMPPOHIHHBJ;
		}
		else
		{
			JCHEFIFPFGK.set_Item(BDGFOHHAONG, DMPPOHIHHBJ);
		}
	}

	public bool OGILLAGFNAL(FBCPBBOHEBN BDGFOHHAONG, out double INBEPFFJIJG)
	{
		INBEPFFJIJG = 0.0;
		if (JCHEFIFPFGK.TryGetValue(BDGFOHHAONG, out var value))
		{
			INBEPFFJIJG = value;
			return true;
		}
		return false;
	}

	public List<double> OGILLAGFNAL(FBCPBBOHEBN BDGFOHHAONG)
	{
		List<double> list = new List<double>();
		foreach (CFAMMAHNJOO item in AMFFBEFFJDH)
		{
			if (item.BDGFOHHAONG != BDGFOHHAONG)
			{
				continue;
			}
			DBIEOBGFFDG dataById = LKPKEOCIFAI.GFADDMEBGAC.GetDataById(item.CMIJCFHPPEM);
			for (int i = 0; i < dataById.BLBAOLKJKLI.Count; i++)
			{
				if (list.Count <= i)
				{
					list.Add(0.0);
				}
				list.get_Item(i) += dataById.BLBAOLKJKLI[i];
			}
		}
		return list;
	}

	public void ADAEEFOHCOL(FBCPBBOHEBN BDGFOHHAONG, double EAGKODKNPDN)
	{
		JCHEFIFPFGK.set_Item(BDGFOHHAONG, EAGKODKNPDN);
	}
}
