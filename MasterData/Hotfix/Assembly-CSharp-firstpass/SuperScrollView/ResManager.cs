using System.Collections.Generic;
using UnityEngine;

namespace SuperScrollView;

public class ResManager : MonoBehaviour
{
	public Sprite[] spriteObjArray;

	private static ResManager BJNGHCLFJAL;

	private string[] DPLNDMAAIAM;

	private Dictionary<string, Sprite> OFOOLBOECNJ = new Dictionary<string, Sprite>();

	public static ResManager GMBACJEEACH
	{
		get
		{
			if (BJNGHCLFJAL == null)
			{
				BJNGHCLFJAL = Object.FindObjectOfType<ResManager>();
			}
			return BJNGHCLFJAL;
		}
	}

	public int AAOIKLNEGNA => spriteObjArray.Length;

	private void MPCNKJNKGOL()
	{
		OFOOLBOECNJ.Clear();
		Sprite[] array = spriteObjArray;
		foreach (Sprite sprite in array)
		{
			OFOOLBOECNJ.set_Item(sprite.name, sprite);
		}
	}

	public string IGOJMIDCBGK(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= spriteObjArray.Length)
		{
			return "";
		}
		return spriteObjArray[JFDBEBMJNEE].name;
	}

	public Sprite MNCHKHJLMIC(string FMEGPAFPPMG)
	{
		Sprite value = null;
		if (OFOOLBOECNJ.TryGetValue(FMEGPAFPPMG, out value))
		{
			return value;
		}
		return null;
	}

	public string IDFABPHHPBN()
	{
		int max = spriteObjArray.Length;
		int num = Random.Range(0, max);
		return spriteObjArray[num].name;
	}

	public Sprite EBPOPEGBOPL(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= spriteObjArray.Length)
		{
			return null;
		}
		return spriteObjArray[JFDBEBMJNEE];
	}

	private void Awake()
	{
		BJNGHCLFJAL = null;
		MPCNKJNKGOL();
	}
}
