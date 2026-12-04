using System;

namespace Model;

public static class ModelFacade4Lobby
{
	private static Type[] _modelTypes = new Type[30]
	{
		typeof(ModelRoom),
		typeof(ModelMail),
		typeof(ModelShop),
		typeof(ModelLobby),
		typeof(ModelAnnouncement),
		typeof(ModelActivitySign),
		typeof(ModelActOnlineReward),
		typeof(ModelBP),
		typeof(ModelBDComp),
		typeof(ModelRank),
		typeof(ModelAchievement),
		typeof(ModelTower),
		typeof(ModelFacePicture),
		typeof(ModelFunction),
		typeof(ModelLottery),
		typeof(ModelActivity),
		typeof(ModelTask),
		typeof(ModelAvatarDecoration),
		typeof(ModelPerformanceHistory),
		typeof(ModelCarouselPicture),
		typeof(ModelRecruitTeam),
		typeof(ModelSubscribe),
		typeof(ModelStoreLottery),
		typeof(ModelPopupGift),
		typeof(ModelStoreScore),
		typeof(ModelBanPick),
		typeof(ModelInvite),
		typeof(ModelCardCollect),
		typeof(ModelAchievementActivity),
		typeof(ModelReputation)
	};

	private static bool _isInited;

	private static ModelManager _modelManager = new ModelManager();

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
