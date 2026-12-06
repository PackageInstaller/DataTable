using CommonFrameWork;
using UnityEngine;

namespace LobbyMinigame.PlatformJump;

public class LobbyPlatformJumpBullet : LobbyPlatformJumpObjBase
{
	public enum CALODBIAAGP
	{
		normal,
		boss,
		player
	}

	public GameObject bossBullet;

	public GameObject normalBullet;

	public GameObject playerLaserBullet;

	private int AFMDNNKBPDO;

	[SerializeField]
	private Vector3 dir;

	private float GMLNMKJCLGK;

	private float IGGJIGCDGHA;

	private float JLKNIBGEFKB = 30f;

	public CALODBIAAGP bulletType;

	public void ELIOOLBBMAD(Vector3 IEELGIJIDAL, Vector3 OCFPBMHKNFO, int PDAFHICGPFD, float GMLNMKJCLGK)
	{
		bulletType = CALODBIAAGP.player;
		bossBullet.SetActive(value: false);
		normalBullet.SetActive(value: false);
		playerLaserBullet.SetActive(value: false);
		Animator component = playerLaserBullet.GetComponent<Animator>();
		if (component != null)
		{
			component.speed = 1f;
		}
		Vector3 toDirection = IEELGIJIDAL - OCFPBMHKNFO;
		transform.rotation = Quaternion.FromToRotation(Vector3.left, toDirection);
		transform.Rotate(0f, 0f, 180f);
		dir = toDirection.normalized;
		KPCCNALCBKM(IEELGIJIDAL, OCFPBMHKNFO, PDAFHICGPFD, GMLNMKJCLGK);
	}

	protected override void HIGBEOPPPGH(Collider2D BMALJDGNHOM)
	{
		if (bulletType == CALODBIAAGP.player)
		{
			base.HIGBEOPPPGH(BMALJDGNHOM);
			BMALJDGNHOM.gameObject.GetComponent<LobbyPlatformJumpEnemy>().PHOBANMDEPG(AFMDNNKBPDO, FJLFIANPFOD: true);
			GEGMMJHKJMP();
		}
	}

	private void KPCCNALCBKM(Vector3 IEELGIJIDAL, Vector3 OCFPBMHKNFO, int PDAFHICGPFD, float GMLNMKJCLGK)
	{
		gameObject.SetActive(value: true);
		transform.position = OCFPBMHKNFO;
		AFMDNNKBPDO = PDAFHICGPFD;
		this.GMLNMKJCLGK = GMLNMKJCLGK;
		IGGJIGCDGHA = 0f;
	}

	private float NLLPELMBOHJ(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error near IL_0003: Unknown opcode: 0xAE*/;
	}

	protected override void MOGPIFJAKJG()
	{
		if (bulletType != CALODBIAAGP.player)
		{
			base.MOGPIFJAKJG();
			MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.player.GBFAPAPNLGG(AFMDNNKBPDO);
			GEGMMJHKJMP();
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		transform.Translate(GMLNMKJCLGK * Time.deltaTime * dir, Space.World);
		IGGJIGCDGHA += Time.deltaTime;
		if (transform.position.x < DDHHHGAFCJN - 1f || transform.position.x > PAJBDOAGNLG + 1f)
		{
			GEGMMJHKJMP();
		}
		else if (transform.position.y > MonoSingleton<LobbyPlatformJumpGameController>.IMEHFOJFKKB.player.transform.position.y + 50f)
		{
			GEGMMJHKJMP();
		}
		if (IGGJIGCDGHA > JLKNIBGEFKB)
		{
			GEGMMJHKJMP();
		}
	}

	public void GEGMMJHKJMP()
	{
		gameObject.SetActive(value: false);
		MonoSingleton<LobbyPlatformJumpGenerator>.IMEHFOJFKKB.BCBFIPBDBGO("bullet", gameObject);
	}

	public void LAIIOADNGGC(bool PFHIENGBDJC, Vector3 IEELGIJIDAL, Vector3 OCFPBMHKNFO, int PDAFHICGPFD, float GMLNMKJCLGK)
	{
		if (PFHIENGBDJC)
		{
			bulletType = CALODBIAAGP.boss;
		}
		else
		{
			bulletType = CALODBIAAGP.normal;
		}
		bossBullet.SetActive(PFHIENGBDJC);
		normalBullet.SetActive(!PFHIENGBDJC);
		playerLaserBullet.SetActive(value: false);
		Vector3 toDirection = IEELGIJIDAL - OCFPBMHKNFO;
		transform.rotation = Quaternion.FromToRotation(Vector3.right, toDirection);
		transform.Rotate(0f, 0f, 180f);
		dir = toDirection.normalized;
		KPCCNALCBKM(IEELGIJIDAL, OCFPBMHKNFO, PDAFHICGPFD, GMLNMKJCLGK);
	}
}
