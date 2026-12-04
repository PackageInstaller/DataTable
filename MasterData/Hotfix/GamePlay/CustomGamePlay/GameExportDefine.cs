namespace CustomGamePlay;

public class GameExportDefine
{
	public static uint LocalPlayerId = 0u;

	public static QualityForDevice CurrentQuality = QualityForDevice.High;

	public static readonly uint[] ExecuteFrameIntervalArray = new uint[6] { 15u, 10u, 5u, 2u, 1u, 1u };
}
