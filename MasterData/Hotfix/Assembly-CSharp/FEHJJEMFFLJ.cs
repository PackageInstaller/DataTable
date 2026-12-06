using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FEHJJEMFFLJ : LAFHHMMEIFI
{
	private List<JIEDAACABGC> KNBJJNAEGHL = new List<JIEDAACABGC>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private UICountdown AEAEMNGPIFA;

	private Button MFOACPGPPMN;

	private ScrollListChild JHKJHEKPFEB;

	private void NFAMDIMLLCC(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
			if (!MFOJJCADFLK.FNGCCMMKDEK(dataById.BIHHIMKLKGC))
			{
				Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(int.Parse(dataById.BIHHIMKLKGC));
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		JHKJHEKPFEB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Quest");
	}

	private void HOEONJGOGON(DNJBEJGCEKM DKMPBDOFJNA = null)
	{
		List<HAJPDBCPEJG> list = LKPKEOCIFAI.HEGMKLOFHBM.GetDataById(FNGJOOCFPDL).BJHIGAPDGBP.Select((uint id) => LKPKEOCIFAI.NHLDDIDODAE.GetDataById(id)).ToList();
		list.Sort((HAJPDBCPEJG a, HAJPDBCPEJG b) => (int)(a.IHCHOJFOAAJ - b.IHCHOJFOAAJ));
		for (int num = 0; num < list.Count; num++)
		{
			if (KNBJJNAEGHL.Count <= num)
			{
				KNBJJNAEGHL.Add(new JIEDAACABGC(JHKJHEKPFEB.GHHMGPGKEBD()));
			}
			KNBJJNAEGHL.get_Item(num).PKBKGFGNFBL(list.get_Item(num));
		}
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		PPLLHILLAJP();
	}

	private void PPLLHILLAJP()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		HNPDKPBBNJF.FPNPPHIPMGF(MFOACPGPPMN, !MFOJJCADFLK.FNGCCMMKDEK(dataById.BIHHIMKLKGC));
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = NFAMDIMLLCC;
		HOEONJGOGON();
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	public override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(6003u, HOEONJGOGON);
		Singleton<MessageSystemEx>.Instance.RemoveListener(6004u, HOEONJGOGON);
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public FEHJJEMFFLJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		Singleton<MessageSystemEx>.Instance.AddListener(6003u, HOEONJGOGON);
		Singleton<MessageSystemEx>.Instance.AddListener(6004u, HOEONJGOGON);
	}
}
