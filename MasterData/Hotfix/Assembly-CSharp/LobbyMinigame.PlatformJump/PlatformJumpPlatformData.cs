using System;

namespace LobbyMinigame.PlatformJump;

[Serializable]
public class PlatformJumpPlatformData
{
	public int id;

	public int groupid;

	public float jumpHeight;

	public int jumpTime;

	public float duration;

	public bool canPutItem;

	public bool canPutMonster;

	public float size;

	public float explodeRadius;

	public int attackPoint;

	public string name;

	public int type;

	public float durationDistance;

	public float transferTime;

	public PlatformJumpPlatformData(CDNBOCNOPHH DMLAAAJAFLL)
	{
		id = (int)DMLAAAJAFLL.IHCHOJFOAAJ;
		groupid = (int)DMLAAAJAFLL.BOOFKHDJAPG;
		jumpHeight = (float)DMLAAAJAFLL.BDDKINBKLKF;
		jumpTime = (int)DMLAAAJAFLL.EMKHJDHNKKE;
		duration = DMLAAAJAFLL.JBGPKFIJNCI;
		canPutItem = DMLAAAJAFLL.LLONLDOIBPM == 1;
		canPutMonster = DMLAAAJAFLL.ONKPJDOPIFO == 1;
		size = (float)DMLAAAJAFLL.GGJNCPBEGHC;
		explodeRadius = (float)DMLAAAJAFLL.DIEEAJMKFIH;
		attackPoint = (int)DMLAAAJAFLL.PPFLDHNKPLA;
		name = DMLAAAJAFLL.BMBBHDECOBF;
		type = (int)DMLAAAJAFLL.DONLEAICCIE;
		durationDistance = (float)DMLAAAJAFLL.BFJFIGMGKNK;
		transferTime = DMLAAAJAFLL.NHGLBBNHCIE;
	}
}
