using System;
using System.Text;
using System.Threading.Tasks;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public static class FLMPOLDAJCL
{
	private static StringBuilder ICIHADJGOOC = new StringBuilder();

	public static async Task<global::JHEICOLONDI<GameObject>> LGMHJJHIJIC(string LJOKKHADJFE)
	{
		if (string.IsNullOrEmpty(LJOKKHADJFE))
		{
			return global::JHEICOLONDI<GameObject>.CPHAJOBJLKL(LJOKKHADJFE, null, FIJHLJOOPKB: false);
		}
		return global::JHEICOLONDI<GameObject>.CPHAJOBJLKL(LJOKKHADJFE, await global::AFNADKOMHBA<GameObject>.HKLHANAMGJN().LGMHJJHIJIC(LJOKKHADJFE), FIJHLJOOPKB: false);
	}

	public static async Task<bool> OANIFNMHBIK(this LODCustomGroup NLNIODAMACF, int JJDBINEHHEK, bool BOGLNCMNGGG, bool EEDDFJCHJJD = false)
	{
		return await CBPKHOJEFKL.HKLHANAMGJN(NLNIODAMACF).ALNOGBAOCCI(JJDBINEHHEK, BOGLNCMNGGG, EEDDFJCHJJD);
	}

	public static void GCOIBHGFMOC(string AIAFJJENNMK, GameObject BPNAMLNEDMJ)
	{
		if ((bool)BPNAMLNEDMJ)
		{
			BPNAMLNEDMJ.transform.parent = null;
			UnityEngine.Object.DestroyImmediate(BPNAMLNEDMJ);
		}
	}

	public static GameObject DJLALJDGCIG(string AIAFJJENNMK, Transform NMMILDIJDLE = null, Action<global::JHEICOLONDI<GameObject>> ABLNPFIBLNL = null)
	{
		global::JHEICOLONDI<GameObject> obj = new global::JHEICOLONDI<GameObject>
		{
			LJOKKHADJFE = AIAFJJENNMK
		};
		GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(AIAFJJENNMK, NMMILDIJDLE);
		if (gameObject == null)
		{
			return null;
		}
		GameObject gameObject2 = gameObject;
		obj.NKLKCJCOOIE = false;
		if (true)
		{
			gameObject2.transform.parent = NMMILDIJDLE;
			gameObject2.SetActive(value: true);
		}
		obj.GMBKEIFHFIC = gameObject2;
		if (1 != 0)
		{
			ABLNPFIBLNL?.Invoke(obj);
		}
		return gameObject2;
	}

	public static async Task<global::JHEICOLONDI<T>> HOHODDAMJKK<T>(string LJOKKHADJFE) where T : UnityEngine.Object
	{
		if (string.IsNullOrEmpty(LJOKKHADJFE))
		{
			return global::JHEICOLONDI<T>.CPHAJOBJLKL(LJOKKHADJFE, null, FIJHLJOOPKB: false);
		}
		return global::JHEICOLONDI<T>.CPHAJOBJLKL(LJOKKHADJFE, await global::AFNADKOMHBA<T>.HKLHANAMGJN().HOHODDAMJKK(LJOKKHADJFE), FIJHLJOOPKB: true);
	}

	public static async Task<bool> GGEFAIMMFAE(this LODCustomGroup NLNIODAMACF, int JJDBINEHHEK)
	{
		return await CBPKHOJEFKL.HKLHANAMGJN(NLNIODAMACF).GBGPMIAIPEF(JJDBINEHHEK);
	}

	public static GameObject FOOBKBDCFAC(string LJOKKHADJFE)
	{
		if (string.IsNullOrEmpty(LJOKKHADJFE))
		{
			return null;
		}
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(LJOKKHADJFE);
	}

	public static void NPHHNFEIFMC(this GameObject LLJMDMEOLKJ, string PGJKIKKCAPJ)
	{
		ICIHADJGOOC.Clear();
		ICIHADJGOOC.Append("[PrintTestError] Tag:");
		ICIHADJGOOC.Append(PGJKIKKCAPJ);
		ICIHADJGOOC.Append("\n");
		ICIHADJGOOC.Append("Target = " + LLJMDMEOLKJ.DKGODJFHGNL());
		WeaponMeshRes[] componentsInChildren = LLJMDMEOLKJ.GetComponentsInChildren<WeaponMeshRes>(includeInactive: true);
		ICIHADJGOOC.Append("Count: ");
		ICIHADJGOOC.Append(componentsInChildren?.Length ?? 0);
		if (componentsInChildren != null)
		{
			WeaponMeshRes[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				string value = array[i].gameObject.DKGODJFHGNL();
				ICIHADJGOOC.Append("delete path: ");
				ICIHADJGOOC.Append(value);
			}
		}
		LoggerHelper.Error(ICIHADJGOOC.ToString());
	}

	public static async Task<GameObject> FBLDKCJFMBC(string AIAFJJENNMK, Transform NMMILDIJDLE = null, Action<global::JHEICOLONDI<GameObject>> ABLNPFIBLNL = null)
	{
		global::JHEICOLONDI<GameObject> assetResult = new global::JHEICOLONDI<GameObject>
		{
			LJOKKHADJFE = AIAFJJENNMK
		};
		global::JHEICOLONDI<GameObject> jHEICOLONDI = await LGMHJJHIJIC(AIAFJJENNMK);
		if (!jHEICOLONDI.FFLPOHGNOJL())
		{
			return null;
		}
		GameObject gMBKEIFHFIC = jHEICOLONDI.GMBKEIFHFIC;
		assetResult.NKLKCJCOOIE = false;
		if (true)
		{
			gMBKEIFHFIC.transform.parent = NMMILDIJDLE;
			gMBKEIFHFIC.SetActive(value: true);
		}
		assetResult.GMBKEIFHFIC = gMBKEIFHFIC;
		if (1 != 0)
		{
			ABLNPFIBLNL?.Invoke(assetResult);
		}
		return gMBKEIFHFIC;
	}
}
