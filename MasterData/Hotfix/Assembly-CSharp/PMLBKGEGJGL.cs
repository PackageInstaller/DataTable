using System;
using System.Collections.Generic;

public sealed class PMLBKGEGJGL
{
	private readonly long FHICCBIDMND;

	private readonly BKLPKDGHJKC MKFFAMOIEAK;

	private readonly Dictionary<Type, object> NEEBPPIPBBP = new Dictionary<Type, object>();

	public unsafe long JJEIJPAPPME
	{
		get
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0005: Stack underflow*/ <= (int)(*(byte*)(nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
	}

	public void FEFCMDCNIAL<T>(T IMBDBDFDNLH)
	{
		NEEBPPIPBBP.set_Item(typeof(T), (object)IMBDBDFDNLH);
	}

	public T GMBACJEEACH<T>()
	{
		object obj;
		if (NEEBPPIPBBP.TryGetValue(typeof(T), out var value) && (obj = value) is T)
		{
			return (T)obj;
		}
		return default;
	}

	public PMLBKGEGJGL(long EBIKBKEKOHI, BKLPKDGHJKC AOFIBJHNADB = null)
	{
		FHICCBIDMND = EBIKBKEKOHI;
		MKFFAMOIEAK = AOFIBJHNADB;
	}

	public unsafe long EGMMPPMFOHG()
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0005: Stack underflow*/ <= (int)(*(byte*)(nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public BKLPKDGHJKC HFIFLMOMLHJ()
	{
		return MKFFAMOIEAK;
	}

	public bool EJFKOLNJNDA<T>(out T IMBDBDFDNLH)
	{
		if (NEEBPPIPBBP.TryGetValue(typeof(T), out var value) && value is T val)
		{
			IMBDBDFDNLH = val;
			return true;
		}
		IMBDBDFDNLH = default;
		return false;
	}
}
