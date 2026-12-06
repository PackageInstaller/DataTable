using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PGPKDHJCKAI
{
	private uint FJKLKANFAGL;

	private uint MABIBBNENIO;

	private uint OJNCBHLKDGO;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private GFButton FFMKONOGMHJ;

	private Animator IIELBLPBLKC;

	public void PKBKGFGNFBL(uint JDOAEINPJFL, uint JBMMCODIEGF, uint HNPMAKOFEGO)
	{
		FJKLKANFAGL = JDOAEINPJFL;
		MABIBBNENIO = JBMMCODIEGF;
		OJNCBHLKDGO = HNPMAKOFEGO;
		PPLLHILLAJP();
	}

	public PGPKDHJCKAI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	[CompilerGenerated]
	private void NHACFMIMDFA(GameObject BPHHALPPCME)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(44021u))
		{
			MLKDHFOFLBM dataById = LKPKEOCIFAI.KLJENOKHPAH.GetDataById(44021L);
			if (dataById != null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(MHCKECCEIAH.HIGIFJNJEGD(dataById));
				return;
			}
		}
		OIIOOCMHDAO.AMFGFCBLEDG(4u, MABIBBNENIO);
		Singleton<FBMILMFLJFI>.Instance.HILKGNPMFIE(FJKLKANFAGL, MABIBBNENIO);
	}

	private void PPLLHILLAJP()
	{
		IPBKBCBBFKC dataById = LKPKEOCIFAI.BKAOPPINNMM.GetDataById(OJNCBHLKDGO);
		DCLHIBHKHKB.text = dataById.KDCDFEHNMNA.EFBNCCHMFCE;
		ALECGJNLLNK.text = "0/1";
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = (GameObject BPHHALPPCME) =>
		{
			if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(44021u))
				{
					MLKDHFOFLBM dataById2 = LKPKEOCIFAI.KLJENOKHPAH.GetDataById(44021L);
					if (dataById2 != null)
					{
						PDOCNHDPILG.DLPJCGHFIBL(MHCKECCEIAH.HIGIFJNJEGD(dataById2));
						return;
					}
				}
				OIIOOCMHDAO.AMFGFCBLEDG(4u, MABIBBNENIO);
				Singleton<FBMILMFLJFI>.Instance.HILKGNPMFIE(FJKLKANFAGL, MABIBBNENIO);
			}
		};
		if (Singleton<BNCAOIBMLMO>.Instance.CMAFFHBPGBL(FJKLKANFAGL, MABIBBNENIO, OJNCBHLKDGO))
		{
			ALECGJNLLNK.text = "1/1";
			IIELBLPBLKC.SetBool("Complete", value: true);
		}
		else
		{
			IIELBLPBLKC.SetBool("Complete", value: false);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
