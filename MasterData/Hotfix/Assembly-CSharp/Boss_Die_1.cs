using CommonFrameWork;
using Hocold;
using TarodevController;
using UnityEngine;

public class Boss_Die_1 : HocoldSceneObjBase
{
	public HocoldPlayerController playerController;

	public float Speed = 1f;

	private Vector3 OKHEJJMLHFA;

	protected override void HEDCNIKFCDC()
	{
		base.HEDCNIKFCDC();
		OKHEJJMLHFA = transform.position;
		playerController = MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player;
		transform.position = new Vector3(playerController.transform.position.x, playerController.transform.position.y, 0f);
	}

	public override void HCMCIOCOFJI()
	{
		base.HCMCIOCOFJI();
		transform.position = OKHEJJMLHFA;
		gameObject.SetActive(value: false);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		transform.Translate(Vector3.up * Time.deltaTime * Speed);
	}

	private void OnEnable()
	{
		playerController = MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player;
		transform.position = playerController.transform.position;
	}
}
