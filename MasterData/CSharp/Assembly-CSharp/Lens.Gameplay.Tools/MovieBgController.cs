using CriWare;
using Gameplay.Tools.TimelineSplitTool;
using UnityEngine;

namespace Lens.Gameplay.Tools;

public class MovieBgController : MonoBehaviour
{
	public Camera camera;

	public CriManaMovieMaterial movieCtrl;

	public RectTransform uiTransform;

	private void Awake()
	{
		if (!(camera != null))
		{
			return;
		}
		TimelineState componentInParent = GetComponentInParent<TimelineState>();
		if (componentInParent != null)
		{
			componentInParent.SetCamera(camera);
			return;
		}
		CinemachineCameraHelper componentInChildren = transform.root.GetComponentInChildren<CinemachineCameraHelper>(includeInactive: true);
		if (componentInChildren != null)
		{
			componentInChildren.SetCamera(camera);
		}
	}
}
