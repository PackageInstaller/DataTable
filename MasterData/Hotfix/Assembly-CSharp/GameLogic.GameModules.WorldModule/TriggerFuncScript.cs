using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncScript : TriggerFunc
{
	public override void Dispose()
	{
	}

	public override void Update()
	{
	}

	public override bool CharacterEnter(Character character, Collider other)
	{
		string text = _param.GetString(0);
		string text2 = _param.GetString(1);
		if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
		{
			if (other != null)
			{
				object obj = _col.bounds.ClosestPoint(other.bounds.center);
				if (_param.miscParams.Length == 0)
				{
					_param.miscParams = new object[1] { obj };
				}
				else
				{
					_param.miscParams[0] = obj;
				}
			}
			_trigger.ExecuteScript(text, text2, character);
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
