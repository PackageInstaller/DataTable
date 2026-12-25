namespace BlackJack.ProjectU.Common.Components.Base;

public static class DemonRefineErrorCode
{
	public const int DefaultError = -1;

	public const int Success = 0;

	public const int FurnaceStartRefineErrorStateNotIdle = 1;

	public const int FurnaceStartRefineErrorNoWeapon = 2;

	public const int FurnaceStartRefineErrorNoGem = 3;

	public const int FurnaceStartRefineErrorNoDemon = 4;

	public const int FurnaceSubmitNoMatchOrder = 5;

	public const int AddMatToFurnaceError = 6;
}
