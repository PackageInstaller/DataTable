using CommonFrameWork;
using Hocold;
using UnityEngine;

public class Env_6 : HocoldSceneObjBase
{
	public Transform[] pos;

	public GameObject MovingGround;

	public float Speed;

	private int LMOJOLOLOCJ;

	public float Stay_Time = 0.6f;

	private float DDOLIBLPIOH;

	private void FMAKHPIMKDF()
	{
		MovingGround.transform.position = Vector2.MoveTowards(MovingGround.transform.position, pos[LMOJOLOLOCJ].position, Speed * Time.deltaTime);
		if (Vector2.Distance(MovingGround.transform.position, pos[LMOJOLOLOCJ].position) < 0.1f)
		{
			DDOLIBLPIOH += Time.deltaTime;
			if (DDOLIBLPIOH > Stay_Time)
			{
				LMOJOLOLOCJ = ((LMOJOLOLOCJ <= 0) ? 1 : 0);
				DDOLIBLPIOH = 0f;
			}
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		FMAKHPIMKDF();
	}

	protected override void MOGPIFJAKJG()
	{
		base.MOGPIFJAKJG();
		MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player.ICNEAHCIBDP();
	}
}
