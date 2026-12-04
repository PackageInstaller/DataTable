using IQIGame.Onigao.GamePlay.NpcTailingCtrl.TailingArea;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay.NpcTailingCtrl;

public class TailingAreaMono : MonoBehaviour
{
	[Header("区域类型")]
	public TailingAreaType areaType;

	[Header("区域大小")]
	public Vector2 size = Vector2.one;

	public virtual TailingAreaType? FixedAreaType => null;

	public TailingAreaType AreaType => FixedAreaType ?? areaType;
}
