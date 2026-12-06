using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BNMFIKHDLJC
{
	[CompilerGenerated]
	private sealed class OLELMOCEFDA
	{
		public BNMFIKHDLJC _003C_003E4__this;

		public PFBGCEMMBHO data;

		internal void IONALCKIEOG(string s, UnityEngine.Object o, object arg)
		{
			if (o != null)
			{
				_003C_003E4__this.FOBCCEGPHCE.sprite = o as Sprite;
			}
			else
			{
				_003C_003E4__this.FOBCCEGPHCE.sprite = APCFNMEIDEM.LAOOBNDFENL(data.KOEOHACHIOF);
			}
			_003C_003E4__this.FOBCCEGPHCE.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		}

		public OLELMOCEFDA()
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
	}

	private uint IHCHOJFOAAJ;

	private bool MLAEJJNBIAI = true;

	private Action EKKHGACDHMG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton BHMBNPHKLKN;

	private RectTransform PMGIGMFDFMD;

	private Text DCLHIBHKHKB;

	private Image FOBCCEGPHCE;

	private RectTransform HDNOCBKKKCH;

	private RectTransform CMELPBOCLDG;

	private RectTransform NGAHDLCHJLE;

	private Image DMNCJAGECHH;

	public uint BJHIGAPDGBP => IHCHOJFOAAJ;

	public void CNOJEBGJKCK()
	{
		PMGIGMFDFMD.gameObject.KLCJCELOAKB(IHCHOJFOAAJ == Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM);
		PFBGCEMMBHO dataById = LKPKEOCIFAI.LLKMNGDBMOL.GetDataById(IHCHOJFOAAJ);
		MLAEJJNBIAI = true;
		if (dataById.FJOHFBDLKDH != 0)
		{
			MLAEJJNBIAI = Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(dataById.FJOHFBDLKDH);
		}
		if (IHCHOJFOAAJ == Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM && dataById.PAPJDGEPNMB != 1 && !Singleton<EBENCENPCAO>.Instance.HCFECCJGCEL(IHCHOJFOAAJ))
		{
			Singleton<EBENCENPCAO>.Instance.PGKGBGNCNJB(IHCHOJFOAAJ);
			HDNOCBKKKCH.gameObject.SetActive(value: false);
		}
		HDNOCBKKKCH.gameObject.SetActive(dataById.PAPJDGEPNMB != 1 && MLAEJJNBIAI && !Singleton<EBENCENPCAO>.Instance.HCFECCJGCEL(IHCHOJFOAAJ));
		NGAHDLCHJLE.gameObject.KLCJCELOAKB(!MLAEJJNBIAI);
	}

	public void PKBKGFGNFBL(PFBGCEMMBHO DMLAAAJAFLL, Action EKKHGACDHMG)
	{
		OLELMOCEFDA CS_0024_003C_003E8__locals10 = new OLELMOCEFDA();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.data = DMLAAAJAFLL;
		IHCHOJFOAAJ = CS_0024_003C_003E8__locals10.data.IHCHOJFOAAJ;
		this.EKKHGACDHMG = EKKHGACDHMG;
		DCLHIBHKHKB.text = CS_0024_003C_003E8__locals10.data.LOFOELMBDBM.EFBNCCHMFCE;
		FOBCCEGPHCE.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		APCFNMEIDEM.NAPOIKEJFPP("CommandCenterBgPic/" + CS_0024_003C_003E8__locals10.data.KOEOHACHIOF, (string s, UnityEngine.Object o, object arg) =>
		{
			if (o != null)
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.FOBCCEGPHCE.sprite = o as Sprite;
			}
			else
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.FOBCCEGPHCE.sprite = APCFNMEIDEM.LAOOBNDFENL(CS_0024_003C_003E8__locals10.data.KOEOHACHIOF);
			}
			CS_0024_003C_003E8__locals10._003C_003E4__this.FOBCCEGPHCE.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		});
		ILHJJCKDBCP(CS_0024_003C_003E8__locals10.data.PAPJDGEPNMB);
		CNOJEBGJKCK();
	}

	private void ILHJJCKDBCP(uint NFJGKJEPKJG)
	{
		if (NFJGKJEPKJG == 1 || NFJGKJEPKJG == 4 || NFJGKJEPKJG == 5 || NFJGKJEPKJG == 6 || NFJGKJEPKJG == 7 || NFJGKJEPKJG == 8)
		{
			CMELPBOCLDG.KJKHOEOBEPE(JLDANEKNAAH: true);
			string text = "Img_CommandCenteBgChange_Icon";
			if (NFJGKJEPKJG == 6)
			{
				text = "Img_CommandCenteBgChange_Skin3D";
			}
			DMNCJAGECHH.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/CommandCenterBg/" + text);
		}
		else
		{
			CMELPBOCLDG.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public void NKKEJDKGIKJ(bool JGOFOKFGDKI)
	{
		if (JGOFOKFGDKI && MLAEJJNBIAI && IHCHOJFOAAJ != Singleton<EBENCENPCAO>.Instance.IENFAKKIPEM && !Singleton<EBENCENPCAO>.Instance.HCFECCJGCEL(IHCHOJFOAAJ))
		{
			Singleton<EBENCENPCAO>.Instance.PGKGBGNCNJB(IHCHOJFOAAJ);
			HDNOCBKKKCH.gameObject.SetActive(value: false);
		}
		BHMBNPHKLKN.interactable = !JGOFOKFGDKI;
	}

	private void CJCNLDHHCFA(GameObject BPHHALPPCME)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL(0.5f);
			if (EKKHGACDHMG != null)
			{
				EKKHGACDHMG();
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public BNMFIKHDLJC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(BHMBNPHKLKN).onClick = CJCNLDHHCFA;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		PMGIGMFDFMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Selected");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		CMELPBOCLDG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Type");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		DMNCJAGECHH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Type");
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}
}
