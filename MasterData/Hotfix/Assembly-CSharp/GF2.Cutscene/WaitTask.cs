using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[JDLGJJPAOKN(typeof(ActorTrack))]
[CustomStyle("SignalEmitter")]
[HideInMenu]
public class WaitTask : AsynTask
{
	public string comment;

	public float duration;

	private float m_TimeLeft;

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

	public override void KODCLKONLGO(Dictionary<string, object> BHNBFNBGGLP, int NDAMMHKAGIA)
	{
	}

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
		m_TimeLeft -= Time.deltaTime;
		IsCompleted = m_TimeLeft < 0f;
	}

	public override void MIOJLKOMEMC(IPMMENMINMA BJNGHCLFJAL, Dictionary<string, object> BHNBFNBGGLP)
	{
	}

	public override void LKAJBCHBCKB()
	{
	}

	public override void GHMPEKMPECH(IPMMENMINMA BJNGHCLFJAL, Dictionary<string, object> BHNBFNBGGLP, int NDAMMHKAGIA)
	{
	}

	public WaitTask()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEC*/;
	}

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		IsCompleted = false;
		m_TimeLeft = duration;
	}
}
