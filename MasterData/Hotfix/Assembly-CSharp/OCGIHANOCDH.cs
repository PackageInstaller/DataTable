using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OCGIHANOCDH
{
	private enum ONFPBPFFIGG
	{
		ToBeDone,
		CanFetch,
		AllFetched
	}

	private const int ICCBLJHJOFB = 3;

	private List<MJHJCPICCOD> IAFKBGKNJAH = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private UICountdown DNNAPLOMOFK;

	private ScrollRect LEOHCLKBGBB;

	private RectTransform FJHBGEKFMPH;

	private RectTransform HCLKAEMHKOC;

	private RectTransform MHIFIAKPLMI;

	private Button FFMKONOGMHJ;

	private ScrollListChild FAALMOIFKAC;

	private Text HOCBFALEKIO;

	public OCGIHANOCDH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ).onClick = (GameObject o) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGashaponRewardDialog);
		};
		GMBABDPHHIL();
	}

	public void BGLOMPPCOBC(List<(uint, uint)> MJBEIBBKNIN, bool PPDJNNALMCB = false)
	{
		int num = 0;
		foreach (var item in MJBEIBBKNIN)
		{
			if (num > 3)
			{
				break;
			}
			if (num >= IAFKBGKNJAH.Count)
			{
				IAFKBGKNJAH.Add(new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD()));
			}
			IAFKBGKNJAH.get_Item(num).OEFDOBHINHI(item.Item1, (int)item.Item2, 0L);
			IAFKBGKNJAH.get_Item(num).OEHACFHOMIH(PPDJNNALMCB);
			IAFKBGKNJAH.get_Item(num).FPNPPHIPMGF(JMIBAFKJDJF: true);
			num++;
		}
		for (int i = num; i < IAFKBGKNJAH.Count; i++)
		{
			IAFKBGKNJAH.get_Item(i).FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
	}

	public void OOBMAFNFHCM()
	{
		List<(uint, uint)> list = Singleton<HAICIEFCEOB>.Instance.CECBABBLFCK();
		bool flag = list.Count > 0;
		uint num = Singleton<HAICIEFCEOB>.Instance.LNJKGBOJJID();
		bool flag2 = num == 0;
		ONFPBPFFIGG oNFPBPFFIGG = ONFPBPFFIGG.ToBeDone;
		if (flag2)
		{
			oNFPBPFFIGG = ONFPBPFFIGG.AllFetched;
			List<(uint, uint)> mJBEIBBKNIN = Singleton<HAICIEFCEOB>.Instance.AMHOJANNFEH();
			BGLOMPPCOBC(mJBEIBBKNIN, PPDJNNALMCB: true);
		}
		else if (flag)
		{
			oNFPBPFFIGG = ONFPBPFFIGG.CanFetch;
			BGLOMPPCOBC(list);
		}
		else
		{
			GKKMIAGNAHD dataById = LKPKEOCIFAI.MNAEMFFIOBD.GetDataById(num);
			List<(uint, uint)> list2 = new List<(uint, uint)>();
			for (int i = 0; i < dataById.MJBEIBBKNIN.OMLJOLDNBOE.Count; i++)
			{
				uint item = dataById.MJBEIBBKNIN.OMLJOLDNBOE[i];
				uint item2 = dataById.MJBEIBBKNIN.DNKINNAGKKE[i];
				list2.Add((item, item2));
			}
			BGLOMPPCOBC(list2);
			uint num2 = Singleton<HAICIEFCEOB>.Instance.NPHOPELMIEJ();
			uint num3 = Math.Max(0u, dataById.IEELGIJIDAL - num2);
			HOCBFALEKIO.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260423), num3);
		}
		FJHBGEKFMPH.KJKHOEOBEPE(oNFPBPFFIGG == ONFPBPFFIGG.AllFetched);
		HCLKAEMHKOC.KJKHOEOBEPE(oNFPBPFFIGG == ONFPBPFFIGG.ToBeDone);
		MHIFIAKPLMI.KJKHOEOBEPE(oNFPBPFFIGG == ONFPBPFFIGG.CanFetch);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void GMBABDPHHIL()
	{
		long jLKKOINJCJM = Singleton<HAICIEFCEOB>.Instance.POOGHFMFHID();
		DNNAPLOMOFK.ONOAKCNHNOI(260008);
		DNNAPLOMOFK.GMBABDPHHIL(jLKKOINJCJM);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DNNAPLOMOFK = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mUICountdown_Text");
		LEOHCLKBGBB = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpRewardList");
		FJHBGEKFMPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpReceived");
		HCLKAEMHKOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHint");
		MHIFIAKPLMI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpReceive");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Root");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		HOCBFALEKIO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Hint");
	}

	public void MHEEICBDOEE()
	{
		foreach (MJHJCPICCOD item in IAFKBGKNJAH)
		{
			item.MHEEICBDOEE();
		}
		IAFKBGKNJAH.Clear();
		DNNAPLOMOFK.FANBMNGPLKC();
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}
}
