namespace Azur.Gameplay.WorldPlayable.CountSheep;

public struct CountSheepInitData
{
	public string tagEntrance;

	public string[] waveTags;

	public int[] targetUnitIds;

	public int cameraReturnPathPoint;

	public WavePathRange[] wavePathRanges;

	public int[] waveStoryIds;

	public float returnMarkInterval;

	public float modelPickWorldRadius;

	public float modelPickToleranceReferencePixels;

	public float wrongKiboClickCooldown;

	public int[] rewardThreshold;
}
