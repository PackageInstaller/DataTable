using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PEKFEJEGECM
{
	private uint NBOACAOAOGN;

	private List<MJHJCPICCOD> IAFKBGKNJAH = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text JLANDIPLNBF;

	private Button NMLEDDFACCG;

	private ScrollListChild KOAOKFEEHHA;

	private RectTransform BPANIINPJPH;

	private RectTransform GMJGMENDLDL;

	public PEKFEJEGECM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(NMLEDDFACCG).onClick = (GameObject BPHHALPPCME) =>
		{
			if (NBOACAOAOGN != 0 && !CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				if (!Singleton<HAICIEFCEOB>.Instance.GOHDJILCDKH(NBOACAOAOGN))
				{
					Singleton<HAICIEFCEOB>.Instance.IDJEBOCOIAF(new List<uint> { NBOACAOAOGN }, (int ACLKPJIAEPK) =>
					{
						if (ACLKPJIAEPK.PDGJBGCPCDD())
						{
							OOBMAFNFHCM();
							Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
						}
					});
				}
			}
		};
	}

	public void PKBKGFGNFBL(uint HGMGNPMEOIN)
	{
		NBOACAOAOGN = HGMGNPMEOIN;
		GKKMIAGNAHD dataById = LKPKEOCIFAI.MNAEMFFIOBD.GetDataById(NBOACAOAOGN);
		if (dataById == null)
		{
			return;
		}
		JLANDIPLNBF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260431), dataById.IEELGIJIDAL);
		int num = 0;
		for (int i = 0; i < dataById.MJBEIBBKNIN.OMLJOLDNBOE.Count; i++)
		{
			if (num >= IAFKBGKNJAH.Count)
			{
				IAFKBGKNJAH.Add(new MJHJCPICCOD(KOAOKFEEHHA.GHHMGPGKEBD()));
			}
			IAFKBGKNJAH.get_Item(num).OEFDOBHINHI(dataById.MJBEIBBKNIN.OMLJOLDNBOE[i], (int)dataById.MJBEIBBKNIN.DNKINNAGKKE[i], 0L);
			IAFKBGKNJAH.get_Item(num).FPNPPHIPMGF(JMIBAFKJDJF: true);
			num++;
		}
		for (int j = num; j < IAFKBGKNJAH.Count; j++)
		{
			IAFKBGKNJAH.get_Item(j).FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		OOBMAFNFHCM();
	}

	[CompilerGenerated]
	private void MEMKGJNDNJP(GameObject BPHHALPPCME)
	{
		if (NBOACAOAOGN == 0 || CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		if (Singleton<HAICIEFCEOB>.Instance.GOHDJILCDKH(NBOACAOAOGN))
		{
			return;
		}
		Singleton<HAICIEFCEOB>.Instance.IDJEBOCOIAF(new List<uint> { NBOACAOAOGN }, (int ACLKPJIAEPK) =>
		{
			if (ACLKPJIAEPK.PDGJBGCPCDD())
			{
				OOBMAFNFHCM();
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			}
		});
	}

	public void OOBMAFNFHCM()
	{
		if (NBOACAOAOGN == 0)
		{
			NMLEDDFACCG.KJKHOEOBEPE(JLDANEKNAAH: false);
			BPANIINPJPH.KJKHOEOBEPE(JLDANEKNAAH: true);
			GMJGMENDLDL.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		GKKMIAGNAHD dataById = LKPKEOCIFAI.MNAEMFFIOBD.GetDataById(NBOACAOAOGN);
		if (dataById != null)
		{
			bool flag = Singleton<HAICIEFCEOB>.Instance.GOHDJILCDKH(NBOACAOAOGN);
			uint num = Singleton<HAICIEFCEOB>.Instance.NPHOPELMIEJ();
			bool flag2 = !flag && num >= dataById.IEELGIJIDAL;
			NMLEDDFACCG.KJKHOEOBEPE(flag2);
			BPANIINPJPH.KJKHOEOBEPE(!flag && !flag2);
			GMJGMENDLDL.KJKHOEOBEPE(flag);
		}
	}

	[CompilerGenerated]
	private void BDNPAPBACDB(int ACLKPJIAEPK)
	{
		if (ACLKPJIAEPK.PDGJBGCPCDD())
		{
			OOBMAFNFHCM();
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JLANDIPLNBF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Info");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		BPANIINPJPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinish");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
	}

	public void MHEEICBDOEE()
	{
		foreach (MJHJCPICCOD item in IAFKBGKNJAH)
		{
			item.MHEEICBDOEE();
		}
		IAFKBGKNJAH.Clear();
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
