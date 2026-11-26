namespace Lens.Framework.Avatar;

public interface IAvatarAgent
{
	IAvatar avatar { get; }

	void OnInit(IAvatar avatar);
}
