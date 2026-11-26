using Lens.Framework.UI;
using UnityEngine;

namespace Assets.Scripts.Gameplay.UI.Navigation;

public class UINavigationIndicatorAdjustment : MonoBehaviour
{
	[Tooltip("指示器跟随的视觉范围；不配置时使用按钮自身的 RectTransform")]
	public RectTransform indicatorTarget;

	public bool isOverwritingType;

	public ESelectableIndicatorType type = ESelectableIndicatorType.Rect;

	public bool isOverwritingScale;

	public Vector3 scale = Vector3.one;

	public bool isOverwritingOffset;

	public Vector3 offset = Vector3.zero;

	public bool isOverwritingPadding;

	public float padding = 10f;
}
