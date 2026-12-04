using System;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导客户端检查战斗道具数量", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_CheckBattleItemCount : Flow_Guide_Condition_Base
{
	[Header("道具id")]
	public int itemId;

	[Header("道具数量")]
	public int itemCount;

	[Header("注册触发间隔 单位:秒")]
	public int triggerInterval = 30;

	private int _timerId;

	public override string name => $"引导客户端检查战斗道具数量\nitemId:{itemId} itemCount:{itemCount}" + GetJumpPoint();

	protected override void InitMessageListener()
	{
		base.InitMessageListener();
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return;
		}
		FastToolComponent singletonComponent = world.GetSingletonComponent<FastToolComponent>();
		if (singletonComponent != null)
		{
			uint localPlayerEntityId = singletonComponent.LocalPlayerEntityId;
			Entity entity = world.GetEntity(localPlayerEntityId);
			if (entity != null)
			{
				BackPackUtils.SetListenAction(world, itemId, itemCount, entity, new FBackPackItemListenInfo
				{
					Id = itemId,
					Num = itemCount,
					NextLogicFrameInterval = triggerInterval * (int)world.CurrentFrameCommandFrameInterval,
					CheckCount = InvokeNum,
					Action = Check
				});
			}
		}
	}

	protected override void ClearMessageListener()
	{
		base.ClearMessageListener();
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return;
		}
		FastToolComponent singletonComponent = world.GetSingletonComponent<FastToolComponent>();
		if (singletonComponent != null)
		{
			uint localPlayerEntityId = singletonComponent.LocalPlayerEntityId;
			Entity entity = world.GetEntity(localPlayerEntityId);
			if (entity != null)
			{
				BackPackUtils.RemoveListenAction(itemId, entity, (Action<uint, int, int>)Check);
			}
		}
	}

	private void Check(uint entityId, int itemID, int count)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return;
		}
		FastToolComponent singletonComponent = world.GetSingletonComponent<FastToolComponent>();
		if (singletonComponent != null)
		{
			uint localPlayerEntityId = singletonComponent.LocalPlayerEntityId;
			if (entityId == localPlayerEntityId && itemID == itemId && count >= itemCount)
			{
				OnSuccess();
			}
		}
	}
}
