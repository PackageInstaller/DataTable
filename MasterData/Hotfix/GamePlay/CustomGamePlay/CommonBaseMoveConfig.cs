using UnityEngine;

namespace CustomGamePlay;

[CreateAssetMenu(fileName = "CommonBaseMoveConfig.asset", menuName = "移动配置/CommonBaseMoveConfig(通用基础配置)")]
public class CommonBaseMoveConfig : ScriptableObject
{
	[Header("着陆时间，这段时间无法起跳")]
	public float LandTime = 0.1f;

	[Header("高处落地无法起跳时间")]
	public float HighLandTime = 0.3f;

	[Header("高处落地判定距离")]
	public float LandHighHeight = 3f;
}
