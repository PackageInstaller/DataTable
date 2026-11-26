using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

public class TrackUtility
{
	public const string story_volume_path = "Assets/ResourcesAssets/Program/Battle/Scene/Volume/ast_story_volume.asset";

	public const string story_volume_name = "ast_story_volume";

	public const string dof_volume_name = "ast_depth_of_field_volume";

	public static string GetHierarchyPath(Transform transform, string path = null)
	{
		if (!(transform != null))
		{
			return path;
		}
		path = ((path != null) ? (transform.name + "/" + path) : transform.name);
		return GetHierarchyPath(transform.parent, path);
	}

	public static string GetHierarchyPath(Transform transform, Transform parent, string path = null)
	{
		if (!(transform != null) || !(transform != parent))
		{
			return path;
		}
		path = ((path != null) ? (transform.name + "/" + path) : transform.name);
		return GetHierarchyPath(transform.parent, parent, path);
	}

	public static EPriorityType CheckVolumeType(VolumeProfile volumeProfile)
	{
		if (volumeProfile.name == "ast_story_volume" || volumeProfile.name == "ast_depth_of_field_volume")
		{
			return EPriorityType.Story;
		}
		return EPriorityType.Default;
	}
}
