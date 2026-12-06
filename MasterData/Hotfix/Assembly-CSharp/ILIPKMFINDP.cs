using System;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;

public abstract class ILIPKMFINDP<TEnum> : OHHIHILEOGG where TEnum : Enum
{
	[CompilerGenerated]
	private sealed class LILMEBKNJBE
	{
		public Action<global::ILIPKMFINDP<TEnum>> callback;

		public global::ILIPKMFINDP<TEnum> _003C_003E4__this;

		internal void FJBIPFKJGKI(GameObject go)
		{
			callback?.Invoke(_003C_003E4__this);
		}

		public LILMEBKNJBE()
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

	[CompilerGenerated]
	private sealed class KNMBPFDBJAA
	{
		public Action<global::ILIPKMFINDP<TEnum>> callback;

		public global::ILIPKMFINDP<TEnum> _003C_003E4__this;

		public KNMBPFDBJAA()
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

		internal void ABDCEHOLPHG(GameObject go)
		{
			callback?.Invoke(_003C_003E4__this);
		}
	}

	[CompilerGenerated]
	private GlobalTab LAIPIHLOGFJ__BackingField;

	[CompilerGenerated]
	private bool KAEPMBNIEPC__BackingField;

	[CompilerGenerated]
	private TEnum GMHJBFPBMDF__BackingField;

	private readonly Button CMABLGIBKDK;

	public GlobalTab JBALMEAODIK
	{
		[CompilerGenerated]
		get
		{
			return LAIPIHLOGFJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LAIPIHLOGFJ__BackingField = value;
		}
	}

	public bool LNHBGBEAHIP
	{
		[CompilerGenerated]
		get
		{
			return KAEPMBNIEPC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KAEPMBNIEPC__BackingField = value;
		}
	}

	public TEnum CFAFBBKOGLP
	{
		[CompilerGenerated]
		get
		{
			return GMHJBFPBMDF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GMHJBFPBMDF__BackingField = value;
		}
	}

	public void MMMEEOMOGDL(TEnum OLPJCDCCCHI)
	{
		CFAFBBKOGLP = OLPJCDCCCHI;
		OHDNOGJGOEC(CFAFBBKOGLP);
	}

	public void OFGHPEHAJFA(Action<global::ILIPKMFINDP<TEnum>> JJKNCOLEFOO)
	{
		KNMBPFDBJAA CS_0024_003C_003E8__locals4 = new KNMBPFDBJAA();
		CS_0024_003C_003E8__locals4.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		if ((bool)CMABLGIBKDK)
		{
			MHCKECCEIAH.DCCGIKDBLPO(CMABLGIBKDK).onClick = (GameObject go) =>
			{
				CS_0024_003C_003E8__locals4.callback?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this);
			};
		}
	}

	public ILIPKMFINDP(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		JBALMEAODIK = IIHMKDNGOAA.gameObject.GGIKAPJFCNL<GlobalTab>();
		CMABLGIBKDK = IIHMKDNGOAA.gameObject.GetComponentInChildren<Button>();
	}

	protected override void IBFLLHDMMKE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(CMABLGIBKDK).onClick = null;
		base.IBFLLHDMMKE();
	}

	protected virtual void OHDNOGJGOEC(TEnum OLPJCDCCCHI)
	{
	}

	public ILIPKMFINDP()
		: base(null)
	{
	}

	public virtual void LJIFGCCBABD(bool NGADOECMJMP)
	{
		if (!CMABLGIBKDK)
		{
			LoggerHelper.Error("mButton is null!");
		}
		else
		{
			CMABLGIBKDK.interactable = NGADOECMJMP;
		}
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		if (LNHBGBEAHIP == GFDABLKFBKG)
		{
			LoggerHelper.Error("尝试选中已选中的页签!");
			return;
		}
		LNHBGBEAHIP = GFDABLKFBKG;
		if ((bool)CMABLGIBKDK)
		{
			CMABLGIBKDK.interactable = !GFDABLKFBKG;
		}
		FGHJMIMGFCH(GFDABLKFBKG);
	}

	protected virtual void FGHJMIMGFCH(bool GFDABLKFBKG)
	{
	}

	public void KFEHMMKEJLO(Action<global::ILIPKMFINDP<TEnum>> JJKNCOLEFOO)
	{
		LILMEBKNJBE CS_0024_003C_003E8__locals4 = new LILMEBKNJBE();
		CS_0024_003C_003E8__locals4.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		if ((bool)CMABLGIBKDK)
		{
			ButtonEventTriggerListener buttonEventTriggerListener = MHCKECCEIAH.DCCGIKDBLPO(CMABLGIBKDK);
			buttonEventTriggerListener.onClick = (ButtonEventTriggerListener.KLCLKGNOJHB)Delegate.Combine(buttonEventTriggerListener.onClick, (ButtonEventTriggerListener.KLCLKGNOJHB)((GameObject go) =>
			{
				CS_0024_003C_003E8__locals4.callback?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this);
			}));
		}
	}
}
