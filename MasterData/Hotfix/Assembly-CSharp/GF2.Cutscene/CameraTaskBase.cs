using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[JDLGJJPAOKN(typeof(CameraTrack))]
[CustomStyle("SignalEmitter")]
[HideInMenu]
public class CameraTaskBase : AsynTask
{
	public bool CanInterrupt;

	[CompilerGenerated]
	private bool HFIAGJDPCIJ__BackingField;

	public override bool IsCompleted
	{
		[CompilerGenerated]
		get
		{
			return HFIAGJDPCIJ__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			HFIAGJDPCIJ__BackingField = value;
		}
	}

	public CameraTaskBase()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEC*/;
	}

	public override void GHMPEKMPECH(IPMMENMINMA BJNGHCLFJAL, Dictionary<string, object> BHNBFNBGGLP, int NDAMMHKAGIA)
	{
	}

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		if (Active)
		{
			IsCompleted = true;
		}
	}

	public override void KODCLKONLGO(Dictionary<string, object> BHNBFNBGGLP, int NDAMMHKAGIA)
	{
	}

	public override void LKAJBCHBCKB()
	{
	}

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
	}

	public override void MIOJLKOMEMC(IPMMENMINMA BJNGHCLFJAL, Dictionary<string, object> BHNBFNBGGLP)
	{
	}
}
