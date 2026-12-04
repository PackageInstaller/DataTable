using System;

namespace Model;

public static class ModelFacade4All
{
	private static Type[] _modelTypes = new Type[30]
	{
		typeof(ModelLogin),
		typeof(ModelSetting),
		typeof(ModelPlayer),
		typeof(ModelBattle),
		typeof(ModelFriend),
		typeof(ModelTroop),
		typeof(ModelLoading),
		typeof(ModelRole),
		typeof(ModelItem),
		typeof(ModelGM),
		typeof(ModelBattleSettle),
		typeof(ModelTreasureChest),
		typeof(ModelCommand),
		typeof(ModelDecoration),
		typeof(ModelSkin),
		typeof(ModelGuide),
		typeof(ModelUrgentNotices),
		typeof(ModelMission),
		typeof(ModelDialogue),
		typeof(ModelPay),
		typeof(ModelLog),
		typeof(ModelVIP),
		typeof(ModelBattleSeason),
		typeof(ModelConfig),
		typeof(ModelSideTip),
		typeof(ModelChat),
		typeof(ModelGME),
		typeof(ModelSecurity),
		typeof(ModelRedDot),
		typeof(ModelLimitedTimeEvent)
	};

	private static ModelManager _modelManager = new ModelManager();

	public static void Init(bool doReset = true)
	{
		_modelManager.Init(_modelTypes, doReset);
	}

	public static void Reset()
	{
		_modelManager.Reset();
	}

	public static void Clear()
	{
		_modelManager.Clear();
	}

	public static T GetModel<T>() where T : ModelBase
	{
		return _modelManager.GetModel<T>();
	}
}
