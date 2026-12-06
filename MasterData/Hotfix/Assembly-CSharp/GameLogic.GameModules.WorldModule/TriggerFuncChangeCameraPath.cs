using Framework.Helper;
using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncChangeCameraPath : TriggerFunc
{
	public override void Dispose()
	{
	}

	public override void Update()
	{
	}

	public override bool CharacterEnter(Character character, Collider other)
	{
		MonoSingleton<WorldCameraCradle>.Get().ChangePath(_param.GetInt(0));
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
