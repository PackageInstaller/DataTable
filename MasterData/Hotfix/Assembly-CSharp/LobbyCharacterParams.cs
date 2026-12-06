using UnityEngine;

public class LobbyCharacterParams : MonoBehaviour
{
	[Header("Movement Settings")]
	public float MoveSpeed = 1f;

	public float SprintSpeed = 5f;

	[Tooltip("左脚 RunEnd 第0帧在 RunLoop 中对应的归一化相位，由 CommanderOverrideTool 根据当前人形动画自动分析")]
	[Range(0f, 1f)]
	[Header("Run Stop Animation Settings")]
	public float RunStopLeftLoopPhase = 0.5f;

	[Tooltip("右脚 RunEnd 第0帧在 RunLoop 中对应的归一化相位，由 CommanderOverrideTool 根据当前人形动画自动分析")]
	[Range(0f, 1f)]
	public float RunStopRightLoopPhase;
}
