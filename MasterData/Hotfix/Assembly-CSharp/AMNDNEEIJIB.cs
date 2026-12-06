using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AMNDNEEIJIB
{
	private const string LMHIGMEGCEM = "UICommonFramework/ComChrScreenDialogV2.prefab";

	public Transform EEICGDNBCHC;

	public GameObject MLLNNPOCEDM;

	public LuaBindingNew CHGDHFKLIFB;

	public KOOODOBOGBA.OFPKOLFGBEM NCIOMIIICEK;

	public Button PGPEMOCDKLL;

	public Button AJEEOHGGHJI;

	public Button NNMGGFBILFD;

	public Button GDAFPBPJKPG;

	public ScrollListChild FAALMOIFKAC;

	public UIFadeOutHelper HOMMILLFHCO;

	public Action KIHFNOKNNJG;

	internal Dictionary<int, IKLHMNGBCDN> GAGMFKJLILO;

	private Action<DMCIOPEEOME> IABDMLMIEPE;

	private HIDInputBindMainPage MAHPHEKDJFC;

	public void AFEFMOJEIME(int NBCFIFBPFAE, int BCDLGENOHEG, bool BILGEJJNEOO = false)
	{
		if (GAGMFKJLILO != null && GAGMFKJLILO.ContainsKey(NBCFIFBPFAE))
		{
			if (BILGEJJNEOO)
			{
				GAGMFKJLILO.get_Item(NBCFIFBPFAE).KOJCCFCEPLK(BCDLGENOHEG);
			}
			else
			{
				GAGMFKJLILO.get_Item(NBCFIFBPFAE).AFEFMOJEIME(BCDLGENOHEG);
			}
		}
	}

	public void MHEEICBDOEE()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(MLLNNPOCEDM);
	}

	public void EFBOGIMBKCH(Action EKKHGACDHMG)
	{
		KIHFNOKNNJG = EKKHGACDHMG;
	}

	public bool ENAIADAGBCM(int NBCFIFBPFAE, int BCDLGENOHEG)
	{
		if (GAGMFKJLILO == null)
		{
			return false;
		}
		if (GAGMFKJLILO.ContainsKey(NBCFIFBPFAE))
		{
			return GAGMFKJLILO.get_Item(NBCFIFBPFAE).ENAIADAGBCM(BCDLGENOHEG);
		}
		return true;
	}

	public bool FLDOGHBLIDC(int NBCFIFBPFAE, int BCDLGENOHEG)
	{
		if (GAGMFKJLILO == null)
		{
			return false;
		}
		if (GAGMFKJLILO.ContainsKey(NBCFIFBPFAE))
		{
			return GAGMFKJLILO.get_Item(NBCFIFBPFAE).FLDOGHBLIDC(BCDLGENOHEG);
		}
		return false;
	}

	public void BDKNOKGCHKB(Action<DMCIOPEEOME> NLGHKEIMJDB)
	{
		IABDMLMIEPE = NLGHKEIMJDB;
	}

	[CompilerGenerated]
	private void BNMENNIOOAN()
	{
		MAHPHEKDJFC?.IJHDOHIDJAF();
		Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL()?.EIDPDFOLFJB();
		KIHFNOKNNJG?.Invoke();
		MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void OCGBNEPLMLC()
	{
		bool flag = false;
		foreach (KeyValuePair<int, IKLHMNGBCDN> item in GAGMFKJLILO)
		{
			if (item.Value.OFEIFPEDEIF != 0)
			{
				flag = true;
			}
			item.Value.AFEFMOJEIME(0);
		}
		if (flag)
		{
			IABDMLMIEPE?.Invoke(null);
		}
	}

	public bool FLDOGHBLIDC(int NBCFIFBPFAE, DMCIOPEEOME MGGHKPDABJC)
	{
		return FLDOGHBLIDC(NBCFIFBPFAE, MGGHKPDABJC.JGHOMMNALCB);
	}

	public int NEIGHNDNDKE(int NBCFIFBPFAE)
	{
		if (GAGMFKJLILO == null)
		{
			return 0;
		}
		if (GAGMFKJLILO.ContainsKey(NBCFIFBPFAE))
		{
			return GAGMFKJLILO.get_Item(NBCFIFBPFAE).NEIGHNDNDKE();
		}
		return 0;
	}

	public void KJMNDLGGJFB(int NBCFIFBPFAE, List<DMCIOPEEOME> ANBBJCNIMGI, string FGEANDDHBBM = "")
	{
		if (GAGMFKJLILO == null)
		{
			GAGMFKJLILO = new Dictionary<int, IKLHMNGBCDN>();
		}
		IKLHMNGBCDN iKLHMNGBCDN;
		if (GAGMFKJLILO.ContainsKey(NBCFIFBPFAE))
		{
			iKLHMNGBCDN = GAGMFKJLILO.get_Item(NBCFIFBPFAE);
		}
		else
		{
			iKLHMNGBCDN = new IKLHMNGBCDN(NBCFIFBPFAE, FAALMOIFKAC);
			GAGMFKJLILO.Add(NBCFIFBPFAE, iKLHMNGBCDN);
		}
		iKLHMNGBCDN.BDKNOKGCHKB(IABDMLMIEPE);
	}

	public void DLJBHKHHFLG(int NBCFIFBPFAE, bool HAGLNLAFGNA)
	{
		if (GAGMFKJLILO != null && GAGMFKJLILO.ContainsKey(NBCFIFBPFAE))
		{
			GAGMFKJLILO.get_Item(NBCFIFBPFAE).FJCKNDEFDKB(HAGLNLAFGNA);
		}
	}

	private void KNMKIAHBLMC()
	{
		PGPEMOCDKLL = CHGDHFKLIFB.JOKJKBCBJAG("mConfirmBtn") as Button;
		AJEEOHGGHJI = CHGDHFKLIFB.JOKJKBCBJAG("mResetBtn") as Button;
		NNMGGFBILFD = CHGDHFKLIFB.JOKJKBCBJAG("mBackgroundBtn") as Button;
		GDAFPBPJKPG = CHGDHFKLIFB.JOKJKBCBJAG("mBtn_Close") as Button;
		FAALMOIFKAC = CHGDHFKLIFB.JOKJKBCBJAG("mScrollListChild_Content") as ScrollListChild;
		HOMMILLFHCO = CHGDHFKLIFB.JOKJKBCBJAG("mUIFadeOutHelper_Root") as UIFadeOutHelper;
	}

	public AMNDNEEIJIB(GameObject LLJMDMEOLKJ = null)
	{
		if (null == LLJMDMEOLKJ)
		{
			LLJMDMEOLKJ = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("UICommonFramework/ComChrScreenDialogV2.prefab");
		}
		MAHPHEKDJFC = LLJMDMEOLKJ.GetComponent<HIDInputBindMainPage>();
		if (MAHPHEKDJFC == null)
		{
			MAHPHEKDJFC = LLJMDMEOLKJ.AddComponent<HIDInputBindMainPage>();
		}
		LLJMDMEOLKJ.SetActive(value: false);
		MLLNNPOCEDM = LLJMDMEOLKJ;
		EEICGDNBCHC = LLJMDMEOLKJ.transform;
		CHGDHFKLIFB = LLJMDMEOLKJ.GetComponent<LuaBindingNew>();
		KNMKIAHBLMC();
	}

	public IKLHMNGBCDN JEBLGNEJBOK(int NBCFIFBPFAE)
	{
		if (GAGMFKJLILO == null)
		{
			GAGMFKJLILO = new Dictionary<int, IKLHMNGBCDN>();
		}
		IKLHMNGBCDN iKLHMNGBCDN;
		if (GAGMFKJLILO.ContainsKey(NBCFIFBPFAE))
		{
			iKLHMNGBCDN = GAGMFKJLILO.get_Item(NBCFIFBPFAE);
		}
		else
		{
			iKLHMNGBCDN = new IKLHMNGBCDN(NBCFIFBPFAE, FAALMOIFKAC);
			GAGMFKJLILO.Add(NBCFIFBPFAE, iKLHMNGBCDN);
		}
		return iKLHMNGBCDN;
	}

	public void PGGIPMNNIKI()
	{
		MLLNNPOCEDM.SetActive(value: true);
		MAHPHEKDJFC?.LPGHBBNLIFA();
		MAHPHEKDJFC?.LOBPLAJMABN();
	}

	public bool EINCHKIMIAJ()
	{
		return GAGMFKJLILO.Any((KeyValuePair<int, IKLHMNGBCDN> combatChrScreenItemV2) => combatChrScreenItemV2.Value.MFONLNDHMJE);
	}

	public void FALCDMCOLAO()
	{
		HOMMILLFHCO.NLDOADIGHNG(() =>
		{
			MAHPHEKDJFC?.IJHDOHIDJAF();
			Singleton<KOOODOBOGBA>.Instance.LLBFHOCCPKL()?.EIDPDFOLFJB();
			KIHFNOKNNJG?.Invoke();
			MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: false);
		});
	}

	public void CDGBJPIFIIN(KOOODOBOGBA.OFPKOLFGBEM EPCAPMFKLCA = KOOODOBOGBA.OFPKOLFGBEM.Default)
	{
		NCIOMIIICEK = EPCAPMFKLCA;
		MAHPHEKDJFC.IBNJIPPNIJI(NCIOMIIICEK);
		Transform parent = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(EPCAPMFKLCA)?.NJGOAIEBIIC().transform;
		EEICGDNBCHC.SetParent(parent, worldPositionStays: false);
	}
}
