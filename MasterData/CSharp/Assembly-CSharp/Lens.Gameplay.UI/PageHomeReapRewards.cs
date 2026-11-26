using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Home;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageHomeReapRewards")]
public class PageHomeReapRewards : Page, ICheckable
{
	protected const string HOME_LEVEL = "homeLevel";

	protected const string MODULE_EXP = "moduleExp";

	protected const string BTN_CLOSE = "btnClose";

	protected const string LIST_SCROLL = "listScroll";

	protected const string BTN_CLOSE_COMMON = "btn_close_common";

	protected UIBindingBinderWrap<CellHomeLevel> m_homeLevel;

	protected UIBindingBinderWrap<ModuleLevelExpBar> m_moduleExp;

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	protected LListBinderModuleWrap<CellRewardList> m_listScroll;

	protected LButtonBinderWrap<UnityAction> m_btnCloseCommon;

	private Dictionary<WorldMapBuildType, List<CommonItem>> m_rewards;

	private List<WorldMapBuildType> sortedKeyList;

	private HomeReapRewardsOptions op;

	private TimerComponent m_timerComponent;

	private bool _isFirstUpdate = true;

	private bool _isHomeLevelExpShown;

	private float stepDelayTime;

	private bool itemClicked;

	public override void BindComponent()
	{
		base.BindComponent();
		m_homeLevel = new UIBindingBinderWrap<CellHomeLevel>("homeLevel", bind, this);
		m_moduleExp = new UIBindingBinderWrap<ModuleLevelExpBar>("moduleExp", bind, this);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btnClose", bind);
		m_listScroll = new LListBinderModuleWrap<CellRewardList>("listScroll", bind, this);
		m_btnCloseCommon = new LButtonBinderWrap<UnityAction>("btn_close_common", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_homeLevel.Dispose();
		m_moduleExp.Dispose();
		m_listScroll.Dispose();
	}

	public override void Created()
	{
		m_timerComponent = AddComponent<TimerComponent>();
		m_listScroll.SetOnAddAction(OnAdd_listScroll);
	}

	public bool Check(UIOptions options)
	{
		if (!(options is HomeReapRewardsOptions homeReapRewardsOptions))
		{
			MJLog.LogError("options：{0} 不是 [HomeReapRewardsOptions] 类型", options?.GetType());
			return false;
		}
		bool result = false;
		if (homeReapRewardsOptions.Rewards != null)
		{
			foreach (KeyValuePair<WorldMapBuildType, List<CommonItem>> reward in homeReapRewardsOptions.Rewards)
			{
				List<CommonItem> value = reward.Value;
				for (int i = 0; i < value.Count; i++)
				{
					if (value.get_Item(i).itemNum != 0)
					{
						result = true;
						break;
					}
				}
			}
		}
		return result;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		GameAudioManager.PlaySound("Play_SFX_System_UI_MyHome_Box_Full_Open");
		op = options as HomeReapRewardsOptions;
		m_rewards = new Dictionary<WorldMapBuildType, List<CommonItem>>();
		foreach (KeyValuePair<WorldMapBuildType, List<CommonItem>> reward in op.Rewards)
		{
			List<CommonItem> value = reward.Value;
			bool flag = false;
			foreach (CommonItem item in value)
			{
				if (item.itemNum != 0)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				m_rewards.Add(reward.Key, reward.Value);
			}
		}
		_isFirstUpdate = true;
		_isHomeLevelExpShown = false;
		UpdateDetail();
		m_timerComponent.AddTimerOnce((float dt) =>
		{
			_isFirstUpdate = false;
		}, 0.4f);
		m_timerComponent.AddTimerOnce((float dt) =>
		{
			m_btnClose.Add = OnCloseBtn;
		}, 2f);
		m_btnCloseCommon.Add = OnCloseBtn;
		NotifyHomeLevelExpShown();
		AzurWorld.JumpMgr.LockJumpByCommon(name);
	}

	public override void OnClose()
	{
		stepDelayTime = 0f;
		m_timerComponent?.ClearTimer();
		AzurWorld.JumpMgr.UnlockJumpByCommon(name);
		base.OnClose();
		if (!UIManager.IsPageShowed("loading"))
		{
			StoreManager.GetStore<HomeStore>().LevelModule.OnCheckOpenHomeLevelUp(isForce: true);
		}
	}

	private void OnAdd_listScroll(GameObject go, int index, bool isAn, CellRewardList cell)
	{
		WorldMapBuildType worldMapBuildType = sortedKeyList.get_Item(index);
		List<CommonItem> value;
		if (m_rewards == null)
		{
			cell.SetShow(show: false);
		}
		else if (!m_rewards.TryGetValue(worldMapBuildType, out value))
		{
			cell.SetShow(show: false);
			MJLog.LogError("没有找到Key [{0}]", worldMapBuildType.ToString("G"));
		}
		else if (_isFirstUpdate)
		{
			cell.SetShow(show: false);
			stepDelayTime = ((stepDelayTime == 0f) ? 0.2f : stepDelayTime);
			if (index == sortedKeyList.Count - 1)
			{
				cell.SetOnLastItemShowComplete(ResetGamepadNavigation);
			}
			cell.SetData(value, worldMapBuildType, _isFirstUpdate, stepDelayTime);
			m_timerComponent.AddTimerOnce("list" + index, (float _) =>
			{
				cell.SetShow(show: true);
			}, stepDelayTime);
			stepDelayTime += (float)value.Count * 0.066f + 0.1f;
		}
		else
		{
			cell.SetData(value, worldMapBuildType, _isFirstUpdate);
		}
	}

	private void OnCloseBtn()
	{
		UIManager.Close(name);
	}

	private void UpdateDetail()
	{
		m_timerComponent?.ClearTimer();
		sortedKeyList = new List<WorldMapBuildType>(m_rewards.Keys);
		sortedKeyList.Sort((WorldMapBuildType a, WorldMapBuildType b) =>
		{
			int num = Array.IndexOf(HomeConst.HomeRewardSortedType, a);
			int num2 = Array.IndexOf(HomeConst.HomeRewardSortedType, b);
			if (num < 0)
			{
				num = int.MaxValue;
			}
			if (num2 < 0)
			{
				num2 = int.MaxValue;
			}
			return num.CompareTo(num2);
		});
		uint oldLevel = op.OldLevel;
		bool isLevelChanged = StoreManager.GetStore<HomeStore>().LevelModule.IsLevelChanged;
		TDHomeLevel data = TDBaseTable<TDHomeLevelTable, TDHomeLevel, int>.GetData((int)oldLevel);
		if (op.IsMax)
		{
			m_moduleExp.Value.SetMax();
		}
		else
		{
			int deltaExp = (int)op.DeltaExp;
			int maxExp = data.exp;
			int curExp;
			if (isLevelChanged)
			{
				curExp = maxExp;
			}
			else
			{
				curExp = (int)(op.OldExp + op.DeltaExp);
			}
			m_moduleExp.Value.SetBasicData(maxExp, (int)op.OldExp);
			float interval = Mathf.Min((float)m_rewards.Values.Sum((List<CommonItem> s) => s.Count) * 0.066f + 0.333f + 0.1f + 0.5f, TDGameTable.GetData("HOME_HARVEST_SHOW_TIME").floatVal);
			m_timerComponent.AddTimerOnce("m_moduleExp", (float _) =>
			{
				m_moduleExp.Value.SetData(maxExp, curExp, deltaExp, op.OldExp);
			}, interval);
		}
		m_homeLevel.Value.SetDataByLevel((int)oldLevel);
		m_listScroll.Count = sortedKeyList.Count;
	}

	private void NotifyHomeLevelExpShown()
	{
		if (!_isHomeLevelExpShown && op != null && op.DeltaExp > 0 && op.OldExp >= 0)
		{
			_isHomeLevelExpShown = true;
			StoreManager.GetStore<HomeStore>().LevelModule.OnHomeReapRewardsExpShown(op.OldLevel, (uint)op.OldExp, (uint)op.DeltaExp);
		}
	}

	public void OnItemClicked(CellBasicItemParams param)
	{
		itemClicked = true;
		LuaShitManager.L_ItemTplManager.DoAction("showInfoTip", param.itemType, param.itemId, param.guid);
	}

	private void ResetGamepadNavigation()
	{
		UINavigationBinding component = bind.GetComponent<UINavigationBinding>("UINavigationBinding");
		if (!(component == null))
		{
			component.ResetCurrentArea();
		}
	}
}
