namespace UnityEngine;

public static class TransformExtension
{
	public static string GetFullPath(this Transform transform)
	{
		if (transform == null)
		{
			return string.Empty;
		}
		if (transform.parent != null)
		{
			return transform.parent.GetFullPath() + "/" + transform.name;
		}
		return transform.name;
	}

	public static string GetRelativePathTo(this Transform transform, Transform parent)
	{
		if (transform == parent)
		{
			return "";
		}
		if (transform.parent == null)
		{
			return null;
		}
		if (transform.parent == parent)
		{
			return transform.name;
		}
		string relativePathTo = transform.parent.GetRelativePathTo(parent);
		if (relativePathTo == null)
		{
			return null;
		}
		return relativePathTo + "/" + transform.name;
	}
}
