using System;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class EntityDriverEnvironment : Singleton<EntityDriverEnvironment>
{
	public Action<IMaterialChangeable> defaultMatColorValueAction;

	public int defaultGroundId { get; set; }

	private EntityDriverEnvironment()
	{
	}

	public void Clear()
	{
		defaultMatColorValueAction = null;
		defaultGroundId = 0;
	}
}
