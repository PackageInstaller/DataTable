using System;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;

public abstract class NMLFELCLBME : OHHIHILEOGG
{
	[CompilerGenerated]
	private sealed class EJNFFAEEIFH
	{
		public Action<NMLFELCLBME> callback;

		public NMLFELCLBME _003C_003E4__this;

		internal void FJBIPFKJGKI(GameObject go)
		{
			callback?.Invoke(_003C_003E4__this);
		}

		public EJNFFAEEIFH()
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
	private GlobalTab LAIPIHLOGFJ__BackingField;

	[CompilerGenerated]
	private bool KAEPMBNIEPC__BackingField;

	[CompilerGenerated]
	private int KIDODLABFEO__BackingField;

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
		set
		{
			KAEPMBNIEPC__BackingField = value;
		}
	}

	public int JGHOMMNALCB
	{
		[CompilerGenerated]
		get
		{
			return KIDODLABFEO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KIDODLABFEO__BackingField = value;
		}
	}

	protected virtual void FGHJMIMGFCH(bool GFDABLKFBKG)
	{
	}

	protected override void IBFLLHDMMKE()
	{
		MHCKECCEIAH.DCCGIKDBLPO(CMABLGIBKDK).onClick = null;
		base.IBFLLHDMMKE();
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		if (LNHBGBEAHIP == GFDABLKFBKG)
		{
			LoggerHelper.Error("尝试选中已选中的页签!");
			return;
		}
		LNHBGBEAHIP = GFDABLKFBKG;
		CMABLGIBKDK.interactable = !GFDABLKFBKG;
		FGHJMIMGFCH(GFDABLKFBKG);
	}

	public void KFEHMMKEJLO(Action<NMLFELCLBME> JJKNCOLEFOO)
	{
		EJNFFAEEIFH CS_0024_003C_003E8__locals4 = new EJNFFAEEIFH();
		CS_0024_003C_003E8__locals4.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		if (!CMABLGIBKDK)
		{
			LoggerHelper.Error("mButton is null!");
		}
		ButtonEventTriggerListener buttonEventTriggerListener = MHCKECCEIAH.DCCGIKDBLPO(CMABLGIBKDK);
		buttonEventTriggerListener.onClick = (ButtonEventTriggerListener.KLCLKGNOJHB)Delegate.Combine(buttonEventTriggerListener.onClick, (ButtonEventTriggerListener.KLCLKGNOJHB)((GameObject go) =>
		{
			CS_0024_003C_003E8__locals4.callback?.Invoke(CS_0024_003C_003E8__locals4._003C_003E4__this);
		}));
	}

	public virtual void LJIFGCCBABD(bool NGADOECMJMP)
	{
		if (!CMABLGIBKDK)
		{
			LoggerHelper.Error("mButton is null!");
		}
		CMABLGIBKDK.interactable = NGADOECMJMP;
	}

	public NMLFELCLBME(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		JBALMEAODIK = IIHMKDNGOAA.gameObject.GGIKAPJFCNL<GlobalTab>();
		CMABLGIBKDK = IIHMKDNGOAA.gameObject.GetComponentInChildren<Button>();
	}

	public virtual void PFCMEJCNCJO(int JFDBEBMJNEE)
	{
		JGHOMMNALCB = JFDBEBMJNEE;
	}
}
