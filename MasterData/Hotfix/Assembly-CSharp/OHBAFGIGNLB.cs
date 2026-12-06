using UnityEngine;
using UnityEngine.UI;

public class OHBAFGIGNLB
{
	private GameObject FAICMKACIFL;

	private string MOLMKCBPIAH;

	public Text NGKDJOAJPGD;

	public Transform EFMPNLKMCFM;

	public GameObject JAPPIIICDBC
	{
		get
		{
			return FAICMKACIFL;
		}
		set
		{
			FAICMKACIFL = value;
			EFMPNLKMCFM = FAICMKACIFL.transform;
		}
	}

	public OHBAFGIGNLB()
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

	public virtual void FNFDGLDALPL(GameObject PJIBLJBPEAO)
	{
	}

	public virtual void MHCBHMHCEJC(string LOFOELMBDBM)
	{
		MOLMKCBPIAH = LOFOELMBDBM;
		NGKDJOAJPGD.text = MOLMKCBPIAH;
	}

	public virtual void LPGHBBNLIFA(string LOFOELMBDBM = "yooo")
	{
		NGKDJOAJPGD = EFMPNLKMCFM.Find("Text").GetComponent<Text>();
		NGKDJOAJPGD.text = LOFOELMBDBM;
		EventTriggerListener.GMBACJEEACH(JAPPIIICDBC).onClick = FNFDGLDALPL;
	}
}
