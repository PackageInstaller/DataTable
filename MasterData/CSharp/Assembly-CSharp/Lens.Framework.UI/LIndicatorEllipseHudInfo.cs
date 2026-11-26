using UnityEngine;

namespace Lens.Framework.UI;

public class LIndicatorEllipseHudInfo : MonoBehaviour
{
	public float angel;

	public float length;

	public float scale = 1f;

	public float lengthMask;

	public bool needShow;

	public bool isAttack;

	public bool isAttackPrepare;

	public bool tryAttack;

	public float GetLength()
	{
		return length * scale;
	}
}
