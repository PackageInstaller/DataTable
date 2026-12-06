using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HOEPHHKNBJD
{
	[CompilerGenerated]
	private sealed class NPHEMDGPICJ
	{
		public int jumpId;

		public NPHEMDGPICJ()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void IAIFNOPMAMJ()
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(jumpId);
		}
	}

	private HJBLMNHKGMG NEEBPPIPBBP;

	private uint LNELHJPOFHG;

	private Action LCFOKDFLPPJ;

	private int GBFDGLCHEBG;

	private MJHJCPICCOD JKKEIFFNNGI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ACHMCPDFFNM;

	private Text ALECGJNLLNK;

	private Text EGGFMCMCMOK;

	private Button NIBLGLHHJDN;

	private ScrollListChild KOAOKFEEHHA;

	private RectTransform GMJGMENDLDL;

	private RectTransform KKMMGECEJFO;

	private RectTransform GGAIIAMAKKJ;

	private RectTransform DFAJENCEBJF;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ACHMCPDFFNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		NIBLGLHHJDN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGoOn");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		KKMMGECEJFO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NotFinished");
		GGAIIAMAKKJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnGoOn");
		DFAJENCEBJF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Expired");
	}

	public uint OFDPLACOICL()
	{
		return LKPKEOCIFAI.PMHGDGJBHCI.GetDataById(LNELHJPOFHG)?.HBKGOOCHOOC ?? 0;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(HJBLMNHKGMG DMLAAAJAFLL, int JFDBEBMJNEE)
	{
		NEEBPPIPBBP = DMLAAAJAFLL;
		GBFDGLCHEBG = JFDBEBMJNEE;
		OOBMAFNFHCM();
	}

	[CompilerGenerated]
	private void GANEDFLGDCF(GameObject BPHHALPPCME)
	{
		LCFOKDFLPPJ?.Invoke();
	}

	public void MHEEICBDOEE()
	{
	}

	public void OOBMAFNFHCM()
	{
		if (NEEBPPIPBBP != null)
		{
			ACHMCPDFFNM.text = NEEBPPIPBBP.JKBFIAPPDKF.LOFOELMBDBM.EFBNCCHMFCE;
			EGGFMCMCMOK.text = NEEBPPIPBBP.JKBFIAPPDKF.BFMLOLHOLPC.EFBNCCHMFCE;
			uint num = NEEBPPIPBBP.DAGGMHBMIGC;
			float num2 = Mathf.Min(NEEBPPIPBBP.NAEJIDJEDKH, num);
			ALECGJNLLNK.text = $"{num2}/{num}";
			JKKEIFFNNGI.OEFDOBHINHI(OFDPLACOICL(), (int)NEEBPPIPBBP.JKBFIAPPDKF.AMAKAMGKBGM, 0L);
			AEKNPJDHLDL();
		}
	}

	public void AEKNPJDHLDL()
	{
		NPHEMDGPICJ CS_0024_003C_003E8__locals2 = new NPHEMDGPICJ();
		if (NEEBPPIPBBP == null)
		{
			return;
		}
		bool flag = NEEBPPIPBBP.BFNMHCFDELN == PNJFNFMIEAA.Received;
		GMJGMENDLDL.KJKHOEOBEPE(flag);
		JKKEIFFNNGI.FJMNGEOGJKF(flag);
		NIBLGLHHJDN.KJKHOEOBEPE(JLDANEKNAAH: false);
		KKMMGECEJFO.KJKHOEOBEPE(JLDANEKNAAH: false);
		DFAJENCEBJF.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (flag)
		{
			return;
		}
		uint num = Singleton<IPEAKAMJFIH>.Instance.GHPIDHILCPA();
		if (num != 0 && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= num)
		{
			NIBLGLHHJDN.KJKHOEOBEPE(JLDANEKNAAH: false);
			KKMMGECEJFO.KJKHOEOBEPE(JLDANEKNAAH: false);
			DFAJENCEBJF.KJKHOEOBEPE(JLDANEKNAAH: true);
			LCFOKDFLPPJ = null;
			return;
		}
		DFAJENCEBJF.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (MFOJJCADFLK.FNGCCMMKDEK(NEEBPPIPBBP.JKBFIAPPDKF.HDJGHIGNODI) || !int.TryParse(NEEBPPIPBBP.JKBFIAPPDKF.HDJGHIGNODI, out CS_0024_003C_003E8__locals2.jumpId))
		{
			NIBLGLHHJDN.KJKHOEOBEPE(JLDANEKNAAH: false);
			KKMMGECEJFO.KJKHOEOBEPE(JLDANEKNAAH: true);
			LCFOKDFLPPJ = null;
			return;
		}
		NIBLGLHHJDN.KJKHOEOBEPE(JLDANEKNAAH: true);
		KKMMGECEJFO.KJKHOEOBEPE(JLDANEKNAAH: false);
		LCFOKDFLPPJ = () =>
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(CS_0024_003C_003E8__locals2.jumpId);
		};
	}

	public HOEPHHKNBJD(Transform IIHMKDNGOAA, uint BBADBPKMNDA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LNELHJPOFHG = BBADBPKMNDA;
		JKKEIFFNNGI = new MJHJCPICCOD(KOAOKFEEHHA.GHHMGPGKEBD());
		ButtonEventTriggerListener.GMBACJEEACH(NIBLGLHHJDN).onClick = (GameObject BPHHALPPCME) =>
		{
			LCFOKDFLPPJ?.Invoke();
		};
	}

	public int CMHGEDJMCAC()
	{
		return GBFDGLCHEBG;
	}
}
