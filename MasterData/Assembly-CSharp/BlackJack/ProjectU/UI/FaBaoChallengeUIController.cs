using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FaBaoChallengeUIController : UIControllerBase
{
	private GameObjectPool<FaBaoChallengeItemUIController> m_itemPool = new GameObjectPool<FaBaoChallengeItemUIController>();

	private List<FaBaoChallengeFaBaoLevelUIController> m_fabaoLevelLst = new List<FaBaoChallengeFaBaoLevelUIController>();

	private FlatActor m_faBaoSpine;

	private string m_faBaoSpinePath;

	private List<int> m_levelDifficultys;

	private Dictionary<int, List<int>> m_difficultyId2LevelIds;

	private int m_levelDifficulty;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./DifficultyState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_difficutyCtrl;

	[AutoBind("./ZongPanel/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./ZongPanel/DifficultySelection", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_difficultyBtn;

	[AutoBind("./ZongPanel/DifficultySelection", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_difficultyStateCtrl;

	[AutoBind("./ZongPanel/DifficultySelection/TagGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_difficultyTxt;

	[AutoBind("./ZongPanel/ListGroup/ListScrollView/ViewPort/Content/ItemGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_levelItemPrefab;

	[AutoBind("./ZongPanel/ListGroup/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_levelScroll;

	[AutoBind("./SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_spineDummy;

	[AutoBind("./ZongPanel/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeTxt;

	[AutoBind("./ZongPanel/PanelTitle/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./ZongPanel/ExchangeButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_achieveBtn;

	[AutoBind("./ZongPanel/ExchangeButton/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_achieveRedMark;

	[AutoBind("./ZongPanel/LoadoutButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_equipBtn;

	[AutoBind("./ZongPanel/LoadoutButton/TagImage", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_kongfu;

	[AutoBind("./TipsGroup/ItemButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_skillBtn;

	[AutoBind("./TipsGroup/ItemButton/HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skillMonsterImg;

	[AutoBind("./ZongPanel/RankGroup/RankGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_fabaoLevelParent;

	[AutoBind("./ZongPanel/Title/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fabaoTitleTxt;

	[AutoBind("./TipsGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<FaBaoChallengeItemUIController>(m_levelItemPrefab);
		m_itemPool.Setup(m_levelItemPrefab, m_levelScroll.content.gameObject);
		m_difficultyBtn.OnClick.AddListener(OnDifficultyBtnClick);
		int num = 0;
		while (num < m_fabaoLevelParent.childCount - 1)
		{
			int levelNumber = num / 2 + 1;
			FaBaoChallengeFaBaoLevelUIController faBaoChallengeFaBaoLevelUIController = new FaBaoChallengeFaBaoLevelUIController();
			faBaoChallengeFaBaoLevelUIController.Init(m_fabaoLevelParent.GetChild(num++), m_fabaoLevelParent.GetChild(num++));
			faBaoChallengeFaBaoLevelUIController.m_titleTrans.GetComponent<Button>().onClick.AddListener(() =>
			{
				OnFabaoLevelItemClick(levelNumber);
			});
			m_fabaoLevelLst.Add(faBaoChallengeFaBaoLevelUIController);
		}
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdatePanel(int _1, List<int> _1, Dictionary<int, List<int>> _1)
	{
		m_levelDifficultys = _1;
		m_difficultyId2LevelIds = _1;
		m_timeTxt.text = OperateActivityUIUtil.GetTimeStr(GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_FaBaoChallenge));
		UpdateRedMark();
		m_kongfu.SetActiveSafely(EquipSeparatorWrapper.IsKongfu(OperationalActivityType.OperationalActivityType_FaBaoChallenge, FaBaoChallengeUtil.GetCurrActivityId()));
		if (m_levelDifficultys.Count >= 1 && m_difficultyId2LevelIds.Count == m_levelDifficultys.Count)
		{
			UpdatePanelImp(_1);
		}
	}

	public void UpdateRedMark()
	{
		m_achieveRedMark.SetActiveSafely(FaBaoChallengeUtil.HaveMissionRedMark());
	}

	private void UpdatePanelImp(int _1)
	{
		m_levelDifficulty = _1;
		if (m_levelDifficultys.IndexOf(_1) == -1)
		{
			Debug.LogError("fabaochallenge error level difficulty:" + _1);
			return;
		}
		ConfigDataFaBaoChallengeActivityInfo configDataFaBaoChallengeActivityInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataFaBaoChallengeActivityInfo(FaBaoChallengeUtil.GetCurrActivityId());
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataFaBaoChallengeActivityInfo.Monster);
		m_skillMonsterImg.sprite = AssetUtility.GetSprite((configDataCharacterInfo != null) ? configDataCharacterInfo.GetCharacterCircleHeadIconPath() : "");
		m_skillBtn.SetActiveSafely(configDataCharacterInfo != null);
		UpdateDifficultyLevelData();
		UpdateFabaoLevelData();
		CreateFaBaoSpine();
	}

	private void UpdateFabaoLevelData()
	{
		FaBaoChallengeUtil.GetLevelFabaoInfo(m_levelDifficulty, out var , out var _2);
		UIUtility.SetGameObjectChildrenActive(m_fabaoLevelParent.gameObject, _2 * 2);
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo();
		if (configDataFaBaoInfo != null)
		{
			m_fabaoTitleTxt.text = ConfigDataUtils._0024kGb(configDataFaBaoInfo.NameStrKey);
			for (int i = 0; i < _2 && i < m_fabaoLevelLst.Count; i++)
			{
				m_fabaoLevelLst.get_Item(i).UpdateItem(m_levelDifficulty, configDataFaBaoInfo.GetLevelInfo(i + 1));
			}
			int num = GameStaticVar.gamePlayer._0024dND(m_levelDifficulty)?.FaBaoLevel ?? 1;
			OnFabaoLevelItemClick(num);
		}
	}

	private void UpdateDifficultyLevelData()
	{
		string text = m_levelDifficultys.IndexOf(m_levelDifficulty) switch
		{
			1 => "Hard", 
			0 => "Normal", 
			_ => "Challenge", 
		};
		m_difficutyCtrl.SetToUIStateExtra(text);
		m_difficultyStateCtrl.SetToUIStateExtra(text);
		m_difficultyTxt.text = m_levelDifficulty.ToString();
		List<int> list = m_difficultyId2LevelIds.get_Item(m_levelDifficulty);
		bool  = false;
		for (int i = 0; i < list.Count; i++)
		{
			FaBaoChallengeItemUIController ctrl = m_itemPool.Refresh(i, out );
			if ()
			{
				ctrl.m_button.OnClick.AddListener(() =>
				{
					OnLevelItemClick(ctrl.LevelId);
				});
			}
			ctrl.UpdateItem(text, list.get_Item(i));
		}
		m_itemPool.DeactiveFrom(list.Count);
	}

	private void OnDifficultyBtnClick()
	{
		if (FaBaoChallengeUtil.CanOpen())
		{
			FaBaoChallengeDifficultUITask.StartUITask(m_levelDifficulty, m_levelDifficultys, OnDifficultyChange);
		}
	}

	private void OnDifficultyChange(int _1)
	{
		UpdatePanelImp(_1);
	}

	private void OnLevelItemClick(int _1)
	{
		if (!FaBaoChallengeUtil.CanOpen())
		{
			return;
		}
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(_1);
		if (gamePlayer != null && configDataFaBaoChallengeLevelInfo != null)
		{
			_ = gamePlayer._0024dND(configDataFaBaoChallengeLevelInfo.LevelDifficulty)?.HighestNumber;
			if (!gamePlayer._0024ERd(configDataFaBaoChallengeLevelInfo.LevelDifficulty, configDataFaBaoChallengeLevelInfo.LevelNumber))
			{
				Debug.Log("fabaochallenge level click unlock " + _1);
			}
			else
			{
				FaBaoChallengeLevelUITask.StartUITask(_1);
			}
		}
	}

	private void OnFabaoLevelItemClick(int _1)
	{
		foreach (FaBaoChallengeFaBaoLevelUIController item in m_fabaoLevelLst)
		{
			item.UpdateSelect(_1);
		}
	}

	private void CreateFaBaoSpine()
	{
		ConfigDataFaBaoChallengeLevelInfo configDataFaBaoChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoChallengeLevelInfo(m_difficultyId2LevelIds.get_Item(m_levelDifficulty).get_Item(0));
		ConfigDataFaBaoInfo configDataFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(configDataFaBaoChallengeLevelInfo.FaBaoId);
		if (!string.Equals(m_faBaoSpinePath, configDataFaBaoInfo.Spine))
		{
			ClearFaoBaoActor();
			m_faBaoSpinePath = configDataFaBaoInfo.Spine;
			m_faBaoSpine = FaBaoUtility.CreateSpine(m_faBaoSpinePath, m_spineDummy.gameObject);
			if (m_text != null && !string.IsNullOrEmpty(configDataFaBaoChallengeLevelInfo.Desc))
			{
				m_text.text = configDataFaBaoChallengeLevelInfo.Desc;
			}
		}
	}

	private void ClearFaoBaoActor()
	{
		if (m_faBaoSpine != null)
		{
			GameObject obj = m_faBaoSpine.gameObject;
			Object.Destroy(m_faBaoSpine);
			Object.DestroyImmediate(obj);
		}
		m_faBaoSpine = null;
	}
}
