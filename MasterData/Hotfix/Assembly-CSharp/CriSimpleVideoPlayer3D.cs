using CriWare;
using UnityEngine;

public class CriSimpleVideoPlayer3D : CriSimpleVideoPlayerBase
{
	[Tooltip("有bug，不能试试重播")]
	public float CustomSpeed = 1f;

	public override void PADJHECFOCO()
	{
		mPlayer.player.SetSpeed(CustomSpeed);
		base.PADJHECFOCO();
	}

	public void PGLBDFKCGOF()
	{
		if (Application.isPlaying)
		{
			mPlayer.player.SetSpeed(CustomSpeed);
			PADJHECFOCO();
		}
	}

	public override void LPGHBBNLIFA()
	{
		mPlayer = gameObject.GGIKAPJFCNL<CriManaMovieController>();
	}
}
