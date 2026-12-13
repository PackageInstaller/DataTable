using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MiniFishMainUIController : UIControllerBase
{
	private int m_showLeftTime;

	private ConfigDataFishLevelInfo m_levelConf;

	private ConfigDataFishMapInfo m_mapInfoConf;

	public List<MiniFishGridUICtrl> m_grid = new List<MiniFishGridUICtrl>();

	public GameObjectPool<MiniFishItemUICtrl> m_fishList = new GameObjectPool<MiniFishItemUICtrl>();

	private List<CommonUIStateController> m_stateCtrls = new List<CommonUIStateController>();

	public GameObjectPool<FishGameFlyItemCtrl> m_fishFlyPool = new GameObjectPool<FishGameFlyItemCtrl>();

	private int m_ctrlIndex;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./DetailPanel/PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_playerCurrency;

	[AutoBind("./DetailPanel/Time", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_time;

	[AutoBind("./DetailPanel/Reward", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_reward;

	[AutoBind("./DetailPanel/Reward/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item1;

	[AutoBind("./DetailPanel/Reward/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_item2;

	[AutoBind("./DetailPanel/Reward/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public Animator m_item1Ani;

	[AutoBind("./DetailPanel/Reward/Item2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_item2Ctrl;

	[AutoBind("./BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./DetailPanel/Time/TextNun", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textNun;

	[AutoBind("./DetailPanel/Time", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_textNumCtrl;

	[AutoBind("./DetailPanel/PlayerCurrency/Score/TextNun", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_curScoreText;

	[AutoBind("./DetailPanel/PlayerCurrency/Target/TextNun", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_aimScoreText;

	[AutoBind("./DetailPanel/PlayerCurrency/Reach", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_reach;

	[AutoBind("./DetailPanel/Cat", AutoBindAttribute.InitState.NotInit, false)]
	private Animator m_catAnimator;

	[AutoBind("./DetailPanel/DownItems/BottomScrollView/Viewport/FishGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fishGroup;

	[AutoBind("./DetailPanel/DownItems/BottomScrollView/Viewport/FishGroup/ItemFish", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_itemFish;

	[AutoBind("./DetailPanel/ChequerGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chequerGroup;

	[AutoBind("./DetailPanel/ChequerGroup/5*4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_5x4;

	[AutoBind("./DetailPanel/ChequerGroup/6*4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_6x4;

	[AutoBind("./DetailPanel/ChequerGroup/7*4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_7x4;

	[AutoBind("./DetailPanel/ChequerGroup/Prefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_prefab;

	[AutoBind("./DetailPanel/ChequerGroup/Prefab/Item", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_item;

	[AutoBind("./DetailPanel/ChequerGroup/Prefab/GridItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_gridItem;

	[AutoBind("./DetailPanel/SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchState;

	[AutoBind("./DetailPanel/Fireworks/Type1/ItemType1_01", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemType1_01;

	[AutoBind("./DetailPanel/Fireworks/Type1/ItemType1_02", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemType1_02;

	[AutoBind("./DetailPanel/Fireworks/Type1/ItemType1_03", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemType1_03;

	[AutoBind("./DetailPanel/Fireworks/Type1/ItemType1_04", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemType1_04;

	[AutoBind("./DetailPanel/Fireworks/Type2/ItemType2_01", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemType2_01;

	[AutoBind("./DetailPanel/Fireworks/Type2/ItemType2_02", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemType2_02;

	[AutoBind("./DetailPanel/Reward/Item1/ImageFilled", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageFilled;

	[AutoBind("./DetailPanel/Reward/Item2/TextNun", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fishValNum;

	[AutoBind("./RoundGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_roundGroup;

	[AutoBind("./RoundGroup/Detail/Text3", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_readyText3;

	[AutoBind("./RoundGroup/Detail/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_readyText2;

	[AutoBind("./RoundGroup/Detail/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_readyText1;

	[AutoBind("./DetailPanel/Cat/ImageFishFill", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageFishFill;

	[AutoBind("./DetailPanel/FishFlyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fishFlyDummy;

	[AutoBind("./DetailPanel/FishFlyDummy/FishFly", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fishFly;

	[AutoBind("./TouchFish", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_touchFish;

	[AutoBind("./DetailPanel/DownItems/FishingRod", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fishingRod;

	[AutoBind("./DetailPanel/DownItems/FishingRod/ShowState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_showState;

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true));
	}

	public void ShowView(ConfigDataFishLevelInfo _1, ConfigDataFishMapInfo _1)
	{
		m_levelConf = _1;
		m_mapInfoConf = _1;
		ShowFishList();
		ShowScore();
	}

	public void ShowFishFly(Transform _1, ConfigDataFishInfo _1, Action _1)
	{
		bool _2 = false;
		FishGameFlyItemCtrl ctrl = m_fishFlyPool.Allocate(out _2);
		ctrl.Show(_1, _1, () =>
		{
			if (_1 != null)
			{
				_1();
			}
			ctrl.SetActiveSafely(_1: false);
		});
	}

	public void RunGame()
	{
		UpdateGridInfo();
	}

	public void ShowReady()
	{
		m_roundGroup.SetToUIStateExtra("Round");
	}

	public void ShowFishRod(Vector3 _1)
	{
		m_showState.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			m_showState.SetToUIStateExtra("Close", true);
		});
		if (_1.x <= 240f)
		{
			m_fishingRod.SetToUIStateExtra("CurvedLeft");
		}
		else if (_1.x > 700f)
		{
			m_fishingRod.SetToUIStateExtra("CurvedRight");
		}
		else
		{
			m_fishingRod.SetToUIStateExtra("Straight");
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_fishList.Setup(m_itemFish.gameObject, m_fishGroup);
		m_itemFish.SetActiveSafely(_1: false);
		m_prefab.SetActiveSafely(_1: false);
		m_reward.SetActiveSafely(_1: false);
		AddGridCtrl(m_5x4, 5, 4);
		AddGridCtrl(m_6x4, 6, 4);
		AddGridCtrl(m_7x4, 7, 4);
		m_stateCtrls.Add(m_itemType1_01);
		m_stateCtrls.Add(m_itemType1_02);
		m_stateCtrls.Add(m_itemType1_03);
		m_stateCtrls.Add(m_itemType1_04);
		m_stateCtrls.Add(m_itemType2_01);
		m_stateCtrls.Add(m_itemType2_02);
		m_catAnimator.enabled = false;
		m_fishFlyPool.Setup(m_fishFly.gameObject, m_fishFlyDummy);
		m_fishFly.SetActiveSafely(_1: false);
	}

	private void AddGridCtrl(GameObject _1, int _1, int _1)
	{
		MiniFishGridUICtrl miniFishGridUICtrl = GameObjectUtility.AddControllerToGameObject<MiniFishGridUICtrl>(_1);
		miniFishGridUICtrl.Init(_1, _1, m_gridItem, m_item.gameObject);
		m_grid.Add(miniFishGridUICtrl);
	}

	public void Tick(float _1)
	{
		m_textNun.text = ((int)Singleton<FishGameContext>.Instance.GetLeftTime()).ToString();
		m_textNun.color = ((Singleton<FishGameContext>.Instance.GetLeftTime() < 30f) ? Color.red : Color.white);
		if (m_showLeftTime > (int)Singleton<FishGameContext>.Instance.GetLeftTime() && Singleton<FishGameContext>.Instance.GetLeftTime() < 30f)
		{
			m_textNumCtrl.SetToUIStateExtra("Show");
			m_showLeftTime = (int)Singleton<FishGameContext>.Instance.GetLeftTime();
		}
		if (Singleton<FishGameContext>.Instance.GetCurrentState() == E_FishGameState.Ready)
		{
			if (Singleton<FishGameContext>.Instance.m_readyTime > 2f)
			{
				AudioPlayUtility.PlaySoundIndependently("UI_TopArena_CountDown_Show");
			}
		}
		else
		{
			if (Singleton<FishGameContext>.Instance.GetCurrentState() != E_FishGameState.Running)
			{
				return;
			}
			m_roundGroup.SetActiveSafely(_1: false);
			foreach (MiniFishGridUICtrl item in m_grid)
			{
				item.Tick(_1);
			}
		}
	}

	public void ShowState()
	{
		m_switchState.SetToUIStateExtra((Singleton<FishGameContext>.Instance.GetFishStatus == FishStatus.Normal) ? "Fish" : "Reward", false, false);
		m_showState.SetToUIStateExtra("Close", true);
		if (Singleton<FishGameContext>.Instance.GetFishStatus == FishStatus.Normal)
		{
			foreach (CommonUIStateController stateCtrl in m_stateCtrls)
			{
				stateCtrl.SetActiveSafely(_1: false);
			}
			return;
		}
		m_touchFish.SetToUIStateExtra("Show");
		OnTypeStateOpen();
	}

	private void OnTypeStateOpen()
	{
		if (m_ctrlIndex >= m_stateCtrls.Count)
		{
			return;
		}
		foreach (CommonUIStateController stateCtrl in m_stateCtrls)
		{
			stateCtrl.SetToUIStateExtra("FireWork");
		}
	}

	public void ShowScore()
	{
		m_curScoreText.text = Singleton<FishGameContext>.Instance.m_score.ToString();
		m_aimScoreText.text = Singleton<FishGameContext>.Instance.FishLevelConf.AimScore.ToString();
		m_reach.SetActiveSafely(Singleton<FishGameContext>.Instance.m_score >= Singleton<FishGameContext>.Instance.FishLevelConf.AimScore);
		FishStatus getFishStatus = Singleton<FishGameContext>.Instance.GetFishStatus;
		m_reward.SetActiveSafely(_1: false);
		if (getFishStatus == FishStatus.FishPower)
		{
			m_reward.SetActiveSafely(_1: true);
			float num = ((float)Singleton<FishGameContext>.Instance.FishLevelConf.FishScoreTime - Singleton<FishGameContext>.Instance.m_fishValTime) / (float)Singleton<FishGameContext>.Instance.FishLevelConf.FishScoreTime;
			m_fishValNum.text = Singleton<FishGameContext>.Instance.m_fishValScore.ToString();
			m_imageFilled.fillAmount = num;
			AniPercent(m_item1Ani, num);
		}
		m_catAnimator.SetActiveSafely(_1: false);
		if (Singleton<FishGameContext>.Instance.FishLevelConf.FishScore > 0)
		{
			m_catAnimator.SetActiveSafely(_1: true);
			float num2 = Singleton<FishGameContext>.Instance.FishLevelConf.FishScore;
			float num3 = (float)Singleton<FishGameContext>.Instance.m_fishValScore / num2;
			m_imageFishFill.fillAmount = ((num3 < 1f) ? num3 : 1f);
			AniPercent(m_catAnimator, num3);
		}
	}

	private void AniPercent(Animator _1, float _1)
	{
		AnimatorClipInfo[] currentAnimatorClipInfo = _1.GetCurrentAnimatorClipInfo(0);
		if (currentAnimatorClipInfo != null && currentAnimatorClipInfo.Length != 0 && currentAnimatorClipInfo[0].clip != null)
		{
			currentAnimatorClipInfo[0].clip.SampleAnimation(_1.gameObject, _1);
		}
		else
		{
			Debug.LogError("~~~~~~~AniPercent CatAni ~~~~~~~~");
		}
	}

	public void UpdateGridInfo()
	{
		int num = Singleton<FishGameContext>.Instance.FishMapConf.MapHeight * Singleton<FishGameContext>.Instance.FishMapConf.MapWidth;
		foreach (MiniFishGridUICtrl item in m_grid)
		{
			if (num == item.Size())
			{
				item.ShowView(m_mapInfoConf);
			}
			else
			{
				item.Hide();
			}
		}
	}

	private void ShowFishList()
	{
		m_fishList.Deactive();
		List<ConfigDataFishInfo> fishLst = Singleton<FishGameContext>.Instance.m_fishLst;
		Dictionary<ConfigDataFishInfo, int> dictionary = new Dictionary<ConfigDataFishInfo, int>();
		foreach (ConfigDataFishInfo item in fishLst)
		{
			if (dictionary.ContainsKey(item))
			{
				dictionary.get_Item(item)++;
			}
			else
			{
				dictionary.Add(item, 1);
			}
		}
		foreach (KeyValuePair<ConfigDataFishInfo, int> item2 in dictionary)
		{
			bool  = false;
			m_fishList.Allocate(out ).ShowView(item2.Key, item2.Value);
		}
	}

	public void ShowGetFishAni(ConfigDataFishInfo _1)
	{
		List<MiniFishItemUICtrl> list = m_fishList.GetList();
		MiniFishItemUICtrl miniFishItemUICtrl = null;
		foreach (MiniFishItemUICtrl item in list)
		{
			if (item.gameObject.activeSelf && item.m_fishInfo.Equals(_1))
			{
				miniFishItemUICtrl = item;
			}
		}
		if (miniFishItemUICtrl != null)
		{
			miniFishItemUICtrl.ShowGetState();
		}
	}
}
