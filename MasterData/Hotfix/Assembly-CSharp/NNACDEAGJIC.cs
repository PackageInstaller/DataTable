using System;
using System.Collections.Generic;

public sealed class NNACDEAGJIC : FMABEJIKOKB
{
	private readonly JCKPLGDOFHB NEEBPPIPBBP;

	public Dictionary<CCOKNHBKJJI, int> HDLEFMLFPFO = new Dictionary<CCOKNHBKJJI, int>();

	public NNACDEAGJIC(BDMBBEEBBJP AGFOOEIJDHF)
		: base(AGFOOEIJDHF)
	{
		NEEBPPIPBBP = GIHKAGKCKEL.ENJLGCDCFFB<JCKPLGDOFHB>();
	}

	public void DHHDJNEJNFO(int HMFCLHPGJDH, CCOKNHBKJJI PAPJDGEPNMB)
	{
		HDLEFMLFPFO.TryGetValue(PAPJDGEPNMB, out var value);
		if (HMFCLHPGJDH != value)
		{
			int num = HMFCLHPGJDH ^ value;
			int dFLCBDJOBMI = ~value & num;
			int mMOEDBACPKK = value & num;
			HDLEFMLFPFO.set_Item(PAPJDGEPNMB, HMFCLHPGJDH);
			ADNPBMLOBBP(num, dFLCBDJOBMI, mMOEDBACPKK, PAPJDGEPNMB);
		}
	}

	private void ADNPBMLOBBP(int NMLMBKMNBOF, int DFLCBDJOBMI, int MMOEDBACPKK, CCOKNHBKJJI PAPJDGEPNMB)
	{
		NEEBPPIPBBP.HHMNOEPBGNG(PAPJDGEPNMB, NMLMBKMNBOF);
		GIHKAGKCKEL.GCKMBLNNGPO.DJGIEFHKCNL((AKJNACLOBKG item, int _changeTags, int _enterTags, int _leaveTags, CCOKNHBKJJI _type) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ < /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0008: ldloc 0 (out-of-bounds)*/;
			/*Error near IL_0009: Unknown opcode: 0xE4*/;
		}, NMLMBKMNBOF, DFLCBDJOBMI, MMOEDBACPKK, PAPJDGEPNMB);
		GIHKAGKCKEL.DIMLPEDMIBI.GCKMBLNNGPO.DJGIEFHKCNL((AKJNACLOBKG item, int _changeTags, int _enterTags, int _leaveTags, CCOKNHBKJJI _type) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ < /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0008: ldloc 0 (out-of-bounds)*/;
			/*Error near IL_0009: Unknown opcode: 0xE4*/;
		}, NMLMBKMNBOF, DFLCBDJOBMI, MMOEDBACPKK, PAPJDGEPNMB);
	}

	public override void Init()
	{
		DHHDJNEJNFO(NEEBPPIPBBP.JDFDIFOJBFH, CCOKNHBKJJI.Action);
		DHHDJNEJNFO(NEEBPPIPBBP.LNCIBKPCABF, CCOKNHBKJJI.Function);
	}

	public override void Destroy()
	{
		HDLEFMLFPFO.Clear();
	}

	public bool PLMDNFIBIJF<TEnum>(TEnum DCNCKLOKFJM) where TEnum : Enum
	{
		foreach (int value in HDLEFMLFPFO.Values)
		{
			if ((value & DCNCKLOKFJM.GetHashCode()) > 0)
			{
				return true;
			}
		}
		return false;
	}

	public bool PLMDNFIBIJF<TEnum>(TEnum DCNCKLOKFJM, CCOKNHBKJJI PAPJDGEPNMB) where TEnum : Enum
	{
		if (HDLEFMLFPFO.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return (value & DCNCKLOKFJM.GetHashCode()) > 0;
		}
		return false;
	}
}
