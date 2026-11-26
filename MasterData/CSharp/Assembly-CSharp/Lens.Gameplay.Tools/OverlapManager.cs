using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Tools;

public static class OverlapManager
{
	private static int profileHandleId;

	private static VolumeProfile volumeProfile;

	private static Overlap instance;

	private static bool usingExistProfile;

	public static Overlap Instance
	{
		get
		{
			Initialize();
			return instance;
		}
	}

	public static void Initialize()
	{
		if (!instance)
		{
			instance = CreateInstance();
		}
	}

	public static void Initialize(VolumeProfile profile)
	{
		if (!instance)
		{
			instance = CreateInstance(profile);
		}
	}

	private static Overlap CreateInstance(VolumeProfile profile)
	{
		usingExistProfile = true;
		if (profileHandleId > 0)
		{
			VolumeProfileManager.Remove(profileHandleId);
		}
		profileHandleId = VolumeProfileManager.Add(profile, EPriorityType.Zero);
		profile.TryGet<Overlap>(out instance);
		volumeProfile = profile;
		return instance;
	}

	private static Overlap CreateInstance()
	{
		usingExistProfile = false;
		VolumeProfile volumeProfile = ScriptableObject.CreateInstance<VolumeProfile>();
		volumeProfile.Add<Overlap>();
		if (profileHandleId > 0)
		{
			VolumeProfileManager.Remove(profileHandleId);
		}
		profileHandleId = VolumeProfileManager.Add(volumeProfile, EPriorityType.Zero);
		volumeProfile.TryGet<Overlap>(out instance);
		OverlapManager.volumeProfile = volumeProfile;
		return instance;
	}

	public static void Release()
	{
		if (volumeProfile != null && !usingExistProfile)
		{
			Object.DestroyImmediate(volumeProfile);
		}
		if (profileHandleId > 0)
		{
			VolumeProfileManager.Remove(profileHandleId);
		}
		profileHandleId = 0;
		volumeProfile = null;
		instance = null;
	}

	public static void SetTexture(Texture tex)
	{
		Instance.texture.value = tex;
		Instance.texture.overrideState = true;
	}

	public static void SetBlend(float blend)
	{
		Instance.blend.value = blend;
		Instance.blend.overrideState = true;
	}
}
