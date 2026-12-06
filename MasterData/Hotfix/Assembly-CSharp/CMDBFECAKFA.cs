using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CMDBFECAKFA : LAFHHMMEIFI
{
	private List<MJHJCPICCOD> POEDINDGEEO = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private UICountdown AEAEMNGPIFA;

	private Button MPKOHBAKKFK;

	private ScrollListChild KFEEKDJCKGC;

	public void MHEEICBDOEE()
	{
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		DCLHIBHKHKB.text = Singleton<DKLFMKBIOFE>.Instance.DBOHBLJILEI(FNGJOOCFPDL);
		MHCKECCEIAH.DCCGIKDBLPO(MPKOHBAKKFK).onClick = EPPDILBOIKJ;
		Transform transform = MPKOHBAKKFK.transform.Find("Root/Trans_RedPoint");
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		if (transform != null)
		{
			transform.gameObject.JMHGAPHAOEO(Singleton<DFPIPJGBAHF>.Instance.LIPMIHPGFIB(dataById.BIHHIMKLKGC.KBPCOLMMOPB()));
		}
		List<uint> list = Singleton<DFPIPJGBAHF>.Instance.JMFOCMGBEML(dataById.BIHHIMKLKGC.KBPCOLMMOPB());
		foreach (MJHJCPICCOD item in POEDINDGEEO)
		{
			item.MHEEICBDOEE();
		}
		POEDINDGEEO.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(KFEEKDJCKGC.GHHMGPGKEBD());
			mJHJCPICCOD.OEFDOBHINHI(list.get_Item(i), 0, 0L);
			POEDINDGEEO.Add(mJHJCPICCOD);
		}
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void EPPDILBOIKJ(GameObject PJIBLJBPEAO)
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		Singleton<DFPIPJGBAHF>.Instance.MOEEIJKEIHH(dataById.BIHHIMKLKGC.KBPCOLMMOPB());
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		MPKOHBAKKFK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Go");
		KFEEKDJCKGC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Item");
	}

	public CMDBFECAKFA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
