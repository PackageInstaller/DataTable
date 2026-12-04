using UnityEngine;

namespace CSnap.Client;

[CreateAssetMenu(fileName = "SO_RoleCommonAnim_", menuName = "AnimationScriptObject/SO_Anim_RoleCommon")]
public class SO_Anim_RoleCommon : ScriptableObject
{
	[Header("角色用动画片段")]
	public FRoleCommonAnim Anims;

	[Header("角色用动画参数")]
	public PlayerAnimationControllerConfig ControllerConfig;
}
