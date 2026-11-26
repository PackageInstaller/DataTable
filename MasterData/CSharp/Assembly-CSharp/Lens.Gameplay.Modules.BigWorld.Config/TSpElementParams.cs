using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.Common.Tools;

namespace Lens.Gameplay.Modules.BigWorld.Config;

[Serializable]
[Label("能量")]
public class TSpElementParams : TElementParams
{
	public enum RecoverType
	{
		Sp,
		WarPath,
		SwitchEnergyPoint,
		CoolDown
	}

	public enum ESwitchEnergyPointType
	{
		Add,
		Set,
		SetMax
	}

	public enum ECDRecoveryType
	{
		Fixed,
		Percentage
	}

	public enum ERecoverTagType
	{
		[Description("攻击回能")]
		AttackRecoverySp,
		[Description("自动回能")]
		AutoRecoverySp,
		Other
	}

	public enum ESPShareType
	{
		NoShare,
		ShareHalf,
		ShareAll
	}

	[Label("回复类型")]
	public RecoverType recoverType;

	public ERecoverTagType recoverTagType;

	[Label("SP/后台英雄共享类型")]
	public ESPShareType shareType;

	[Label("SP/可增幅的")]
	public bool enhanceable;

	[Label("CD/技能槽\ufffd?")]
	public int slot;

	[Label("CD/不共享给其他英雄")]
	public bool stopSharing;

	[Label("CD/cd回复类型")]
	public ECDRecoveryType cdRecoveryType;

	[Label("SwitchEnergyPoint/switch设置类型")]
	public ESwitchEnergyPointType switchEnergyPointType;

	[Label("SP/后台宠物共享类型")]
	public ESPShareType petShareType;

	[Label("SP/主控宠物共享类型")]
	public ESPShareType mainPetShareType;

	public override EElementType EElementType => EElementType.SpElement;

	public override Type RuntimeType => typeof(SpElement);
}
