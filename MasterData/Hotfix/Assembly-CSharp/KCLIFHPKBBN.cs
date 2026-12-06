using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

internal sealed class KCLIFHPKBBN
{
	public const string GDOGAJDIHKI = "FarView_";

	public const string DNFHDBGPDPC = "_FarView";

	public const float JLNKEMEPNMD = 0.01f;

	public const int DBCGAGHJACK = 2;

	public readonly float EIDIBPDDAPG;

	public readonly List<GNNICKPNGNH> CONMKNPOAPA = new List<GNNICKPNGNH>(4);

	public readonly List<GameObject> IMCNKCGDNGI = new List<GameObject>(2);

	public int FOGCAJFEKFD => CONMKNPOAPA.Count + IMCNKCGDNGI.Count;

	public bool MODNFMELMLK
	{
		get
		{
			for (int i = 0; i < CONMKNPOAPA.Count; i++)
			{
				NOOPBJAPMDP pKLHLHFFCLD = CONMKNPOAPA.get_Item(i).JHCHFBNDCNJ.PKLHLHFFCLD;
				if (pKLHLHFFCLD != NOOPBJAPMDP.Instantiated && pKLHLHFFCLD != NOOPBJAPMDP.Failed)
				{
					return false;
				}
			}
			return true;
		}
	}

	public static bool HBHCCIPHPHH(string LOFOELMBDBM, out float KLCPEBDGJAM)
	{
		KLCPEBDGJAM = 0f;
		if (!LLIFDPMHONC(LOFOELMBDBM))
		{
			return false;
		}
		return EPMMDDCEGCJ(LOFOELMBDBM.Split('_'), 1, out KLCPEBDGJAM);
	}

	public void MAEBNHCGLEM(bool ECACABAAFDJ)
	{
		for (int i = 0; i < IMCNKCGDNGI.Count; i++)
		{
			GameObject gameObject = IMCNKCGDNGI.get_Item(i);
			if (gameObject != null && gameObject.activeSelf != ECACABAAFDJ)
			{
				gameObject.SetActive(ECACABAAFDJ);
			}
		}
	}

	private static bool EPMMDDCEGCJ(string[] EKMJMNDJLJF, int INLLLLLKLDA, out float KLCPEBDGJAM)
	{
		for (int i = INLLLLLKLDA; i < EKMJMNDJLJF.Length; i++)
		{
			string text = EKMJMNDJLJF[i];
			if (text.Length >= 2 && text.get_Chars(0) == 'H')
			{
				int num = text.IndexOf(' ');
				if (float.TryParse((num > 0) ? text.Substring(1, num - 1) : text.Substring(1), NumberStyles.Float, CultureInfo.InvariantCulture, out KLCPEBDGJAM))
				{
					return true;
				}
			}
		}
		KLCPEBDGJAM = 0f;
		return false;
	}

	public static bool LLIFDPMHONC(string LOFOELMBDBM)
	{
		if (!string.IsNullOrEmpty(LOFOELMBDBM))
		{
			return LOFOELMBDBM.StartsWith("FarView_", StringComparison.Ordinal);
		}
		return false;
	}

	public static bool PMBBHAOHAAL(string LOFOELMBDBM)
	{
		if (!string.IsNullOrEmpty(LOFOELMBDBM))
		{
			return LOFOELMBDBM.StartsWith("_FarView", StringComparison.Ordinal);
		}
		return false;
	}

	public int KFEGKPPDHCB()
	{
		int num = 0;
		for (int i = 0; i < CONMKNPOAPA.Count; i++)
		{
			if (CONMKNPOAPA.get_Item(i).JHCHFBNDCNJ.PKLHLHFFCLD == NOOPBJAPMDP.Instantiated)
			{
				num++;
			}
		}
		for (int j = 0; j < IMCNKCGDNGI.Count; j++)
		{
			if (IMCNKCGDNGI.get_Item(j) != null && IMCNKCGDNGI.get_Item(j).activeSelf)
			{
				num++;
			}
		}
		return num;
	}

	public KCLIFHPKBBN(float KLCPEBDGJAM)
	{
		EIDIBPDDAPG = KLCPEBDGJAM;
	}

	public static bool HPJOIBEDEHD(string LOFOELMBDBM, out float KLCPEBDGJAM)
	{
		KLCPEBDGJAM = 0f;
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			return false;
		}
		if (LLIFDPMHONC(LOFOELMBDBM))
		{
			return HBHCCIPHPHH(LOFOELMBDBM, out KLCPEBDGJAM);
		}
		return EPMMDDCEGCJ(LOFOELMBDBM.Split('_'), 0, out KLCPEBDGJAM);
	}
}
