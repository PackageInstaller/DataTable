using System;

namespace LobbyMinigame.PlatformJump;

[Serializable]
public class LobbyPlatformJumpItemData
{
	public int id;

	public int itemGroup;

	public bool decendOnly;

	public int itemtype;

	public float bounceHeight;

	public float ascendHeight;

	public int duration;

	public int isImmune;

	public int buffId;

	public int shieldPoint;

	public int itemScore;

	public string name;

	public LobbyPlatformJumpItemData(FFFGOAJNOJM DMLAAAJAFLL)
	{
		id = (int)DMLAAAJAFLL.IHCHOJFOAAJ;
		itemGroup = (int)DMLAAAJAFLL.EMLDFNOFMEA;
		decendOnly = DMLAAAJAFLL.CGAMGKIKNBH == 1;
		itemtype = (int)DMLAAAJAFLL.LDDHHGFEBBI;
		if (DMLAAAJAFLL.MKDPAOGBGHC == "item_rocket")
		{
			ascendHeight = (float)DMLAAAJAFLL.HDPNGKNIIDA;
		}
		else
		{
			bounceHeight = (float)DMLAAAJAFLL.HDPNGKNIIDA;
		}
		duration = (int)DMLAAAJAFLL.KMFHKNCCJBG;
		shieldPoint = (int)DMLAAAJAFLL.ELHBFECENEG;
		isImmune = (int)DMLAAAJAFLL.OCHPJOOGPJG;
		buffId = (int)DMLAAAJAFLL.OCHPJOOGPJG;
		itemScore = (int)DMLAAAJAFLL.APBBNBFFCHF;
		name = DMLAAAJAFLL.MKDPAOGBGHC;
	}
}
