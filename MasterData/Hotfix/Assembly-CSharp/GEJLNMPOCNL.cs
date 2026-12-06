using System.Collections.Generic;
using CommonFrameWork;

public class GEJLNMPOCNL
{
	private List<PEMCNICCLIB> HAPEJGEOKCN = new List<PEMCNICCLIB>();

	private int DBCJOJGIAGB;

	private static List<PEMCNICCLIB> PEDBBJBLGJI = new List<PEMCNICCLIB>();

	public T BHABIDDLHHO<T>() where T : class, PEMCNICCLIB
	{
		foreach (PEMCNICCLIB item in HAPEJGEOKCN)
		{
			if (item is T result)
			{
				return result;
			}
		}
		return null;
	}

	public void LDOOFNLNCDJ<T>(T DKCCIKDMMLJ) where T : class, PEMCNICCLIB, new()
	{
		foreach (PEMCNICCLIB item in HAPEJGEOKCN)
		{
			if (item == DKCCIKDMMLJ)
			{
				HAPEJGEOKCN.Remove(DKCCIKDMMLJ);
				Singleton<CKLDCNIBFAG>.Instance.OJPKJKGGLJI.NALMLFBHNBK(DKCCIKDMMLJ);
				break;
			}
		}
	}

	public GEJLNMPOCNL(int JFDBEBMJNEE)
	{
		DBCJOJGIAGB = JFDBEBMJNEE;
	}

	public void BHABIDDLHHO<T>(List<PEMCNICCLIB> IFHPGKIMHKD, bool LCLMAJGCADD = false) where T : class, PEMCNICCLIB
	{
		if (LCLMAJGCADD)
		{
			IFHPGKIMHKD.Clear();
		}
		foreach (PEMCNICCLIB item in HAPEJGEOKCN)
		{
			if (item is T)
			{
				IFHPGKIMHKD.Add(item);
			}
		}
	}

	public void GFIEBHHFKPL()
	{
		foreach (PEMCNICCLIB item in HAPEJGEOKCN)
		{
			item.GCOIBHGFMOC();
		}
		HAPEJGEOKCN.Clear();
	}

	public int CAECBNLNHBG()
	{
		return DBCJOJGIAGB;
	}

	public void AAHAFAJOEDN(PEMCNICCLIB DKCCIKDMMLJ)
	{
		HAPEJGEOKCN.Add(DKCCIKDMMLJ);
	}

	public void GAFIHOMADFP(int JFDBEBMJNEE)
	{
		DBCJOJGIAGB = JFDBEBMJNEE;
	}

	public void GCOIBHGFMOC()
	{
		GFIEBHHFKPL();
	}

	public void BCFKDBAHPAI<T>() where T : class, PEMCNICCLIB, new()
	{
		PEDBBJBLGJI.Clear();
		foreach (PEMCNICCLIB item in HAPEJGEOKCN)
		{
			if (item is T val)
			{
				PEDBBJBLGJI.Add(val);
				Singleton<CKLDCNIBFAG>.Instance.OJPKJKGGLJI.NALMLFBHNBK(val);
			}
		}
		foreach (PEMCNICCLIB item2 in PEDBBJBLGJI)
		{
			HAPEJGEOKCN.Remove(item2);
		}
	}
}
