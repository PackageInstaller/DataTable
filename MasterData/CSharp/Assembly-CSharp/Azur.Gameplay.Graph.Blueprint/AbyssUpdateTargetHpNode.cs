using System.Collections.Generic;
using Azur.Gameplay.Abyss;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("(深渊)更新守护目标血量", 0)]
[Category("世界/深渊")]
[Description("从配置读取守护目标内容，监听血量变化并更新到挑战目标UI")]
public class AbyssUpdateTargetHpNode : WorldFlowNode
{
	private ChallengeOperateHandle m_ChallengeHandle;

	[Name("标题Key", 0)]
	public BBParameter<string> titleKey;

	private FlowOutput m_Out;

	private int m_MainHpItemId = -1;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("Out");
	}

	protected override void OnStart()
	{
		m_ChallengeHandle = default;
		base.OnStart();
		AzurWorld.abyssMgr.RegisterEvent(EAbyssEvent.AbyssEnemyHpUpdated, OnEnemyHpUpdated);
	}

	protected override void OnStop()
	{
		base.OnStop();
		AzurWorld.abyssMgr.UnregisterEvent(EAbyssEvent.AbyssEnemyHpUpdated, OnEnemyHpUpdated);
	}

	private void OnFlowInput(Flow flow)
	{
		UpdateHpDisplay(AzurWorld.abyssMgr.GetHpPercent());
		m_Out.Call(flow);
	}

	private void OnEnemyHpUpdated(EAbyssEvent ev, VarList args)
	{
		if (ev == EAbyssEvent.AbyssEnemyHpUpdated)
		{
			int hpPercent = args.GetInt(0);
			UpdateHpDisplay(hpPercent);
		}
	}

	private void UpdateHpDisplay(int hpPercent)
	{
		ChallengeMutexKey sourceKey = ChallengeHelper.GetSourceKey(graph.graphTarget?.GetTarget<PlayableUnit>(), graph.GetInstanceID());
		m_ChallengeHandle = AzurWorld.ChallengeMgr.GetOperateHandle(sourceKey);
		string content = TDWordsTable.Get(titleKey.value, hpPercent);
		IReadOnlyList<ChallengeItem> allItem = m_ChallengeHandle.GetAllItem();
		bool flag = false;
		if (allItem != null)
		{
			foreach (ChallengeItem item in allItem)
			{
				if (m_MainHpItemId == item.Id)
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			m_ChallengeHandle.UpdateItemData(new ChallengeItemDungeonUpdateData
			{
				Id = m_MainHpItemId,
				Content = content,
				challengeState = EChallengeStatus.Running
			});
		}
		else
		{
			m_MainHpItemId = m_ChallengeHandle.AddItem(new ChallengeItemDungeonInitData
			{
				itemType = EChallengeTargetItemType.Dungeon,
				Content = content,
				itemGroup = EItemGroup.Main
			});
		}
	}
}
