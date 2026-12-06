using UnityEngine.Timeline;

namespace GF2.Cutscene;

[HideInMenu]
[CustomStyle("Bgm")]
[JDLGJJPAOKN(typeof(NormalActionTrack))]
public class AudioBgmTask : NormalTaskBase
{
	public int Audioid;

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
	}

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		IsCompleted = true;
		CGBMGEDJEOK.GIHGGCIHBLK(Audioid);
	}
}
