using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using cfg.common;

namespace CSnap.Client;

public class ExploreTargetItemView : AUIItemView
{
	private ModelPlayer _playerModel;

	private ModelActivity _activityModel;

	private MonoExploreTargetItemView _monoData;

	private TaskInfo _currentTaskInfo;

	public ModelPlayer PlayerModel
	{
		get
		{
			if (_playerModel == null)
			{
				_playerModel = ModelFacade4All.GetModel<ModelPlayer>();
			}
			return _playerModel;
		}
	}

	public ModelActivity ActivityModel
	{
		get
		{
			if (_activityModel == null)
			{
				_activityModel = ModelFacade4Lobby.GetModel<ModelActivity>();
			}
			return _activityModel;
		}
	}

	protected override void OnInit()
	{
		_monoData = GetComponent<MonoExploreTargetItemView>();
	}

	protected override void OnOpen()
	{
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoExploreTargetItemView>();
		}
		_monoData.btnBgBtn.onClick.AddListener(OnClick);
		Signals.Get<PlayerExploreExpOrLevelChange>().AddListener(Refresh);
	}

	protected override void OnShow()
	{
		UserData userData = PlayerModel.UserData;
		Refresh(userData.ExploreLevel, userData.ExploreExp);
	}

	protected override void OnClose()
	{
		Signals.Get<PlayerExploreExpOrLevelChange>().RemoveListener(Refresh);
		_monoData.btnBgBtn.onClick.RemoveListener(OnClick);
	}

	private void Refresh(int level, int exp)
	{
		if (PlayerModel != null)
		{
			InfinityModeExporeLevel infinityModeExporeLevel = PbConfigManager.GetTables().TbInfinityModeExporeLevel.Get(level + 1);
			if (infinityModeExporeLevel != null)
			{
				_monoData.sliderProgress.value = (float)exp / (float)infinityModeExporeLevel.Exp;
				_monoData.txtLevel.SetText(IntToStringCache.ToStringCached(level));
			}
			else
			{
				_monoData.sliderProgress.SetValueWithoutNotify(1f);
				_monoData.txtLevel.SetText(IntToStringCache.ToStringCached(level));
			}
		}
	}

	private void OnClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("TargetRewardPreviewPanelController", new TargetRewardPreviewEnterData(pvpMode: false));
	}
}
