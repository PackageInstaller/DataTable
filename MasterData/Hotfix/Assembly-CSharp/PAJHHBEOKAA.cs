using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PAJHHBEOKAA
{
	private OIDJNIDKJKN DOOKDDOEPED;

	private List<GameObject> FOPJNIEFNIP = new List<GameObject>();

	private bool JMIBAFKJDJF;

	private KeyCode JJHIEGJDPCP;

	private string FGNKOGMCELB;

	private Action JJKNCOLEFOO;

	private Action IPCODHHAHNM;

	private Button ODAABBMNNHB;

	private JLAOALIBKFD ALHOMFMCECP;

	private List<JLAOALIBKFD> JODHDEFNGJC = new List<JLAOALIBKFD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform DLABECIBKKA;

	private Text MJLFLDNNCJB;

	private PCKeyComponent ANMELCDJGFE;

	private Text NLIDLIMMBCM;

	private Image GCLAMIDCKEG;

	public Text HJOLMMECFKN => NLIDLIMMBCM;

	public void LHCDFDEACCO()
	{
		DLABECIBKKA.transform.SetAsFirstSibling();
		ANMELCDJGFE.transform.SetAsFirstSibling();
	}

	public void LMPAAOHKEHE()
	{
		DLABECIBKKA.KJKHOEOBEPE(JLDANEKNAAH: false);
		ANMELCDJGFE.KJKHOEOBEPE(JLDANEKNAAH: true);
		ALHOMFMCECP.MHCBHMHCEJC("W");
		for (int i = 1; i <= 3; i++)
		{
			if (JODHDEFNGJC.Count <= i)
			{
				JODHDEFNGJC.Add(new JLAOALIBKFD(UnityEngine.Object.Instantiate(ANMELCDJGFE.GPJCOMGOKNB().transform, ANMELCDJGFE.transform)));
			}
		}
		JODHDEFNGJC.get_Item(1).MHCBHMHCEJC("A");
		JODHDEFNGJC.get_Item(2).MHCBHMHCEJC("S");
		JODHDEFNGJC.get_Item(3).MHCBHMHCEJC("D");
	}

	private void EJBAPKHMGPN()
	{
		IPCODHHAHNM = () =>
		{
			if (JMIBAFKJDJF)
			{
				JMIBAFKJDJF = false;
				JJKNCOLEFOO?.Invoke();
				foreach (GameObject item in FOPJNIEFNIP)
				{
					item.SetActive(value: false);
				}
				MJLFLDNNCJB.text = HOMJKCMHFCE.OEFJKLGKDEC(280017);
			}
			else
			{
				JMIBAFKJDJF = true;
				JJKNCOLEFOO?.Invoke();
				foreach (GameObject item2 in FOPJNIEFNIP)
				{
					item2.SetActive(value: true);
				}
				MJLFLDNNCJB.text = HOMJKCMHFCE.OEFJKLGKDEC(280018);
			}
		};
		ALHOMFMCECP.NJLJPBDMGMN.onClick.AddListener(() =>
		{
			IPCODHHAHNM();
		});
		if (JJHIEGJDPCP == KeyCode.Mouse2)
		{
			ODAABBMNNHB = DOOKDDOEPED.GPCKFOEJKPA();
			MJLFLDNNCJB.text = HOMJKCMHFCE.OEFJKLGKDEC(230019);
		}
		else if (JJHIEGJDPCP == KeyCode.H)
		{
			ODAABBMNNHB = ALHOMFMCECP.NJLJPBDMGMN;
		}
		DLABECIBKKA.gameObject.SetActive(JJHIEGJDPCP == KeyCode.Mouse2);
		ANMELCDJGFE.gameObject.SetActive(JJHIEGJDPCP != KeyCode.Mouse2);
		DOOKDDOEPED.CPABNECANMF(JJHIEGJDPCP, ODAABBMNNHB);
	}

	[CompilerGenerated]
	private void LCKBALNDMLE()
	{
		if (JMIBAFKJDJF)
		{
			JMIBAFKJDJF = false;
			JJKNCOLEFOO?.Invoke();
			foreach (GameObject item in FOPJNIEFNIP)
			{
				item.SetActive(value: false);
			}
			MJLFLDNNCJB.text = HOMJKCMHFCE.OEFJKLGKDEC(280017);
			return;
		}
		JMIBAFKJDJF = true;
		JJKNCOLEFOO?.Invoke();
		foreach (GameObject item2 in FOPJNIEFNIP)
		{
			item2.SetActive(value: true);
		}
		MJLFLDNNCJB.text = HOMJKCMHFCE.OEFJKLGKDEC(280018);
	}

	private void NGKDJOAJPGD()
	{
		EJBAPKHMGPN();
	}

	public PAJHHBEOKAA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		if (ANMELCDJGFE != null)
		{
			ALHOMFMCECP = new JLAOALIBKFD(ANMELCDJGFE.GPJCOMGOKNB().transform);
			JODHDEFNGJC.Add(ALHOMFMCECP);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void FEACEBNGBBL()
	{
		IPCODHHAHNM();
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void HIFJHEGMBHF(string LOFOELMBDBM)
	{
		DLABECIBKKA.KJKHOEOBEPE(JLDANEKNAAH: true);
		MJLFLDNNCJB.text = LOFOELMBDBM;
		ANMELCDJGFE.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void BIPHEMFGAFD(List<GameObject> FOPJNIEFNIP, OIDJNIDKJKN DOOKDDOEPED, KeyCode OMLJOLDNBOE, string FGNKOGMCELB, Action JJKNCOLEFOO = null)
	{
		this.DOOKDDOEPED = DOOKDDOEPED;
		this.FOPJNIEFNIP = FOPJNIEFNIP;
		JMIBAFKJDJF = Singleton<CBKFICBBIIB>.Instance.EMKDBNAFNNJ;
		NLIDLIMMBCM.text = FGNKOGMCELB;
		JJHIEGJDPCP = OMLJOLDNBOE;
		this.FGNKOGMCELB = FGNKOGMCELB;
		this.JJKNCOLEFOO = JJKNCOLEFOO;
		ODAABBMNNHB = null;
		ALHOMFMCECP.MHCBHMHCEJC(FGNKOGMCELB);
		if (JMIBAFKJDJF)
		{
			MJLFLDNNCJB.text = HOMJKCMHFCE.OEFJKLGKDEC(280018);
		}
		else
		{
			MJLFLDNNCJB.text = HOMJKCMHFCE.OEFJKLGKDEC(280017);
		}
		NGKDJOAJPGD();
	}

	public void NHAONKJBFNO(string CEMJENOOJFB)
	{
		ALHOMFMCECP.MHCBHMHCEJC(CEMJENOOJFB);
		DLABECIBKKA.KJKHOEOBEPE(JLDANEKNAAH: false);
		ANMELCDJGFE.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon");
		MJLFLDNNCJB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Show");
		ANMELCDJGFE = EBPOFLJGDIC.GMBACJEEACH<PCKeyComponent>("mPCKey");
		NLIDLIMMBCM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_InputKey");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	public void DPACIPCHGHO(Sprite IFECOKPIPNB, string CEMJENOOJFB)
	{
		GCLAMIDCKEG.sprite = IFECOKPIPNB;
		ALHOMFMCECP.MHCBHMHCEJC(CEMJENOOJFB);
		DLABECIBKKA.KJKHOEOBEPE(JLDANEKNAAH: true);
		ANMELCDJGFE.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void HACMGHNIMIE(Sprite IFECOKPIPNB)
	{
		GCLAMIDCKEG.sprite = IFECOKPIPNB;
		DLABECIBKKA.KJKHOEOBEPE(JLDANEKNAAH: true);
		ANMELCDJGFE.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void EKAECLFGCCK(bool IDJOLHPECMD)
	{
		if (IIOABMACGMK != null)
		{
			IIOABMACGMK.parent.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		}
	}

	public void PPFAMNKOMPJ(string CKDEHPPKOEB)
	{
		MJLFLDNNCJB.text = CKDEHPPKOEB;
	}

	public void PJOPIOOMKIH()
	{
		DLABECIBKKA.KJKHOEOBEPE(JLDANEKNAAH: false);
		ANMELCDJGFE.KJKHOEOBEPE(JLDANEKNAAH: true);
		ALHOMFMCECP.MHCBHMHCEJC("↑");
		for (int i = 1; i <= 3; i++)
		{
			if (JODHDEFNGJC.Count <= i)
			{
				JODHDEFNGJC.Add(new JLAOALIBKFD(UnityEngine.Object.Instantiate(ANMELCDJGFE.GPJCOMGOKNB().transform, ANMELCDJGFE.transform)));
			}
		}
		JODHDEFNGJC.get_Item(1).MHCBHMHCEJC("↓");
		JODHDEFNGJC.get_Item(2).MHCBHMHCEJC("←");
		JODHDEFNGJC.get_Item(3).MHCBHMHCEJC("→");
	}

	public void INGPHANAFGI(bool JMIBAFKJDJF)
	{
		MJLFLDNNCJB.KJKHOEOBEPE(JMIBAFKJDJF);
	}
}
