using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class CommTimelineBehaviorData : SkillBehaviorData
{
	public string timelinePath;

	public override Type runtimeType => typeof(CommTimelineBehavior);

	public override Type runtimeRemoteType => typeof(RemoteCommTimelineBehavior);

	public override bool runOnRemote => true;

	public override void ConvertSimplePath()
	{
		base.ConvertSimplePath();
		if (!string.IsNullOrEmpty(timelinePath))
		{
			if (!timelinePath.StartsWith("Assets/ResourcesAssets/"))
			{
				timelinePath = "Assets/ResourcesAssets/" + timelinePath;
			}
			timelinePath = PathSwtichUtility.PathT2S(timelinePath);
		}
	}

	public override void ComparePath(ref string oldPath, ref string newPath)
	{
		base.ComparePath(ref oldPath, ref newPath);
		if (!string.IsNullOrEmpty(timelinePath))
		{
			string text = timelinePath;
			oldPath = oldPath + text + "\n";
			if (!text.StartsWith("Assets/ResourcesAssets/"))
			{
				text = "Assets/ResourcesAssets/" + text;
			}
			newPath = newPath + PathSwtichUtility.PathT2S(text) + "\n";
		}
	}
}
