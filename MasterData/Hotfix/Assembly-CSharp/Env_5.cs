using CommonFrameWork;
using UnityEngine;

public class Env_5 : Env_Manager
{
	public BoxCollider2D box;

	public GameObject gm;

	public bool isThisReversed;

	private Vector3 GFJLEDIDCNG = new Vector3(0f, 0f, 0f);

	private Vector3 AOFBMHNMJHP = new Vector3(180f, 0f, 0f);

	public override void Update()
	{
		base.Update();
		BCHNEAMDAFD();
		FAKKDEIPMGI();
	}

	private void FAKKDEIPMGI()
	{
		if (!(MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isReverse ^ isThisReversed))
		{
			if (_colDown_other)
			{
				box.enabled = false;
			}
			if (!_colLeft_other && !_colRight_other && !_colDown_other && !_colUp_other)
			{
				box.enabled = true;
			}
		}
		else
		{
			if (_colUp_other)
			{
				box.enabled = false;
			}
			if (!_colLeft_other && !_colRight_other && !_colDown_other && !_colUp_other)
			{
				box.enabled = true;
			}
		}
	}

	private void BCHNEAMDAFD()
	{
		gm.transform.localEulerAngles = ((!MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isReverse) ? GFJLEDIDCNG : AOFBMHNMJHP);
	}

	private void Start()
	{
		_otherLayer = 1 << LayerMask.NameToLayer("Friend");
		isThisReversed = box.gameObject.transform.localRotation.z != 0f;
	}
}
