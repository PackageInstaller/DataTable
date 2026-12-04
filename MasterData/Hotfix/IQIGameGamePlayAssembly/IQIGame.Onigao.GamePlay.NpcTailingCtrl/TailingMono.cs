using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay.NpcTailingCtrl;

public class TailingMono : MonoBehaviour
{
	[Header("警戒值每秒最小速率")]
	public float MinDeltaPerSec = 0.5f;

	[Header("警戒值每秒最大速率")]
	public float MaxDeltaPerSec = 10f;

	[Header("警戒值变化速率因子 越大，警戒值变化速率越快")]
	public float DropRateFactor = 0.3f;

	[Header("离开跟踪的检测时间")]
	public float EXIT_TIME = 5f;

	[Header("跟踪最大范围半径")]
	public int TailingMaxRadius = 1000;

	[Header("警告的范围半径")]
	public int TailingWarnRadius = 500;

	[Header("安全区警戒值降低速度")]
	public float safeDecreaseRate = 0.1f;

	[Header("退出游戏主角位置")]
	public Transform exitPos;

	[Header("警戒状态气泡组")]
	public List<int> checkBubbleIds;

	[Header("跟踪游戏BGM")]
	public int bgmAudioId;
}
