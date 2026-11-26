using System;
using UnityEngine;

namespace VirtualTexture;

[Serializable]
public class VTFeedbackConfigs
{
	public Shader DownSampleShader;

	[Tooltip("降采样模式: 4x4 (16帧循环) 或 8x8 (64帧循环)")]
	public VTDownSampleMode DownSampleMode;

	[Tooltip("按照距离区分优先级")]
	public int[] DistanceThresholds = new int[4] { 2, 8, 32, 2147483647 };

	[Tooltip("每帧处理的最大Page数量，用于限制VT反馈处理开销")]
	public int MaxProcessPerPageFrame = 16;

	[Header("GPU 去重优化")]
	[Tooltip("ComputeShader 用于 GPU 端去重，大幅减少 CPU 处理开销")]
	public ComputeShader DeduplicateShader;

	[Tooltip("是否启用 GPU 去重优化。启用后将使用 ComputeShader 在 GPU 端完成去重，减少 GPU->CPU 数据传输")]
	public bool UseGPUDeduplication = true;

	[Header("Job 调度配置")]
	[Tooltip("Job 调度模式: true 使用 Schedule 异步调度（默认），false 使用 Run 同步执行（更稳定）")]
	public bool UseJobSchedule = true;

	[Header("LRU 刷新配置")]
	[Tooltip("是否启用 LRU 刷新。启用后会对 FLAG_LOADED 状态的页面更新 LRU 链表，防止被淘汰")]
	public bool EnableLruRefresh = true;

	[Header("DOD 流程配置")]
	[Tooltip("是否启用 DOD 流程。启用后将使用 VTFeedbackProcessSystem 处理 ProcessLruRefreshPages 和 ProcessBucketsByPriority")]
	public bool UseFeedbackProcessSystem = true;

	[Header("批量处理优化")]
	[Tooltip("是否启用批量 ProcessForFlagNone。启用后使用 IJob/Burst 加速 CachedPhysData 更新和状态设置，并将页面索引一次性提交给 Finalizer")]
	public bool UseBatchProcessForFlagNone;
}
