using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MissionDailyScoreItemUIController : UIControllerBase
{
	protected List<RewardItemWithTagUIController> m_items = new List<RewardItemWithTagUIController>();

	[AutoBind("./Centre", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Centre/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./VerLineDown/ImageLight", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_light;

	[AutoBind("./RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_clickBtn;

	[AutoBind("./RightGroup/Item1/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy1;

	[AutoBind("./RightGroup/Item2/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy2;

	[AutoBind("./RightGroup/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_redMark;

	public int m_targetScore { get; private set; }

	public int m_startScore { get; private set; }

	public event Action<int> EventOnGetMissionReward;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_light.fillAmount = 0f;
		if (m_items.Count == 0)
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_rewardItemWithTagResPath);
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset, m_itemDummy1);
			m_items.Add(GameObjectUtility.AddControllerToGameObject<RewardItemWithTagUIController>(gameObject));
			gameObject = GameObjectInstanteUtil.Instantiate(asset, m_itemDummy2);
			m_items.Add(GameObjectUtility.AddControllerToGameObject<RewardItemWithTagUIController>(gameObject));
			m_items.ForEach((RewardItemWithTagUIController rewardItemWithTagUIController) =>
			{
				rewardItemWithTagUIController.Init();
				rewardItemWithTagUIController.ItemCtrl.Init();
				rewardItemWithTagUIController.ItemCtrl.RegisterItemClickEvent((UIControllerBase uIControllerBase) =>
				{
					if (MissionUIController.CangetDailyMissionScore(m_targetScore))
					{
						OnGetRewardBtnClick();
					}
					else
					{
						(uIControllerBase as CommonItemIconUIController).OnDefaultItemIconClickEvent(uIControllerBase);
					}
				});
			});
		}
		m_clickBtn.OnClick.AddListener(OnGetRewardBtnClick);
	}

	public void UpdateView(int _1, int _1, int _1, int _1 = -1)
	{
		m_startScore = _1;
		m_targetScore = _1;
		m_scoreText.text = m_targetScore.ToString();
		FillDropItemInfo(_1, _1);
	}

	public void UpdateLightState(bool _1 = true, float _1 = 1f)
	{
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return;
		}
		int num = projectUPlayerContext.GamePlayer._0024wtd();
		bool flag = projectUPlayerContext.GamePlayer._0024Wtd(m_targetScore);
		bool flag2 = num >= m_targetScore;
		string text = "Normal";
		if (_1)
		{
			_1 = ((flag | flag2) ? 1f : ((m_startScore > num) ? 0f : ((float)(num - m_startScore) * 1f / (float)(m_targetScore - m_startScore))));
			if (flag)
			{
				text = "Gotten";
			}
			else
			{
				text = ((!flag2) ? "Normal" : "Canget");
			}
		}
		else if (_1 < 0.999f)
		{
			text = "Normal";
		}
		else if (flag)
		{
			text = "Gotten";
		}
		else
		{
			text = (flag2 ? "Canget" : "Normal");
		}
		m_light.fillAmount = _1;
		m_stateCtrl.SetToUIStateExtra(text);
		m_redMark.SetActiveSafely(text == "Canget");
		for (int i = 0; i < m_items.Count; i++)
		{
			if (m_items.get_Item(i).gameObject.activeSelf)
			{
				m_items.get_Item(i).ItemCtrl.m_stateCtrl.SetToUIStateExtra((text == "Gotten") ? "Taken" : "Normal");
			}
		}
	}

	private void OnGetRewardBtnClick()
	{
		if (EventOnGetMissionReward != null)
		{
			EventOnGetMissionReward(m_targetScore);
		}
	}

	protected virtual void FillDropItemInfo(int _1, int _1 = -1)
	{
		int i = 0;
		List<BagItem> _2;
		if (_1 > 0)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(_1, out _2);
			foreach (BagItem item in _2)
			{
				if (m_items.Count > i)
				{
					m_items.get_Item(i).SetActiveSafely(_1: true);
					m_items.get_Item(i).SetItemInfo(item);
					m_items.get_Item(i).SetRewardState(RewardItemWithTagUIController.ERewardState.None);
					i++;
				}
			}
		}
		else if (_1 > 0)
		{
			CommonLogicUtil.ConvertDropIdToBagItemBase(_1, out _2);
			foreach (BagItem item2 in _2)
			{
				if (m_items.Count > i)
				{
					m_items.get_Item(i).SetActiveSafely(_1: true);
					m_items.get_Item(i).SetItemInfo(item2);
					m_items.get_Item(i).SetRewardState(RewardItemWithTagUIController.ERewardState.None);
					i++;
				}
			}
		}
		for (; i < m_items.Count; i++)
		{
			m_items.get_Item(i).SetActiveSafely(_1: false);
			m_items.get_Item(i).SetRewardState(RewardItemWithTagUIController.ERewardState.None);
		}
	}
}
