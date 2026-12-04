using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("检查引导组状态", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_CheckGuideState : Flow_Guide_Condition_Base
{
	[Header("检查引导组完成列表 以;分割")]
	public string needCompleteGuide = "";

	[Header("检查引导组未完成列表 以;分割")]
	public string needNoCompleteGuide = "";

	private List<int> needCompleteGuideList;

	private List<int> needNoCompleteGuideList;

	public override string name
	{
		get
		{
			string text = (string.IsNullOrEmpty(needCompleteGuide) ? "" : ("\n需要完成的任务：" + needCompleteGuide));
			string text2 = (string.IsNullOrEmpty(needNoCompleteGuide) ? "" : ("\n需要未完成的任务：" + needNoCompleteGuide));
			return "<color=cyan>检查引导组状态</color>" + text + text2 + GetJumpPoint();
		}
	}

	protected override void InitMessageListener()
	{
		base.InitMessageListener();
		Log("[引导][GuideFlowLog][检查Log]【检查引导组状态】需完成:" + needCompleteGuide + " 需未完成:" + needNoCompleteGuide);
		if (needCompleteGuideList == null)
		{
			needCompleteGuideList = new List<int>();
			if (!string.IsNullOrEmpty(needCompleteGuide))
			{
				foreach (string item in Enumerable.ToList(needCompleteGuide.Split(";")))
				{
					if (int.TryParse(item, out var result))
					{
						if (!needCompleteGuideList.Contains(result))
						{
							needCompleteGuideList.Add(result);
						}
					}
					else
					{
						LogError($"[引导][GuideFlowLog][检查Log]引导完成id有误！string:{item} guideId:{result}");
					}
				}
			}
		}
		if (needNoCompleteGuideList == null)
		{
			needNoCompleteGuideList = new List<int>();
			if (!string.IsNullOrEmpty(needNoCompleteGuide))
			{
				foreach (string item2 in Enumerable.ToList(needNoCompleteGuide.Split(";")))
				{
					if (int.TryParse(item2, out var result2))
					{
						if (!needNoCompleteGuideList.Contains(result2))
						{
							needNoCompleteGuideList.Add(result2);
						}
					}
					else
					{
						LogError($"[引导][GuideFlowLog][检查Log]引导未完成id有误！string:{item2} guideId:{result2}");
					}
				}
			}
		}
		foreach (int needCompleteGuide in needCompleteGuideList)
		{
			if (!MonoSingleton<GuideManager>.Instance.IsGuideGroupFinish(needCompleteGuide))
			{
				Log($"[引导][GuideFlowLog][检查Log]引导完成id【{needCompleteGuide}】未完成！后续分支不会继续进行，如果需要重新检查请再次跳转到该节点！");
				return;
			}
		}
		foreach (int needNoCompleteGuide in needNoCompleteGuideList)
		{
			if (MonoSingleton<GuideManager>.Instance.IsGuideGroupFinish(needNoCompleteGuide))
			{
				Log($"[引导][GuideFlowLog][检查Log]引导未完成id【{needNoCompleteGuide}】已完成！后续分支不会继续进行，如果需要重新检查请再次跳转到该节点！");
				return;
			}
		}
		Log("[引导][GuideFlowLog][检查Log]【引导组状态符合要求】，直接执行后续逻辑 需已完成:" + this.needCompleteGuide + " 需未完成:" + this.needNoCompleteGuide);
		OnSuccess();
	}

	protected override void JumpToOther()
	{
		if (jumpGuideGroupId > 0 && jumpGuideStepId > 0)
		{
			Signals.Get<FlowGuideGroupStepJumpForce>().Dispatch(jumpGuideGroupId, jumpGuideStepId);
		}
	}

	protected override void ClearMessageListener()
	{
		base.ClearMessageListener();
		needCompleteGuideList?.Clear();
		needCompleteGuideList = null;
		needNoCompleteGuideList?.Clear();
		needNoCompleteGuideList = null;
	}
}
