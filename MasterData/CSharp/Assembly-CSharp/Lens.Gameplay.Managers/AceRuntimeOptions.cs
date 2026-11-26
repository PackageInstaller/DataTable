namespace Lens.Gameplay.Managers;

internal readonly struct AceRuntimeOptions(bool enabled, int gameId, string appKey)
{
	public static readonly AceRuntimeOptions Disabled = new AceRuntimeOptions(enabled: false, 0, string.Empty);

	public bool Enabled { get; } = enabled;

	public int GameId { get; } = gameId;

	public string AppKey { get; } = appKey;

	public bool IsValid
	{
		get
		{
			if (Enabled && GameId > 0)
			{
				return !string.IsNullOrEmpty(AppKey);
			}
			return false;
		}
	}
}
