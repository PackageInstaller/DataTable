using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VirtualListExDemo : MonoBehaviour
{
	public class DLEOLKDCKFP
	{
		public bool JGOFOKFGDKI;

		public int JFDBEBMJNEE;

		public DLEOLKDCKFP()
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

	public class DMFGAFDBGLN
	{
		private Image PELDEDIPLNI;

		private Text BFDBOIFOODE;

		private DLEOLKDCKFP PCCOADKMDPB;

		private Action<DLEOLKDCKFP> PMMLMLDAFPC;

		private void OJEECEJIDFF()
		{
			PMMLMLDAFPC(PCCOADKMDPB);
		}

		public void PKBKGFGNFBL(DLEOLKDCKFP DMLAAAJAFLL)
		{
			PCCOADKMDPB = DMLAAAJAFLL;
			BFDBOIFOODE.text = DMLAAAJAFLL.JFDBEBMJNEE.ToString();
			PELDEDIPLNI.color = (DMLAAAJAFLL.JGOFOKFGDKI ? Color.black : Color.white);
		}

		public DMFGAFDBGLN(GameObject BPNAMLNEDMJ, Action<DLEOLKDCKFP> FAPMMFAGJFE)
		{
			PMMLMLDAFPC = FAPMMFAGJFE;
			PELDEDIPLNI = BPNAMLNEDMJ.GetComponent<Image>();
			BFDBOIFOODE = BPNAMLNEDMJ.GetComponentInChildren<Text>();
			BFDBOIFOODE.alignment = TextAnchor.MiddleCenter;
			BPNAMLNEDMJ.GetComponent<Button>().onClick.AddListener(OJEECEJIDFF);
		}
	}

	private List<DLEOLKDCKFP> PMHHKIGGOBN = new List<DLEOLKDCKFP>();

	private int EHKOPJIDGIL = -1;

	private VirtualListEx PGFEADPLLML;

	private void Start()
	{
		PMHHKIGGOBN = new List<DLEOLKDCKFP>(1000);
		for (int i = 0; i < 1000; i++)
		{
			PMHHKIGGOBN.Add(new DLEOLKDCKFP
			{
				JFDBEBMJNEE = i,
				JGOFOKFGDKI = false
			});
		}
		PGFEADPLLML = GetComponent<VirtualListEx>();
		PGFEADPLLML.ABEOKLHACPO = IMEGMNLEKDE;
		PGFEADPLLML.PLPAJEHLGFB = IBKHNIKNMJB;
		PGFEADPLLML.NDHGHLJMJKB = PMHHKIGGOBN.Count;
	}

	public OONLPLPJHMF IMEGMNLEKDE()
	{
		OONLPLPJHMF oONLPLPJHMF = new OONLPLPJHMF();
		GameObject gameObject = new GameObject("renderItem");
		gameObject.AddComponent<RectTransform>();
		gameObject.AddComponent<Image>();
		DefaultControls.CreateText(default).transform.SetParent(gameObject.transform);
		gameObject.AddComponent<Button>();
		oONLPLPJHMF.DMLAAAJAFLL = new DMFGAFDBGLN(gameObject, OJEECEJIDFF);
		oONLPLPJHMF.DNGMPHCIJAM = gameObject;
		return oONLPLPJHMF;
	}

	private void OJEECEJIDFF(DLEOLKDCKFP DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.JFDBEBMJNEE != EHKOPJIDGIL)
		{
			if (EHKOPJIDGIL >= 0)
			{
				PMHHKIGGOBN.get_Item(EHKOPJIDGIL).JGOFOKFGDKI = false;
				PGFEADPLLML.GKHIABNLNHG(EHKOPJIDGIL);
			}
			DMLAAAJAFLL.JGOFOKFGDKI = true;
			PGFEADPLLML.GKHIABNLNHG(DMLAAAJAFLL.JFDBEBMJNEE);
			EHKOPJIDGIL = DMLAAAJAFLL.JFDBEBMJNEE;
		}
	}

	public void IBKHNIKNMJB(int JFDBEBMJNEE, OONLPLPJHMF OIAPNLFMIFI)
	{
		(OIAPNLFMIFI.DMLAAAJAFLL as DMFGAFDBGLN).PKBKGFGNFBL(PMHHKIGGOBN.get_Item(JFDBEBMJNEE));
	}
}
