using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

[AddComponentMenu("")]
public class PlayerAvatarMono : MonoBehaviour
{
	private Image JJONDECPJFG;

	private Transform DIPLEAOBNNL;

	private GameObject EEFKNBLLLEN;

	private void OnDestroy()
	{
		GCOIBHGFMOC();
	}

	private void MOPGOCLNGHN()
	{
		if (EEFKNBLLLEN != null)
		{
			Object.Destroy(EEFKNBLLLEN);
			EEFKNBLLLEN = null;
		}
	}

	public void FJBBDMIJJNE(Transform IIHMKDNGOAA)
	{
		DIPLEAOBNNL = IIHMKDNGOAA;
	}

	public void NCNAAOJCCDG()
	{
		if (!(DIPLEAOBNNL != null) || !DIPLEAOBNNL.gameObject.activeSelf)
		{
			return;
		}
		Animator componentInChildren = DIPLEAOBNNL.GetComponentInChildren<Animator>();
		if (componentInChildren != null)
		{
			componentInChildren.enabled = false;
			componentInChildren.enabled = true;
			return;
		}
		Animation componentInChildren2 = DIPLEAOBNNL.GetComponentInChildren<Animation>();
		if (componentInChildren2 != null)
		{
			componentInChildren2.Stop();
			componentInChildren2.Play();
		}
	}

	private void OnValidate()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (8u != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void PLGDDJMHMHL(Image HOLIGFLIEDK)
	{
		JJONDECPJFG = HOLIGFLIEDK;
	}

	private void HOJIHNJFLKI(string PPLJJKBFGDO)
	{
		MOPGOCLNGHN();
		JJONDECPJFG.sprite = APCFNMEIDEM.LACOLGMKKAJ(PPLJJKBFGDO);
		JJONDECPJFG.enabled = true;
	}

	private void FBJIBLAMGLE(string OEGJLBAHNMI, bool POFBEOANFGF = false)
	{
		MOPGOCLNGHN();
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Dynamic/Head/" + OEGJLBAHNMI + ".prefab", MOAEJIFDJCF: false);
		if (gameObject != null)
		{
			EEFKNBLLLEN = Object.Instantiate(gameObject, DIPLEAOBNNL);
			if (POFBEOANFGF)
			{
				EEFKNBLLLEN.transform.SetSiblingIndex(0);
			}
		}
		JJONDECPJFG.enabled = false;
		DIPLEAOBNNL.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public PlayerAvatarMono()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void GCOIBHGFMOC()
	{
		MOPGOCLNGHN();
	}

	public void HKNFIHOKLMN(uint IHCHOJFOAAJ, bool DJCIMKBEJOM, bool POFBEOANFGF = false)
	{
		IJPAGDNBOOA dataById = LKPKEOCIFAI.DEHLHNGNLDD.GetDataById(IHCHOJFOAAJ);
		if (dataById == null)
		{
			return;
		}
		if (DJCIMKBEJOM)
		{
			if (!string.IsNullOrEmpty(dataById.LFBCBGOAGGG))
			{
				FBJIBLAMGLE(dataById.LFBCBGOAGGG, POFBEOANFGF);
			}
			else
			{
				HOJIHNJFLKI(dataById.HKPDAKGPPEF);
			}
		}
		else if (!string.IsNullOrEmpty(dataById.OEHBJHOIKDN))
		{
			FBJIBLAMGLE(dataById.OEHBJHOIKDN, POFBEOANFGF);
		}
		else
		{
			HOJIHNJFLKI(dataById.HJANMMINPGN);
		}
	}
}
