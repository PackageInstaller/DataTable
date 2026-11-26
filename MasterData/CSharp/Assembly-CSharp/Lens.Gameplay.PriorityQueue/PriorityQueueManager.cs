using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using XLua;

namespace Lens.Gameplay.PriorityQueue;

public class PriorityQueueManager : BasePlay
{
	public const int QUEUETYPE_UI = 0;

	public const int QUEUETYPE_FLYMSG = 1;

	private int guid = 1;

	private bool isFreeze;

	private int blockValue;

	private List<PriorityQueue> queues;

	public int BlockValue => blockValue;

	protected override void OnCreate()
	{
		queues = new List<PriorityQueue>();
	}

	protected override void OnDispose()
	{
		for (int i = 0; i < queues.Count; i++)
		{
			queues.get_Item(i).Dispose();
		}
	}

	private void OnUIPageClosed(EUIStatus id, VarList args)
	{
		int curWorldId = AzurWorld.Instance.CurWorldId;
		if (curWorldId == 0 || UIManager.GetGroup(EUIGroup.Stack).showedTop != null)
		{
			return;
		}
		LuaTable luaTable = LuaShitManager.L_WorldMapLvStore.DoFunc<int, LuaTable>("getInfoByMapId", curWorldId);
		string key = "mapWorldLv" + curWorldId;
		int num = PlayerPrefsUtility.GetInt(key, 0, forceNoEncrypt: true);
		if (num == 0)
		{
			num = LuaShitManager.L_WorldMapLvStore.DoFunc<int, int>("getMapsMinDifficultLevel", curWorldId);
		}
		if (luaTable != null)
		{
			int num2 = ((!luaTable.ContainsKey("difficulty")) ? 1 : luaTable.Get<int>("difficulty"));
			if (num2 != num)
			{
				LuaTable luaTable2 = LuaManager.GetLuaEnv().NewTable();
				luaTable2.Set("lvBef", num);
				luaTable2.Set("lvCur", num2);
				luaTable2.Set("mapId", curWorldId);
				UIManager.Open("pageMapWorldLevelChange", ClassManager.Get<LuaUIOptions>().SetTable(luaTable2));
				PlayerPrefsUtility.SetInt(key, num2, forceNoEncrypt: true);
				luaTable.Set("needShowLevel", value: false);
			}
		}
	}

	public void CheckSignInSystem()
	{
		if (LuaShitManager.GameStore.DoFunc<bool>("isEntered"))
		{
			LuaTable luaTable = LuaShitManager.L_GameEventStore.DoFunc<int, LuaTable>("getDataByType", 1);
			if (luaTable != null && luaTable.DoFunc<bool>("isValid") && !UIManager.IsPageShowed("pageAttendance"))
			{
				UIManager.Open("pageAttendance");
			}
		}
	}

	private void CheckSignInSystem(ESystemUnlockEvent eType, VarList varList)
	{
		CheckSignInSystem();
	}

	private void DispatchQueue(int type = -1)
	{
		if (isFreeze)
		{
			return;
		}
		if (type >= 0 && type < queues.Count)
		{
			queues.get_Item(type).Play();
			return;
		}
		for (int i = 0; i < queues.Count; i++)
		{
			queues.get_Item(i).Play();
		}
	}

	private void DispatchQueue(float t)
	{
		DispatchQueue();
	}

	public PriorityQueue CreateQueue()
	{
		PriorityQueue priorityQueue = new PriorityQueue();
		queues.Add(priorityQueue);
		return priorityQueue;
	}

	private void Freeze(bool isFreeze)
	{
		this.isFreeze = isFreeze;
		if (!isFreeze)
		{
			TimerMgr.instance.Once(DispatchQueue, 0.1f, "PriorityQueue TryDuelPriorityShowData");
		}
	}

	public void AddNormalMsg(string msg, float duration = 0f)
	{
		AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", msg);
	}

	public void Freeze(bool isFreeze, int blockType)
	{
		if (isFreeze)
		{
			blockValue |= 1 << blockType;
		}
		else
		{
			blockValue &= ~(1 << blockType);
		}
		if (!isFreeze)
		{
			TimerMgr.instance.Once(DispatchQueue, 0.1f, "PriorityQueue TryDuelPriorityShowData");
		}
	}

	public int GetUniqueId()
	{
		return guid++;
	}

	public bool JumpEnabled()
	{
		if (KiboDuelAPI.IsInKiBoDuel())
		{
			return false;
		}
		int proxyType = (int)AzurWorld.proxyCenter.curProxy.proxyType;
		IReadOnlyList<int> listVal = TDGameTable.GetData("COMMON_JUMP_BAN").listVal;
		for (int i = 0; i < listVal.Count; i++)
		{
			if (listVal.get_Item(i) == proxyType)
			{
				return false;
			}
		}
		if (AzurWorld.StoryMgr.IsPlaying)
		{
			return false;
		}
		if (UIManager.IsPageShowed("PageHomeDormRoleInteraction"))
		{
			return false;
		}
		return true;
	}
}
