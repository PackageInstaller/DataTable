using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace SkillTimeline;

[HideInMenu]
public class TimerRootPlayableAssets : PlayableAsset
{
	public int minDuration;

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		ScriptPlayable<EJCDMIPFFLM> scriptPlayable = ScriptPlayable<EJCDMIPFFLM>.Create(AGPJGJBJACB);
		EJCDMIPFFLM behaviour = scriptPlayable.GetBehaviour();
		BOKIHGAIAGG component = AGFOOEIJDHF.GetComponent<BOKIHGAIAGG>();
		if (component != null)
		{
			behaviour.NPDMGKJOMDO(component);
			return scriptPlayable;
		}
		throw new Exception(string.Format("{0}节点上找不到实现了{1}接口的脚本", AGFOOEIJDHF, "ISkillTimelineInstance"));
	}

	public TimerRootPlayableAssets()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
