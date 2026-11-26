using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BoneInfo
{
	public static BoneInfo GLOBAL = new BoneInfo("Global");

	public static BoneInfo ROOT_RECORD = new BoneInfo("rootRecord");

	public static BoneInfo HEAD = new BoneInfo("Head");

	public static BoneInfo HIPS = new BoneInfo("Hips");

	public static BoneInfo SPINE1 = new BoneInfo("Spine1");

	public string name { get; private set; }

	public int hash { get; private set; }

	public BoneInfo(string name)
	{
		this.name = name;
		hash = Animator.StringToHash(name);
	}
}
