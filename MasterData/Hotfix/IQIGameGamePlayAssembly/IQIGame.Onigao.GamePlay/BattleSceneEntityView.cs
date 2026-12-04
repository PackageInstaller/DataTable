using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BattleSceneEntityView : Entity
{
	public Component comp;

	public override void OnPutBackToPool()
	{
		comp = null;
		if ((bool)gameObject)
		{
			gameObject.SetActive(value: true);
		}
		base.OnPutBackToPool();
	}

	public override void OnReset()
	{
		base.OnReset();
		comp = null;
	}

	public void Put()
	{
		ManagerCenter.Entity.HideEntity(this);
	}
}
