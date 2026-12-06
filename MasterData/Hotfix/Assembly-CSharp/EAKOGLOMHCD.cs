using System.Collections.Generic;
using UnityEngine;

public static class EAKOGLOMHCD
{
	public static readonly Dictionary<int, string> IMBMLDLAJKF = new Dictionary<int, string>
	{
		[0] = "lod0",
		[5] = "lodm0",
		[1] = "lod1"
	};

	public static Renderer[] LCJBGLHEPED(GameObject BKGEDMJNKBB, int CLNHKOKMOEG, bool DEGIKJNDPNE = false)
	{
		if (BKGEDMJNKBB == null)
		{
			return null;
		}
		Renderer[] componentsInChildren = BKGEDMJNKBB.GetComponentsInChildren<Renderer>(DEGIKJNDPNE);
		if (componentsInChildren == null || componentsInChildren.Length == 0)
		{
			return null;
		}
		string text = (IMBMLDLAJKF.TryGetValue(CLNHKOKMOEG, out var value) ? value : "lod1");
		List<Renderer> list = new List<Renderer>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer renderer in array)
		{
			if (!(renderer is ParticleSystemRenderer) && renderer.name.ToLower().Contains("_" + text))
			{
				list.Add(renderer);
			}
		}
		if (list.Count > 0)
		{
			return list.ToArray();
		}
		array = componentsInChildren;
		foreach (Renderer renderer2 in array)
		{
			if (!(renderer2 is ParticleSystemRenderer))
			{
				list.Add(renderer2);
			}
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return list.ToArray();
	}

	public static Renderer[] LCBAMOHIPHC(GameObject BKGEDMJNKBB, bool DEGIKJNDPNE = false)
	{
		Renderer[] array = LCJBGLHEPED(BKGEDMJNKBB, 1, DEGIKJNDPNE);
		if (array != null && array.Length != 0)
		{
			return array;
		}
		return LCJBGLHEPED(BKGEDMJNKBB, 0, DEGIKJNDPNE);
	}
}
