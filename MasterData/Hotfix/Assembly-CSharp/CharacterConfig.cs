using UnityEngine;

[CreateAssetMenu(menuName = "VR/角色生成配置文件")]
public class CharacterConfig : ScriptableObject
{
	public static readonly char SPLIT_CHAT_ANIMATION_SUFFIX = ',';

	public CharacterConfig_common Common;

	public CharacterConfig_meshAndMaterial MeshAndMaterial;

	public CharacterConfig_animation Animation;

	public CharacterConfig_modelReduceOption LowModel;
}
