namespace Lens.Gameplay.Managers;

internal readonly struct AcePcCallResult(bool success, int code)
{
	public bool Success { get; } = success;

	public int Code { get; } = code;
}
