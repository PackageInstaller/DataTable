using System.Text;
using UnityEngine;

public static class INEMMMDIKIL
{
	private static StringBuilder KGLMPLILFFD = new StringBuilder();

	public static void CDGBJPIFIIN(GameObject PBIOFMJENIH, GameObject BHNHDJKABDL, bool ENBLEAFGONC = true)
	{
		if (!(PBIOFMJENIH == null) && !(BHNHDJKABDL == null))
		{
			PBIOFMJENIH.transform.SetParent(BHNHDJKABDL.transform);
			PBIOFMJENIH.SetActive(ENBLEAFGONC);
		}
	}

	public static GameObject JICBBPKPFFC(GameObject IIHMKDNGOAA, string LOFOELMBDBM)
	{
		if (IIHMKDNGOAA == null)
		{
			return null;
		}
		Transform transform = IIHMKDNGOAA.transform.Find(LOFOELMBDBM);
		if (transform != null)
		{
			return transform.gameObject;
		}
		return null;
	}

	public static T DGNOIAMIIEE<T>(GameObject PJIBLJBPEAO) where T : Component
	{
		if (PJIBLJBPEAO == null)
		{
			return null;
		}
		T val = PJIBLJBPEAO.GetComponent<T>();
		if (val == null)
		{
			val = PJIBLJBPEAO.AddComponent<T>();
		}
		return val;
	}

	public static string BFFGAPIMEGG(this Transform BPNAMLNEDMJ)
	{
		KGLMPLILFFD.Clear();
		Transform transform = BPNAMLNEDMJ;
		while (transform != null)
		{
			KGLMPLILFFD.Insert(0, transform.name + "/");
			transform = transform.parent;
		}
		KGLMPLILFFD.Length--;
		return KGLMPLILFFD.ToString();
	}

	public static void BGEOHDGJPOC(GameObject PJIBLJBPEAO, bool KOIOGLNOFPH = false)
	{
		if ((bool)PJIBLJBPEAO)
		{
			if (KOIOGLNOFPH)
			{
				Object.DestroyImmediate(PJIBLJBPEAO);
			}
			else
			{
				Object.Destroy(PJIBLJBPEAO);
			}
			PJIBLJBPEAO = null;
		}
	}

	public static GameObject JOJECJKDEOF(string LOFOELMBDBM)
	{
		GameObject gameObject = new GameObject();
		gameObject.name = LOFOELMBDBM;
		gameObject.transform.position = Vector3.zero;
		gameObject.transform.rotation = Quaternion.identity;
		gameObject.transform.localScale = Vector3.one;
		return gameObject;
	}

	public static void IBHLNCGFODE(Transform GIANBBJADPH, int MOOIAKONNFG)
	{
		GIANBBJADPH.gameObject.layer = MOOIAKONNFG;
		for (int i = 0; i < GIANBBJADPH.childCount; i++)
		{
			Transform child = GIANBBJADPH.GetChild(i);
			child.gameObject.layer = MOOIAKONNFG;
			IBHLNCGFODE(child, MOOIAKONNFG);
		}
	}

	public static string DKGODJFHGNL(this GameObject BPNAMLNEDMJ)
	{
		return BPNAMLNEDMJ.transform.BFFGAPIMEGG();
	}

	public static GameObject JOJECJKDEOF(GameObject NMMILDIJDLE, string LOFOELMBDBM)
	{
		GameObject gameObject = JOJECJKDEOF(LOFOELMBDBM);
		CDGBJPIFIIN(gameObject, NMMILDIJDLE);
		return gameObject;
	}
}
