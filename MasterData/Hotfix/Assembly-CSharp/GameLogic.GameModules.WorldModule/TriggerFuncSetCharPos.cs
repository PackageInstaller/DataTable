using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncSetCharPos : TriggerFunc
{
	public override void Dispose()
	{
	}

	public override void Update()
	{
	}

	public override bool CharacterEnter(Character character, Collider other)
	{
		GameObject gameObject = _param.goParams[0];
		if (gameObject != null && character?.ActiveModel?.CachedTrans != null)
		{
			character.ActiveModel.CachedTrans.position = gameObject.transform.position;
		}
		return true;
	}

	public override void CharacterExit(Character character, Collider other)
	{
	}

	public override void ColliderEnter(Collider other)
	{
	}

	public override void ColliderExit(Collider other)
	{
	}
}
