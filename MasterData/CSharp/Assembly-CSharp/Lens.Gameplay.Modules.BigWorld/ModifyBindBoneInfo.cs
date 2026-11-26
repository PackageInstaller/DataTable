using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public struct ModifyBindBoneInfo
{
	public SpecialStateBehaviorData.BindBoneInfo xBindBoneInfo;

	public SpecialStateBehaviorData.BindBoneInfo yBindBoneInfo;

	public SpecialStateBehaviorData.BindBoneInfo zBindBoneInfo;

	public int exitBlendTime;

	public string bindBoneName;

	public SpecialStateBehaviorData.EModifyBindBoneType modifyBindBoneType;

	public EntityHandle target;

	public Transform bindBone;
}
