using IQIGame.Onigao.GamePlay.NpcTailingCtrl.TailingArea;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay.NpcTailingCtrl;

public class TailingObstructAreaMono : TailingAreaMono
{
	[Header("障碍物")]
	public Transform obstruct;

	[Header("初始状态(开或关)")]
	public bool isOpen;

	public override TailingAreaType? FixedAreaType => TailingAreaType.Obstruct;
}
