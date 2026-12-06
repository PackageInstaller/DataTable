using System;
using System.Collections.Generic;
using System.IO;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Text;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class FAIELLLBKDO
{
	public static Sequence OABHLFCLLAJ(this Sequence ILNNHDBMNMF, float FIKGBNBAOAI, TweenCallback JJKNCOLEFOO)
	{
		return ILNNHDBMNMF.AppendInterval(FIKGBNBAOAI).AppendCallback(JJKNCOLEFOO);
	}

	public static string LHOCNIJLPOF(this Transform NLNGAMAOCKO)
	{
		List<Transform> list = new List<Transform>();
		Transform transform = NLNGAMAOCKO;
		list.Add(transform);
		while ((bool)transform.parent)
		{
			transform = transform.parent;
			list.Add(transform);
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(list.get_Item(list.Count - 1).name);
		for (int num = list.Count - 2; num >= 0; num--)
		{
			stringBuilder.Append("/" + list.get_Item(num).name);
		}
		return stringBuilder.ToString();
	}

	public static void CJGJJGGNJGO(List<GameObject> KMJFHKHIHJC)
	{
		if (KMJFHKHIHJC == null)
		{
			KMJFHKHIHJC = new List<GameObject>();
		}
		else
		{
			KMJFHKHIHJC.Clear();
		}
		List<GameObject> list = new List<GameObject>();
		for (int i = 0; i < SceneManager.sceneCount; i++)
		{
			SceneManager.GetSceneAt(i).GetRootGameObjects(list);
			KMJFHKHIHJC.AddRange(list);
		}
	}

	public static void IIGCHJNGLNL<T>(this MonoBehaviour COAFHLEADCK, List<T> KMJFHKHIHJC, bool DEGIKJNDPNE = false) where T : Component
	{
		if (KMJFHKHIHJC == null)
		{
			KMJFHKHIHJC = new List<T>();
		}
		else
		{
			KMJFHKHIHJC.Clear();
		}
		for (int i = 0; i < COAFHLEADCK.transform.childCount; i++)
		{
			Transform child = COAFHLEADCK.transform.GetChild(i);
			T component = child.GetComponent<T>();
			if ((bool)component)
			{
				if (child.gameObject.activeSelf)
				{
					KMJFHKHIHJC.Add(component);
				}
				else if (DEGIKJNDPNE)
				{
					KMJFHKHIHJC.Add(component);
				}
			}
		}
	}

	public static void BIGIHOBPKKB<T>(this T[] GNCIPBELLEF, Action<T, int> EKKHGACDHMG)
	{
		for (int i = 0; i < GNCIPBELLEF.Length; i++)
		{
			EKKHGACDHMG(GNCIPBELLEF[i], i);
		}
	}

	public static bool FMKJDFDOHKD<T>(this Enum IMBDBDFDNLH, bool MBOHGOADELN = false) where T : Attribute
	{
		return IMBDBDFDNLH.FMKJDFDOHKD(typeof(T), MBOHGOADELN);
	}

	public static void LKHIKGMFABJ<T>(List<T> KMJFHKHIHJC) where T : Component
	{
		if (KMJFHKHIHJC == null)
		{
			KMJFHKHIHJC = new List<T>();
		}
		else
		{
			KMJFHKHIHJC.Clear();
		}
		List<T> list = new List<T>();
		GameObject[] rootGameObjects = SceneManager.GetActiveScene().GetRootGameObjects();
		for (int i = 0; i < rootGameObjects.Length; i++)
		{
			rootGameObjects[i].transform.GetComponentsInChildren(includeInactive: true, list);
			KMJFHKHIHJC.AddRange(list);
		}
	}

	public static Attribute OIGNNCKGEFP(this Enum IMBDBDFDNLH, Type PAPJDGEPNMB, bool MBOHGOADELN = false)
	{
		FieldInfo field = IMBDBDFDNLH.GetType().GetField(IMBDBDFDNLH.ToString());
		if (field == null)
		{
			return null;
		}
		return field.GetCustomAttribute(PAPJDGEPNMB, MBOHGOADELN);
	}

	public static T AAHLMJMJLOG<T>(this object IEELGIJIDAL) where T : class
	{
		return IEELGIJIDAL as T;
	}

	public static bool IFJABGMAMOB(this int[] GNCIPBELLEF, int IMBDBDFDNLH)
	{
		for (int i = 0; i < GNCIPBELLEF.Length; i++)
		{
			if (GNCIPBELLEF[i] == IMBDBDFDNLH)
			{
				return true;
			}
		}
		return false;
	}

	public static void BIGIHOBPKKB<T>(this List<T> GNCIPBELLEF, Action<T, int> EKKHGACDHMG)
	{
		for (int i = 0; i < GNCIPBELLEF.Count; i++)
		{
			EKKHGACDHMG(GNCIPBELLEF.get_Item(i), i);
		}
	}

	public static void BNHJCDDHAEM(this GameObject BPNAMLNEDMJ)
	{
		BPNAMLNEDMJ.SetActive(!BPNAMLNEDMJ.activeSelf);
	}

	public static string FNFKPAHJILJ(this Color DEMILDDLMBN)
	{
		return string.Format("#{0}{1}{2}{3}", ((int)(DEMILDDLMBN.r * 255f)).ToString("x2"), ((int)(DEMILDDLMBN.g * 255f)).ToString("x2"), ((int)(DEMILDDLMBN.b * 255f)).ToString("x2"), ((int)(DEMILDDLMBN.a * 255f)).ToString("x2"));
	}

	public static T NAILPCEGCMC<T>(this MonoBehaviour COAFHLEADCK, string LOFOELMBDBM) where T : Component
	{
		Transform transform = COAFHLEADCK.transform.Find(LOFOELMBDBM);
		if (transform == null)
		{
			return null;
		}
		return transform.GetComponent<T>();
	}

	public static bool FMKJDFDOHKD(this Enum IMBDBDFDNLH, Type PAPJDGEPNMB, bool MBOHGOADELN = false)
	{
		FieldInfo field = IMBDBDFDNLH.GetType().GetField(IMBDBDFDNLH.ToString());
		if (field == null)
		{
			return false;
		}
		if (field.GetCustomAttribute(PAPJDGEPNMB, MBOHGOADELN) != null)
		{
			return true;
		}
		return false;
	}

	public static TOutput[] LFLFKMHBCEG<TOutput, TInput>(this TInput[] GNCIPBELLEF) where TOutput : class where TInput : class
	{
		if (GNCIPBELLEF == null)
		{
			return null;
		}
		TOutput[] array = new TOutput[GNCIPBELLEF.Length];
		for (int i = 0; i < GNCIPBELLEF.Length; i++)
		{
			array[i] = GNCIPBELLEF[i] as TOutput;
		}
		return array;
	}

	public static void EOKOHGMAPGK(this GameObject LLJMDMEOLKJ, int MOOIAKONNFG)
	{
		Transform[] componentsInChildren = LLJMDMEOLKJ.GetComponentsInChildren<Transform>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.layer = MOOIAKONNFG;
		}
	}

	public static T OIGNNCKGEFP<T>(this Enum IMBDBDFDNLH, bool MBOHGOADELN = false) where T : Attribute
	{
		return IMBDBDFDNLH.OIGNNCKGEFP(typeof(T), MBOHGOADELN) as T;
	}

	public static T NAILPCEGCMC<T>(this GameObject BPNAMLNEDMJ, string LOFOELMBDBM) where T : Component
	{
		Transform transform = BPNAMLNEDMJ.transform.Find(LOFOELMBDBM);
		if (transform == null)
		{
			return null;
		}
		return transform.GetComponent<T>();
	}

	public static void IIGCHJNGLNL<T>(this GameObject BPNAMLNEDMJ, List<T> KMJFHKHIHJC, bool DEGIKJNDPNE = false) where T : Component
	{
		if (KMJFHKHIHJC == null)
		{
			KMJFHKHIHJC = new List<T>();
		}
		else
		{
			KMJFHKHIHJC.Clear();
		}
		for (int i = 0; i < BPNAMLNEDMJ.transform.childCount; i++)
		{
			Transform child = BPNAMLNEDMJ.transform.GetChild(i);
			T component = child.GetComponent<T>();
			if ((bool)component)
			{
				if (child.gameObject.activeSelf)
				{
					KMJFHKHIHJC.Add(component);
				}
				else if (DEGIKJNDPNE)
				{
					KMJFHKHIHJC.Add(component);
				}
			}
		}
	}

	public static Sprite HLBHOANMMLK(string LJOKKHADJFE)
	{
		if (!File.Exists(LJOKKHADJFE))
		{
			return null;
		}
		FileStream fileStream = new FileStream(LJOKKHADJFE, FileMode.Open, FileAccess.Read);
		byte[] array = new byte[fileStream.Length];
		fileStream.Read(array, 0, (int)fileStream.Length);
		Texture2D texture2D = new Texture2D(80, 80);
		texture2D.LoadImage(array);
		Sprite result = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), new Vector2(0f, 0f));
		fileStream.Close();
		return result;
	}

	public static string NOODJFECGAF(this Enum IMBDBDFDNLH, bool MBOHGOADELN = false)
	{
		FieldInfo field = IMBDBDFDNLH.GetType().GetField(IMBDBDFDNLH.ToString());
		if (field == null)
		{
			return IMBDBDFDNLH.ToString();
		}
		MLCEFLONEOP customAttribute = field.GetCustomAttribute<MLCEFLONEOP>(MBOHGOADELN);
		if (customAttribute != null)
		{
			return customAttribute.OMKJGIGGBIF;
		}
		return IMBDBDFDNLH.ToString();
	}

	public static GameObject KHGLCHMCNDC(this Transform NLNGAMAOCKO, string LOFOELMBDBM)
	{
		GameObject result = null;
		if ((bool)NLNGAMAOCKO.parent)
		{
			Transform transform = NLNGAMAOCKO.parent.Find(LOFOELMBDBM);
			result = (transform ? transform.gameObject : null);
		}
		else
		{
			GameObject[] rootGameObjects = SceneManager.GetActiveScene().GetRootGameObjects();
			foreach (GameObject gameObject in rootGameObjects)
			{
				if (gameObject.name == LOFOELMBDBM)
				{
					result = gameObject;
					break;
				}
			}
		}
		return result;
	}

	public static RectTransform AJCPPGBMDJO(this MonoBehaviour COAFHLEADCK)
	{
		return COAFHLEADCK.GetComponent<RectTransform>();
	}

	public static RectTransform AJCPPGBMDJO(this GameObject BPNAMLNEDMJ)
	{
		//IL_0003: Invalid comparison between Unknown and Obj
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((object)/*Error near IL_0005: Stack underflow*/ != BPNAMLNEDMJ)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: ldloca 26 (out-of-bounds)*/;
		/*Error: End of method reached without returning.*/;
	}

	public static void OENCDFIBGFH(this GameObject LLJMDMEOLKJ, bool OMIMJDPMLCJ)
	{
		Collider[] componentsInChildren = LLJMDMEOLKJ.GetComponentsInChildren<Collider>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = OMIMJDPMLCJ;
		}
	}

	public static string JOBHCKPJMJI()
	{
		try
		{
			NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			for (int i = 0; i < allNetworkInterfaces.Length; i++)
			{
				string text = allNetworkInterfaces[i].GetPhysicalAddress().ToString();
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	public static GameObject KHGLCHMCNDC(this GameObject BPNAMLNEDMJ, string LOFOELMBDBM)
	{
		GameObject result = null;
		if ((bool)BPNAMLNEDMJ.transform.parent)
		{
			Transform transform = BPNAMLNEDMJ.transform.parent.Find(LOFOELMBDBM);
			result = (transform ? transform.gameObject : null);
		}
		else
		{
			GameObject[] rootGameObjects = SceneManager.GetActiveScene().GetRootGameObjects();
			foreach (GameObject gameObject in rootGameObjects)
			{
				if (gameObject.name == LOFOELMBDBM)
				{
					result = gameObject;
					break;
				}
			}
		}
		return result;
	}

	public static void JLPOBFJCJMC<T>(this List<T> GNCIPBELLEF)
	{
		int num = 0;
		for (int i = 0; i < GNCIPBELLEF.Count; i++)
		{
			num = UnityEngine.Random.Range(0, GNCIPBELLEF.Count);
			if (num != i)
			{
				T value = GNCIPBELLEF.get_Item(i);
				GNCIPBELLEF.set_Item(i, GNCIPBELLEF.get_Item(num));
				GNCIPBELLEF.set_Item(num, value);
			}
		}
	}

	public static string HOFAACLJAFF(this DateTime LMPKNNDBFFF)
	{
		return LMPKNNDBFFF.ToString("yyyy/MM/dd HH:mm:ss");
	}

	public static GameObject LMJLCJPLEBA(this MonoBehaviour COAFHLEADCK, string LOFOELMBDBM)
	{
		Transform transform = COAFHLEADCK.transform.Find(LOFOELMBDBM);
		if (transform == null)
		{
			return null;
		}
		return transform.gameObject;
	}

	public static GameObject KHGLCHMCNDC(this MonoBehaviour COAFHLEADCK, string LOFOELMBDBM)
	{
		GameObject result = null;
		if ((bool)COAFHLEADCK.transform.parent)
		{
			Transform transform = COAFHLEADCK.transform.parent.Find(LOFOELMBDBM);
			result = (transform ? transform.gameObject : null);
		}
		else
		{
			GameObject[] rootGameObjects = SceneManager.GetActiveScene().GetRootGameObjects();
			foreach (GameObject gameObject in rootGameObjects)
			{
				if (gameObject.name == LOFOELMBDBM)
				{
					result = gameObject;
					break;
				}
			}
		}
		return result;
	}

	public static void IIGCHJNGLNL<T>(this Transform NLNGAMAOCKO, List<T> KMJFHKHIHJC, bool DEGIKJNDPNE = false) where T : Component
	{
		if (KMJFHKHIHJC == null)
		{
			KMJFHKHIHJC = new List<T>();
		}
		else
		{
			KMJFHKHIHJC.Clear();
		}
		for (int i = 0; i < NLNGAMAOCKO.childCount; i++)
		{
			Transform child = NLNGAMAOCKO.GetChild(i);
			T component = child.GetComponent<T>();
			if ((bool)component)
			{
				if (child.gameObject.activeSelf)
				{
					KMJFHKHIHJC.Add(component);
				}
				else if (DEGIKJNDPNE)
				{
					KMJFHKHIHJC.Add(component);
				}
			}
		}
	}

	public static GameObject LMJLCJPLEBA(this GameObject BPNAMLNEDMJ, string LOFOELMBDBM)
	{
		Transform transform = BPNAMLNEDMJ.transform.Find(LOFOELMBDBM);
		if (transform == null)
		{
			return null;
		}
		return transform.gameObject;
	}

	public static RectTransform AJCPPGBMDJO(this Transform NLNGAMAOCKO)
	{
		return NLNGAMAOCKO.GetComponent<RectTransform>();
	}

	public static void JLPOBFJCJMC<T>(this T[] GNCIPBELLEF)
	{
		int num = 0;
		for (int i = 0; i < GNCIPBELLEF.Length; i++)
		{
			num = UnityEngine.Random.Range(0, GNCIPBELLEF.Length);
			if (num != i)
			{
				T val = GNCIPBELLEF[i];
				GNCIPBELLEF[i] = GNCIPBELLEF[num];
				GNCIPBELLEF[num] = val;
			}
		}
	}

	public static Sequence OABHLFCLLAJ(this Sequence ILNNHDBMNMF, TweenCallback JJKNCOLEFOO, float FIKGBNBAOAI)
	{
		return ILNNHDBMNMF.AppendCallback(JJKNCOLEFOO).AppendInterval(FIKGBNBAOAI);
	}

	public static T NAILPCEGCMC<T>(this Transform NLNGAMAOCKO, string LOFOELMBDBM) where T : Component
	{
		Transform transform = NLNGAMAOCKO.Find(LOFOELMBDBM);
		if (transform == null)
		{
			return null;
		}
		return transform.GetComponent<T>();
	}

	public static bool IFJABGMAMOB(this string[] GNCIPBELLEF, string IMBDBDFDNLH)
	{
		for (int i = 0; i < GNCIPBELLEF.Length; i++)
		{
			if (GNCIPBELLEF[i] == IMBDBDFDNLH)
			{
				return true;
			}
		}
		return false;
	}

	public static Tweener LICLCBDAFKA(this Text IEELGIJIDAL, string GMOBBPEAJFL, float MKLGCENPBKL)
	{
		IEELGIJIDAL.text = "";
		return IEELGIJIDAL.DOText(GMOBBPEAJFL, MKLGCENPBKL);
	}

	public static GameObject LMJLCJPLEBA(this Transform NLNGAMAOCKO, string LOFOELMBDBM)
	{
		Transform transform = NLNGAMAOCKO.Find(LOFOELMBDBM);
		if (transform == null)
		{
			return null;
		}
		return transform.gameObject;
	}

	public static List<TOutput> LFLFKMHBCEG<TOutput, TInput>(this List<TInput> GNCIPBELLEF) where TOutput : class where TInput : class
	{
		if (GNCIPBELLEF == null)
		{
			return null;
		}
		List<TOutput> list = new List<TOutput>();
		for (int i = 0; i < GNCIPBELLEF.Count; i++)
		{
			list.Add(GNCIPBELLEF.get_Item(i) as TOutput);
		}
		return list;
	}
}
