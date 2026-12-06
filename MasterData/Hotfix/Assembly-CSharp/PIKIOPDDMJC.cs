using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class PIKIOPDDMJC : DBNIBECPPNB
{
	[CompilerGenerated]
	private sealed class LOKAKBJMIOB
	{
		public CAGHLJLLCAI mNewView;

		public PIKIOPDDMJC _003C_003E4__this;

		public LOKAKBJMIOB()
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
				mNewView.MKMMHBMJNEE();
				_003C_003E4__this.JFFKKOLKFMH(mNewView);
			}
		}
	}

	private AJKNCHEJGEA MOANDGMOFNN;

	private AJKNCHEJGEA FCAACPEEILD;

	public override void BCHALHMDDGC()
	{
		LOKAKBJMIOB CS_0024_003C_003E8__locals8 = new LOKAKBJMIOB();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CAGHLJLLCAI jHCEICKGPPH = new CAGHLJLLCAI(HKHNLOMKDMN);
		JHCEICKGPPH = jHCEICKGPPH;
		FIINHIBMCOD fIINHIBMCOD = JPCDKDEOKMG as FIINHIBMCOD;
		CS_0024_003C_003E8__locals8.mNewView = JHCEICKGPPH as CAGHLJLLCAI;
		CS_0024_003C_003E8__locals8.mNewView.POCADIOFKLJ(fIINHIBMCOD.CONEILLICCH, fIINHIBMCOD.JCECOLIPJCB);
		MOANDGMOFNN?.OFCHJEBIIKP();
		MOANDGMOFNN = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.6f, (object o) =>
		{
			if (CS_0024_003C_003E8__locals8.mNewView != null && CS_0024_003C_003E8__locals8.mNewView.IIOABMACGMK != null)
			{
				CS_0024_003C_003E8__locals8.mNewView.MKMMHBMJNEE();
				CS_0024_003C_003E8__locals8._003C_003E4__this.JFFKKOLKFMH(CS_0024_003C_003E8__locals8.mNewView);
			}
		});
	}

	[CompilerGenerated]
	private void HFNKFBIHDBL(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xFA*/;
	}

	public override void MHEEICBDOEE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(IHNIGKKFKBL.OnFavorPopSetupBarrier, PKHPCLHDEAN);
		if (PDOCNHDPILG.BGGDJKLMMAO.Count > 0)
		{
			PDOCNHDPILG.BGGDJKLMMAO.Dequeue();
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
		if (JHCEICKGPPH is CAGHLJLLCAI cAGHLJLLCAI)
		{
			cAGHLJLLCAI.OFCHJEBIIKP();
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

	public void AKKDMMCPAGL()
	{
		if (MOANDGMOFNN != null)
		{
			MOANDGMOFNN?.OFCHJEBIIKP();
		}
		if (FCAACPEEILD == null)
		{
			JFFKKOLKFMH(JHCEICKGPPH as CAGHLJLLCAI);
		}
	}

	public PIKIOPDDMJC(IMPPAIPJKPA IHIJNGMLPPK)
		: base(IHIJNGMLPPK)
	{
		Singleton<MessageSystemEx>.Instance.AddListener(IHNIGKKFKBL.OnFavorPopSetupBarrier, PKHPCLHDEAN);
	}

	public void JFFKKOLKFMH(CAGHLJLLCAI IEHJAENFIBM)
	{
		FCAACPEEILD?.OFCHJEBIIKP();
		FCAACPEEILD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.6f, (object BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFA*/;
		});
	}

	protected override void FAGHHFMMNLH()
	{
		OGJIJAEAKOI = "KittyCafe/KittyCafePopularTipDialog.prefab";
		HKHNLOMKDMN = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OGJIJAEAKOI);
		HKHNLOMKDMN.transform.SetParent(PDOCNHDPILG.NPPKNPJMJNP.transform);
		NBDCJEFOPML = HKHNLOMKDMN.transform;
		RectTransform component = HKHNLOMKDMN.GetComponent<RectTransform>();
		HKHNLOMKDMN.transform.localScale = Vector3.one;
		HKHNLOMKDMN.transform.localPosition = Vector3.zero;
		component.anchorMin = Vector2.zero;
		component.anchorMax = Vector2.one;
		component.offsetMin = Vector2.zero;
		component.offsetMax = Vector2.zero;
	}

	public void PKHPCLHDEAN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (Singleton<LMAIIFAKIDH>.Instance.EMELEPJJNCI)
		{
			AKKDMMCPAGL();
		}
	}
}
