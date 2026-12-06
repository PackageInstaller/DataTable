using Framework.Helper;
using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncSetCanAtt : TriggerFunc
{
	public override void Dispose()
	{
	}

	public override void Update()
	{
	}

	public override bool CharacterEnter(Character character, Collider other)
	{
		MonoSingleton<DungeonSwitchMgr>.Get()?.GetDungeonContext()?.SetCanAtt(_param.GetInt(0), _param.GetFloat(0), _param.GetFloat(1));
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
