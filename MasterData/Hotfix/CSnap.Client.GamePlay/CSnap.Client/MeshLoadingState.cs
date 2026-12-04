namespace CSnap.Client;

public enum MeshLoadingState
{
	Init,
	AvatarModelLoading,
	AvatarModelLoaded,
	AvatarModelAttachToSocket,
	AvatarModelHasAttachedToSocket,
	AvatarModelAttachToDefaultSocket,
	AvatarModelDestroying
}
