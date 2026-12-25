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

	public void ShowItem(BossChallengeExLevelInfo p1)
	{
		BossChallengeLevelInfo = p1;
		if (BossChallengeLevelInfo == null)
		{
			Debug.LogError("in NewBossChallengeItemUIController, get info error !!!");
			return;
		}
		BossChallengeExConf = ConfigDataLoader.Instance.GetConfigDataBossChallengeExLevelInfo(p1.Id);
		ShowInternal();
	}

	public void SetSelect(bool p1)
	{
		m_selectedState.SetToUIStateExtra(p1 ? "SeceltedStay" : "Normal");
		m_imageSelect.SetActiveSafely(p1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnSelectCb);
		m_levelSelectButton.onClick.AddListener(OnRemarkCb);
		m_charPool.Setup(m_heroItem, m_heroItemDummy1);
		m_heroItem.SetActiveSafely(p2: false);
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_itemPool.Setup(asset, m_itemDummy1);
	}

	private void ShowInternal()
	{
		BossChallengeExLevelSate state = BossChallengeLevelInfo.State;
		int p = 0;
		CanEnter = GameStaticVar.gamePlayer._0024flD(BossChallengeLevelInfo.Id, out p);
		IsPass = state != BossChallengeExLevelSate.New;
		IsLock = p == 12003;
		CommonUIStateController panelState = m_panelState;
		string p2;
		if (IsPass)
		{
			p2 = "Normal";
		}
		else
		{
			p2 = (IsLock ? "Lock" : "Reward");
		}
		panelState.SetToUIStateExtra(p2);
		SetSelect(p1: false);
		m_levelSelectButton.SetActiveSafely(state == BossChallengeExLevelSate.Cleared);
		bool p3 = false;
		if (state != BossChallengeExLevelSate.Cleared)
		{
			p3 = GameStaticVar.gamePlayer._0024jlD(BossChallengeLevelInfo.Id).Count() > 0;
		}
		m_teamEditTrans.SetActiveSafely(p3);
		if (BossChallengeExConf == null)
		{
			Debug.LogError("============= NewBossChallengeItemUIController, get conf error !");
			return;
		}
		m_textNum.text = BossChallengeExConf.LevelDifficulty.ToString();
		bool flag = BossChallengeExConf.LevelType == BossChallengeExLevelType.BossChallengeExLevelType_Easy;
		m_imageHardIcon.SetActiveSafely(!flag);
		m_imageEasyIcon.SetActiveSafely(flag);
		if (!string.IsNullOrEmpty(BossChallengeExConf.ShowMonsterPropImg))
		{
			if (flag)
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
			m_textYichongzhi.SetActiveSafely(p2: true);
			break;
		case BossChallengeExLevelSate.Cleared:
			m_textYitongguan.SetActiveSafely(p2: true);
			break;
		}
	}

	private void ShowReward()
	{
		m_itemPool.Deactive();
		CommonLogicUtil.ConvertDropIdToBagItemBase(BossChallengeExConf.FirstRewardDropId, out var p);
		GameObject[] array = new GameObject[4] { m_itemDummy1, m_itemDummy2, m_itemDummy3, m_itemDummy4 };
		for (int i = 0; i < array.Length && i < p.Count; i++)
		{
			bool p2 = false;
			CommonItemIconUIController commonItemIconUIController = m_itemPool.Allocate(out p2, array[i]);
			commonItemIconUIController.SetItemInfo(p.get_Item(i), p.get_Item(i).m_count > 0);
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
				m_fxRed.SetActiveSafely(p2: true);
				break;
			case ActorSign.ActorSign_Ice:
				m_fxBlue.SetActiveSafely(p2: true);
				break;
			case ActorSign.ActorSign_Electricity:
				m_fxGreen.SetActiveSafely(p2: true);
				break;
			case ActorSign.ActorSign_Light:
				m_fxYellow.SetActiveSafely(p2: true);
				break;
			case ActorSign.ActorSign_Shadow:
				m_fxPurple.SetActiveSafely(p2: true);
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
			bool p = false;
			GameObject p2 = array[i];
			GameObject p3 = m_charPool.Allocate(out p, p2);
			XianJianChallengeUtils.ShowInternalChar((i < usedCharSimpleInfos.Count) ? usedCharSimpleInfos.get_Item(i).CharId : 0, p3);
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
