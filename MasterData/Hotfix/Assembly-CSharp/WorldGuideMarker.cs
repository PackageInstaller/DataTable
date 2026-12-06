public class WorldGuideMarker : WorldMarker
{
	public static WorldGuideMarker Current { get; private set; }

	private void OnEnable()
	{
		Current = this;
	}

	private void OnDisable()
	{
		Current = null;
	}
}
