using Framework.Helper;
using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncEnableDDG : TriggerFunc
{
	public override void Dispose()
	{
	}

	public override void Update()
	{
	}

	public override bool CharacterEnter(Character character, Collider other)
	{
		if (MonoSingleton<DDGMgr>.Valid())
		{
			string text = _param.GetAssetPath(0);
			if (!string.IsNullOrEmpty(text))
			{
				MonoSingleton<DDGMgr>.Get().CreateNowDungeonDesignGraph(text);
			}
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
