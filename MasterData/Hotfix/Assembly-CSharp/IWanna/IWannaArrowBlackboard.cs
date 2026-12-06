using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

public class IWannaArrowBlackboard : IWannaBlackboardBase
{
	public Transform ArrowTarget;

	[Range(0f, 360f)]
	public int ArrowAngle;

	private void HDOFNMOACJN()
	{
		Vector3 eulerAngles = ArrowTarget.eulerAngles;
		eulerAngles.z = ArrowAngle;
		ArrowTarget.eulerAngles = eulerAngles;
	}

	public override void HOGNPFPLAKF(StringBuilder MKBCPAMGEJG)
	{
		base.HOGNPFPLAKF(MKBCPAMGEJG);
		MKBCPAMGEJG.Append($"ArrowAngle:{ArrowAngle},");
	}

	public IWannaArrowBlackboard()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void OHKDJFJFJNC(IDictionary<string, string> DMLAAAJAFLL, bool KAKPGKPKHFL = false)
	{
		base.OHKDJFJFJNC(DMLAAAJAFLL, KAKPGKPKHFL);
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("ArrowAngle", out value))
		{
			ArrowAngle = Convert.ToInt32(value);
		}
		HDOFNMOACJN();
	}
}
