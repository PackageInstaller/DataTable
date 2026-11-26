using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("轨道组选择")]
public class TTrackGroupSelectElementParams : TElementParams
{
	[Label("轨道白名单")]
	public int whitelistTrackGroups;

	[Label("优先级")]
	public int priority;

	[Label("技能ID和子技能序号列表")]
	public List<SkillSubSkillPair> skillSubSkillPairs = new List<SkillSubSkillPair>();

	[Label("持续时间")]
	public int time;

	public override EElementType EElementType => EElementType.TrackGroupSelectElement;

	public override Type RuntimeType => typeof(TrackGroupSelectElement);
}
