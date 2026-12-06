using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

public class IWannaSpringBlackboard : IWannaBlackboardBase
{
	public float addForce = 1f;

	public SpriteRenderer renderer;

	[JDIMOFDFJIA]
	public string style;

	public IWannaEffect flyEffect;

	public override void HOGNPFPLAKF(StringBuilder MKBCPAMGEJG)
	{
		base.HOGNPFPLAKF(MKBCPAMGEJG);
		MKBCPAMGEJG.Append($"addForce:{addForce},");
		MKBCPAMGEJG.Append("style:" + style + ",");
	}

	public override void OHKDJFJFJNC(IDictionary<string, string> DMLAAAJAFLL, bool KAKPGKPKHFL = false)
	{
		base.OHKDJFJFJNC(DMLAAAJAFLL, KAKPGKPKHFL);
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("addForce", out value))
		{
			addForce = (int)(LayerMask)(int)Convert.ToSingle(value);
		}
		if (DMLAAAJAFLL.TryGetValue("style", out value))
		{
			style = value;
		}
	}
}
