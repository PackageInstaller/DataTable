using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class FOCHJNGFOKG : DBNIBECPPNB
{
	[CompilerGenerated]
	private sealed class HIGNABBGKND
	{
		public OCPKKPNJIOO mNewView;

		public FOCHJNGFOKG _003C_003E4__this;

		public HIGNABBGKND()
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

		internal void ENIIMKHADLE(object o)
		{
			if (mNewView != null && mNewView.IIOABMACGMK != null)
			{
				mNewView.NEBDBCJMFPL();
				_003C_003E4__this.JFFKKOLKFMH(mNewView);
			}
		}
	}

	private AJKNCHEJGEA MOANDGMOFNN;

	private AJKNCHEJGEA FCAACPEEILD;

	public uint EFFDNCPLLKG;

	public override void BCHALHMDDGC()
	{
		HIGNABBGKND CS_0024_003C_003E8__locals9 = new HIGNABBGKND();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		OCPKKPNJIOO jHCEICKGPPH = new OCPKKPNJIOO(HKHNLOMKDMN);
		JHCEICKGPPH = jHCEICKGPPH;
		CS_0024_003C_003E8__locals9.mNewView = JHCEICKGPPH as OCPKKPNJIOO;
		CS_0024_003C_003E8__locals9.mNewView.PKBKGFGNFBL();
		CS_0024_003C_003E8__locals9.mNewView.JNAEGLFNPDG(IDJOLHPECMD: true);
		EFFDNCPLLKG = Singleton<BNBBMLJDNKF>.Instance.APPDANDKMMN;
		MOANDGMOFNN?.OFCHJEBIIKP();
		MOANDGMOFNN = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.8f, (object o) =>
		{
			if (CS_0024_003C_003E8__locals9.mNewView != null && CS_0024_003C_003E8__locals9.mNewView.IIOABMACGMK != null)
			{
				CS_0024_003C_003E8__locals9.mNewView.NEBDBCJMFPL();
				CS_0024_003C_003E8__locals9._003C_003E4__this.JFFKKOLKFMH(CS_0024_003C_003E8__locals9.mNewView);
			}
		});
	}

	protected override void FAGHHFMMNLH()
	{
		OGJIJAEAKOI = "Lobby/LobbyMainDailyQuestItem.prefab";
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
		HKHNLOMKDMN.transform.SetParent(PDOCNHDPILG.INNJIBOEGIB.transform);
		NBDCJEFOPML = HKHNLOMKDMN.transform;
		RectTransform component = HKHNLOMKDMN.GetComponent<RectTransform>();
		HKHNLOMKDMN.transform.localScale = Vector3.one;
		HKHNLOMKDMN.transform.localPosition = Vector3.zero;
		component.anchorMin = Vector2.zero;
		component.anchorMax = Vector2.one;
		component.offsetMin = Vector2.zero;
		component.offsetMax = Vector2.zero;
	}

	[CompilerGenerated]
	private void JOAPBNCHOJH(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xFA*/;
	}

	public void JFFKKOLKFMH(OCPKKPNJIOO IEHJAENFIBM)
	{
		FCAACPEEILD?.OFCHJEBIIKP();
		FCAACPEEILD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2.35f, (object BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFA*/;
		});
	}

	public FOCHJNGFOKG(IMPPAIPJKPA DMLAAAJAFLL)
		: base(DMLAAAJAFLL)
	{
	}

	public override void MHEEICBDOEE()
	{
		EFFDNCPLLKG = 0u;
		if (PDOCNHDPILG.AFAJHBBIDDF.Count > 0)
		{
			PDOCNHDPILG.AFAJHBBIDDF.Dequeue();
		}
		base.MHEEICBDOEE();
		if (FCAACPEEILD != null)
		{
			FCAACPEEILD.OFCHJEBIIKP();
		}
		if (MOANDGMOFNN != null)
		{
			MOANDGMOFNN.OFCHJEBIIKP();
		}
	}

	public void OFCHJEBIIKP()
	{
		if (JHCEICKGPPH is OCPKKPNJIOO oCPKKPNJIOO)
		{
			oCPKKPNJIOO.OFCHJEBIIKP();
		}
		if (FCAACPEEILD != null)
		{
			FCAACPEEILD.OFCHJEBIIKP();
		}
		if (MOANDGMOFNN != null)
		{
			MOANDGMOFNN.OFCHJEBIIKP();
		}
	}
}
