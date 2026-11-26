using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("87CEEB")]
[Name("【挑战目标】 显示挑战目标", 0)]
[Category("世界/通用/挑战目标")]
[Description("【挑战目标】 显示挑战目标")]
public class ShowChallengeTarget : ChallengeTargetFlowNode
{
	[Name("显示", 0)]
	public bool Show = true;

	[Name("挑战目标数量", 0)]
	[GatherPortsCallback]
	public float ItemNum;

	[Name("挑战目标列", 0)]
	private List<ValueInput<IChallengeItemInitData>> m_ItemDatas = new List<ValueInput<IChallengeItemInitData>>();

	[Name("挑战目标ID", 0)]
	private List<ValueOutput<int>> m_ItemIdOutputs = new List<ValueOutput<int>>();

	[Name("显示按键P", 0)]
	public BBParameter<bool> showResetKeyP;

	[Name("重新挑战弹窗标题文本Key", 0)]
	public BBParameter<string> retryTitleKey;

	[Name("重新挑战弹窗正文文本Key", 0)]
	public BBParameter<string> retryContentKey;

	private FlowOutput m_Output;

	private FlowOutput m_OnReset;

	private FlowOutput m_OnReStart;

	private List<int> m_ItemIds;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_ItemDatas.Clear();
		m_ItemIdOutputs.Clear();
		if (ItemNum > 1f)
		{
			for (int i = 0; (float)i < ItemNum; i++)
			{
				m_ItemDatas.Add(AddValueInput<IChallengeItemInitData>($"挑战目标条目{i}"));
				int index = i;
				m_ItemIdOutputs.Add(AddValueOutput($"挑战目标条目ID{i}", () => (m_ItemIds != null && m_ItemIds.Count > index) ? m_ItemIds.get_Item(index) : 0));
			}
		}
		else
		{
			m_ItemDatas.Add(AddValueInput<IChallengeItemInitData>("挑战目标条目"));
			m_ItemIdOutputs.Add(AddValueOutput("挑战目标条目ID", GetFirstItemId));
		}
		m_Output = AddFlowOutput("Out");
		m_OnReStart = AddFlowOutput("重新开始按钮点击");
		m_OnReset = AddFlowOutput("重置按钮点击");
	}

	private void OnInput(Flow f)
	{
		if (Show)
		{
			m_ChallengeHandle = AzurWorld.ChallengeMgr.ShowChallengeTarget(ChallengeKey);
			m_ChallengeHandle.SetShowResetKeyP(showResetKeyP?.value ?? false);
			ChallengeHandle.ClearTargets();
			ChallengeHandle.SetRetryTipKeys(retryTitleKey?.value, retryContentKey?.value);
			m_ItemIds.Clear();
			for (int i = 0; (float)i < ItemNum; i++)
			{
				int item = ChallengeHandle.AddItem(m_ItemDatas.get_Item(i).value);
				m_ItemIds.Add(item);
			}
			if (m_OnReset.isConnected)
			{
				ChallengeHandle.SetResetAction(() =>
				{
					m_OnReset.Call(f);
				});
			}
			if (m_OnReStart.isConnected)
			{
				ChallengeHandle.SetReStartAction(() =>
				{
					m_OnReStart.Call(f);
				});
			}
		}
		else
		{
			ChallengeHandle.CloseChallengeTarget();
		}
		m_Output.Call(f);
	}

	private int GetFirstItemId()
	{
		if (m_ItemIds != null && m_ItemIds.Count > 0)
		{
			return m_ItemIds.get_Item(0);
		}
		return 0;
	}

	protected override void OnStart()
	{
		base.OnStart();
		m_ItemIds = AzurCollectionPool<List<int>, int>.Get();
	}

	protected override void OnStop()
	{
		m_ChallengeHandle.CloseChallengeTarget();
		m_ChallengeHandle = default;
		if (m_ItemIds != null)
		{
			m_ItemIds.Clear();
			AzurCollectionPool<List<int>, int>.Release(m_ItemIds);
			m_ItemIds = null;
		}
		base.OnStop();
	}
}
