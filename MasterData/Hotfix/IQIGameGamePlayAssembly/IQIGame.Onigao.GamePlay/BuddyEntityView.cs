using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BuddyEntityView : Entity
{
	public override uint MaxStore => 5u;

	public override void OnGetFromPool()
	{
		base.OnGetFromPool();
	}

	public override void OnPutBackToPool()
	{
		base.OnPutBackToPool();
		if (gameObject != null)
		{
			gameObject.transform.localScale = Vector3.one;
		}
	}
}
