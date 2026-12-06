using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KLALALBIPIB
{
	[CompilerGenerated]
	private sealed class PMMLOGEGJCO
	{
		public Action<KLALALBIPIB> onClick;

		public KLALALBIPIB _003C_003E4__this;

		internal void IONALCKIEOG(GameObject o)
		{
			onClick?.Invoke(_003C_003E4__this);
			_003C_003E4__this.NKKEJDKGIKJ(BBIDFCCAKMM: true);
		}

		public PMMLOGEGJCO()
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

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BALPIFAECBK;

	private GFButton FFMKONOGMHJ;

	private RectTransform HCCCMKBBEIF;

	private RectTransform CMKLGAFEKJI;

	private RectTransform ENMINDNPMPG;

	private Image MCLCEDOAKLC;

	private RectTransform GHKALPAAAAH;

	private RectTransform BDBDCNCIHKE;

	private RectTransform MKKEIDMEBCP;

	[CompilerGenerated]
	private GHCJGELIJML BPBGDNJIFKH__BackingField;

	public GHCJGELIJML LDAEOACEHHM
	{
		[CompilerGenerated]
		get
		{
			return BPBGDNJIFKH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BPBGDNJIFKH__BackingField = value;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		CMKLGAFEKJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIcon");
		ENMINDNPMPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpState");
		MCLCEDOAKLC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_State");
		GHKALPAAAAH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Loop");
		BDBDCNCIHKE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TimeLimit_1");
		MKKEIDMEBCP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TimeoutFail");
	}

	public void NKKEJDKGIKJ(bool BBIDFCCAKMM)
	{
		FFMKONOGMHJ.interactable = !BBIDFCCAKMM;
	}

	public KLALALBIPIB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(GHCJGELIJML BBBCBJOMFIE, Action<KLALALBIPIB> FAPMMFAGJFE, bool OLKMELEKANL = true)
	{
		PMMLOGEGJCO CS_0024_003C_003E8__locals5 = new PMMLOGEGJCO();
		CS_0024_003C_003E8__locals5.onClick = FAPMMFAGJFE;
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		LDAEOACEHHM = BBBCBJOMFIE;
		BALPIFAECBK.text = BBBCBJOMFIE.MOLMKCBPIAH;
		BDBDCNCIHKE.KJKHOEOBEPE(BBBCBJOMFIE.KNNGFDLJCNI);
		IBANJAHEGHE(BBBCBJOMFIE, OLKMELEKANL);
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = (GameObject o) =>
		{
			CS_0024_003C_003E8__locals5.onClick?.Invoke(CS_0024_003C_003E8__locals5._003C_003E4__this);
			CS_0024_003C_003E8__locals5._003C_003E4__this.NKKEJDKGIKJ(BBIDFCCAKMM: true);
		};
	}

	private void IBANJAHEGHE(GHCJGELIJML BBBCBJOMFIE, bool OLKMELEKANL)
	{
		bool flag = BBBCBJOMFIE.CEPHLFDJMMO();
		MKKEIDMEBCP.KJKHOEOBEPE(flag);
		if (flag)
		{
			MCLCEDOAKLC.KJKHOEOBEPE(JLDANEKNAAH: false);
			GHKALPAAAAH.KJKHOEOBEPE(JLDANEKNAAH: false);
			ENMINDNPMPG.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		ENMINDNPMPG.KJKHOEOBEPE(JLDANEKNAAH: true);
		OOJNGADBFIK.DDKIEOPNEJF(BBBCBJOMFIE, out var ONKHCFCMHDE);
		string gKDIGOENCBN = ONKHCFCMHDE.GKDIGOENCBN;
		Sprite sprite = (string.IsNullOrEmpty(gKDIGOENCBN) ? null : APCFNMEIDEM.FMDKIMCMDMB(gKDIGOENCBN));
		MCLCEDOAKLC.sprite = sprite;
		MCLCEDOAKLC.color = Color.white;
		bool jLDANEKNAAH = OLKMELEKANL && JCFBEKBMEJI.DALEECININJ?.HGDPGLJBLDN().DBOHNGAAECE == BBBCBJOMFIE.NIGNAOPNOIE;
		GHKALPAAAAH.KJKHOEOBEPE(jLDANEKNAAH);
		MCLCEDOAKLC.KJKHOEOBEPE(sprite != null && (BBBCBJOMFIE.BFNMHCFDELN == PABGMDOBDPM.CanAccept || BBBCBJOMFIE.BFNMHCFDELN == PABGMDOBDPM.CanFinish));
	}
}
