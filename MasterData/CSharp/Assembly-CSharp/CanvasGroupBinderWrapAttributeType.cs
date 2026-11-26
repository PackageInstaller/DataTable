using Lens.Framework.UI;
using UnityEngine;

[BinderParams(typeof(CanvasGroup))]
public enum CanvasGroupBinderWrapAttributeType
{
	alpha = 10006,
	interactable = 20003,
	blocksRaycasts = 30003,
	ignoreParentGroups = 40003
}
