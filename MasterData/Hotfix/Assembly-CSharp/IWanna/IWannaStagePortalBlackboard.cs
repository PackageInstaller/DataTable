using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

public class IWannaStagePortalBlackboard : IWannaBlackboardBase
{
	public uint targetStageId;

	public SpriteRenderer renderer;

	[JDIMOFDFJIA]
	public string style;

	public IWannaStagePortalBlackboard()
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

	public override void HOGNPFPLAKF(StringBuilder MKBCPAMGEJG)
	{
		base.HOGNPFPLAKF(MKBCPAMGEJG);
		MKBCPAMGEJG.Append($"targetStageId:{targetStageId},");
		MKBCPAMGEJG.Append("style:" + style + ",");
	}

	public override void OHKDJFJFJNC(IDictionary<string, string> DMLAAAJAFLL, bool KAKPGKPKHFL = false)
	{
		base.OHKDJFJFJNC(DMLAAAJAFLL, KAKPGKPKHFL);
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("targetStageId", out value))
		{
			targetStageId = Convert.ToUInt32(value);
		}
		if (DMLAAAJAFLL.TryGetValue("style", out value))
		{
			style = value;
		}
	}
}
