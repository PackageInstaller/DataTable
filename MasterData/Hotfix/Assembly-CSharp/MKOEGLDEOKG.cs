using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class MKOEGLDEOKG
{
	public class JJODCOMDPKA
	{
		public Dictionary<int, AnimationState> BJFADKFHDDO;

		public void GCOIBHGFMOC()
		{
			BJFADKFHDDO.Clear();
		}

		public JJODCOMDPKA()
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

	private static bool CPDEAMLCDAL;

	private Dictionary<string, JJODCOMDPKA> KAKDJHEOMII = new Dictionary<string, JJODCOMDPKA>(10);

	private Dictionary<string, RuntimeAnimatorController> NODOJFMIGAJ = new Dictionary<string, RuntimeAnimatorController>(10);

	private HashSet<string> ILEKFKKOMOE = new HashSet<string>();

	public void IAMCKJPAHLL(string ACHIDJKIIDK, int LCHEENAAGGA, GameObject IEELGIJIDAL)
	{
		if (CPDEAMLCDAL)
		{
			CODPONIKPAG(ACHIDJKIIDK, IEELGIJIDAL);
		}
		else
		{
			GAEIINOHIKG(ACHIDJKIIDK, LCHEENAAGGA, IEELGIJIDAL);
		}
	}

	public void DEPNNPANIPE(HashSet<string> JPFCMHEDDEJ)
	{
		foreach (string item in JPFCMHEDDEJ)
		{
			if (!ILEKFKKOMOE.Contains(item))
			{
				ILEKFKKOMOE.Add(item);
			}
		}
	}

	public bool CODPONIKPAG(string LJOKKHADJFE, GameObject IEELGIJIDAL)
	{
		Animator component = IEELGIJIDAL.GetComponent<Animator>();
		if (component == null)
		{
			return false;
		}
		component.cullingMode = AnimatorCullingMode.AlwaysAnimate;
		if (NODOJFMIGAJ.TryGetValue(LJOKKHADJFE, out var value))
		{
			value = NODOJFMIGAJ.get_Item(LJOKKHADJFE);
		}
		else
		{
			value = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(LJOKKHADJFE);
			NODOJFMIGAJ.Add(LJOKKHADJFE, value);
		}
		if (value == null)
		{
			return false;
		}
		component.runtimeAnimatorController = value;
		return true;
	}

	public bool GAEIINOHIKG(string LJOKKHADJFE, int LCHEENAAGGA, GameObject IEELGIJIDAL)
	{
		if (IEELGIJIDAL.GetComponent<Animator>() == null)
		{
			return false;
		}
		return true;
	}

	public void GCOIBHGFMOC()
	{
		foreach (KeyValuePair<string, JJODCOMDPKA> item in KAKDJHEOMII)
		{
			if (!ILEKFKKOMOE.Contains(item.Key))
			{
				item.Value.GCOIBHGFMOC();
			}
		}
		KAKDJHEOMII.Clear();
		foreach (KeyValuePair<string, RuntimeAnimatorController> item2 in NODOJFMIGAJ)
		{
			if (!ILEKFKKOMOE.Contains(item2.Key))
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(item2.Value);
			}
		}
		NODOJFMIGAJ.Clear();
		ILEKFKKOMOE.Clear();
	}
}
