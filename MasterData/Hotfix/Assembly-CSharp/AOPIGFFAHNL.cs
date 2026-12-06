using System.Collections.Generic;
using UnityEngine;

public class AOPIGFFAHNL : MLEDOEHDOAM
{
	public AEJCGNPMFAO KOAKOLGDPAL;

	public Vector3 IOJGNANLEHK;

	private List<uint> PNINGEBFIEM = new List<uint>();

	private float NLLPELMBOHJ(Vector3 GPGLDAMGHHI)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public List<uint> ABHGOMNMEBF()
	{
		return PNINGEBFIEM;
	}

	private unsafe void NBJPBKPCKHC()
	{
		List<(float, uint)> list = new List<(float, uint)>();
		foreach (KeyValuePair<uint, NAPKFPOOGCH> item2 in KOAKOLGDPAL.OCJPLHHBJCB)
		{
			if (!item2.Value.LNHHOGOKAGA.Equals(ODDNKIGFOIL.Disable))
			{
				Vector3 gPGLDAMGHHI = DMAIBPDOCDD.JOFCDBFLMNO.CMDBLAMBGPC.MKDMIICFNMN(KOAKOLGDPAL, item2.Key);
				float item = NLLPELMBOHJ(gPGLDAMGHHI);
				list.Add((item, item2.Key));
			}
		}
		list.Sort(((float, uint) x, (float, uint) y) =>
		{
			if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_000a: Stack underflow*/ = /*Error near IL_000a: Stack underflow*/;
			if (/*Error near IL_000d: Stack underflow*/ < /*Error near IL_000a: ldloc 3 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (4 > 7)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0012: Stack underflow*/ > /*Error near IL_0012: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0012: Read out of bounds.*/;
		});
		foreach (var item3 in list)
		{
			PNINGEBFIEM.Add(item3.Item2);
		}
	}

	public AOPIGFFAHNL(DGJLFHADLFC NOIDFEFDALM, AEJCGNPMFAO DCMGLKEOFEI)
		: base(NOIDFEFDALM)
	{
		EJNJEKKMDMC = 0u;
		KOAKOLGDPAL = DCMGLKEOFEI;
		IOJGNANLEHK = DMAIBPDOCDD.JOFCDBFLMNO.CMDBLAMBGPC.POHIPANFICE(DCMGLKEOFEI.KPNGOLPJMBL.BEGGJMADLDC);
		if (DCMGLKEOFEI.OCJPLHHBJCB.Count >= 2)
		{
			NBJPBKPCKHC();
		}
	}
}
