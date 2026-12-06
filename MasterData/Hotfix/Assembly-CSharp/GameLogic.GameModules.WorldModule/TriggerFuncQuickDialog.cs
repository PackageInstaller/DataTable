using Framework.Helper;
using Framework.Signal;
using GameLogic.UI;
using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncQuickDialog : TriggerFunc
{
	public override void Dispose()
	{
	}

	public override void Update()
	{
	}

	public override bool CharacterEnter(Character character, Collider other)
	{
		int dialogGroup = _param.GetInt(0);
		Singleton<SignalManager>.Get().Find<Signal_Play__PlayQuickDialog>()?.Invoke(dialogGroup, DialogType.UI);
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
