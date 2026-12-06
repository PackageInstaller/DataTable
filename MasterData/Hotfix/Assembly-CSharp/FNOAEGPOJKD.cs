using System;
using CommonFrameWork;
using IWanna;
using UnityEngine;

public static class FNOAEGPOJKD
{
	public static bool ECOMNJFBICL;

	public static bool DACLIKOLMJC => MBBBKJALPHC.IMEHFOJFKKB.BJOCDONIKOC;

	public static bool CAOBGKOCAMN()
	{
		//IL_0001: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0003: Stack underflow*/ <= 4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Invalid branch target*/;
	}

	public static bool EHOHPEIGEMI()
	{
		//IL_0001: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0003: Stack underflow*/ <= 4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000c: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000e: Stack underflow*/ != /*Error near IL_000e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static void CKEECKLNGDL(SpriteRenderer BBDIJKAODIH)
	{
		if (!(BBDIJKAODIH == null) && !(BBDIJKAODIH.sprite == null))
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(BBDIJKAODIH.sprite);
		}
	}

	public static GameObject IDOCLMMMDFD(string GIBMILGELMJ, Transform NMMILDIJDLE = null)
	{
		return Singleton<JIHMNDGPNMF>.Instance.IDOCLMMMDFD(GIBMILGELMJ);
	}

	public static IWannaActorBase GLFODBHFPEB(int EKBKJFAPPEB)
	{
		IWannaActorBase[] array = UnityEngine.Object.FindObjectsOfType<IWannaActorBase>();
		foreach (IWannaActorBase wannaActorBase in array)
		{
			if (wannaActorBase.EEIHHPDOLBF == EKBKJFAPPEB)
			{
				return wannaActorBase;
			}
		}
		return null;
	}

	public static string BOKBNACOEGG(float BAKGBJGDHAB)
	{
		int num = Mathf.FloorToInt(BAKGBJGDHAB);
		int num2 = num / 86400;
		int num3 = num % 86400 / 3600;
		int num4 = num % 3600 / 60;
		int num5 = num % 60;
		if (num2 > 0)
		{
			return $"{num2}:{num3:00}:{num4:00}:{num5:00}";
		}
		if (num3 > 0)
		{
			return $"{num3}:{num4:00}:{num5:00}";
		}
		return $"{num4:00}:{num5:00}";
	}

	public static GameObject GHHMGPGKEBD(string LJOKKHADJFE, Transform NMMILDIJDLE = null)
	{
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(LJOKKHADJFE, NMMILDIJDLE);
	}

	public static Transform HCNOPICJAKO(string BLBAOLKJKLI, Transform NMMILDIJDLE)
	{
		string[] array = BLBAOLKJKLI.Split('?');
		Transform transform = KBHGDMJNMBN(NMMILDIJDLE);
		if (array.Length == 3)
		{
			transform.transform.position = new Vector3(Convert.ToSingle(array[0]), Convert.ToSingle(array[1]), Convert.ToSingle(array[2]));
		}
		else if (array.Length == 2)
		{
			transform.transform.position = new Vector3(Convert.ToSingle(array[0]), Convert.ToSingle(array[1]));
		}
		return transform;
	}

	public static void LOCIPCNFIHB(GameObject BPNAMLNEDMJ)
	{
	}

	public static void GCCMABMJBBD(GameObject GHKCAHCNLMK)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xEF*/;
	}

	public static void ALHCJGOFOBO()
	{
		if (!ECOMNJFBICL)
		{
			OIIOOCMHDAO.DFODCGCCCOM(default);
		}
	}

	public static Transform KBHGDMJNMBN(Transform NMMILDIJDLE)
	{
		GameObject gameObject = new GameObject();
		gameObject.transform.parent = NMMILDIJDLE;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.transform.localScale = Vector3.one;
		return gameObject.transform;
	}

	public static void HLBHOANMMLK(SpriteRenderer BBDIJKAODIH, string LJOKKHADJFE, bool KAKPGKPKHFL)
	{
		BBDIJKAODIH.sprite = APCFNMEIDEM.FMDKIMCMDMB(LJOKKHADJFE);
	}

	public static Transform ONLCDHGBEAI(Transform NMMILDIJDLE, string LOFOELMBDBM)
	{
		if (NMMILDIJDLE.name == LOFOELMBDBM)
		{
			return NMMILDIJDLE.transform;
		}
		foreach (Transform item in NMMILDIJDLE)
		{
			Transform transform = ONLCDHGBEAI(item, LOFOELMBDBM);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	public static IWannaStage DOEAHBKNDEB(PIFEFKIGMGN JDNMKPCKAOB, bool KAKPGKPKHFL = false)
	{
		if (KAKPGKPKHFL)
		{
			return AJHAJPBFAOM.IMEHFOJFKKB.DOEAHBKNDEB<GIODFHCBMOE>(JDNMKPCKAOB);
		}
		return AJHAJPBFAOM.IMEHFOJFKKB.DOEAHBKNDEB<LPPHHODMGEH>(JDNMKPCKAOB);
	}

	public static void HDJBHLLKGNP(string LOFOELMBDBM, Action<string, UnityEngine.Object, object> JJKNCOLEFOO)
	{
		Singleton<JIHMNDGPNMF>.Instance.HDJBHLLKGNP(LOFOELMBDBM, JJKNCOLEFOO);
	}

	public static bool KAKGOBDGHCI()
	{
		//IL_0001: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0003: Stack underflow*/ <= 4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Unknown opcode: 0x24*/;
	}
}
