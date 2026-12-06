using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NILMGEAABFC : LAFHHMMEIFI
{
	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text EANMNJCIKNF;

	private UICountdown AEAEMNGPIFA;

	private Button MFOACPGPPMN;

	private ScrollListChild GHBNELPHPCD;

	public NILMGEAABFC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BAPLPIKFMKH();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	private void ALCICBNCEED(GameObject ILBHDFODPJI)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		if (Singleton<KILCFJOMFKF>.Instance.CPFDFBDLDFF())
		{
			Vector3 zero = Vector3.zero;
			int num = Mathf.Min(3, LKPKEOCIFAI.POPKBLDKFOI.KIMKBPPEJCE.Count);
			for (int i = 0; i < num; i++)
			{
				zero.set_Item(i, (float)(int)LKPKEOCIFAI.POPKBLDKFOI.KIMKBPPEJCE[i]);
			}
			Vector3 zero2 = Vector3.zero;
			num = Mathf.Min(3, LKPKEOCIFAI.POPKBLDKFOI.EHGAKKEMNJA.Count);
			for (int j = 0; j < num; j++)
			{
				zero2.set_Item(j, (float)(int)LKPKEOCIFAI.POPKBLDKFOI.EHGAKKEMNJA[j]);
			}
			Singleton<FBMILMFLJFI>.Instance.GEIOABBAJIF(LKPKEOCIFAI.POPKBLDKFOI.JAFDAMMHJKI, KLPOLAPCBLG: false, HKHIBHNJOBM: true, zero, zero2.y);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EANMNJCIKNF = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextFit_Info");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		GHBNELPHPCD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Rewards");
	}

	public override void GCOIBHGFMOC()
	{
		for (int i = 0; i < JHDGFPINPLC.Count; i++)
		{
			JHDGFPINPLC.get_Item(i).MHEEICBDOEE();
		}
		GHBNELPHPCD.PNIJEOPHBEE();
		GIJKHKOKNJF();
		base.GCOIBHGFMOC();
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = ALCICBNCEED;
		LuaBindingNew component = MFOACPGPPMN.GetComponent<LuaBindingNew>();
		if (component != null)
		{
			Transform transform = component.GMBACJEEACH<RectTransform>("mTran_RedPoint");
			if (transform != null)
			{
				UIRedPointWatcher.FNHOIPPPNIL(transform, "Main/Activity/MaylingProcurement");
			}
		}
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = null;
	}

	public override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public override void OHFINPJHGHO()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(DFENLGALDEA);
		EANMNJCIKNF.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		uint[] array = Singleton<AGGGDPHMFMI>.Instance.ACDBAAPEGLC(FNGJOOCFPDL);
		if (array != null)
		{
			for (int i = 0; i < array.Length; i++)
			{
				MJHJCPICCOD mJHJCPICCOD = null;
				if (i < JHDGFPINPLC.Count)
				{
					mJHJCPICCOD = JHDGFPINPLC.get_Item(i);
				}
				else
				{
					mJHJCPICCOD = new MJHJCPICCOD(GHBNELPHPCD.JBJILGPFMHJ());
					JHDGFPINPLC.Add(mJHJCPICCOD);
				}
				OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(array[i]);
				mJHJCPICCOD.GIPDDBFAEND(oEDJAIAEONJ);
				mJHJCPICCOD.FPNPPHIPMGF(JMIBAFKJDJF: true);
			}
			for (int j = array.Length; j < JHDGFPINPLC.Count; j++)
			{
				JHDGFPINPLC.get_Item(j).FPNPPHIPMGF(JMIBAFKJDJF: false);
			}
		}
		base.OHFINPJHGHO();
	}
}
