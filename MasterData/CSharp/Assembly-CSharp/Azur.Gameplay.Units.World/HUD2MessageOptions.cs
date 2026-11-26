using Azur.Gameplay.Table;

namespace Azur.Gameplay.Units.World;

public struct HUD2MessageOptions
{
	public string message;

	public bool forceReplace;

	public string backgroundPath;

	public string iconPath;

	public float duration;

	public const float kDefaultDuration = 3f;

	public HUD2MessageOptions(string _message, bool _forceReplace = true, int configId = -1, float duration = 3f, string backgroundPath = null, string iconPath = null)
	{
		message = _message;
		forceReplace = _forceReplace;
		this.duration = ((duration > 0f) ? duration : 3f);
		this.backgroundPath = backgroundPath;
		this.iconPath = iconPath;
		if (configId <= 0)
		{
			return;
		}
		TDWorldHud data = TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetData(configId);
		if (!(data == null) && !string.IsNullOrEmpty(data.imagePath))
		{
			string[] array = data.imagePath.Split('|');
			if (string.IsNullOrEmpty(backgroundPath) && array.Length != 0)
			{
				this.backgroundPath = array[0];
			}
			if (string.IsNullOrEmpty(iconPath) && array.Length > 1)
			{
				this.iconPath = array[1];
			}
		}
	}
}
