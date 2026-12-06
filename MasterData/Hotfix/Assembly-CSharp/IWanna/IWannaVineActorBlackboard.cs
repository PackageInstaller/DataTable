using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

public class IWannaVineActorBlackboard : IWannaBlackboardBase
{
	public BoxCollider2D collider;

	public IWannaEffect effect;

	public SpriteRenderer renderer;

	[JDIMOFDFJIA]
	public string style;

	public float closeColliderTime = 0.05f;

	protected override void DOOCCEOCFCO()
	{
		base.DOOCCEOCFCO();
	}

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
