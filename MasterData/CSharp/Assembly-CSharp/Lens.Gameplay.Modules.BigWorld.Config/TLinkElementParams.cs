using System;
using System.Collections.Generic;
using System.ComponentModel;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("链条")]
public class TLinkElementParams : TElementParams
{
	public enum EStartPointType
	{
		[Description("自身")]
		Self,
		[Description("子弹")]
		Bullet
	}

	public enum EEndPointType
	{
		[Description("技能目标(元素来源的技能目标)")]
		SkillTarget,
		[Description("碰撞传入")]
		ColliderTarget
	}

	public enum ELinkType
	{
		[Description("叉状")]
		ForkedLink,
		[Description("闪电链")]
		LineLink
	}

	public EStartPointType startPointType;

	public EEndPointType endPointType;

	public ELinkType linkType;

	public bool closeLink;

	public int maxLimit;

	public int interval;

	public EForkedTargetDeadProcess forkedTargetDeadProcess;

	public ELinkTargetDeadProcess linkTargetDeadProcess;

	public bool deleteChildElement;

	public int time;

	public List<TElementParams> injectElementDataList;

	public List<LinkElementEffect> linkElementEffect;

	public override EElementType EElementType => EElementType.LinkElement;

	public override Type RuntimeType => typeof(LinkElement);
}
