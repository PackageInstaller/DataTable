namespace Lens.Gameplay.Modules.BigWorld;

public class EmojiTransmitArgs : BaseTransmitArgs
{
	public string emojiName;

	public override void OnReset()
	{
		emojiName = null;
		base.OnReset();
	}
}
