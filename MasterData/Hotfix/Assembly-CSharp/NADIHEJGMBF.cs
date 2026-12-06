using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NADIHEJGMBF
{
	public class JMJMNDPGHMF
	{
		public OONLPLPJHMF FDMMKGKDJHI;

		public RectTransform AJCPPGBMDJO;

		public bool KGLHBNLBMMA;

		public Vector2 FGCJGJGMKDD;

		public JMJMNDPGHMF()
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

	public GPMMKEIEHNJ BENNMEADIHC;

	protected List<JMJMNDPGHMF> FJCKKPPFOEF = new List<JMJMNDPGHMF>(64);

	protected List<OONLPLPJHMF> JEKBCECGHJP = new List<OONLPLPJHMF>(64);

	protected List<JMJMNDPGHMF> GJJDFJKANME = new List<JMJMNDPGHMF>(64);

	private List<GameObject> IJFGAOLEKEH;

	private bool KHDACMIJBPB;

	protected int OGIACBIKDNO;

	private static Vector3 MHPPOIEOBGB = new Vector3(-99999f, -99999f, -99999f);

	private static Vector3[] OAFJKNEONNM = new Vector3[4];

	public List<JMJMNDPGHMF> OLDCFFCHHMK => FJCKKPPFOEF;

	public int NDHGHLJMJKB
	{
		get
		{
			return OGIACBIKDNO;
		}
		set
		{
			if (value < 0)
			{
				value = 0;
			}
			if (value == OGIACBIKDNO)
			{
				return;
			}
			for (int i = 0; i < OGIACBIKDNO; i++)
			{
				LKKAGGCGMMP(FJCKKPPFOEF.get_Item(i).FDMMKGKDJHI);
				FJCKKPPFOEF.get_Item(i).FDMMKGKDJHI = null;
			}
			if (OGIACBIKDNO < value)
			{
				if (GJJDFJKANME.Count < value)
				{
					for (int j = GJJDFJKANME.Count; j < value; j++)
					{
						JMJMNDPGHMF jMJMNDPGHMF = new JMJMNDPGHMF();
						GameObject gameObject = null;
						gameObject = new GameObject("virtualItem");
						jMJMNDPGHMF.AJCPPGBMDJO = gameObject.AddComponent<RectTransform>();
						gameObject.transform.SetParent(BENNMEADIHC.FCMKJABEDAA.transform, worldPositionStays: false);
						gameObject.hideFlags = HideFlags.HideInHierarchy;
						gameObject.transform.SetSiblingIndex(j);
						GJJDFJKANME.Add(jMJMNDPGHMF);
					}
				}
				for (int k = OGIACBIKDNO; k < value; k++)
				{
					JMJMNDPGHMF jMJMNDPGHMF2 = GJJDFJKANME.get_Item(k);
					jMJMNDPGHMF2.AJCPPGBMDJO.gameObject.SetActive(value: true);
					FJCKKPPFOEF.Add(jMJMNDPGHMF2);
				}
			}
			else
			{
				for (int num = OGIACBIKDNO - 1; num >= value; num--)
				{
					GJJDFJKANME.get_Item(num).AJCPPGBMDJO.gameObject.SetActive(value: false);
				}
				FJCKKPPFOEF.RemoveRange(value, OGIACBIKDNO - value);
			}
			EOGOLICEBPL();
			OGIACBIKDNO = value;
			LayoutRebuilder.ForceRebuildLayoutImmediate(BENNMEADIHC.FCMKJABEDAA);
			BENNMEADIHC.MCGPKGOGJGJ();
		}
	}

	public void KBIEPEIGKDF()
	{
		if (KHDACMIJBPB)
		{
			KHDACMIJBPB = false;
			Rect rect = OGOAIPLCFON(BENNMEADIHC.KFDHPCJLIPL, BENNMEADIHC.CBHFAMFACPF, BENNMEADIHC.EGAIIGKDDDK);
			for (int i = 0; i < OGIACBIKDNO; i++)
			{
				JMJMNDPGHMF jMJMNDPGHMF = FJCKKPPFOEF.get_Item(i);
				jMJMNDPGHMF.KGLHBNLBMMA = rect.Contains(jMJMNDPGHMF.AJCPPGBMDJO.position);
			}
			for (int j = 0; j < OGIACBIKDNO; j++)
			{
				JMJMNDPGHMF jMJMNDPGHMF2 = FJCKKPPFOEF.get_Item(j);
				if (!jMJMNDPGHMF2.KGLHBNLBMMA && jMJMNDPGHMF2.FDMMKGKDJHI != null)
				{
					LKKAGGCGMMP(FJCKKPPFOEF.get_Item(j).FDMMKGKDJHI);
					jMJMNDPGHMF2.FDMMKGKDJHI = null;
				}
			}
			bool flag = BENNMEADIHC.EAKLJEEKHFE();
			if (flag && IJFGAOLEKEH == null)
			{
				IJFGAOLEKEH = new List<GameObject>();
			}
			for (int k = 0; k < OGIACBIKDNO; k++)
			{
				JMJMNDPGHMF jMJMNDPGHMF3 = FJCKKPPFOEF.get_Item(k);
				if (!jMJMNDPGHMF3.KGLHBNLBMMA)
				{
					continue;
				}
				if (jMJMNDPGHMF3.FDMMKGKDJHI == null)
				{
					OONLPLPJHMF oONLPLPJHMF = (jMJMNDPGHMF3.FDMMKGKDJHI = BHOMIGOENMA(k));
					if (!BENNMEADIHC.FGFMFMBIPKO)
					{
						oONLPLPJHMF.DNGMPHCIJAM.name = $"item_{k}";
					}
					if (BENNMEADIHC.PLPAJEHLGFB == null)
					{
						Debug.LogError("You should assign itemRenderer first!!!");
					}
					else
					{
						BENNMEADIHC.PLPAJEHLGFB(k, oONLPLPJHMF);
					}
				}
				if (flag)
				{
					IJFGAOLEKEH.Add(jMJMNDPGHMF3.FDMMKGKDJHI.DNGMPHCIJAM);
				}
			}
			if (flag)
			{
				BENNMEADIHC.NMAMFNCMCIL(IJFGAOLEKEH.ToArray());
				IJFGAOLEKEH.Clear();
			}
			PPBCPGHCAGJ();
		}
		for (int l = 0; l < OGIACBIKDNO; l++)
		{
			JMJMNDPGHMF jMJMNDPGHMF4 = FJCKKPPFOEF.get_Item(l);
			if (jMJMNDPGHMF4.FDMMKGKDJHI != null && (jMJMNDPGHMF4.AJCPPGBMDJO.localPosition != jMJMNDPGHMF4.FDMMKGKDJHI.AJCPPGBMDJO.localPosition || jMJMNDPGHMF4.AJCPPGBMDJO.sizeDelta != jMJMNDPGHMF4.FDMMKGKDJHI.AJCPPGBMDJO.sizeDelta))
			{
				jMJMNDPGHMF4.FDMMKGKDJHI.PHHLGNJIOGB(jMJMNDPGHMF4.AJCPPGBMDJO);
				jMJMNDPGHMF4.FDMMKGKDJHI.NCNGGGHMJDN(NMBFAHLNFFF: true);
			}
		}
	}

	public void GKHIABNLNHG(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= OGIACBIKDNO)
		{
			return;
		}
		JMJMNDPGHMF jMJMNDPGHMF = FJCKKPPFOEF.get_Item(JFDBEBMJNEE);
		if (jMJMNDPGHMF.FDMMKGKDJHI != null)
		{
			if (BENNMEADIHC.PLPAJEHLGFB == null)
			{
				Debug.LogError("You should assign itemRenderer first!!!");
			}
			else
			{
				BENNMEADIHC.PLPAJEHLGFB(JFDBEBMJNEE, jMJMNDPGHMF.FDMMKGKDJHI);
			}
		}
	}

	private void PPBCPGHCAGJ()
	{
		for (int num = JEKBCECGHJP.Count - 1; num >= 0; num--)
		{
			if (JEKBCECGHJP.get_Item(num).AJCPPGBMDJO != null)
			{
				JEKBCECGHJP.get_Item(num).AJCPPGBMDJO.localPosition = MHPPOIEOBGB;
				JEKBCECGHJP.get_Item(num).NCNGGGHMJDN(NMBFAHLNFFF: false);
			}
			else
			{
				JEKBCECGHJP.RemoveAt(num);
			}
		}
	}

	protected void LKKAGGCGMMP(OONLPLPJHMF OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null && !(OIAPNLFMIFI.DNGMPHCIJAM == null))
		{
			OIAPNLFMIFI.DNGMPHCIJAM.name = "item_";
			JEKBCECGHJP.Add(OIAPNLFMIFI);
		}
	}

	protected OONLPLPJHMF BHOMIGOENMA(int JFDBEBMJNEE)
	{
		if (JEKBCECGHJP.Count > 0)
		{
			OONLPLPJHMF result = JEKBCECGHJP.get_Item(JEKBCECGHJP.Count - 1);
			JEKBCECGHJP.RemoveAt(JEKBCECGHJP.Count - 1);
			return result;
		}
		if (BENNMEADIHC.ABEOKLHACPO == null)
		{
			Debug.LogError("You should assign itemProvider first!!!");
			return new OONLPLPJHMF();
		}
		OONLPLPJHMF oONLPLPJHMF = BENNMEADIHC.ABEOKLHACPO();
		if (oONLPLPJHMF == null)
		{
			Debug.LogError("You should make sure itemProvider return GameObject !!!");
			return new OONLPLPJHMF();
		}
		LayoutElement layoutElement = oONLPLPJHMF.DNGMPHCIJAM.GetComponent<LayoutElement>();
		if (layoutElement == null)
		{
			layoutElement = oONLPLPJHMF.DNGMPHCIJAM.AddComponent<LayoutElement>();
		}
		layoutElement.ignoreLayout = true;
		oONLPLPJHMF.DNGMPHCIJAM.transform.SetParent(BENNMEADIHC.FCMKJABEDAA.transform, worldPositionStays: false);
		BENNMEADIHC.OBMNFHECBON(oONLPLPJHMF.DNGMPHCIJAM, JFDBEBMJNEE);
		return oONLPLPJHMF;
	}

	public NADIHEJGMBF(GPMMKEIEHNJ PFCFBMGOGMH)
	{
		BENNMEADIHC = PFCFBMGOGMH;
	}

	public void EOGOLICEBPL()
	{
		KHDACMIJBPB = true;
	}

	private static Rect OGOAIPLCFON(RectTransform ODKMBEEDKME, float FGCMPAFPBJP, float KLCPEBDGJAM)
	{
		ODKMBEEDKME.GetWorldCorners(OAFJKNEONNM);
		float num = Mathf.Abs(OAFJKNEONNM[2].x - OAFJKNEONNM[0].x);
		float num2 = Mathf.Abs(OAFJKNEONNM[2].y - OAFJKNEONNM[0].y);
		FGCMPAFPBJP = FGCMPAFPBJP * num / ODKMBEEDKME.rect.width;
		KLCPEBDGJAM = KLCPEBDGJAM * num2 / ODKMBEEDKME.rect.height;
		return new Rect(OAFJKNEONNM[0].x - FGCMPAFPBJP, OAFJKNEONNM[0].y - KLCPEBDGJAM, num + FGCMPAFPBJP * 2f, num2 + KLCPEBDGJAM * 2f);
	}

	public void OOBMAFNFHCM()
	{
		for (int num = OGIACBIKDNO - 1; num >= 0; num--)
		{
			if (FJCKKPPFOEF.get_Item(num).FDMMKGKDJHI != null)
			{
				LKKAGGCGMMP(FJCKKPPFOEF.get_Item(num).FDMMKGKDJHI);
				FJCKKPPFOEF.get_Item(num).FDMMKGKDJHI = null;
			}
		}
		KHDACMIJBPB = true;
		LayoutRebuilder.ForceRebuildLayoutImmediate(BENNMEADIHC.FCMKJABEDAA);
	}
}
