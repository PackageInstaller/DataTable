namespace VGame.AutoTest
{
	public static class InteractabilityCheck
	{
		public static bool IsInteractable(GameObject target, bool isWorldHit)
		{
			if (target == null)
			{
				return false;
			}
			if (!target.activeInHierarchy)
			{
				return false;
			}
			if (isWorldHit)
			{
				return true;
			}
			Selectable selectable = target.GetComponent<Selectable>();
			if (selectable == null)
			{
				selectable = target.GetComponentInParent<Selectable>();
			}
			if (selectable != null)
			{
				if (!selectable.IsInteractable())
				{
					return false;
				}
				if (!selectable.isActiveAndEnabled)
				{
					return false;
				}
			}
			Transform transform = target.transform;
			while (transform != null)
			{
				CanvasGroup component = transform.GetComponent<CanvasGroup>();
				if (component != null)
				{
					if (!component.interactable || !component.blocksRaycasts)
					{
						return false;
					}
					if (component.ignoreParentGroups)
					{
						break;
					}
				}
				transform = transform.parent;
			}
			return true;
		}
	}
}
