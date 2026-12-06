using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

public class IWannaTargetDummyBlackboard : IWannaBlackboardBase
{
	public Color dummyColor = Color.blue;

	public SpriteRenderer renderer;

	[JDIMOFDFJIA]
	public string style;

	public IWannaEffect destroyEffect;

	public Transform targetRoot;

	public override void OHKDJFJFJNC(IDictionary<string, string> DMLAAAJAFLL, bool KAKPGKPKHFL = false)
	{
		base.OHKDJFJFJNC(DMLAAAJAFLL, KAKPGKPKHFL);
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("style", out value))
		{
			style = value;
		}
	}

	public override void HOGNPFPLAKF(StringBuilder MKBCPAMGEJG)
	{
		base.HOGNPFPLAKF(MKBCPAMGEJG);
		MKBCPAMGEJG.Append("style:" + style + ",");
	}
}
