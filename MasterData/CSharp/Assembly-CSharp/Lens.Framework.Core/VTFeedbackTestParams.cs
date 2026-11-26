using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.Core;

[Serializable]
public class VTFeedbackTestParams
{
	[Header("Manual Trigger")]
	[Tooltip("手动触发单个 Page 的 X 坐标")]
	public int ManualPageX;

	[Tooltip("手动触发单个 Page 的 Y 坐标")]
	public int ManualPageY;

	[Tooltip("手动触发单个 Page 的 Mip 层级")]
	public int ManualMip;

	[Tooltip("勾选后触发单个 Page 的 Feedback")]
	public bool TriggerManual;

	[Header("Batch Trigger")]
	[Tooltip("批量触发的中心 X 坐标")]
	public int BatchCenterX;

	[Tooltip("批量触发的中心 Y 坐标")]
	public int BatchCenterY;

	[Tooltip("批量触发的半径范围")]
	public int BatchRadius = 2;

	[Tooltip("批量触发的 Mip 层级")]
	public int BatchMip;

	[Tooltip("勾选后批量触发周围 Page 的 Feedback")]
	public bool TriggerBatch;

	[Header("Camera Position")]
	[Tooltip("显示相机所在的 Page 坐标")]
	public bool ShowCameraPage = true;

	[Tooltip("世界坐标范围（从 VTTerrainConfigs 自动获取）")]
	public Rect WorldBounds;

	[Tooltip("Page 大小（世界单位）")]
	public int PageSize = 64;

	[Tooltip("相机所在的 Page X 坐标（只读）")]
	[SerializeField]
	public int CameraPageX;

	[Tooltip("相机所在的 Page Y 坐标（只读）")]
	[SerializeField]
	public int CameraPageY;

	[Tooltip("Indirection 纹理大小（只读）")]
	[SerializeField]
	public int IndirectionSize;

	[Tooltip("勾选后触发相机周围的 Page")]
	public bool TriggerCameraSurrounding;

	[Tooltip("触发相机周围的半径")]
	public int CameraSurroundingRadius = 3;

	[Tooltip("触发相机周围的 Mip 层级")]
	public int CameraSurroundingMip;

	[Header("Debug Log")]
	[Tooltip("是否打印触发日志")]
	public bool LogTrigger = true;

	[Header("Recorded Data Playback")]
	[Tooltip("录制的 Feedback 数据列表")]
	public List<RecordedFeedbackData> RecordedData;

	[Tooltip("当前播放索引（只读）")]
	[SerializeField]
	public int PlaybackIndex;

	[Tooltip("剩余数量（只读）")]
	[SerializeField]
	public int RemainingCount;

	[Tooltip("勾选后执行下一条录制数据")]
	public bool TriggerNextRecorded;

	[Tooltip("勾选后执行所有剩余录制数据")]
	public bool TriggerAllRecorded;

	public VTFeedbackTestParams()
	{
		RecordedData = new List<RecordedFeedbackData>
		{
			new RecordedFeedbackData(95, 86, 0),
			new RecordedFeedbackData(93, 86, 0),
			new RecordedFeedbackData(92, 86, 0),
			new RecordedFeedbackData(95, 86, 0),
			new RecordedFeedbackData(94, 86, 0),
			new RecordedFeedbackData(98, 86, 0),
			new RecordedFeedbackData(99, 86, 0),
			new RecordedFeedbackData(99, 85, 0),
			new RecordedFeedbackData(99, 84, 0),
			new RecordedFeedbackData(94, 83, 0),
			new RecordedFeedbackData(94, 84, 0)
		};
	}
}
