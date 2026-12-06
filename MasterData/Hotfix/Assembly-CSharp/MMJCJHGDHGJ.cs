using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;

public static class MMJCJHGDHGJ
{
	[CompilerGenerated]
	private sealed class LMJFCCKFIFA
	{
		public Action callBack;

		internal void FGPKIPKCOEP(object o)
		{
			callBack?.Invoke();
		}

		public LMJFCCKFIFA()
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

	private static List<Transform> NOCEDKOBHMD = new List<Transform>(16);

	private static StringBuilder AKOADFODKHH = new StringBuilder();

	public static Transform MPEOMEALCON(this Transform NMMILDIJDLE, string LOFOELMBDBM)
	{
		Transform transform = NMMILDIJDLE.Find(LOFOELMBDBM);
		if (transform == null)
		{
			transform = new GameObject(LOFOELMBDBM).transform;
			transform.SetParent(NMMILDIJDLE, worldPositionStays: false);
		}
		return transform;
	}

	public static Transform CEIBIMPNLPJ(Transform NMMILDIJDLE, string LOFOELMBDBM)
	{
		for (int i = 0; i < NMMILDIJDLE.childCount; i++)
		{
			Transform child = NMMILDIJDLE.GetChild(i);
			if (child.name == LOFOELMBDBM)
			{
				return child;
			}
			Transform transform = CEIBIMPNLPJ(child, LOFOELMBDBM);
			if (null != transform)
			{
				return transform;
			}
		}
		return null;
	}

	public static Transform ILEHEJEGAGD(Transform CKDIAPGMONF, Transform BDFBCELEFLO, Transform IIFNEBFEMAN, bool LHKPMLBIDDC = true)
	{
		if (IIFNEBFEMAN == BDFBCELEFLO)
		{
			return CKDIAPGMONF;
		}
		string text = EAHJEPCJOJJ(BDFBCELEFLO, IIFNEBFEMAN);
		if (string.IsNullOrEmpty(text))
		{
			LoggerHelper.Error("TransformUtils.FindRelative Error path is Empty");
			return CKDIAPGMONF;
		}
		Transform transform = CKDIAPGMONF.Find(text);
		if ((transform == null) & LHKPMLBIDDC)
		{
			LoggerHelper.Error($"在目标节点{CKDIAPGMONF}下没有找到指定路径的节点{text} 走程序创建，");
			transform = GIOPOBKJCDA(CKDIAPGMONF, text);
		}
		return transform;
	}

	public static AJKNCHEJGEA OGPIICAKBGP(Transform IIHMKDNGOAA, Action LBMGENDDBAI)
	{
		LMJFCCKFIFA CS_0024_003C_003E8__locals3 = new LMJFCCKFIFA();
		CS_0024_003C_003E8__locals3.callBack = LBMGENDDBAI;
		AJKNCHEJGEA result = null;
		AniTime[] componentsInChildren = IIHMKDNGOAA.GetComponentsInChildren<AniTime>();
		Animator[] componentsInChildren2 = IIHMKDNGOAA.GetComponentsInChildren<Animator>();
		if (componentsInChildren == null || componentsInChildren.Length == 0)
		{
			CS_0024_003C_003E8__locals3.callBack?.Invoke();
		}
		else
		{
			float num = 0f;
			AniTime[] array = componentsInChildren;
			foreach (AniTime aniTime in array)
			{
				num = ((num < aniTime.m_FadeOutTime) ? aniTime.m_FadeOutTime : num);
			}
			result = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num, (object o) =>
			{
				CS_0024_003C_003E8__locals3.callBack?.Invoke();
			});
		}
		Animator[] array2 = componentsInChildren2;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].SetTrigger("FadeOut");
		}
		return result;
	}

	public static bool EJNPKDAADCL(Vector3 PLBJLNMMDCI)
	{
		Camera main = Camera.main;
		if (null == main)
		{
			return false;
		}
		Vector3 vector = main.WorldToViewportPoint(PLBJLNMMDCI);
		if (vector.x >= 0f && vector.y >= 0f && vector.x <= 1f)
		{
			return vector.y <= 1f;
		}
		return false;
	}

	public static Transform GIOPOBKJCDA(Transform NMMILDIJDLE, string LJOKKHADJFE)
	{
		Transform transform = NMMILDIJDLE.Find(LJOKKHADJFE);
		if (transform != null)
		{
			return transform;
		}
		Transform transform2 = NMMILDIJDLE;
		int num = 0;
		int length = LJOKKHADJFE.Length;
		for (int i = 0; i <= length; i++)
		{
			if (i != length && LJOKKHADJFE.get_Chars(i) != '/')
			{
				continue;
			}
			if (i > num)
			{
				string text = LJOKKHADJFE.Substring(num, i - num);
				Transform transform3 = transform2.Find(text);
				if (transform3 == null)
				{
					transform3 = new GameObject(text).transform;
					transform3.SetParent(transform2);
					transform3.localPosition = Vector3.zero;
					transform3.localRotation = Quaternion.identity;
					transform3.localScale = Vector3.one;
				}
				transform2 = transform3;
			}
			num = i + 1;
		}
		return transform2;
	}

	public static void DJFKHFOGNND(Transform OFMMBJAKPIN, bool JLDANEKNAAH)
	{
		if (!(null == OFMMBJAKPIN))
		{
			OFMMBJAKPIN.localScale = (JLDANEKNAAH ? Vector3.one : Vector3.zero);
		}
	}

	public static void JJJAFOLKLBG(Transform IIHMKDNGOAA, float NCAKKBGLALN = 1f)
	{
		CanvasGroup[] componentsInChildren = IIHMKDNGOAA.GetComponentsInChildren<CanvasGroup>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].alpha = NCAKKBGLALN;
		}
	}

	public static bool EJNPKDAADCL(float ONGOCIIFDHH, float JCAIANEHFOD, float BEDDOOOLFAG)
	{
		Camera main = Camera.main;
		if (null == main)
		{
			return false;
		}
		Vector3 vector = main.WorldToViewportPoint(new Vector3(ONGOCIIFDHH, JCAIANEHFOD, BEDDOOOLFAG));
		if (vector.x >= 0f && vector.y >= 0f && vector.x <= 1f)
		{
			return vector.y <= 1f;
		}
		return false;
	}

	public static string EAHJEPCJOJJ(Transform IIHMKDNGOAA, Transform IIFNEBFEMAN)
	{
		if (!IIFNEBFEMAN)
		{
			LoggerHelper.Error("GetRelativePath Target = " + KBEBLHEANKM.DKGODJFHGNL(null, IIHMKDNGOAA) + " Target = " + KBEBLHEANKM.DKGODJFHGNL(null, IIFNEBFEMAN) + " Error");
			return string.Empty;
		}
		NOCEDKOBHMD.Clear();
		NOCEDKOBHMD.Add(IIFNEBFEMAN);
		while (IIFNEBFEMAN.parent != null && IIFNEBFEMAN.parent != IIHMKDNGOAA)
		{
			IIFNEBFEMAN = IIFNEBFEMAN.parent;
			NOCEDKOBHMD.Add(IIFNEBFEMAN);
		}
		AKOADFODKHH.Clear();
		AKOADFODKHH.Append(NOCEDKOBHMD.get_Item(NOCEDKOBHMD.Count - 1).gameObject.name);
		for (int num = NOCEDKOBHMD.Count - 2; num >= 0; num--)
		{
			AKOADFODKHH.Append("/");
			AKOADFODKHH.Append(NOCEDKOBHMD.get_Item(num).gameObject.name);
		}
		return AKOADFODKHH.ToString();
	}

	public static void DGGKOILCEBJ(this Graphic GMJCMGJNLKM, float NCAKKBGLALN)
	{
		Color color = GMJCMGJNLKM.color;
		color.a = NCAKKBGLALN;
		GMJCMGJNLKM.color = color;
	}

	public static Transform BIOGPANOLBM(Transform CKDIAPGMONF, Transform BDFBCELEFLO, Transform IIFNEBFEMAN, bool LHKPMLBIDDC = true)
	{
		if (IIFNEBFEMAN == BDFBCELEFLO)
		{
			return CKDIAPGMONF;
		}
		string text = EAHJEPCJOJJ(BDFBCELEFLO, IIFNEBFEMAN);
		if (string.IsNullOrEmpty(text))
		{
			LoggerHelper.Error("TransformUtils.FindRelative Error path is Empty");
			return CKDIAPGMONF;
		}
		Transform transform = CKDIAPGMONF.Find(text);
		if ((transform == null) & LHKPMLBIDDC)
		{
			LoggerHelper.Error($"在目标节点{CKDIAPGMONF}下没有找到指定路径的节点{text}");
		}
		return transform;
	}

	public static bool FJLJHJKBIBM(Transform NMMILDIJDLE, string AHEIGFLMOBP)
	{
		for (int i = 0; i < NMMILDIJDLE.childCount; i++)
		{
			if (NMMILDIJDLE.GetChild(i).name.Equals(AHEIGFLMOBP))
			{
				return true;
			}
		}
		return false;
	}

	public static Vector3 CACCMFGNHCK(this Vector3 PDHLMMLEFML, float JNMGEKPDOCF)
	{
		PDHLMMLEFML = new Vector3(PDHLMMLEFML.x, JNMGEKPDOCF, PDHLMMLEFML.z);
		return PDHLMMLEFML;
	}

	public static void CFNPGNKOOJG(Transform IIHMKDNGOAA, bool MHOIELAMDBN = false)
	{
		if (IIHMKDNGOAA == null)
		{
			return;
		}
		for (int num = IIHMKDNGOAA.transform.childCount - 1; num >= 0; num--)
		{
			if (MHOIELAMDBN)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IIHMKDNGOAA.transform.GetChild(num).gameObject);
			}
			else
			{
				UnityEngine.Object.Destroy(IIHMKDNGOAA.transform.GetChild(num).gameObject);
			}
		}
	}

	public static Vector3 NPJBGKIHKBB(this Vector3 PDHLMMLEFML, float DMDHHKAKIGL)
	{
		PDHLMMLEFML = new Vector3(PDHLMMLEFML.x, PDHLMMLEFML.y, DMDHHKAKIGL);
		return PDHLMMLEFML;
	}

	public static Transform ELKJBCBJPNG(Transform IIHMKDNGOAA, string AHEIGFLMOBP)
	{
		if (IIHMKDNGOAA == null)
		{
			return null;
		}
		Transform transform = null;
		transform = IIHMKDNGOAA.Find(AHEIGFLMOBP);
		if (transform == null)
		{
			foreach (Transform item in IIHMKDNGOAA)
			{
				transform = ELKJBCBJPNG(item, AHEIGFLMOBP);
				if (transform != null)
				{
					return transform;
				}
			}
		}
		return transform;
	}

	public static Vector3 KCLNMEODEMN(this Vector3 PDHLMMLEFML, float MDLJCPCEJCM)
	{
		PDHLMMLEFML = new Vector3(MDLJCPCEJCM, PDHLMMLEFML.y, PDHLMMLEFML.z);
		return PDHLMMLEFML;
	}
}
