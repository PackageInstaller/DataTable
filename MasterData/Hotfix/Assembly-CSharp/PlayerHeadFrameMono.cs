using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

[AddComponentMenu("")]
public class PlayerHeadFrameMono : MonoBehaviour
{
	private Image HGBKFHBENLP;

	private Transform BOLJMEOPDMG;

	private GameObject EJNAJDJLBKL;

	public void GCOIBHGFMOC()
	{
		AFFCGEIAHBA();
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

	private void KDKPBGNHJLG(string PPLJJKBFGDO)
	{
		AFFCGEIAHBA();
		HGBKFHBENLP.sprite = APCFNMEIDEM.LDIPKKEMAFC(PPLJJKBFGDO);
		HGBKFHBENLP.enabled = true;
	}

	public void LPIAEEAFBBO(uint IHCHOJFOAAJ)
	{
		ILEOMOLBNLL dataById = LKPKEOCIFAI.IGOODPMMKDI.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true);
		if (dataById != null)
		{
			if (!string.IsNullOrEmpty(dataById.OEHBJHOIKDN))
			{
				KKFDFKCJMBM(dataById.OEHBJHOIKDN);
			}
			else
			{
				KDKPBGNHJLG(dataById.HJANMMINPGN);
			}
		}
	}

	private void OnDestroy()
	{
		GCOIBHGFMOC();
	}

	public void NFMEMIBPGMG(Image HOLIGFLIEDK)
	{
		HGBKFHBENLP = HOLIGFLIEDK;
	}

	public PlayerHeadFrameMono()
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

	private void AFFCGEIAHBA()
	{
		if (EJNAJDJLBKL != null)
		{
			Object.Destroy(EJNAJDJLBKL);
			EJNAJDJLBKL = null;
		}
	}

	public void NCNAAOJCCDG()
	{
		if (!(BOLJMEOPDMG != null) || !BOLJMEOPDMG.gameObject.activeSelf)
		{
			return;
		}
		Animator componentInChildren = BOLJMEOPDMG.GetComponentInChildren<Animator>();
		if (componentInChildren != null)
		{
			componentInChildren.enabled = false;
			componentInChildren.enabled = true;
			return;
		}
		Animation componentInChildren2 = BOLJMEOPDMG.GetComponentInChildren<Animation>();
		if (componentInChildren2 != null)
		{
			componentInChildren2.Stop();
			componentInChildren2.Play();
		}
	}

	private void KKFDFKCJMBM(string OEGJLBAHNMI)
	{
		AFFCGEIAHBA();
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Dynamic/HeadFrame/" + OEGJLBAHNMI + ".prefab", MOAEJIFDJCF: false);
		if (gameObject != null)
		{
			EJNAJDJLBKL = Object.Instantiate(gameObject, BOLJMEOPDMG);
		}
		HGBKFHBENLP.enabled = false;
		BOLJMEOPDMG.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void BBACKLOIMLF(Transform IIHMKDNGOAA)
	{
		BOLJMEOPDMG = IIHMKDNGOAA;
	}
}
