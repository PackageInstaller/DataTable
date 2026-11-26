using System.Collections.Generic;
using Azur.Gameplay.Condition;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Shop;
using XLua;

namespace Azur.Gameplay.Jump;

[LuaCallCSharp(GenFlag.No)]
public class JumpManager : BasePlay
{
	private List<int> m_worldTypeJumpLock;

	private List<string> m_lockJumpState;

	private readonly HashSet<string> m_lockJumpCommonKeyHashSet = new HashSet<string>();

	private const string COMMON_LOCK_JUMP_TIPS = "common_jump_ban_tips";

	private string m_jumpBevTreePageName;

	private readonly Dictionary<int, JumpTypeBase> m_jumpDict = new Dictionary<int, JumpTypeBase>
	{
		{
			1,
			new JumpTypePage()
		},
		{
			2,
			new JumpTypeHomeJump()
		},
		{
			3,
			new JumpTypeSuperLink()
		},
		{
			4,
			new JumpTypeMapCollectionTrace()
		},
		{
			5,
			new JumpTypeHomeHub()
		},
		{
			6,
			new JumpTypeDungeonEntrust()
		},
		{
			7,
			new JumpTypeFavorabilityHero()
		},
		{
			8,
			new JumpTypeFavorabilityGift()
		},
		{
			9,
			new JumpTypeBigMapCollection()
		},
		{
			10,
			new JumpTypeMallJump()
		},
		{
			11,
			new JumpTypeUseGift()
		},
		{
			12,
			new JumpTypeAbyssMain()
		},
		{
			97,
			new JumpTypePageBigMapKiboTrace()
		},
		{
			98,
			new JumpTypePageBigMapHomeTrace()
		},
		{
			99,
			new JumpTypePageBigMapSpecialPet()
		}
	};

	private readonly HashSet<int> m_jumpWhiteHashSet = new HashSet<int>();

	public bool JumpTo(int jumpId, LuaTable luaTable, bool ignoreProxyType)
	{
		JumpParamBase extraParam = null;
		if (luaTable != null)
		{
			extraParam = new JumpParamLuaShit(luaTable);
		}
		return JumpToCs(jumpId, extraParam, ignoreProxyType);
	}

	public bool JumpToCs(int jumpId, JumpParamBase extraParam = null, bool ignoreProxyType = false)
	{
		if (jumpId == 0)
		{
			return false;
		}
		if (UIManager.GetGroup(EUIGroup.Stack).FindPage((Page page) => page.options is LuaUIOptions luaUIOptions && luaUIOptions.Get<bool>("failure_jump")) != null)
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("common_jump_failure_tips");
			return false;
		}
		TDCommonJump data = TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetData(jumpId);
		if (data.id == 0)
		{
			MJLog.LogError("jumpId不存在 = {0}", jumpId);
			return false;
		}
		if (!CheckCondition(data, needTips: true))
		{
			return false;
		}
		if (!ignoreProxyType && CheckJumpBan((int)AzurWorld.proxyCenter.curProxy.proxyType))
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("common_jump_ban_tips");
			return false;
		}
		List<string> lockJumpState = m_lockJumpState;
		if (((lockJumpState != null && lockJumpState.Count > 0) || m_lockJumpCommonKeyHashSet.Count > 0) && !CheckWhitelist(jumpId))
		{
			string text;
			if (m_lockJumpState.Count <= 0)
			{
				text = "common_jump_ban_tips";
			}
			else
			{
				List<string> lockJumpState2 = m_lockJumpState;
				text = lockJumpState2.get_Item(lockJumpState2.Count - 1);
			}
			string wordsKey = text;
			AzurWorld.FlymsgManager.ShowNormalMsgByKey(wordsKey);
			return false;
		}
		bool result = false;
		if (data.main != 0)
		{
			UIManager.BackToRoot((bool b) =>
			{
				result = JumpToTarget();
				if (result)
				{
					TryStartJumpBevTree(jumpId);
				}
			});
		}
		else
		{
			result = JumpToTarget();
			if (result)
			{
				TryStartJumpBevTree(jumpId);
			}
		}
		return result;
		bool JumpToTarget()
		{
			TDCommonJump data2 = TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetData(jumpId);
			if (data2.id == 0)
			{
				MJLog.LogError("jumpId不存在 = {0}", jumpId);
				return false;
			}
			if (m_jumpDict.TryGetValue(data2.type, out var value))
			{
				return value.Jump(data2, extraParam, ignoreProxyType);
			}
			return false;
		}
	}

	private void TryStartJumpBevTree(int jumpId)
	{
		if (!IsGuideRunning())
		{
			TDCommonJump data = TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetData(jumpId);
			StopJumpBevTree();
			string page = data.page;
			if (!string.IsNullOrEmpty(page))
			{
				m_jumpBevTreePageName = page;
				UIManager.RegisterEvent(EUIStatus.Closed, OnJumpBevTreePageClosed);
			}
			LuaTable table = LuaShitManager.GetTable("L_JumpBevTreeRunner");
			if (table != null)
			{
				table.DoAction("onJumpComplete", jumpId);
			}
		}
	}

	private void OnJumpBevTreePageClosed(EUIStatus eState, VarList args)
	{
		if (!(args.GetString(0) != m_jumpBevTreePageName))
		{
			StopJumpBevTree();
		}
	}

	private bool IsGuideRunning()
	{
		return LuaShitManager.GuideManager.DoFunc<bool>("isGuideOnRunning");
	}

	private void StopJumpBevTree()
	{
		if (!string.IsNullOrEmpty(m_jumpBevTreePageName))
		{
			UIManager.UnregisterEvent(EUIStatus.Closed, OnJumpBevTreePageClosed);
			m_jumpBevTreePageName = null;
		}
		LuaTable table = LuaShitManager.GetTable("L_JumpBevTreeRunner", isCreate: false);
		if (table != null)
		{
			table.DoAction("stop");
		}
	}

	public bool CheckCanJump(int jumpId)
	{
		TDCommonJump data = TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetData(jumpId);
		if (data.id == 0)
		{
			return false;
		}
		if (CheckJumpBan((int)AzurWorld.proxyCenter.curProxy.proxyType))
		{
			return false;
		}
		if (m_lockJumpState != null)
		{
			string text = null;
			if (m_lockJumpState.Count > 0)
			{
				text = m_lockJumpState.get_Item(0);
			}
			else if (m_lockJumpCommonKeyHashSet.Count > 0)
			{
				text = "common_jump_ban_tips";
			}
			if (text != null)
			{
				return false;
			}
		}
		if (m_jumpDict.TryGetValue(data.type, out var value) && !value.CheckCanJump(this, data))
		{
			return false;
		}
		return CheckCondition(data);
	}

	public bool CheckJumpFuncOpen(int jumpId)
	{
		TDCommonJump data = TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetData(jumpId);
		if (data.id == 0)
		{
			return false;
		}
		return CheckCondition(data);
	}

	public void LockJump(bool lockState, string tipWords)
	{
		if (lockState)
		{
			if (!m_lockJumpState.Contains(tipWords))
			{
				m_lockJumpState.Add(tipWords);
			}
		}
		else
		{
			m_lockJumpState.Remove(tipWords);
		}
	}

	public void LockJumpByCommon(string key)
	{
		m_lockJumpCommonKeyHashSet.Add(key);
	}

	public void UnlockJumpByCommon(string key)
	{
		m_lockJumpCommonKeyHashSet.Remove(key);
	}

	private bool CheckJumpBan(int targetType)
	{
		return m_worldTypeJumpLock.Contains(targetType);
	}

	private void ShowFlyHomeTips(string condition, string tips)
	{
		string s = condition.Split('|')[0].Split('#')[1];
		bool flag = false;
		if (int.TryParse(s, out var result))
		{
			List<int> buildingsByGroup = TDBaseTable<TDHomeBuildingTable, TDHomeBuilding, int>.GetInstance().GetBuildingsByGroup(result);
			if (buildingsByGroup != null && buildingsByGroup.Count > 0)
			{
				int rewardId = buildingsByGroup.get_Item(0);
				List<int> datasByReward = TDBaseTable<TDProductsTable, TDProducts, int>.GetInstance().GetDatasByReward(13, rewardId);
				if (datasByReward != null && datasByReward.Count > 0)
				{
					ConditionData conditionData = ConditionDataParser.ParseListList(TDProductsTable.GetUnlockCondition(TDBaseTable<TDProductsTable, TDProducts, int>.GetData(datasByReward.get_Item(0))));
					flag = AzurWorld.ConditionMgr.CheckCond(conditionData.ParamList);
				}
			}
		}
		if (flag)
		{
			AzurWorld.FlymsgManager.ShowNormalMsgByKey("tips_commonjump_products_unlock");
		}
		else
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(tips);
		}
	}

	private List<List<int>> ParseConditionStrGroup(string conditionStr)
	{
		List<List<int>> list = new List<List<int>>();
		string[] array = conditionStr.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			list.Add(AzurWorld.ConditionMgr.ParseConditionStr(array[i]));
		}
		return list;
	}

	private bool CheckCondition(TDCommonJump jumpData, bool needTips = false)
	{
		if (string.IsNullOrEmpty(jumpData.condition))
		{
			return true;
		}
		List<List<int>> list = ParseConditionStrGroup(jumpData.condition);
		for (int i = 0; i < list.Count; i++)
		{
			List<int> cond = list.get_Item(i);
			if (AzurWorld.ConditionMgr.CheckCond(cond))
			{
				continue;
			}
			if (needTips)
			{
				string value = jumpData.lockTips.get_Item(i).value;
				if (jumpData.type == 5)
				{
					ShowFlyHomeTips(jumpData.condition, value);
				}
				else
				{
					AzurWorld.FlymsgManager.ShowNormalMsg(value);
				}
			}
			return false;
		}
		return true;
	}

	private bool CheckWhitelist(int jumpId)
	{
		if (!m_jumpWhiteHashSet.Contains(jumpId))
		{
			return false;
		}
		ShopStore store = StoreManager.GetStore<ShopStore>();
		if (!store.m_enterMall)
		{
			return store.IsInSpecialShop;
		}
		return true;
	}

	public bool CheckMapCollectionJumpSystemUnlock(int jumpId)
	{
		TDCommonJump data = TDBaseTable<TDCommonJumpTable, TDCommonJump, int>.GetData(jumpId);
		if (data.id == 0)
		{
			MJLog.LogError("jumpId不存在 = {0}", jumpId);
			return false;
		}
		if (data.type == 4)
		{
			return AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(102);
		}
		return true;
	}

	protected override void OnCreate()
	{
		if (m_worldTypeJumpLock == null)
		{
			m_worldTypeJumpLock = new List<int>();
		}
		m_worldTypeJumpLock.Clear();
		IReadOnlyList<int> listVal = TDGameTable.GetData("COMMON_JUMP_BAN").listVal;
		if (listVal != null && listVal.Count > 0)
		{
			m_worldTypeJumpLock.AddRange(listVal);
		}
		if (m_lockJumpState == null)
		{
			m_lockJumpState = new List<string>();
		}
		m_lockJumpState.Clear();
		m_lockJumpCommonKeyHashSet.Clear();
		m_jumpWhiteHashSet.Clear();
		IReadOnlyList<int> listVal2 = TDGameTable.GetData("COMMON_JUMP_WHITELIST").listVal;
		if (listVal2 == null || listVal2.Count <= 0)
		{
			return;
		}
		foreach (int item in listVal2)
		{
			m_jumpWhiteHashSet.Add(item);
		}
	}

	protected override void OnDispose()
	{
		StopJumpBevTree();
		m_worldTypeJumpLock?.Clear();
		m_worldTypeJumpLock = null;
		m_lockJumpState?.Clear();
		m_lockJumpState = null;
		m_lockJumpCommonKeyHashSet.Clear();
	}
}
