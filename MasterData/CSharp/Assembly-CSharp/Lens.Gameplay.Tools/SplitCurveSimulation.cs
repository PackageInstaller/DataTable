using System;
using Lens.Framework;
using Lens.Framework.Animancer;
using Lens.Framework.Utility;
using UnityEngine;

namespace Lens.Gameplay.Tools;

public class SplitCurveSimulation
{
	private static ConfigAnimancerComponent m_animancer;

	public static void EditorEvent(SplitCurveController controller, int type, string value)
	{
		switch (type)
		{
		case 1:
			if (m_animancer == null)
			{
				LuaUtility.InstantiateAsync("Character/Prefab/pre_girl_playgirl.prefab", (GameObject go) =>
				{
					m_animancer = go.transform.GetComponent<ConfigAnimancerComponent>();
					AnimatorConfig config = LuaUtility.LoadAnimatorConfig("Config/PlayableConfig/World/F30/ast_girl_playgirl.asset").config;
					m_animancer.UpdateAnimatorConfig(config);
					controller.SetCargo(go);
					m_animancer.CrossFade(value);
				});
			}
			else
			{
				controller.SetCargo(m_animancer.transform.gameObject);
				m_animancer.CrossFade(value);
			}
			break;
		case 2:
			controller.SetCartRotationType(Convert.ToInt32(value));
			break;
		}
	}
}
