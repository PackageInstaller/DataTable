using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

public class IWannaSavePointBlackboard : IWannaBlackboardBase
{
	public int CheckPointId = 1;

	public bool IsFakePoint;

	[JDIMOFDFJIA]
	public string style = "1";

	public IWannaEffect ActiveEffec;

	public SpriteRenderer renderer;

	public override void HOGNPFPLAKF(StringBuilder MKBCPAMGEJG)
	{
		base.HOGNPFPLAKF(MKBCPAMGEJG);
		MKBCPAMGEJG.Append($"CheckPointId:{CheckPointId},");
		MKBCPAMGEJG.Append($"IsFakePoint:{(IsFakePoint ? 1u : 0u)},");
		MKBCPAMGEJG.Append("style:" + style + ",");
	}

	public override void OHKDJFJFJNC(IDictionary<string, string> DMLAAAJAFLL, bool KAKPGKPKHFL = false)
	{
		base.OHKDJFJFJNC(DMLAAAJAFLL, KAKPGKPKHFL);
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("CheckPointId", out value))
		{
			CheckPointId = BGEHJPHGIKO(value);
		}
		if (DMLAAAJAFLL.TryGetValue("IsFakePoint", out value))
		{
			IsFakePoint = CKIFJINKFBM(value);
		}
		if (DMLAAAJAFLL.TryGetValue("style", out value))
		{
			style = value;
		}
	}
}
