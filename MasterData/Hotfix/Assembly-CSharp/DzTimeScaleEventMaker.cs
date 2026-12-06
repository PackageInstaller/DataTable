using DefaultNamespace.Timeline.DarkSpace;
using UnityEngine;
using UnityEngine.Serialization;

public class DzTimeScaleEventMaker : DzAnimEventMarkerBase
{
	[FormerlySerializedAs("Speed")]
	[FormerlySerializedAs("Scale")]
	public float TimeScale = 1f;

	public new unsafe PropertyName id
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

	public override void HPEMFOAJBLD(PDGBPOHCJPD CDJLGOEDNMD)
	{
		if (DebugCenter.Instance != null)
		{
			DebugCenter.Instance.MLOELOEPCIB(TimeScale);
		}
	}
}
