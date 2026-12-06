using UnityEngine;

public class RectTransformFollower : MonoBehaviour
{
	[Tooltip("目标 RectTransform，当前对象将跟随此对象的位置和尺寸")]
	public RectTransform target;

	[Tooltip("是否跟随锚点（anchors）")]
	public bool followAnchors = true;

	[Tooltip("是否跟随 pivot")]
	public bool followPivot = true;

	[Tooltip("是否跟随尺寸（sizeDelta）")]
	public bool followSize = true;

	[Tooltip("是否跟随位置（anchoredPosition）")]
	public bool followPosition = true;

	[Tooltip("是否跟随旋转")]
	public bool followRotation = true;

	[Tooltip("是否跟随缩放")]
	public bool followScale = true;

	private RectTransform ECKKFNNPDFE;

	private void Awake()
	{
		ECKKFNNPDFE = GetComponent<RectTransform>();
		if (ECKKFNNPDFE == null)
		{
			Debug.LogError("RectTransformFollower 需要挂载在带有 RectTransform 的 GameObject 上", this);
			enabled = false;
		}
		else if (target == null)
		{
			Debug.LogWarning("RectTransformFollower: target 未设置，请在 Inspector 中指定目标 RectTransform", this);
		}
	}

	private void LateUpdate()
	{
		if (!(target == null) && !(ECKKFNNPDFE == null))
		{
			if (followAnchors)
			{
				ECKKFNNPDFE.anchorMin = target.anchorMin;
				ECKKFNNPDFE.anchorMax = target.anchorMax;
			}
			if (followPivot)
			{
				ECKKFNNPDFE.pivot = target.pivot;
			}
			if (followSize)
			{
				ECKKFNNPDFE.sizeDelta = target.sizeDelta;
			}
			if (followPosition)
			{
				ECKKFNNPDFE.anchoredPosition = target.anchoredPosition;
			}
			if (followRotation)
			{
				ECKKFNNPDFE.rotation = target.rotation;
			}
			if (followScale)
			{
				ECKKFNNPDFE.localScale = target.localScale;
			}
		}
	}
}
