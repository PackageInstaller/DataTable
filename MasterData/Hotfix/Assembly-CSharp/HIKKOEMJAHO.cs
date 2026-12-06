using System;
using System.Collections.Generic;
using UnityEngine;

public class HIKKOEMJAHO
{
	private Dictionary<int, string> JLLPBOPKMDM;

	private Dictionary<int, List<MNEGIFCKOFN>> ACBAKBKHJBA;

	private Dictionary<int, int> DICKIDIACFP;

	private List<MNEGIFCKOFN> NMIPEGDKAFG;

	public MNEGIFCKOFN IEEPAENKGOJ(int MKJLNKAAMFB, bool NLICIHAFMDA = false)
	{
		List<MNEGIFCKOFN> list = ACBAKBKHJBA.get_Item(MKJLNKAAMFB);
		if (list == null)
		{
			return default;
		}
		int num = 0;
		uint[] array = new uint[list.Count];
		for (int i = 0; i < list.Count; i++)
		{
			COIDLJDMAJC dataById = LKPKEOCIFAI.DBLMBBBCBAH.GetDataById(list.get_Item(i).IHCHOJFOAAJ);
			array[i] = dataById.CHDBDNOHNOD;
			num += (int)dataById.CHDBDNOHNOD;
		}
		int index = IDCFILBFBKG(array, num);
		if (NLICIHAFMDA)
		{
			MNEGIFCKOFN mNEGIFCKOFN = list.get_Item(index);
			mNEGIFCKOFN.INBEPFFJIJG = 1;
			KFLCNBBIPFN(MKJLNKAAMFB, mNEGIFCKOFN);
			return mNEGIFCKOFN;
		}
		return list.get_Item(index);
	}

	public MNEGIFCKOFN NMJHCOMNELB(int MKJLNKAAMFB, int LBJPCHLLKIA, int INBEPFFJIJG, bool NLICIHAFMDA = false)
	{
		if (ACBAKBKHJBA.get_Item(MKJLNKAAMFB).Count > LBJPCHLLKIA)
		{
			if (NLICIHAFMDA)
			{
				MNEGIFCKOFN mNEGIFCKOFN = ACBAKBKHJBA.get_Item(MKJLNKAAMFB).get_Item(LBJPCHLLKIA);
				mNEGIFCKOFN.INBEPFFJIJG = ((INBEPFFJIJG > mNEGIFCKOFN.INBEPFFJIJG) ? mNEGIFCKOFN.INBEPFFJIJG : INBEPFFJIJG);
				KFLCNBBIPFN(MKJLNKAAMFB, mNEGIFCKOFN);
				return mNEGIFCKOFN;
			}
			return ACBAKBKHJBA.get_Item(MKJLNKAAMFB).get_Item(LBJPCHLLKIA);
		}
		return default;
	}

	public void LFOLHJOHKPH(int IHCHOJFOAAJ, string LOFOELMBDBM)
	{
		if (!JLLPBOPKMDM.ContainsKey(IHCHOJFOAAJ))
		{
			JLLPBOPKMDM.Add(IHCHOJFOAAJ, LOFOELMBDBM);
		}
		else
		{
			JLLPBOPKMDM.set_Item(IHCHOJFOAAJ, LOFOELMBDBM);
		}
	}

	public bool MGBMAGEAOKA(int IHCHOJFOAAJ, MNEGIFCKOFN OIAPNLFMIFI)
	{
		if (!ACBAKBKHJBA.ContainsKey(IHCHOJFOAAJ))
		{
			ACBAKBKHJBA.Add(IHCHOJFOAAJ, new List<MNEGIFCKOFN>());
		}
		NMIPEGDKAFG = ACBAKBKHJBA.get_Item(IHCHOJFOAAJ);
		bool flag = false;
		for (int i = 0; i < NMIPEGDKAFG.Count; i++)
		{
			if (NMIPEGDKAFG.get_Item(i).BCEIJIMDAJC(OIAPNLFMIFI))
			{
				NMIPEGDKAFG.set_Item(i, NMIPEGDKAFG.get_Item(i).NBIHLIJFMLH(OIAPNLFMIFI.INBEPFFJIJG));
				flag = true;
			}
		}
		if (!flag)
		{
			NMIPEGDKAFG.Add(OIAPNLFMIFI);
		}
		return true;
	}

	public void FILIHIFJFGH(int IHCHOJFOAAJ, int GKLIAEHJENM)
	{
		if (!DICKIDIACFP.ContainsKey(IHCHOJFOAAJ))
		{
			DICKIDIACFP.Add(IHCHOJFOAAJ, GKLIAEHJENM);
		}
		else
		{
			DICKIDIACFP.set_Item(IHCHOJFOAAJ, GKLIAEHJENM);
		}
	}

	public bool JCNEEBALDEF(int IHCHOJFOAAJ, List<MNEGIFCKOFN> PLOKPIGKAOH)
	{
		if (!ACBAKBKHJBA.ContainsKey(IHCHOJFOAAJ))
		{
			ACBAKBKHJBA.Add(IHCHOJFOAAJ, PLOKPIGKAOH);
			return false;
		}
		ACBAKBKHJBA.set_Item(IHCHOJFOAAJ, PLOKPIGKAOH);
		return true;
	}

	public static int IDCFILBFBKG(uint[] AIJFCOCOIDE, int KJINGCOFNIN)
	{
		int num = UnityEngine.Random.Range(1, KJINGCOFNIN + 1);
		uint num2 = 0u;
		for (int i = 0; i < AIJFCOCOIDE.Length; i++)
		{
			num2 += AIJFCOCOIDE[i];
			if (num < num2)
			{
				return i;
			}
		}
		return 0;
	}

	public void CEENNHHBACL(int GIHANCHNOKE)
	{
		UnityEngine.Random.InitState(GIHANCHNOKE);
	}

	public MNEGIFCKOFN EBNEDFEMKPC(int MKJLNKAAMFB, bool NLICIHAFMDA = false)
	{
		int num = 0;
		List<MNEGIFCKOFN> list = ACBAKBKHJBA.get_Item(MKJLNKAAMFB);
		if (list == null)
		{
			return default;
		}
		for (int i = 0; i < list.Count; i++)
		{
			num += list.get_Item(i).INBEPFFJIJG;
		}
		int num2 = UnityEngine.Random.Range(1, num + 1);
		for (int j = 0; j < list.Count; j++)
		{
			if (num2 > list.get_Item(j).INBEPFFJIJG)
			{
				num2 -= list.get_Item(j).INBEPFFJIJG;
				continue;
			}
			if (NLICIHAFMDA)
			{
				MNEGIFCKOFN mNEGIFCKOFN = list.get_Item(j);
				mNEGIFCKOFN.INBEPFFJIJG = 1;
				KFLCNBBIPFN(MKJLNKAAMFB, mNEGIFCKOFN);
				return mNEGIFCKOFN;
			}
			return list.get_Item(j);
		}
		return default;
	}

	public bool KFLCNBBIPFN(int IHCHOJFOAAJ, MNEGIFCKOFN OIAPNLFMIFI)
	{
		if (!ACBAKBKHJBA.ContainsKey(IHCHOJFOAAJ))
		{
			return false;
		}
		NMIPEGDKAFG = ACBAKBKHJBA.get_Item(IHCHOJFOAAJ);
		bool flag = false;
		for (int i = 0; i < NMIPEGDKAFG.Count; i++)
		{
			if (NMIPEGDKAFG.get_Item(i).BCEIJIMDAJC(OIAPNLFMIFI))
			{
				NMIPEGDKAFG.set_Item(i, NMIPEGDKAFG.get_Item(i).NBIHLIJFMLH(-OIAPNLFMIFI.INBEPFFJIJG));
				flag = true;
				if (NMIPEGDKAFG.get_Item(i).INBEPFFJIJG <= 0)
				{
					NMIPEGDKAFG.RemoveAt(i);
					break;
				}
			}
		}
		if (!flag)
		{
			return false;
		}
		return true;
	}

	public HIKKOEMJAHO()
	{
		JLLPBOPKMDM = new Dictionary<int, string>();
		NMIPEGDKAFG = new List<MNEGIFCKOFN>();
		ACBAKBKHJBA = new Dictionary<int, List<MNEGIFCKOFN>>();
		CEENNHHBACL(DateTime.Now.Second);
	}
}
