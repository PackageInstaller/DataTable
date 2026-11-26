using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class ShowBubbleMsgAction : WorldInteractActionBase
{
	private const string HUD_DEFAULT_BIND_NODE_NAME = "TopHud";

	private const float HUD_DEFAULT_DELTA_Y = 1.65f;

	private string[] paramArray;

	private int m_MsgId;

	private float m_Duration;

	private int m_Config;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnStoryStart, OnStoryStart);
		if (string.IsNullOrEmpty(Data.overrideParam))
		{
			return;
		}
		ParamReader.SetStr(Data.overrideParam);
		paramArray = Data.overrideParam.Split("|");
		if (paramArray.Length > 1)
		{
			if (!float.TryParse(paramArray[1], out m_Duration))
			{
				m_Duration = 0f;
			}
		}
		else
		{
			m_Duration = 0f;
		}
		if (paramArray.Length > 2)
		{
			if (!int.TryParse(paramArray[2], out m_Config))
			{
				m_Config = 0;
			}
		}
		else
		{
			m_Config = 0;
		}
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		return base.CanTrigger(inRange, data);
	}

	private int GetTextId(string param)
	{
		string[] array = param.Split(",");
		foreach (string text in array)
		{
			int result3;
			if (text.Contains("D") && GameTime.GetCurPeriod() <= ETimePeriod.Afternoon)
			{
				if (int.TryParse(text.Replace("D", ""), out var result))
				{
					return result;
				}
			}
			else if (text.Contains("N") && GameTime.GetCurPeriod() >= ETimePeriod.Evening)
			{
				if (int.TryParse(text.Replace("N", ""), out var result2))
				{
					return result2;
				}
			}
			else if (text.Contains("IC"))
			{
				if (CheckTextCondition(text, shouldInverse: true, out var textId))
				{
					return textId;
				}
			}
			else if (text.Contains("C"))
			{
				if (CheckTextCondition(text, shouldInverse: false, out var textId2))
				{
					return textId2;
				}
			}
			else if (int.TryParse(text, out result3))
			{
				return result3;
			}
		}
		return 0;
	}

	private bool CheckTextCondition(string param, bool shouldInverse, out int textId)
	{
		ReadOnlySpan<char> readOnlySpan = param;
		int num = 0;
		textId = 0;
		List<int> list = AzurCollectionPool<List<int>, int>.Get();
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			switch (readOnlySpan.get_Item(i))
			{
			case 'I':
				if (!int.TryParse(readOnlySpan.Slice(num, i - num), out textId))
				{
					MJLog.LogError("[交互][NPC头顶气泡][{0}] 参数错误 textId", Host.GetHostName(), ELogModule.WorldInteract);
				}
				num = i + 1;
				continue;
			case 'C':
				if (!shouldInverse && !int.TryParse(readOnlySpan.Slice(num, i - num), out textId))
				{
					MJLog.LogError("[交互][NPC头顶气泡][{0}] 参数错误 textId", Host.GetHostName(), ELogModule.WorldInteract);
				}
				num = i + 1;
				continue;
			case '-':
			{
				int result = 0;
				if (!int.TryParse(readOnlySpan.Slice(num, i - num), out result))
				{
					MJLog.LogError("[交互][NPC头顶气泡][{0}] 配置参数错误 conditionParam", Host.GetHostName(), ELogModule.WorldInteract);
				}
				list.Add(result);
				num = i + 1;
				continue;
			}
			}
			if (i == readOnlySpan.Length - 1)
			{
				int result2 = 0;
				if (!int.TryParse(readOnlySpan.Slice(num, i - num + 1), out result2))
				{
					MJLog.LogError("[交互][NPC头顶气泡][{0}] 配置参数错误 conditionParam", Host.GetHostName(), ELogModule.WorldInteract);
				}
				list.Add(result2);
			}
		}
		bool flag = AzurWorld.ConditionMgr.CheckCond(list);
		AzurCollectionPool<List<int>, int>.Release(list);
		if (!shouldInverse)
		{
			return flag;
		}
		return !flag;
	}

	private EntityHandle GetBubbleEntityHandle()
	{
		if (Data == null || Host == null)
		{
			return null;
		}
		EntityHandle entityHandle = Host.GetEntityHandle();
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return null;
		}
		return entityHandle;
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if ((uint)(reason - 1) <= 1u && !AzurWorld.StoryMgr.IsPlaying && !AzurWorld.FreedomDialogMgr.IsPlayBlockingFreedom())
		{
			EntityHandle bubbleEntityHandle = GetBubbleEntityHandle();
			if (bubbleEntityHandle != null && !AzurWorld.TaskMgr.ShouldBlockWorldDefaultNpcBubble(bubbleEntityHandle) && paramArray != null && paramArray.Length != 0)
			{
				m_MsgId = GetTextId(paramArray[0]);
				float duration = ((m_Duration > 0.01f) ? m_Duration : 3f);
				int configId = ((m_Config > 0) ? m_Config : 20013);
				WorldHelper.ShowBubbleMsg(bubbleEntityHandle, m_MsgId, duration, configId);
			}
		}
	}

	protected override void OnDestroy()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnStoryStart, OnStoryStart);
		EntityHandle bubbleEntityHandle = GetBubbleEntityHandle();
		if (bubbleEntityHandle != null && !AzurWorld.TaskMgr.ShouldBlockWorldDefaultNpcBubble(bubbleEntityHandle))
		{
			KillBubble();
		}
		base.OnDestroy();
	}

	private void OnStoryStart(EWorldEvent ev, VarList args)
	{
		KillBubble();
	}

	private void KillBubble()
	{
		EntityHandle bubbleEntityHandle = GetBubbleEntityHandle();
		if (bubbleEntityHandle != null)
		{
			WorldHelper.HideBubbleMsg(bubbleEntityHandle);
		}
	}
}
