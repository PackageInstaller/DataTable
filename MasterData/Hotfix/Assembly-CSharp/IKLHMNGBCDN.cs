using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IKLHMNGBCDN
{
	public Transform EEICGDNBCHC;

	public GameObject MLLNNPOCEDM;

	public LuaBindingNew CHGDHFKLIFB;

	public Text DCLHIBHKHKB;

	public ScrollListChild GNOFHLAEMOA;

	private int IPBMAPFFIID;

	public int EFKMDBBEEEG;

	public int OFEIFPEDEIF;

	private uint OMHPGLKBJKI;

	public bool MFONLNDHMJE;

	private Dictionary<int, int> EJBKCDFBIDK = new Dictionary<int, int>();

	private List<DMCIOPEEOME> PBFHEONGGEF;

	private List<IDLLBLBKAIL> NLPLHJJMPLA;

	private Action<DMCIOPEEOME> LDPMOJKPAKN;

	public void OHIGPHIMJNF(List<int> PCEABGMCHNH)
	{
		IPBMAPFFIID = 0;
		if (NLPLHJJMPLA == null)
		{
			return;
		}
		foreach (IDLLBLBKAIL item in NLPLHJJMPLA)
		{
			int jGHOMMNALCB = item.MCHAMAGIGPF.JGHOMMNALCB;
			int dNKINNAGKKE = item.MCHAMAGIGPF.DNKINNAGKKE;
			bool flag = dNKINNAGKKE == 0 || PCEABGMCHNH.Contains(dNKINNAGKKE);
			if (!flag)
			{
				IPBMAPFFIID |= 1 << jGHOMMNALCB;
			}
			item.MLLNNPOCEDM.KJKHOEOBEPE(flag);
		}
		OMHPGLKBJKI = PIKDBFJDMHE();
	}

	public void FJCKNDEFDKB(bool HAGLNLAFGNA)
	{
		if (HAGLNLAFGNA)
		{
			EBEDBEBLEND();
		}
		else
		{
			CBNHIAGIGNK();
		}
	}

	private uint PIKDBFJDMHE()
	{
		uint num = 0u;
		for (int i = 0; i < PBFHEONGGEF.Count; i++)
		{
			int jGHOMMNALCB = PBFHEONGGEF.get_Item(i).JGHOMMNALCB;
			if (jGHOMMNALCB > 0 && !GDDGANHDLIJ(jGHOMMNALCB))
			{
				num |= (uint)(1 << jGHOMMNALCB);
			}
		}
		return num;
	}

	public void CNOJEBGJKCK(List<DMCIOPEEOME> ANBBJCNIMGI, string FGEANDDHBBM = "")
	{
		if (NLPLHJJMPLA.Count == ANBBJCNIMGI.Count)
		{
			PBFHEONGGEF = ANBBJCNIMGI;
			DCLHIBHKHKB.text = FGEANDDHBBM;
			for (int i = 0; i < ANBBJCNIMGI.Count; i++)
			{
				NLPLHJJMPLA.get_Item(i).PKBKGFGNFBL(EFKMDBBEEEG, ANBBJCNIMGI.get_Item(i));
			}
		}
	}

	public void EFCHJGJMEBI(int BCDLGENOHEG)
	{
		OFEIFPEDEIF = BCDLGENOHEG;
		if (BCDLGENOHEG == 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(36002u, NLPLHJJMPLA.get_Item(0));
		}
		foreach (IDLLBLBKAIL item in NLPLHJJMPLA)
		{
			if (BCDLGENOHEG == 0 || item.FLDOGHBLIDC(0))
			{
				item.EFCHJGJMEBI(BCDLGENOHEG);
			}
		}
	}

	private void KNMKIAHBLMC()
	{
		DCLHIBHKHKB = CHGDHFKLIFB.JOKJKBCBJAG("mText_Name") as Text;
		GNOFHLAEMOA = CHGDHFKLIFB.JOKJKBCBJAG("mScrollListChild_GrpBtnList") as ScrollListChild;
	}

	public void EBEDBEBLEND()
	{
		MLLNNPOCEDM.SetActive(value: true);
	}

	public void KOJCCFCEPLK(int BCDLGENOHEG)
	{
		OFEIFPEDEIF = BCDLGENOHEG;
		foreach (IDLLBLBKAIL item in NLPLHJJMPLA)
		{
			item.KOJCCFCEPLK(BCDLGENOHEG);
		}
	}

	public int NEIGHNDNDKE()
	{
		return OFEIFPEDEIF;
	}

	private void CFAEKAPHDNF(bool JNFINIOCLBP, DMCIOPEEOME MGGHKPDABJC)
	{
		int num = OFEIFPEDEIF;
		if (MGGHKPDABJC.JGHOMMNALCB != 0)
		{
			num = ((!JNFINIOCLBP) ? (num & ~(1 << MGGHKPDABJC.JGHOMMNALCB)) : (num | (1 << MGGHKPDABJC.JGHOMMNALCB)));
		}
		if (OMHPGLKBJKI == num || MGGHKPDABJC.JGHOMMNALCB == 0)
		{
			num = 0;
		}
		MFONLNDHMJE = OFEIFPEDEIF != num;
		OFEIFPEDEIF = num;
		EFCHJGJMEBI(OFEIFPEDEIF);
		if (MFONLNDHMJE)
		{
			DMCIOPEEOME obj = MGGHKPDABJC;
			if (FLDOGHBLIDC(0))
			{
				obj = PBFHEONGGEF.get_Item(0);
			}
			LDPMOJKPAKN?.Invoke(obj);
		}
	}

	public bool ENAIADAGBCM(int IMBDBDFDNLH)
	{
		if (EJBKCDFBIDK.TryGetValue(IMBDBDFDNLH, out var value))
		{
			return FLDOGHBLIDC(value);
		}
		return false;
	}

	public void BDKNOKGCHKB(Action<DMCIOPEEOME> NLGHKEIMJDB)
	{
		LDPMOJKPAKN = NLGHKEIMJDB;
	}

	public bool FLDOGHBLIDC(int BCDLGENOHEG)
	{
		if (OFEIFPEDEIF == 0)
		{
			return true;
		}
		return (OFEIFPEDEIF & (1 << BCDLGENOHEG)) != 0;
	}

	public bool FLDOGHBLIDC(DMCIOPEEOME MGGHKPDABJC)
	{
		return FLDOGHBLIDC(MGGHKPDABJC.JGHOMMNALCB);
	}

	public void PKBKGFGNFBL(List<DMCIOPEEOME> ANBBJCNIMGI, string FGEANDDHBBM = "")
	{
		PBFHEONGGEF = ANBBJCNIMGI;
		DCLHIBHKHKB.text = FGEANDDHBBM;
		BBAHFHJFANH();
	}

	public void AFEFMOJEIME(int BCDLGENOHEG)
	{
		OFEIFPEDEIF = BCDLGENOHEG;
		foreach (IDLLBLBKAIL item in NLPLHJJMPLA)
		{
			item.AFEFMOJEIME(BCDLGENOHEG);
		}
	}

	private bool GDDGANHDLIJ(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE > 0)
		{
			return (IPBMAPFFIID & (1 << JFDBEBMJNEE)) > 0;
		}
		return false;
	}

	public List<DMCIOPEEOME> GHMPEKMPECH()
	{
		return PBFHEONGGEF;
	}

	private void BBAHFHJFANH()
	{
		for (int i = 0; i < GNOFHLAEMOA.transform.childCount; i++)
		{
			GNOFHLAEMOA.transform.GetChild(i).gameObject.SetActive(value: false);
		}
		if (NLPLHJJMPLA == null)
		{
			NLPLHJJMPLA = new List<IDLLBLBKAIL>();
		}
		EJBKCDFBIDK.Clear();
		for (int j = 0; j < PBFHEONGGEF.Count; j++)
		{
			DMCIOPEEOME dMCIOPEEOME = PBFHEONGGEF.get_Item(j);
			GameObject lLJMDMEOLKJ = null;
			if (j < GNOFHLAEMOA.transform.childCount)
			{
				lLJMDMEOLKJ = GNOFHLAEMOA.transform.GetChild(j).gameObject;
			}
			IDLLBLBKAIL iDLLBLBKAIL;
			if (j < NLPLHJJMPLA.Count)
			{
				iDLLBLBKAIL = NLPLHJJMPLA.get_Item(j);
			}
			else
			{
				iDLLBLBKAIL = new IDLLBLBKAIL(GNOFHLAEMOA, lLJMDMEOLKJ);
				NLPLHJJMPLA.Add(iDLLBLBKAIL);
			}
			iDLLBLBKAIL.MLLNNPOCEDM.SetActive(value: true);
			iDLLBLBKAIL.PKBKGFGNFBL(EFKMDBBEEEG, dMCIOPEEOME);
			iDLLBLBKAIL.NACJGPJCCJF(CFAEKAPHDNF);
			OMHPGLKBJKI = PIKDBFJDMHE();
			EJBKCDFBIDK.Add(dMCIOPEEOME.DNKINNAGKKE, j);
		}
		for (int k = PBFHEONGGEF.Count; k < NLPLHJJMPLA.Count; k++)
		{
			NLPLHJJMPLA.get_Item(k).MLLNNPOCEDM.SetActive(value: false);
		}
	}

	public void CBNHIAGIGNK()
	{
		foreach (IDLLBLBKAIL item in NLPLHJJMPLA)
		{
			item.CBNHIAGIGNK();
		}
		MLLNNPOCEDM.SetActive(value: false);
	}

	public IKLHMNGBCDN(int NBCFIFBPFAE, ScrollListChild FPOBJFHKGJI, GameObject LLJMDMEOLKJ = null)
	{
		EFKMDBBEEEG = NBCFIFBPFAE;
		if (null == LLJMDMEOLKJ)
		{
			MLLNNPOCEDM = UnityEngine.Object.Instantiate(FPOBJFHKGJI.childItem.gameObject);
		}
		else
		{
			MLLNNPOCEDM = LLJMDMEOLKJ;
		}
		EEICGDNBCHC = MLLNNPOCEDM.transform;
		EEICGDNBCHC.SetParent(FPOBJFHKGJI.transform, worldPositionStays: false);
		CHGDHFKLIFB = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		KNMKIAHBLMC();
	}

	public void JIMDJANDPPD()
	{
		if (NLPLHJJMPLA == null)
		{
			return;
		}
		foreach (IDLLBLBKAIL item in NLPLHJJMPLA)
		{
			item.MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public string EMBLPBIDCMJ()
	{
		return DCLHIBHKHKB.text;
	}
}
