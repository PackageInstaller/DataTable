using System.Collections;
using System.Collections.Generic;
using DarkSpace.AVG;
using UnityEngine;

public static class GOHGCAKMIGL
{
	private static Dictionary<NNADPDJJFJG, IEnumerator> MMFJOCBNGBF = new Dictionary<NNADPDJJFJG, IEnumerator>();

	public static Coroutine IGBAKPAJDDM(this NNADPDJJFJG EIKBPCDDPBM, IEnumerator EEPBANFOHEC)
	{
		if (EIKBPCDDPBM == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("AdvBootCoroutine comp is null");
			return null;
		}
		if (MMFJOCBNGBF.TryGetValue(EIKBPCDDPBM, out var value))
		{
			OMLLIAFNJAH(value);
		}
		else
		{
			MMFJOCBNGBF.Add(EIKBPCDDPBM, value);
		}
		return IKHAPCFFJFC(EEPBANFOHEC);
	}

	public static void OMLLIAFNJAH(IEnumerator ANHLKLMAPOJ)
	{
		if (ANHLKLMAPOJ != null)
		{
			if (null != GameRoot.Instance)
			{
				GameRoot.Instance.OFDOEHKHDFF(ANHLKLMAPOJ);
			}
			if (null != DzAdvTest.Ins)
			{
				DzAdvTest.Ins.StopCoroutine(ANHLKLMAPOJ);
			}
		}
	}

	public static Coroutine IKHAPCFFJFC(this NNADPDJJFJG EIKBPCDDPBM, IEnumerator EEPBANFOHEC)
	{
		return IKHAPCFFJFC(EEPBANFOHEC);
	}

	public static Coroutine IKHAPCFFJFC(IEnumerator EEPBANFOHEC)
	{
		if (null != GameRoot.Instance)
		{
			return GameRoot.Instance.StartCoroutineSys(EEPBANFOHEC);
		}
		if (null != DzAdvTest.Ins)
		{
			return DzAdvTest.Ins.StartCoroutine(EEPBANFOHEC);
		}
		ICGIBJMKKJL.HCACLDKOOCC("StartCoroutine 失败 没有合适的启动器");
		return null;
	}
}
