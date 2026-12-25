using BlackJack.ConfigData;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public struct EfxOptions
{
	public string EfxPath;

	public int EfxId;

	public int ActorId;

	public CharacterSocketType SocketType;

	public bool IsFollow;

	public bool IsLockRotation;

	public bool IsBScale;

	public Vector3 Offset;

	public bool AddActorContainer;

	public MapType MapType;

	public int EffectInstanceId;

	public bool OnlyLoop;

	public bool IsDistortion;

	public Transform Parent;

	public bool AutoRelease;

	public int OwnerActorId;
}
