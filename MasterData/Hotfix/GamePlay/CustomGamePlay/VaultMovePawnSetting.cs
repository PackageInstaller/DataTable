using UnityEngine;

namespace CustomGamePlay;

[CreateAssetMenu(fileName = "VaultMovePawnSetting.asset", menuName = "移动配置/基础移动配置/翻越配置/VaultMovePawnSetting")]
public class VaultMovePawnSetting : ScriptableObject
{
	[SerializeField]
	public VaultMovePawnSettingStruct PawnSettingStruct = new VaultMovePawnSettingStruct();
}
