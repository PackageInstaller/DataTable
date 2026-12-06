using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

public class IWannaSpikesBlackboard : IWannaBlackboardBase
{
	public int damage = 1;

	[JDIMOFDFJIA]
	public string style;

	public SpriteRenderer renderer;

	private static string IBLFJGAKIHF = "Coll_1";

	private static Dictionary<string, string> HJHGADLKHDC = new Dictionary<string, string>
	{
		{ "1", "Coll_1" },
		{ "2", "Coll_2" },
		{ "3", "Coll_3" },
		{ "4", "Coll_2" },
		{ "5", "Coll_4" }
	};

	public override void OHKDJFJFJNC(IDictionary<string, string> DMLAAAJAFLL, bool KAKPGKPKHFL = false)
	{
		base.OHKDJFJFJNC(DMLAAAJAFLL, KAKPGKPKHFL);
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("style", out value))
		{
			style = value;
		}
		if (!MFOJJCADFLK.FNGCCMMKDEK(style) && HJHGADLKHDC.TryGetValue(style, out var value2))
		{
			Transform transform = base.transform.Find("Root/Coll/" + value2);
			if (transform != null)
			{
				actorCollider.KJKHOEOBEPE(JLDANEKNAAH: false);
				actorCollider = transform.gameObject.GetComponent<ActorCollider2D>();
				actorCollider.KJKHOEOBEPE(JLDANEKNAAH: true);
				if (actorCollider != null)
				{
					actorCollider.c2d.isTrigger = true;
				}
			}
		}
		else
		{
			base.transform.Find("Root/Coll/" + IBLFJGAKIHF).KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public override void HOGNPFPLAKF(StringBuilder MKBCPAMGEJG)
	{
		base.HOGNPFPLAKF(MKBCPAMGEJG);
		MKBCPAMGEJG.Append("style:" + style + ",");
	}
}
