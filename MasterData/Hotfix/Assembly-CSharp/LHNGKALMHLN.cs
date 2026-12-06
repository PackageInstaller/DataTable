using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public static class LHNGKALMHLN
{
	[CompilerGenerated]
	private sealed class EIIDOKANGEF<TComponent, TList> where TComponent : Component
	{
		public List<TList> list;

		public Action<TComponent, TList> callback;

		internal void OMIHBBJOILC(TComponent item, int index)
		{
			if (index < list.Count)
			{
				item.gameObject.SetActive(value: true);
				callback(item, list.get_Item(index));
			}
			else
			{
				item.gameObject.SetActive(value: false);
			}
		}

		public EIIDOKANGEF()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	internal unsafe static Rect EHDEHIFMPHE(this Rect ODKMBEEDKME, float IEPEBCKJHKF, float PMLLAOBEDGB)
	{
		//IL_0004: Invalid comparison between Unknown and F8
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_001d: Invalid comparison between I4 and Unknown
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0009: Stack underflow*/ <= *(double*)6)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ >= /*Error near IL_0009: ldloca 50 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000d: stloc 3 (out-of-bounds)*/;
		if (/*Error near IL_0013: Stack underflow*/ == /*Error near IL_0013: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0015: Stack underflow*/ < /*Error near IL_0015: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0017: Stack underflow*/ >= /*Error near IL_0017: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_001a: Stack underflow*/ < (int)(uint)/*Error near IL_0018: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (6 != (int)/*Error near IL_001b: ldarga 49 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0021: Stack underflow*/ <= /*Error near IL_0021: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0026: Stack underflow*/ < /*Error near IL_0026: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0028: Stack underflow*/ >= /*Error near IL_0028: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_002a: Stack underflow*/ < /*Error near IL_002a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_002f: Stack underflow*/ < /*Error near IL_002f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public static T EDMFCKNEDOJ<T>(this GameObject PJIBLJBPEAO, ref T AAKDAINNPBB) where T : Component
	{
		if (AAKDAINNPBB == null)
		{
			AAKDAINNPBB = FPDNHHIDDEA<T>(PJIBLJBPEAO);
		}
		return AAKDAINNPBB;
	}

	public static float KLMEHADCIFF(this Graphic GMJCMGJNLKM)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0008: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ < 6)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 2)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public unsafe static void PLAHIPLGBKA(this Transform GIANBBJADPH)
	{
		//Discarded unreachable code: IL_000d, IL_0057, IL_006f, IL_0076, IL_007e, IL_0089
		//IL_0080: Invalid comparison between Unknown and I4
		_ = *(uint*)(nint)/*Error near IL_0001: Stack underflow*/;
		/*Error near IL_0001: Unknown opcode: 0xBD*/;
	}

	public static T FPDNHHIDDEA<T>(this Component IEELGIJIDAL) where T : Component
	{
		return FPDNHHIDDEA<T>(IEELGIJIDAL.gameObject);
	}

	public static T ENMIJANAJOB<T>(this GameObject PJIBLJBPEAO, ref T AAKDAINNPBB) where T : Component
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid metadata token*/;
	}

	public static T KJELOIAGBGA<T>(this Transform GIANBBJADPH) where T : Component
	{
		return KJELOIAGBGA<T>(GIANBBJADPH, typeof(T).Name);
	}

	public static void KLNNPECEDBL<T>(this Transform GIANBBJADPH, int CCFNJIAIHMB) where T : Component
	{
		T[] componentsInChildren = GIANBBJADPH.GetComponentsInChildren<T>(includeInactive: true);
		if (componentsInChildren.Length == 0)
		{
			Debug.LogError(typeof(T).Name + " is not under " + GIANBBJADPH.gameObject.name);
			return;
		}
		int num = Mathf.Max(0, CCFNJIAIHMB - componentsInChildren.Length);
		for (int i = 0; i < num; i++)
		{
			JHJLOGNEDBN(GIANBBJADPH, componentsInChildren[0].gameObject, componentsInChildren[0].gameObject.transform.localPosition, componentsInChildren[0].gameObject.transform.localScale);
		}
	}

	public static T FPDNHHIDDEA<T>(this GameObject PJIBLJBPEAO) where T : Component
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0009: Not a type handle*/;
	}

	public static void DGGKOILCEBJ(this Graphic GMJCMGJNLKM, float NCAKKBGLALN)
	{
		Color color = GMJCMGJNLKM.color;
		color.a = NCAKKBGLALN;
		GMJCMGJNLKM.color = color;
	}

	public static void PEOMINCKAIK<T>(this GameObject IEELGIJIDAL, bool EGJMJPGDGIL = true) where T : Component
	{
		T[] components = IEELGIJIDAL.GetComponents<T>();
		for (int i = 0; i < components.Length; i++)
		{
			OPLINAHOOBD(components[i], EGJMJPGDGIL);
		}
	}

	public static T FGHENAKNPKN<T>(this GameObject PJIBLJBPEAO, ref T AAKDAINNPBB) where T : class
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x77*/;
	}

	public static T[] JIKHJAFPHDO<T>(this Component IEELGIJIDAL, ref T[] ILMGCCFPDEN) where T : class
	{
		try
		{
			return JIKHJAFPHDO(IEELGIJIDAL.gameObject, ref ILMGCCFPDEN);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
			return null;
		}
	}

	public static void PNKHBCMAHLG(this RectTransform GIANBBJADPH, float FGCMPAFPBJP)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ >> (int)/*Error near IL_0005: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: Invalid branch target*/;
	}

	public static RenderTexture KOLNPNAFANO(this RenderTexture BFLDJKKANKN, int KABDNJFGKME)
	{
		//IL_001f: Invalid comparison between I4 and Unknown
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldloca 33 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (sbyte)1;
		if (1 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (6 > (int)/*Error near IL_001d: ldloc 55 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (505363767 > 2)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static GameObject KPIDMJAMDAK(this Transform GIANBBJADPH, UnityEngine.Object BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 5;
		_ = 3;
		_ = -1;
		/*Error near IL_0005: Invalid branch target*/;
	}

	public static bool GCCFHCIBJNK(this Vector2 ACCGGGPIHAM, Vector2 FMDHHEJLPML)
	{
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	public static GameObject JHJLOGNEDBN(this Transform GIANBBJADPH, GameObject JOKHGFMKLHL)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldloc 171 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ > /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static GameObject JHJLOGNEDBN(this Transform GIANBBJADPH, GameObject JOKHGFMKLHL, Vector3 ANDDEMIPBPJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: Unknown opcode: 0xCE*/;
	}

	public static T JICBBPKPFFC<T>(this Transform GIANBBJADPH, string LOFOELMBDBM) where T : Component
	{
		Transform transform = GIANBBJADPH.Find(LOFOELMBDBM);
		if (transform == null)
		{
			return null;
		}
		return transform.GetComponent<T>();
	}

	public static void FHOHKHLGAMM(this RectTransform GIANBBJADPH, Vector2 MICLJJNHJEA)
	{
		PNKHBCMAHLG(GIANBBJADPH, MICLJJNHJEA.x);
		BACAOAGGCMG(GIANBBJADPH, MICLJJNHJEA.y);
	}

	public static float IJDGAKAGOLI(this RectTransform GIANBBJADPH)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (object)/*Error near IL_0003: Stack underflow*/;
		if ((int)/*Error near IL_0008: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Invalid branch target*/;
	}

	public static List<T> ABGJMLCBJBI<T>(this Component IEELGIJIDAL, ref List<T> ILMGCCFPDEN) where T : class
	{
		try
		{
			return ABGJMLCBJBI(IEELGIJIDAL.gameObject, ref ILMGCCFPDEN);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
			return null;
		}
	}

	public static T DOGLFBDIPAA<T>(this Transform GIANBBJADPH, string LOFOELMBDBM, Vector3 ANDDEMIPBPJ) where T : Component
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: Unknown opcode: 0xCE*/;
	}

	public static T MCJFCCOOKJM<T>(this GameObject PJIBLJBPEAO, ref T AAKDAINNPBB) where T : class
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x78*/;
	}

	public static void KCKMMCFDMMA(this GameObject PJIBLJBPEAO, string MNIMGEJOJEM, object BPNAMLNEDMJ = null, bool LHNHHKEBJMO = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (IntPtr)/*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 3.936136124793913E-62 - 3.936136124793913E-62;
			_ = 18;
			/*Error near IL_0019: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ <= /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ != /*Error near IL_0016: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0017: Stack underflow*/- /*Error near IL_0017: Stack underflow*/;
		_ = 18;
		/*Error near IL_0019: Invalid branch target*/;
	}

	public static T DOGLFBDIPAA<T>(this Transform GIANBBJADPH, string LOFOELMBDBM, Vector3 ANDDEMIPBPJ, Vector3 LEHHNMHJKJO) where T : Component
	{
		GameObject gameObject = NPABFKHHAAJ(GIANBBJADPH, LOFOELMBDBM, ANDDEMIPBPJ, LEHHNMHJKJO);
		T component = gameObject.GetComponent<T>();
		if (component == null)
		{
			return gameObject.AddComponent<T>();
		}
		return component;
	}

	public static T[] JIKHJAFPHDO<T>(this GameObject PJIBLJBPEAO, ref T[] ILMGCCFPDEN) where T : class
	{
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ <= 3)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0008: Stack underflow*/& /*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: Unknown opcode: 0xAD*/;
	}

	public static T KJELOIAGBGA<T>(this Transform GIANBBJADPH, string LOFOELMBDBM) where T : Component
	{
		T val = GIANBBJADPH.GetComponentInChildren<T>();
		if (val == null)
		{
			val = DOGLFBDIPAA<T>(GIANBBJADPH, LOFOELMBDBM);
		}
		return val;
	}

	public unsafe static void IOCNKDMOECI(this RectTransform GIANBBJADPH, Vector2 MOMKFFADDKH)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
			switch ((int)/*Error near IL_0049: Stack underflow*/)
			{
			default:
				/*Error: End of method reached without returning.*/;
			case 0:
				/*Error: Invalid branch target*/;
			case 1:
				/*Error: Invalid branch target*/;
			case 2:
				/*Error: Invalid branch target*/;
			case 3:
				/*Error: Invalid branch target*/;
			case 4:
				/*Error: Invalid branch target*/;
			case 5:
				/*Error: Invalid branch target*/;
			case 6:
				/*Error: Invalid branch target*/;
			case 7:
				/*Error: Invalid branch target*/;
			case 8:
				/*Error: Invalid branch target*/;
			case 9:
				/*Error: Invalid branch target*/;
			case 10:
				/*Error: Invalid branch target*/;
			case 11:
				/*Error: Invalid branch target*/;
			case 12:
				/*Error: Invalid branch target*/;
			case 13:
				/*Error: Invalid branch target*/;
			case 14:
				/*Error: Invalid branch target*/;
			case 15:
				/*Error: Invalid branch target*/;
			}
		}
		checked
		{
			if (/*Error near IL_0040: Stack underflow*/ >= /*Error near IL_003e: Stack underflow*/* unchecked(/*Error near IL_003d: Stack underflow*/ + /*Error near IL_003d: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0045: Stack underflow*/ >= /*Error near IL_0045: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0047: Stack underflow*/ > /*Error near IL_0047: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0048: Stack underflow*/ < /*Error near IL_0048: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 6;
			/*Error: End of method reached without returning.*/;
		}
	}

	public static void LBANOHBGCPI(this GameObject PJIBLJBPEAO, int MOOIAKONNFG)
	{
		PJIBLJBPEAO.layer = MOOIAKONNFG;
		foreach (Transform item in PJIBLJBPEAO.transform)
		{
			LBANOHBGCPI(item.gameObject, MOOIAKONNFG);
		}
	}

	public static bool FNGCCMMKDEK(this string EFBNCCHMFCE)
	{
		return string.IsNullOrEmpty(EFBNCCHMFCE);
	}

	public static GameObject NPABFKHHAAJ(this Transform GIANBBJADPH, string LOFOELMBDBM)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldloc 171 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ > /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static GameObject JHJLOGNEDBN(this Transform GIANBBJADPH, GameObject JOKHGFMKLHL, Vector3 ANDDEMIPBPJ, Vector3 LEHHNMHJKJO)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(JOKHGFMKLHL, GIANBBJADPH);
		gameObject.transform.localScale = LEHHNMHJKJO;
		gameObject.transform.localPosition = ANDDEMIPBPJ;
		LBANOHBGCPI(gameObject, GIANBBJADPH.gameObject.layer);
		return gameObject;
	}

	public static T MCJFCCOOKJM<T>(this Component IEELGIJIDAL, ref T AAKDAINNPBB) where T : class
	{
		try
		{
			return MCJFCCOOKJM(IEELGIJIDAL.gameObject, ref AAKDAINNPBB);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
			return null;
		}
	}

	public static T DOGLFBDIPAA<T>(this Transform GIANBBJADPH, string LOFOELMBDBM) where T : Component
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldloc 171 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		_ = 7;
		/*Error: End of method reached without returning.*/;
	}

	public static GameObject NPABFKHHAAJ(this Transform GIANBBJADPH, string LOFOELMBDBM, Vector3 ANDDEMIPBPJ, Vector3 LEHHNMHJKJO)
	{
		GameObject gameObject = ((GIANBBJADPH is RectTransform) ? new GameObject(LOFOELMBDBM, typeof(RectTransform)) : new GameObject(LOFOELMBDBM));
		LNILLCFJMOJ(GIANBBJADPH, gameObject, ANDDEMIPBPJ, LEHHNMHJKJO);
		return gameObject;
	}

	public static T ENMIJANAJOB<T>(this Component IEELGIJIDAL, ref T AAKDAINNPBB) where T : Component
	{
		return ENMIJANAJOB(IEELGIJIDAL.gameObject, ref AAKDAINNPBB);
	}

	public static T FGHENAKNPKN<T>(this Component IEELGIJIDAL, ref T AAKDAINNPBB) where T : Component
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid metadata token*/;
	}

	public static GameObject LNILLCFJMOJ(this Transform GIANBBJADPH, GameObject IIFNEBFEMAN)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0002: ldloc 171 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ > /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static Vector3 KGELNEHCDHL(this Transform GIANBBJADPH, Vector3 HLGOMBEFJGN)
	{
		return GIANBBJADPH.InverseTransformPoint(HLGOMBEFJGN);
	}

	public static TValue DDFGFPCIJFO<TKey, TValue>(this IDictionary<TKey, TValue> CFFDCACHDKM, TKey JJHIEGJDPCP, TValue ILCDJPJKMIA)
	{
		//IL_0008: Invalid comparison between I4 and Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (-1 < (int)/*Error near IL_0006: ldloca 57 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ > /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0017: Stack underflow*/ <= /*Error near IL_0017: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static Vector2 DFHODNIIAFF(this RectTransform GIANBBJADPH, Vector2 IFGJNIKONIP)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	public static void FEGOPPKBHKH(this Transform GIANBBJADPH)
	{
		List<Transform> list = new List<Transform>();
		foreach (Transform item in GIANBBJADPH)
		{
			item.gameObject.SetActive(value: false);
			list.Add(item);
		}
		GIANBBJADPH.DetachChildren();
		foreach (Transform item2 in list)
		{
			UnityEngine.Object.Destroy(item2.gameObject);
		}
	}

	public unsafe static void JNBLJPKPKDA(this RectTransform GIANBBJADPH)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0007: Stack underflow*/* /*Error near IL_0007: Stack underflow*/;
			/*Error near IL_0007: Invalid branch target*/;
		}
		if (/*Error near IL_0015: Stack underflow*/ <= checked(/*Error near IL_0013: Stack underflow*/ * /*Error near IL_0013: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_001a: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001c: Stack underflow*/ >= /*Error near IL_001c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0020: Stack underflow*/ < (int)(*(sbyte*)(nint)(/*Error near IL_001d: Stack underflow*/ % /*Error near IL_001d: Stack underflow*/)))
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0020: Invalid branch target*/;
	}

	public static T JCMNNGLAIJE<T>(this Transform GIANBBJADPH, string LOFOELMBDBM, bool DEGIKJNDPNE = false) where T : Component
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			_ = /*Error near IL_0003: Stack underflow*/- /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Not a type handle*/;
		}
		if (/*Error near IL_003b: Stack underflow*/ < /*Error near IL_0038: Stack underflow*/)
		{
			if (/*Error near IL_000c: Stack underflow*/ > /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000e: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = ((byte[])/*Error near IL_000f: Stack underflow*/)[/*Error near IL_000f: Stack underflow*/];
			/*Error near IL_000f: Unknown opcode: 0x77*/;
		}
		if ((float)/*Error near IL_0041: Stack underflow*/ < 1.636172E-13f)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public static void CLGMKCFHPHB<T>(this T IEELGIJIDAL, ref T BJNGHCLFJAL) where T : Component
	{
		if (BJNGHCLFJAL != null && BJNGHCLFJAL != IEELGIJIDAL)
		{
			Debug.LogErrorFormat("{0} is multiple created", typeof(T).ToString());
			UnityEngine.Object.Destroy(IEELGIJIDAL.gameObject);
		}
		else
		{
			BJNGHCLFJAL = IEELGIJIDAL;
		}
	}

	public static T JMBEKFGCKJF<T>(this T IEELGIJIDAL, ref T BJNGHCLFJAL) where T : Component
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid metadata token*/;
	}

	public static void KLNNPECEDBL<T>(this Transform GIANBBJADPH, int CCFNJIAIHMB, Action<T, int> JJKNCOLEFOO) where T : Component
	{
		KLNNPECEDBL<T>(GIANBBJADPH, CCFNJIAIHMB);
		T[] componentsInChildren = GIANBBJADPH.GetComponentsInChildren<T>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (i < CCFNJIAIHMB)
			{
				componentsInChildren[i].gameObject.SetActive(value: true);
				JJKNCOLEFOO(componentsInChildren[i], i);
			}
			else
			{
				componentsInChildren[i].gameObject.SetActive(value: false);
			}
		}
	}

	public static Vector2 BNEPOAMGOOI(this RectTransform GIANBBJADPH, Vector3 HLGOMBEFJGN)
	{
		Vector3 vector = KGELNEHCDHL(GIANBBJADPH, HLGOMBEFJGN);
		return DFHODNIIAFF(GIANBBJADPH, vector);
	}

	public static List<T> ABGJMLCBJBI<T>(this GameObject PJIBLJBPEAO, ref List<T> ILMGCCFPDEN) where T : class
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xA8*/;
	}

	public static Vector2 PGCMAAPABCK(this RectTransform GIANBBJADPH)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAB*/;
	}

	public static T NBJJBMGDNPL<T>(this GameObject PJIBLJBPEAO, ref T AAKDAINNPBB) where T : class
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x78*/;
	}

	public static float LMMECNLGAOD(this RectTransform GIANBBJADPH)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (object)/*Error near IL_0003: Stack underflow*/;
		if ((int)/*Error near IL_0008: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Invalid branch target*/;
	}

	public static T NBJJBMGDNPL<T>(this Component IEELGIJIDAL, ref T AAKDAINNPBB) where T : class
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x78*/;
	}

	public static GameObject NPABFKHHAAJ(this Transform GIANBBJADPH, string LOFOELMBDBM, Vector3 ANDDEMIPBPJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: Unknown opcode: 0xCE*/;
	}

	public static void BACAOAGGCMG(this RectTransform GIANBBJADPH, float KLCPEBDGJAM)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ >> (int)/*Error near IL_0005: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: Invalid branch target*/;
	}

	public unsafe static Vector2 LGOENEEOLFM(this RectTransform GIANBBJADPH)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((object[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (object)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ <= /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0012: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0014: Stack underflow*/ <= /*Error near IL_0014: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (ushort)(*unchecked((double*)(nint)/*Error near IL_0015: Stack underflow*/));
			/*Error near IL_0016: Invalid branch target*/;
		}
	}

	public static GameObject LNILLCFJMOJ(this Transform GIANBBJADPH, GameObject IIFNEBFEMAN, Vector3 ANDDEMIPBPJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: Unknown opcode: 0xCE*/;
	}

	public static Transform KKNMIKDLOGO(this Transform GIANBBJADPH, string LOFOELMBDBM, bool DEGIKJNDPNE = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ != ((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (5 == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0011: Stack underflow*/ <= /*Error near IL_0011: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0013: Stack underflow*/)[/*Error near IL_0013: Stack underflow*/] = (short)(/*Error near IL_0012: Stack underflow*/ + /*Error near IL_0012: Stack underflow*/);
		if (/*Error near IL_0015: Stack underflow*/ > /*Error near IL_0015: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0017: Stack underflow*/ < /*Error near IL_0017: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0017: Unknown opcode: 0xC5*/;
	}

	public static Rect FGPMHAHBOOJ(this RectTransform GIANBBJADPH, Canvas JAOOCHFJHGJ)
	{
		Vector3 position = GIANBBJADPH.TransformPoint(GIANBBJADPH.rect.center);
		position = JAOOCHFJHGJ.transform.InverseTransformPoint(position);
		Vector3 vector = LGOENEEOLFM(GIANBBJADPH);
		GIANBBJADPH.TransformVector(vector);
		JAOOCHFJHGJ.transform.InverseTransformVector(vector);
		return new Rect
		{
			size = vector,
			center = position
		};
	}

	public static void PEFIOHEKKED<T>(this GameObject IEELGIJIDAL, bool EGJMJPGDGIL = true) where T : Component
	{
		T component = IEELGIJIDAL.GetComponent<T>();
		if (component != null)
		{
			OPLINAHOOBD(component, EGJMJPGDGIL);
		}
	}

	public static GameObject LNILLCFJMOJ(this Transform GIANBBJADPH, GameObject IIFNEBFEMAN, Vector3 ANDDEMIPBPJ, Vector3 LEHHNMHJKJO)
	{
		IIFNEBFEMAN.transform.SetParent(GIANBBJADPH);
		IIFNEBFEMAN.transform.localScale = LEHHNMHJKJO;
		IIFNEBFEMAN.transform.localPosition = ANDDEMIPBPJ;
		if (IIFNEBFEMAN.transform is RectTransform)
		{
			(IIFNEBFEMAN.transform as RectTransform).anchoredPosition = ANDDEMIPBPJ;
		}
		IIFNEBFEMAN.transform.localRotation = Quaternion.identity;
		LBANOHBGCPI(IIFNEBFEMAN, GIANBBJADPH.gameObject.layer);
		return IIFNEBFEMAN;
	}

	public static void OPLINAHOOBD(this Component IEELGIJIDAL, bool EGJMJPGDGIL = true)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (!float.IsFinite(8))
		{
			throw new ArithmeticException();
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < 8)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ < /*Error near IL_0012: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 59;
		/*Error near IL_0014: starg 217 (out-of-bounds)*/;
		/*Error near IL_0016: Invalid branch target*/;
	}

	public static Vector3 LNFLCKGNCBL(this Transform GIANBBJADPH, Vector3 IFGJNIKONIP)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected Obj, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((object[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = /*Error near IL_0003: Stack underflow*/+ /*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static void KJCFCLKCEDH(this RectTransform GIANBBJADPH, float HIEIONGJBHK)
	{
		float fGCMPAFPBJP = IJDGAKAGOLI(GIANBBJADPH.parent as RectTransform) * HIEIONGJBHK;
		PNKHBCMAHLG(GIANBBJADPH, fGCMPAFPBJP);
	}

	public static Vector2 FHLJGJDJKHG(this RectTransform GIANBBJADPH, Vector2 MOMKFFADDKH)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	public static void BBLFBNKGGFJ<T>(this GameObject IEELGIJIDAL, bool EGJMJPGDGIL = true) where T : Component
	{
		OPLINAHOOBD(IEELGIJIDAL.GetComponent<T>(), EGJMJPGDGIL);
	}

	public static TValue LBJFCDCDGHO<TKey, TValue>(this IDictionary<TKey, TValue> CFFDCACHDKM, TKey JJHIEGJDPCP) where TValue : class
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public static T EDMFCKNEDOJ<T>(this Component IEELGIJIDAL, ref T AAKDAINNPBB) where T : Component
	{
		try
		{
			return EDMFCKNEDOJ(IEELGIJIDAL.gameObject, ref AAKDAINNPBB);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
			return null;
		}
	}

	public static void KLNNPECEDBL<TComponent, TList>(this Transform GIANBBJADPH, List<TList> JPFCMHEDDEJ, Action<TComponent, TList> JJKNCOLEFOO) where TComponent : Component
	{
		EIIDOKANGEF<TComponent, TList> CS_0024_003C_003E8__locals6 = new EIIDOKANGEF<TComponent, TList>();
		CS_0024_003C_003E8__locals6.list = JPFCMHEDDEJ;
		CS_0024_003C_003E8__locals6.callback = JJKNCOLEFOO;
		KLNNPECEDBL(GIANBBJADPH, Mathf.Max(CS_0024_003C_003E8__locals6.list.Count, 1), (TComponent item, int index) =>
		{
			if (index < CS_0024_003C_003E8__locals6.list.Count)
			{
				item.gameObject.SetActive(value: true);
				CS_0024_003C_003E8__locals6.callback(item, CS_0024_003C_003E8__locals6.list.get_Item(index));
			}
			else
			{
				item.gameObject.SetActive(value: false);
			}
		});
	}

	public static RenderTexture KOLNPNAFANO(this RenderTexture BFLDJKKANKN)
	{
		return KOLNPNAFANO(BFLDJKKANKN, BFLDJKKANKN.depth);
	}

	public static void NGHCOPKNOAO(this string EFBNCCHMFCE, char GBOMNDDCBDD, bool LDIKKALICGJ, out string JCFCHJDBMGL, out string MOEKBCLKNBO)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (ulong)/*Error near IL_0007: Stack underflow*/;
			/*Error near IL_0007: Invalid calli metadata token*/;
		}
		if (/*Error near IL_0023: Stack underflow*/ < ~/*Error near IL_001e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0025: Stack underflow*// (long)/*Error near IL_0024: Stack underflow*/;
		/*Error near IL_0025: Unknown opcode: 0xF6*/;
	}

	public static void FHOHKHLGAMM(this RectTransform GIANBBJADPH, float FGCMPAFPBJP, float KLCPEBDGJAM)
	{
		PNKHBCMAHLG(GIANBBJADPH, FGCMPAFPBJP);
		BACAOAGGCMG(GIANBBJADPH, KLCPEBDGJAM);
	}
}
