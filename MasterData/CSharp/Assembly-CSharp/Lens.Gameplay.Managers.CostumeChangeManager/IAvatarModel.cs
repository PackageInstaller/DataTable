namespace Lens.Gameplay.Managers.CostumeChangeManager;

public interface IAvatarModel : IAvatarActivable
{
	string modelName { get; }

	AvatarModelRegistry registry { get; set; }

	EBiologyOrder order { get; }

	bool isInit { get; set; }

	void OnInitialize();

	void OnDestroy();

	void OnMessage(EAvatarEvent eve, AvatarMessage message = null);
}
