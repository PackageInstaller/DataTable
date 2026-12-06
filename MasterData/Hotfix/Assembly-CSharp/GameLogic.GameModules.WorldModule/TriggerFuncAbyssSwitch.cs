using Framework.Helper;
using Framework.Signal;
using UnityEngine;

namespace GameLogic.GameModules.WorldModule;

public class TriggerFuncAbyssSwitch : TriggerFunc
{
	public override void Dispose()
	{
	}

	public override void Update()
	{
	}

	public override bool CharacterEnter(Character character, Collider other)
	{
		doAbyssSwitchEffect();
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

	private void doAbyssSwitchEffect()
	{
		bool in_on = _param.GetInt(0) == 1;
		int num = _param.GetInt(1) - 1;
		for (int i = 1; i < num; i++)
		{
			GameObject gameObject = _param.GetGameObject(i);
			if (!(gameObject == null))
			{
				CommonEffect component = gameObject.GetComponent<CommonEffect>();
				if (!(component == null))
				{
					component.enabled = true;
				}
			}
		}
		Singleton<SignalManager>.Get().Find<Signal_EnvironmentEffect_abyss>()?.Invoke(in_on);
	}
}
