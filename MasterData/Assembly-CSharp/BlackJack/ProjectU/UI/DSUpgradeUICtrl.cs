using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class DSUpgradeUICtrl : UIControllerBase
{
	public int m_chrID;

	public int m_stepID;

	public Action OnStarUpProcess;

	public Action OnStarOpenProcess;

	public Color m_defConsumeClr;

	public DSUpgradeCostItemUICtrl m_SoulCostCtrl;

	public DSUpgradeCostItemUICtrl m_GoldCostCtrl;

	public DSUpgradeCostItemUICtrl[] m_ItemCostCtrl = new DSUpgradeCostItemUICtrl[4];

	public DesitnyUISkillController mBelongCtrl;

	public Sprite SoulSprite;

	public Sprite GoldSprite;

	[AutoBind("./ButtonSwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_starupuistate;

	[AutoBind("./StarButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_starBtn;

	[AutoBind("./WatchStarButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_watchstarBtn;

	[AutoBind("./ItemGroup/StatusGroup/SoulGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goSoulconsume;

	[AutoBind("./ItemGroup/StatusGroup/CoinGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goGoldconsume;

	[AutoBind("./ItemGroup/StatusGroup/ItemGroup/ItemGroup1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goItem1consume;

	[AutoBind("./ItemGroup/StatusGroup/ItemGroup/ItemGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goItem2consume;

	[AutoBind("./ItemGroup/StatusGroup/ItemGroup/ItemGroup3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goItem3consume;

	[AutoBind("./ItemGroup/StatusGroup/ItemGroup/ItemGroup4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goItem4consume;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup;

	[AutoBind("./ItemGroup/StatusGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemCostState;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_SoulCostCtrl = GameObjectUtility.AddControllerToGameObject<DSUpgradeCostItemUICtrl>(m_goSoulconsume);
		m_GoldCostCtrl = GameObjectUtility.AddControllerToGameObject<DSUpgradeCostItemUICtrl>(m_goGoldconsume);
		m_ItemCostCtrl[0] = GameObjectUtility.AddControllerToGameObject<DSUpgradeCostItemUICtrl>(m_goItem1consume);
		m_ItemCostCtrl[1] = GameObjectUtility.AddControllerToGameObject<DSUpgradeCostItemUICtrl>(m_goItem2consume);
		m_ItemCostCtrl[2] = GameObjectUtility.AddControllerToGameObject<DSUpgradeCostItemUICtrl>(m_goItem3consume);
		m_ItemCostCtrl[3] = GameObjectUtility.AddControllerToGameObject<DSUpgradeCostItemUICtrl>(m_goItem4consume);
		m_defConsumeClr = m_SoulCostCtrl.m_txtconsumvalue.color;
		SoulSprite = m_SoulCostCtrl.m_imgIcon.sprite;
		GoldSprite = m_GoldCostCtrl.m_imgIcon.sprite;
		SetButtonClickListener("m_starBtn", OnStarUp);
		SetButtonClickListener("m_watchstarBtn", OnStarOpen);
	}

	public void ShowState(string _1)
	{
	}

	public void SetUnLockValue(int _1)
	{
	}

	public void SetCanUnLock(string _1)
	{
	}

	public bool UpdateUpgradeInfo(int _1, int _1)
	{
		IStaticActor staticActor = PlayerContext.GamePlayer._0024qmD(_1);
		if (staticActor == null)
		{
			return false;
		}
		m_chrID = _1;
		m_stepID = _1;
		int num = staticActor._0024LKd();
		long num2 = PlayerContext.GamePlayer._0024ajD(CurrencyType.CurrencyType_Gold);
		for (int i = 0; i < m_ItemCostCtrl.Length; i++)
		{
			if (m_ItemCostCtrl[i] != null)
			{
				m_ItemCostCtrl[i].Reset();
				m_ItemCostCtrl[i].taskIntent = mBelongCtrl.mBelongTask.CurrentIntent;
			}
		}
		m_SoulCostCtrl.Reset();
		m_SoulCostCtrl.taskIntent = mBelongCtrl.mBelongTask.CurrentIntent;
		m_GoldCostCtrl.Reset();
		m_GoldCostCtrl.taskIntent = mBelongCtrl.mBelongTask.CurrentIntent;
		int _2 = 0;
		bool flag = false;
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(_1);
		if (configDataCharacterStargazingStepInfo == null)
		{
			return false;
		}
		if ((configDataCharacterStargazingStepInfo.StepType != StargazingStepType.StargazingStepType_BigStar) ? staticActor._0024RKd(_1, out _2) : staticActor._0024YKd(_1, out _2))
		{
			m_itemGroup.SetActiveSafely(_1: true);
			m_starBtn.SetActiveSafely(_1: true);
			m_starupuistate.SetToUIStateExtra("StarButton");
			int num3 = ((configDataCharacterStargazingStepInfo.StepType == StargazingStepType.StargazingStepType_BigStar) ? staticActor._0024fNC(_1).Level : staticActor._0024uKd(_1));
			ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo = staticActor._0024TKd(_1, num3 + 1);
			if (configDataCharacterStargazingLevelInfo != null)
			{
				int footprint = configDataCharacterStargazingLevelInfo.Footprint;
				int num4 = configDataCharacterStargazingLevelInfo.Materials.Count;
				if (footprint > 0)
				{
					num4++;
				}
				int num5 = 0;
				for (int j = 0; j < configDataCharacterStargazingLevelInfo.Materials.Count; j++)
				{
					if (configDataCharacterStargazingLevelInfo.Materials.get_Item(j).ItemType == ItemType.ItemType_Currency)
					{
						num5 = configDataCharacterStargazingLevelInfo.Materials.get_Item(j).Count;
						break;
					}
				}
				if (num4 <= 2)
				{
					if (num5 > 0)
					{
						m_itemCostState.SetToUIStateExtra("State1", true);
						m_GoldCostCtrl.SetItem(1, ItemType.ItemType_Currency, GoldSprite, num5, num2);
						if (footprint > 0)
						{
							m_SoulCostCtrl.SetItem(0, ItemType.ItemType_Unknow, SoulSprite, footprint, num);
						}
						else
						{
							for (int k = 0; k < configDataCharacterStargazingLevelInfo.Materials.Count; k++)
							{
								if (configDataCharacterStargazingLevelInfo.Materials.get_Item(k).ItemType != ItemType.ItemType_Currency)
								{
									m_SoulCostCtrl.SetMatItem(configDataCharacterStargazingLevelInfo.Materials.get_Item(k).ItemId, configDataCharacterStargazingLevelInfo.Materials.get_Item(k).Count, PlayerContext.GamePlayer._0024Qtd(configDataCharacterStargazingLevelInfo.Materials.get_Item(k).ItemId, ItemType.ItemType_Material));
									break;
								}
							}
						}
					}
					else if (footprint > 0)
					{
						m_itemCostState.SetToUIStateExtra("State1", true);
						m_SoulCostCtrl.SetItem(0, ItemType.ItemType_Unknow, SoulSprite, footprint, num);
						for (int l = 0; l < configDataCharacterStargazingLevelInfo.Materials.Count; l++)
						{
							m_GoldCostCtrl.SetMatItem(configDataCharacterStargazingLevelInfo.Materials.get_Item(l).ItemId, configDataCharacterStargazingLevelInfo.Materials.get_Item(l).Count, PlayerContext.GamePlayer._0024Qtd(configDataCharacterStargazingLevelInfo.Materials.get_Item(l).ItemId, ItemType.ItemType_Material));
						}
					}
					else
					{
						m_itemCostState.SetToUIStateExtra("State2", true);
						for (int m = 0; m < m_ItemCostCtrl.Length; m++)
						{
							if (m >= configDataCharacterStargazingLevelInfo.Materials.Count)
							{
								m_ItemCostCtrl[m].SetActiveSafely(_1: false);
							}
							else
							{
								m_ItemCostCtrl[m].SetMatItem(configDataCharacterStargazingLevelInfo.Materials.get_Item(m).ItemId, configDataCharacterStargazingLevelInfo.Materials.get_Item(m).Count, PlayerContext.GamePlayer._0024Qtd(configDataCharacterStargazingLevelInfo.Materials.get_Item(m).ItemId, ItemType.ItemType_Material));
							}
						}
					}
				}
				else
				{
					if (num4 <= 3)
					{
						m_itemCostState.SetToUIStateExtra("State3", true);
					}
					else
					{
						m_itemCostState.SetToUIStateExtra("State4", true);
					}
					int num6 = 0;
					if (footprint > 0)
					{
						m_ItemCostCtrl[num6].SetItem(0, ItemType.ItemType_Unknow, SoulSprite, footprint, num);
						num6 = 1;
					}
					for (int n = 0; n < configDataCharacterStargazingLevelInfo.Materials.Count; n++)
					{
						if (num6 >= m_ItemCostCtrl.Length)
						{
							break;
						}
						m_ItemCostCtrl[num6++].SetMatItem(configDataCharacterStargazingLevelInfo.Materials.get_Item(n).ItemId, configDataCharacterStargazingLevelInfo.Materials.get_Item(n).Count, PlayerContext.GamePlayer._0024Qtd(configDataCharacterStargazingLevelInfo.Materials.get_Item(n).ItemId, ItemType.ItemType_Material));
					}
				}
			}
			else
			{
				m_itemGroup.SetActiveSafely(_1: false);
			}
		}
		else
		{
			m_itemGroup.SetActiveSafely(_1: false);
			m_starBtn.SetActiveSafely(_1: false);
			m_watchstarBtn.SetActiveSafely(_1: false);
			ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(staticActor._0024MIC());
			if (configDataCharacterStargazingInfo.StepKey.Count > 6 && _1 == configDataCharacterStargazingInfo.StepKey.get_Item(6))
			{
				m_starupuistate.SetToUIStateExtra("WatchStarButton");
			}
		}
		return true;
	}

	public void RefreshMatCount()
	{
		UpdateUpgradeInfo(m_chrID, m_stepID);
	}

	private void OnStarUp(UIControllerBase _1)
	{
		if (m_GoldCostCtrl.CheckShowItemLack() || m_SoulCostCtrl.CheckShowItemLack())
		{
			return;
		}
		for (int i = 0; i < m_ItemCostCtrl.Length; i++)
		{
			if (m_ItemCostCtrl[i] != null && m_ItemCostCtrl[i].CheckShowItemLack())
			{
				return;
			}
		}
		if (OnStarUpProcess != null)
		{
			OnStarUpProcess();
		}
	}

	private void OnStarOpen(UIControllerBase _1)
	{
		if (OnStarOpenProcess != null)
		{
			OnStarOpenProcess();
		}
	}
}
