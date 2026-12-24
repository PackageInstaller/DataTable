namespace YIUIBind
{
	public static class UIStateUtils
	{
		public static string GetRelativePath(Transform target, Transform root)
		{
			if (WrappersManagerImpl.IsPatched(1466))
			{
				return WrappersManagerImpl.GetPatch(1466).__Gen_Wrap_273(target, root);
			}
			if (target == root)
			{
				return "";
			}
			string text = target.name;
			Transform parent = target.parent;
			while (parent != null && parent != root)
			{
				text = parent.name + "/" + text;
				parent = parent.parent;
			}
			return text;
		}

		public static Transform FindTransformByPath(Transform root, string path)
		{
			if (WrappersManagerImpl.IsPatched(1467))
			{
				return WrappersManagerImpl.GetPatch(1467).__Gen_Wrap_277(root, path);
			}
			if (string.IsNullOrEmpty(path))
			{
				return root;
			}
			string[] array = path.Split('/');
			Transform transform = root;
			string[] array2 = array;
			foreach (string n in array2)
			{
				transform = transform.Find(n);
				if (transform == null)
				{
					return null;
				}
			}
			return transform;
		}

		public static GameObject FindObjectByPath(Transform root, string path)
		{
			if (WrappersManagerImpl.IsPatched(1468))
			{
				return WrappersManagerImpl.GetPatch(1468).__Gen_Wrap_278(root, path);
			}
			Transform transform = FindTransformByPath(root, path);
			if (!(transform != null))
			{
				return null;
			}
			return transform.gameObject;
		}
	}
}
