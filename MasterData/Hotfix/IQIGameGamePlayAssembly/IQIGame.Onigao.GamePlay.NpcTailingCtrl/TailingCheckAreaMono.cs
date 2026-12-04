using System.Collections.Generic;
using IQIGame.Onigao.GamePlay.NpcTailingCtrl.TailingArea;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay.NpcTailingCtrl;

public class TailingCheckAreaMono : TailingAreaMono
{
	[Header("警戒区域警戒时间")]
	public float checkTime = 2f;

	[Header("警戒区播放气泡文本的ID")]
	public List<int> bubbleIds;

	public override TailingAreaType? FixedAreaType => TailingAreaType.Check;
}
