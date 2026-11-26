using Lens.Framework.Extension;
using Spine.Unity;
using UnityEngine;

namespace Lens.Gameplay.UI;

[ExecuteInEditMode]
public class LSoulEssenceRandomPlay : MonoBehaviour
{
	private void Awake()
	{
		foreach (Transform item in transform)
		{
			item.gameObject.SetActive(value: false);
		}
		int index = Random.Range(0, transform.childCount);
		transform.GetChild(index).gameObject.SetActive(value: true);
	}

	private void OnEnable()
	{
		Transform transform = base.transform.parent.FindInChildren("SpineObject", includeHidden: true);
		if (transform != null)
		{
			SkeletonGraphic componentInChildren = transform.GetComponentInChildren<SkeletonGraphic>();
			if ((bool)componentInChildren)
			{
				componentInChildren.PhysicsPositionInheritanceFactor = Vector2.zero;
			}
		}
	}
}
