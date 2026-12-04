using System;

namespace Model;

public static class ModelFacade4Battle
{
	private static Type[] _modelTypes = new Type[6]
	{
		typeof(ModelSwitchBattleRole),
		typeof(ModelBattleStore),
		typeof(ModelBattleTips),
		typeof(ModelGMBattle),
		typeof(ModelMinion),
		typeof(ModelObstacleItem)
	};

	private static ModelManager _modelManager = new ModelManager();

	private static bool _isInited;

	public static bool IsInited => _isInited;

	public static void Init(bool doReset = true)
	{
		_modelManager.Init(_modelTypes, doReset);
		_isInited = true;
	}

	public static void Reset()
	{
		_modelManager.Reset();
	}

	public static void Clear()
	{
		_isInited = false;
		_modelManager.Clear();
	}

	public static T GetModel<T>() where T : ModelBase
	{
		return _modelManager.GetModel<T>();
	}
}
