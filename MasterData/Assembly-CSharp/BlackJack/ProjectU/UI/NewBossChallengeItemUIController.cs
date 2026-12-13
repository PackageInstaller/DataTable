using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengeItemUIController : UIControllerBase
{
	private GameObjectPoolIns m_charPool = new GameObjectPoolIns();

	private GameObjectPool<CommonItemIconUIController> m_itemPool = new GameObjectPool<CommonItemIconUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	[AutoBind("./LevelSelectButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_levelSelectButton;

	[AutoBind("./SelectedState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_selectedState;

	[AutoBind("./LevelSelectButton/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_roundTextNum;

	[AutoBind("./TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textNum;

	[AutoBind("./ImageSelect", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageSelect;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./ImageLight", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageLight;

	[AutoBind("./ImageHardIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageHardIcon;

	[AutoBind("./ImageEasyIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageEasyIcon;

	[AutoBind("./HeroGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroGroup;

	[AutoBind("./HeroGroup/HeroItemDummy1/HeroItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_heroItem;

	[AutoBind("./HeroGroup/HeroItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemDummy1;

	[AutoBind("./HeroGroup/HeroItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemDummy2;

	[AutoBind("./HeroGroup/HeroItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemDummy3;

	[AutoBind("./HeroGroup/HeroItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemDummy4;

	[AutoBind("./HeroGroup/HeroItemDummy5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroItemDummy5;

	[AutoBind("./LevelSelectButton/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textNum1;

	[AutoBind("./Reward/Items/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1;

	[AutoBind("./Reward/Items/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy2;

	[AutoBind("./Reward/Items/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy3;

	[AutoBind("./Reward/Items/ItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy4;

	[AutoBind("./FxGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fxGroup;

	[AutoBind("./FxGroup/FxBlue", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fxBlue;

	[AutoBind("./FxGroup/FxRed", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fxRed;

	[AutoBind("./FxGroup/FxGreen", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fxGreen;

	[AutoBind("./FxGroup/FxYellow", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fxYellow;

	[AutoBind("./FxGroup/FxPurple", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fxPurple;

	[AutoBind("./FxGroup/FxSeven", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_fxDusk;

	[AutoBind("./Horn", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_horn;

	[AutoBind("./Horn/TextShixiaozhong", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textShixiaozhong;

	[AutoBind("./Horn/TextYichongzhi", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textYichongzhi;

	[AutoBind("./Horn/TextYitongguan", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textYitongguan;

	[AutoBind("./Horn/NewImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_newImage;

	[AutoBind("./YuBianGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_teamEditTrans;

	public ConfigDataBossChallengeExLevelInfo BossChallengeExConf { get; set; }

	public BossChallengeExLevelInfo BossChallengeLevelInfo { get; set; }

	public bool IsLock { get; private set; }

	public bool IsPass { get; private set; }

	public bool CanEnter { get; private set; }

	public event Action<NewBossChallengeItemUIController> EventOnSelect;

	public event Action<NewBossChallengeItemUIController> EventOnReset;

	public void ShowItem(BossChallengeExLevelInfo _1)
	{
		BossChallengeLevelInfo = _1;
		if (BossChallengeLevelInfo == null)
		{
			Debug.LogError("in NewBossChallengeItemUIController, get info error !!!");
			return;
		}
		BossChallengeExConf = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(_1.Id);
		ShowInternal();
	}

	public void SetSelect(bool _1)
	{
		m_selectedState.SetToUIStateExtra(_1 ? "SeceltedStay" : "Normal");
		m_imageSelect.SetActiveSafely(_1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnSelectCb);
		m_levelSelectButton.onClick.AddListener(OnRemarkCb);
		m_charPool.Setup(m_heroItem, m_heroItemDummy1);
		m_heroItem.SetActiveSafely(_1: false);
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_itemPool.Setup(asset, m_itemDummy1);
	}

	private void ShowInternal()
	{
		BossChallengeExLevelSate state = BossChallengeLevelInfo.State;
		int  = 0;
		CanEnter = GameStaticVar.gamePlayer._0024dkD(BossChallengeLevelInfo.Id, out );
		IsPass = state != BossChallengeExLevelSate.New;
		IsLock =  == 12003;
		CommonUIStateController panelState = m_panelState;
		string text;
		if (IsPass)
		{
			text = "Normal";
		}
		else
		{
			text = (IsLock ? "Lock" : "Reward");
		}
		panelState.SetToUIStateExtra(text);
		SetSelect(_1: false);
		m_levelSelectButton.SetActiveSafely(state == BossChallengeExLevelSate.Cleared);
		bool flag = false;
		if (state != BossChallengeExLevelSate.Cleared)
		{
			flag = GameStaticVar.gamePlayer._0024hkD(BossChallengeLevelInfo.Id).Count() > 0;
		}
		m_teamEditTrans.SetActiveSafely(flag);
		if (BossChallengeExConf == null)
		{
			Debug.LogError("============= NewBossChallengeItemUIController, get conf error !");
			return;
		}
		m_textNum.text = BossChallengeExConf.LevelDifficulty.ToString();
		bool flag2 = BossChallengeExConf.LevelType == BossChallengeExLevelType.BossChallengeExLevelType_Easy;
		m_imageHardIcon.SetActiveSafely(!flag2);
		m_imageEasyIcon.SetActiveSafely(flag2);
		if (!string.IsNullOrEmpty(BossChallengeExConf.ShowMonsterPropImg))
		{
			if (flag2)
			{
				m_imageEasyIcon.sprite = AssetUtility.GetSprite(BossChallengeExConf.ShowMonsterPropImg);
			}
			else
			{
				m_imageHardIcon.sprite = AssetUtility.GetSprite(BossChallengeExConf.ShowMonsterPropImg);
			}
		}
		m_roundTextNum.text = BossChallengeLevelInfo.RoundNum.ToString();
		if (!string.IsNullOrEmpty(BossChallengeExConf.ShowLevelBgImg))
		{
			m_imageSelect.sprite = AssetUtility.GetSprite(BossChallengeExConf.ShowLevelBgImg);
			m_image.sprite = AssetUtility.GetSprite(BossChallengeExConf.ShowLevelBgImg);
			m_imageLight.sprite = AssetUtility.GetSprite(BossChallengeExConf.ShowLevelBgImg);
		}
		ShowHeroList();
		ShowReward();
		ShowEffect();
		ShowHorn();
	}

	private void ShowHorn()
	{
		BossChallengeExLevelSate state = BossChallengeLevelInfo.State;
		UIUtility.SetGameObjectChildrenActive(m_horn, 0);
		switch (state)
		{
		case BossChallengeExLevelSate.New:
			m_newImage.SetActiveSafely(CanEnter);
			break;
		case BossChallengeExLevelSate.Reset:
			m_textYichongzhi.SetActiveSafely(_1: true);
			break;
		case BossChallengeExLevelSate.Cleared:
			m_textYitongguan.SetActiveSafely(_1: true);
			break;
		}
	}

	private void ShowReward()
	{
		m_itemPool.Deactive();
		CommonLogicUtil.ConvertDropIdToBagItemBase(BossChallengeExConf.FirstRewardDropId, out var );
		GameObject[] array = new GameObject[4] { m_itemDummy1, m_itemDummy2, m_itemDummy3, m_itemDummy4 };
		for (int i = 0; i < array.Length && i < .Count; i++)
		{
			bool _2 = false;
			CommonItemIconUIController commonItemIconUIController = m_itemPool.Allocate(out _2, array[i]);
			commonItemIconUIController.SetItemInfo(.get_Item(i), .get_Item(i).m_count > 0);
			commonItemIconUIController.RegisterDefaultItemClick();
		}
	}

	private void ShowEffect()
	{
		bool flag = CanEnter && BossChallengeLevelInfo.State != BossChallengeExLevelSate.Cleared;
		m_fxGroup.SetActiveSafely(flag);
		if (flag)
		{
			UIUtility.SetGameObjectChildrenActive(m_fxGroup, 0);
			ActorSign actorSignId = BossChallengeExConf.ActorSignId;
			switch (actorSignId)
			{
			case ActorSign.ActorSign_Fire:
				m_fxRed.SetActiveSafely(_1: true);
				break;
			case ActorSign.ActorSign_Ice:
				m_fxBlue.SetActiveSafely(_1: true);
				break;
			case ActorSign.ActorSign_Electricity:
				m_fxGreen.SetActiveSafely(_1: true);
				break;
			case ActorSign.ActorSign_Light:
				m_fxYellow.SetActiveSafely(_1: true);
				break;
			case ActorSign.ActorSign_Shadow:
				m_fxPurple.SetActiveSafely(_1: true);
				break;
			}
			m_fxDusk.SetActiveSafely(actorSignId == ActorSign.ActorSign_Dusk);
		}
	}

	private void ShowHeroList()
	{
		m_charPool.Deactive();
		GameObject[] array = new GameObject[5] { m_heroItemDummy1, m_heroItemDummy2, m_heroItemDummy3, m_heroItemDummy4, m_heroItemDummy5 };
		List<CharSimpleInfo> usedCharSimpleInfos = BossChallengeLevelInfo.UsedCharSimpleInfos;
		for (int i = 0; i < array.Length; i++)
		{
			bool  = false;
			GameObject gameObject = array[i];
			GameObject gameObject2 = m_charPool.Allocate(out , gameObject);
			XianJianChallengeUtils.ShowInternalChar((i < usedCharSimpleInfos.Count) ? usedCharSimpleInfos.get_Item(i).CharId : 0, gameObject2);
		}
	}

	private void OnSelectCb()
	{
		if (EventOnSelect != null)
		{
			EventOnSelect(this);
		}
	}

	private void OnRemarkCb()
	{
		if (EventOnReset != null)
		{
			EventOnReset(this);
		}
	}
}
