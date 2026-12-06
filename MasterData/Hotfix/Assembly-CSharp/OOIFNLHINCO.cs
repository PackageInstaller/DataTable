using System.Collections.Generic;
using UnityEngine;

public abstract class OOIFNLHINCO
{
	public Dictionary<ulong, FBBAFDMAOON> JLBHOFBPFAC;

	public List<NILHJCGNPPL> CBDEDCBFMNI;

	public List<GameObject> MBCFKHJFHEI;

	private Stack<GameObject> EHNKKKOPOPD;

	public OOIFNLHINCO()
	{
		JLBHOFBPFAC = new Dictionary<ulong, FBBAFDMAOON>();
		CBDEDCBFMNI = new List<NILHJCGNPPL>();
		MBCFKHJFHEI = new List<GameObject>();
		EHNKKKOPOPD = new Stack<GameObject>();
	}

	public void LPGHBBNLIFA(FBBAFDMAOON LOJCPNMBDJD)
	{
		LOJCPNMBDJD.IAONNKEFGHI = this;
		JLBHOFBPFAC.Add(LOJCPNMBDJD.HCJPPENCLFB, LOJCPNMBDJD);
	}

	public void ALMIJNGGIPC()
	{
		CBDEDCBFMNI.Clear();
		List<OCAGJJAPDJB> list = new List<OCAGJJAPDJB>();
		FBBAFDMAOON fBBAFDMAOON = null;
		list.Clear();
		foreach (FBBAFDMAOON value in JLBHOFBPFAC.Values)
		{
			DFPPOJADPOJ iGANCIMPHNK = value.IGANCIMPHNK;
			bool flag = true;
			bool flag2 = true;
			NILHJCGNPPL eNDCAJMJALL = iGANCIMPHNK.ENDCAJMJALL;
			NILHJCGNPPL iACCDMHFGNC = iGANCIMPHNK.IACCDMHFGNC;
			foreach (FBBAFDMAOON value2 in JLBHOFBPFAC.Values)
			{
				if (value != value2)
				{
					if (flag && value2.IGANCIMPHNK.IFJABGMAMOB(eNDCAJMJALL))
					{
						flag = false;
					}
					if (flag2 && value2.IGANCIMPHNK.IFJABGMAMOB(iACCDMHFGNC))
					{
						flag2 = false;
					}
				}
				if (!flag && !flag2)
				{
					break;
				}
			}
			if (flag)
			{
				OCAGJJAPDJB item = new OCAGJJAPDJB(value, eNDCAJMJALL);
				list.Add(item);
			}
			if (flag2)
			{
				OCAGJJAPDJB item2 = new OCAGJJAPDJB(value, iACCDMHFGNC);
				list.Add(item2);
			}
		}
		list.Sort(JMNDGFHAOBL);
		fBBAFDMAOON = list.get_Item(0).CKBOBFIHOFA;
		MDEBODHNDPD(list.get_Item(0).LFJEMCDADAN);
		for (int i = 1; i < list.Count; i++)
		{
			list.get_Item(i);
			if (fBBAFDMAOON != list.get_Item(i).CKBOBFIHOFA)
			{
				fBBAFDMAOON = list.get_Item(i).CKBOBFIHOFA;
				MDEBODHNDPD(new NILHJCGNPPL(list.get_Item(i - 1).LFJEMCDADAN.BDFDDDMNJBL, list.get_Item(i).LFJEMCDADAN.BOMFNOBHNJA));
				MDEBODHNDPD(list.get_Item(i).LFJEMCDADAN);
			}
			else
			{
				MDEBODHNDPD(list.get_Item(i).LFJEMCDADAN);
			}
		}
		list.Clear();
		foreach (FBBAFDMAOON value3 in JLBHOFBPFAC.Values)
		{
			DFPPOJADPOJ iGANCIMPHNK2 = value3.IGANCIMPHNK;
			bool flag3 = true;
			bool flag4 = true;
			NILHJCGNPPL iACCDMHFGNC2 = iGANCIMPHNK2.IACCDMHFGNC;
			NILHJCGNPPL iNEFCDHNNDM = iGANCIMPHNK2.INEFCDHNNDM;
			foreach (FBBAFDMAOON value4 in JLBHOFBPFAC.Values)
			{
				if (value3 != value4)
				{
					if (flag3 && value4.IGANCIMPHNK.IFJABGMAMOB(iACCDMHFGNC2))
					{
						flag3 = false;
					}
					if (flag4 && value4.IGANCIMPHNK.IFJABGMAMOB(iNEFCDHNNDM))
					{
						flag4 = false;
					}
				}
				if (!flag3 && !flag4)
				{
					break;
				}
			}
			if (flag3)
			{
				OCAGJJAPDJB item3 = new OCAGJJAPDJB(value3, iACCDMHFGNC2);
				list.Add(item3);
			}
			if (flag4)
			{
				OCAGJJAPDJB item4 = new OCAGJJAPDJB(value3, iNEFCDHNNDM);
				list.Add(item4);
			}
		}
		list.Sort(CMJPHOEPNNB);
		fBBAFDMAOON = list.get_Item(0).CKBOBFIHOFA;
		MDEBODHNDPD(list.get_Item(0).LFJEMCDADAN);
		for (int j = 1; j < list.Count; j++)
		{
			list.get_Item(j);
			if (fBBAFDMAOON != list.get_Item(j).CKBOBFIHOFA)
			{
				fBBAFDMAOON = list.get_Item(j).CKBOBFIHOFA;
				MDEBODHNDPD(new NILHJCGNPPL(list.get_Item(j).LFJEMCDADAN.BDFDDDMNJBL, list.get_Item(j - 1).LFJEMCDADAN.BOMFNOBHNJA));
				MDEBODHNDPD(list.get_Item(j).LFJEMCDADAN);
			}
			else
			{
				MDEBODHNDPD(list.get_Item(j).LFJEMCDADAN);
			}
		}
		list.Clear();
		foreach (FBBAFDMAOON value5 in JLBHOFBPFAC.Values)
		{
			DFPPOJADPOJ iGANCIMPHNK3 = value5.IGANCIMPHNK;
			bool flag5 = true;
			bool flag6 = true;
			NILHJCGNPPL iNEFCDHNNDM2 = iGANCIMPHNK3.INEFCDHNNDM;
			NILHJCGNPPL hFOPFBKKOFI = iGANCIMPHNK3.HFOPFBKKOFI;
			foreach (FBBAFDMAOON value6 in JLBHOFBPFAC.Values)
			{
				if (value5 != value6)
				{
					if (flag5 && value6.IGANCIMPHNK.IFJABGMAMOB(iNEFCDHNNDM2))
					{
						flag5 = false;
					}
					if (flag6 && value6.IGANCIMPHNK.IFJABGMAMOB(hFOPFBKKOFI))
					{
						flag6 = false;
					}
				}
				if (!flag5 && !flag6)
				{
					break;
				}
			}
			if (flag5)
			{
				OCAGJJAPDJB item5 = new OCAGJJAPDJB(value5, iNEFCDHNNDM2);
				list.Add(item5);
			}
			if (flag6)
			{
				OCAGJJAPDJB item6 = new OCAGJJAPDJB(value5, hFOPFBKKOFI);
				list.Add(item6);
			}
		}
		list.Sort(MPMGACJLOJF);
		fBBAFDMAOON = list.get_Item(0).CKBOBFIHOFA;
		MDEBODHNDPD(list.get_Item(0).LFJEMCDADAN);
		for (int k = 1; k < list.Count; k++)
		{
			list.get_Item(k);
			if (fBBAFDMAOON != list.get_Item(k).CKBOBFIHOFA)
			{
				fBBAFDMAOON = list.get_Item(k).CKBOBFIHOFA;
				MDEBODHNDPD(new NILHJCGNPPL(list.get_Item(k).LFJEMCDADAN.BDFDDDMNJBL, list.get_Item(k - 1).LFJEMCDADAN.BOMFNOBHNJA));
				MDEBODHNDPD(list.get_Item(k).LFJEMCDADAN);
			}
			else
			{
				MDEBODHNDPD(list.get_Item(k).LFJEMCDADAN);
			}
		}
		list.Clear();
		foreach (FBBAFDMAOON value7 in JLBHOFBPFAC.Values)
		{
			DFPPOJADPOJ iGANCIMPHNK4 = value7.IGANCIMPHNK;
			bool flag7 = true;
			bool flag8 = true;
			NILHJCGNPPL hFOPFBKKOFI2 = iGANCIMPHNK4.HFOPFBKKOFI;
			NILHJCGNPPL eNDCAJMJALL2 = iGANCIMPHNK4.ENDCAJMJALL;
			foreach (FBBAFDMAOON value8 in JLBHOFBPFAC.Values)
			{
				if (value7 != value8)
				{
					if (flag7 && value8.IGANCIMPHNK.IFJABGMAMOB(hFOPFBKKOFI2))
					{
						flag7 = false;
					}
					if (flag8 && value8.IGANCIMPHNK.IFJABGMAMOB(eNDCAJMJALL2))
					{
						flag8 = false;
					}
				}
				if (!flag7 && !flag8)
				{
					break;
				}
			}
			if (flag7)
			{
				OCAGJJAPDJB item7 = new OCAGJJAPDJB(value7, hFOPFBKKOFI2);
				list.Add(item7);
			}
			if (flag8)
			{
				OCAGJJAPDJB item8 = new OCAGJJAPDJB(value7, eNDCAJMJALL2);
				list.Add(item8);
			}
		}
		list.Sort(KGANCKKOIBP);
		fBBAFDMAOON = list.get_Item(0).CKBOBFIHOFA;
		MDEBODHNDPD(list.get_Item(0).LFJEMCDADAN);
		for (int l = 1; l < list.Count; l++)
		{
			list.get_Item(l);
			if (fBBAFDMAOON != list.get_Item(l).CKBOBFIHOFA)
			{
				fBBAFDMAOON = list.get_Item(l).CKBOBFIHOFA;
				MDEBODHNDPD(new NILHJCGNPPL(list.get_Item(l).LFJEMCDADAN.BDFDDDMNJBL, list.get_Item(l - 1).LFJEMCDADAN.BOMFNOBHNJA));
				MDEBODHNDPD(list.get_Item(l).LFJEMCDADAN);
			}
			else
			{
				MDEBODHNDPD(list.get_Item(l).LFJEMCDADAN);
			}
		}
	}

	protected void KHAJGAGBHGL()
	{
		if (MBCFKHJFHEI.Count != 0)
		{
			for (int i = 0; i < MBCFKHJFHEI.Count; i++)
			{
				GameObject gameObject = MBCFKHJFHEI.get_Item(i).gameObject;
				gameObject.SetActive(value: false);
				EHNKKKOPOPD.Push(gameObject);
			}
			MBCFKHJFHEI.Clear();
		}
	}

	private int JMNDGFHAOBL(OCAGJJAPDJB ACCGGGPIHAM, OCAGJJAPDJB FMDHHEJLPML)
	{
		if (ACCGGGPIHAM.LFJEMCDADAN.BDFDDDMNJBL <= FMDHHEJLPML.LFJEMCDADAN.BDFDDDMNJBL)
		{
			return -1;
		}
		return 1;
	}

	private int KGANCKKOIBP(OCAGJJAPDJB ACCGGGPIHAM, OCAGJJAPDJB FMDHHEJLPML)
	{
		if (ACCGGGPIHAM.LFJEMCDADAN.BOMFNOBHNJA >= FMDHHEJLPML.LFJEMCDADAN.BOMFNOBHNJA)
		{
			return -1;
		}
		return 1;
	}

	private void MDEBODHNDPD(NILHJCGNPPL CFGCMFJLFID)
	{
		foreach (NILHJCGNPPL item in CBDEDCBFMNI)
		{
			if (item.BDFDDDMNJBL == CFGCMFJLFID.BDFDDDMNJBL && item.BOMFNOBHNJA == CFGCMFJLFID.BOMFNOBHNJA)
			{
				return;
			}
		}
		CBDEDCBFMNI.Add(CFGCMFJLFID);
	}

	protected GameObject LFELNGAODKL(bool ECACABAAFDJ)
	{
		GameObject gameObject = null;
		gameObject = ((EHNKKKOPOPD.Count <= 0) ? HJBDOLGKFDI() : EHNKKKOPOPD.Pop());
		gameObject?.SetActive(ECACABAAFDJ);
		return gameObject;
	}

	protected virtual void OONPKLNIDAK()
	{
	}

	protected virtual GameObject HJBDOLGKFDI()
	{
		/*Error: Read out of bounds.*/;
	}

	public void GGMBBFPLMHH()
	{
		JLBHOFBPFAC.Clear();
		CBDEDCBFMNI.Clear();
		KHAJGAGBHGL();
	}

	public virtual void ENFCNBDNALJ(bool DKGGFGBKJKE)
	{
	}

	private int CMJPHOEPNNB(OCAGJJAPDJB ACCGGGPIHAM, OCAGJJAPDJB FMDHHEJLPML)
	{
		if (ACCGGGPIHAM.LFJEMCDADAN.BOMFNOBHNJA <= FMDHHEJLPML.LFJEMCDADAN.BOMFNOBHNJA)
		{
			return -1;
		}
		return 1;
	}

	public void GIHFCMGBOGI(bool IDJOLHPECMD)
	{
		for (int i = 0; i < MBCFKHJFHEI.Count; i++)
		{
			MBCFKHJFHEI.get_Item(i).SetActive(IDJOLHPECMD);
		}
	}

	public void BGEOHDGJPOC()
	{
		for (int i = 0; i < MBCFKHJFHEI.Count; i++)
		{
			Object.Destroy(MBCFKHJFHEI.get_Item(i).gameObject);
		}
		while (EHNKKKOPOPD.Count > 0)
		{
			Object.Destroy(EHNKKKOPOPD.Pop().gameObject);
		}
		OONPKLNIDAK();
	}

	private int MPMGACJLOJF(OCAGJJAPDJB ACCGGGPIHAM, OCAGJJAPDJB FMDHHEJLPML)
	{
		if (ACCGGGPIHAM.LFJEMCDADAN.BDFDDDMNJBL >= FMDHHEJLPML.LFJEMCDADAN.BDFDDDMNJBL)
		{
			return -1;
		}
		return 1;
	}

	public void LPGHBBNLIFA(List<FBBAFDMAOON> DIOACLOGGML)
	{
		foreach (FBBAFDMAOON item in DIOACLOGGML)
		{
			item.IAONNKEFGHI = this;
			JLBHOFBPFAC.Add(item.HCJPPENCLFB, item);
		}
	}

	public void LPGHBBNLIFA(HashSet<FBBAFDMAOON> DIOACLOGGML)
	{
		foreach (FBBAFDMAOON item in DIOACLOGGML)
		{
			item.IAONNKEFGHI = this;
			JLBHOFBPFAC.Add(item.HCJPPENCLFB, item);
		}
	}
}
