using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public class HeroCreateData : IClass
{
	public ulong heroGuid;

	public int heroConfigId;

	public ulong petGuid;

	public int petConfigId;

	public int petSkinId;

	public int clothingId;

	public Vector3 position;

	public Quaternion rotation;

	public AvatarData avatarData;

	public ECreateModule createModule;

	public int customPreloadStateId;

	public StateModeTypeMask stateModeTypeMask;

	public bool isPhotoHero;

	public bool isPhantomHero;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		heroGuid = 0uL;
		heroConfigId = 0;
		petGuid = 0uL;
		petConfigId = 0;
		petSkinId = 0;
		clothingId = 0;
		position = default;
		rotation = default;
		isPhotoHero = false;
		createModule = ECreateModule.None;
		customPreloadStateId = 0;
		stateModeTypeMask = StateModeTypeMask.None;
		avatarData = null;
		isPhantomHero = false;
	}
}
