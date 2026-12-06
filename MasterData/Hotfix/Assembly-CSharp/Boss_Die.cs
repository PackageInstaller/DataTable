using CommonFrameWork;
using Hocold;
using TarodevController;
using UnityEngine;

public class Boss_Die : HocoldSceneObjBase
{
	public HocoldPlayerController playerController;

	public float Speed = 1f;

	private Vector3 OKHEJJMLHFA = new Vector3(9.2f, 1.5f, 0f);

	private void OnEnable()
	{
		playerController = MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player;
		transform.position = playerController.transform.position;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (!MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isReverse)
		{
			transform.Translate(Vector3.up * Time.deltaTime * Speed);
		}
		else
		{
			transform.Translate(Vector3.down * Time.deltaTime * Speed);
		}
	}

	protected override void HEDCNIKFCDC()
	{
		base.HEDCNIKFCDC();
		playerController = MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player;
		transform.position = new Vector3(playerController.transform.position.x, playerController.transform.position.y, 0f);
	}

	public override void HCMCIOCOFJI()
	{
		base.HCMCIOCOFJI();
		transform.position = OKHEJJMLHFA;
		gameObject.SetActive(value: false);
	}
}
