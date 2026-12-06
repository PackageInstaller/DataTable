using CriWare;

public class CriSimpleVideoPlayer : CriSimpleVideoPlayerBase
{
	public override void LPGHBBNLIFA()
	{
		mPlayer = gameObject.GetComponent<CriManaMovieControllerForUI>();
		if (mPlayer == null)
		{
			mPlayer = gameObject.AddComponent<CriManaMovieControllerForUI>();
		}
	}
}
