using System;

namespace LobbyMinigame.PlatformJump;

[Serializable]
public class LobbyPlatformJumpEnemyData
{
	public int id;

	public int enemyType;

	public float attackRadius;

	public int bulletAttackPoint;

	public float attackCD;

	public int attackPoint;

	public int health;

	public float riseSpeed;

	public float moveSpeed;

	public float size;

	public float sizeHeight;

	public float jumpHeight;

	public int enermyScore;

	public bool bindToPlatform;

	public string name;

	public bool isBoss
	{
		get
		{
			if (enemyType != 3)
			{
				return enemyType == 4;
			}
			return true;
		}
	}

	public string NFOHNMBCPAM()
	{
		if (isBoss)
		{
			if (enemyType == 4)
			{
				return "atkboss";
			}
			return "boss";
		}
		if (enemyType == 2)
		{
			return "atkswap";
		}
		return "swap";
	}

	public LobbyPlatformJumpEnemyData(ENODAGAELMN DMLAAAJAFLL)
	{
		id = (int)DMLAAAJAFLL.IHCHOJFOAAJ;
		enemyType = (int)DMLAAAJAFLL.LKEPEBLNINN;
		attackRadius = (float)DMLAAAJAFLL.GDFIAMLJJMC;
		bulletAttackPoint = (int)DMLAAAJAFLL.MNNDGGAICJG;
		attackCD = (float)DMLAAAJAFLL.NIJGDHCKNGI;
		attackPoint = (int)DMLAAAJAFLL.FBGGANHPOHP;
		health = (int)DMLAAAJAFLL.DJOAFNOHCAF;
		riseSpeed = (int)DMLAAAJAFLL.HIOEPMFLIEE;
		moveSpeed = (int)DMLAAAJAFLL.BFCBBDIOKIB;
		size = (int)DMLAAAJAFLL.BMHOJNPDOHO;
		sizeHeight = (int)DMLAAAJAFLL.MBHCAAOPNCC;
		bindToPlatform = DMLAAAJAFLL.MEMADEECGLL == 1;
		jumpHeight = (float)DMLAAAJAFLL.FGOEOAIKKDE;
		enermyScore = (int)DMLAAAJAFLL.JFANFHNKCOA;
	}
}
