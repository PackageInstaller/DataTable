using System.Collections.Generic;
using CommonFrameWork;

public class KKCIBFANBJH : Singleton<KKCIBFANBJH>
{
	private Dictionary<int, LAHEHLDHBCE> CHDMKLILKIL = new Dictionary<int, LAHEHLDHBCE>();

	private List<LAHEHLDHBCE> HLEAMBIIOOP = new List<LAHEHLDHBCE>();

	private AJKNCHEJGEA IFJMBNGNBFP;

	private bool MEPIBAJIHMI = true;

	private static readonly float FBHBMBCFFGI = 60f;

	private void CKCOFBGOFPM(object BLBAOLKJKLI)
	{
		MEPIBAJIHMI = true;
	}

	public void BCFPBHNMAOC()
	{
	}

	private void ACKDNDALPJL()
	{
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(FBHBMBCFFGI, CKCOFBGOFPM);
	}

	public LAHEHLDHBCE APFEGBIFOOD(int PAPJDGEPNMB)
	{
		if (CHDMKLILKIL.ContainsKey(PAPJDGEPNMB))
		{
			return CHDMKLILKIL.get_Item(PAPJDGEPNMB);
		}
		return null;
	}

	public List<LAHEHLDHBCE> HKFMGHEMMND()
	{
		if (HLEAMBIIOOP != null)
		{
			return HLEAMBIIOOP;
		}
		return null;
	}

	public void LPGHBBNLIFA()
	{
	}

	public void HIEEPMPIBJD()
	{
		CHDMKLILKIL.Clear();
		HLEAMBIIOOP.Clear();
		IFJMBNGNBFP = null;
		MEPIBAJIHMI = true;
	}
}
