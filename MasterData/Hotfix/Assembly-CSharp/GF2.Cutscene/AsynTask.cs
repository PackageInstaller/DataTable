using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[HideInMenu]
public abstract class AsynTask : Marker, NHENHDLFBDA, INotification
{
	public bool Active = true;

	public unsafe PropertyName id
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0x24*/;
		}
	}

	public abstract bool IsCompleted { get; protected set; }

	public abstract void MIOJLKOMEMC(IPMMENMINMA BJNGHCLFJAL, Dictionary<string, object> BHNBFNBGGLP);

	public abstract void KODCLKONLGO(Dictionary<string, object> BHNBFNBGGLP, int NDAMMHKAGIA);

	public abstract void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL);

	public abstract void GHMPEKMPECH(IPMMENMINMA BJNGHCLFJAL, Dictionary<string, object> BHNBFNBGGLP, int NDAMMHKAGIA);

	public abstract void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL);

	public abstract void LKAJBCHBCKB();
}
