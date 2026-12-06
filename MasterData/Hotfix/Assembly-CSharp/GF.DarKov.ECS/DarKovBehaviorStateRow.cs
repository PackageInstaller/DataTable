using System;
using UnityEngine;

namespace GF.DarKov.ECS;

[Serializable]
public class DarKovBehaviorStateRow
{
	[JDIMOFDFJIA]
	public string StateName;

	[JDIMOFDFJIA]
	[Tooltip("身位由代码声明,只读。并行关系由它推导。")]
	public string TypeName;

	[JDIMOFDFJIA]
	[Tooltip("派生值 = 身位不冲突的状态。与本状态天然共存,不需要填。")]
	public DILMEGFGPBI ParallelWith;

	[Tooltip("勾选的状态可以打断本状态。")]
	public DILMEGFGPBI InterruptibleBy;

	[JDIMOFDFJIA]
	[Tooltip("派生值 = 身位冲突集 − 可被打断。不手填,保证闭合且不与左列矛盾。")]
	public DILMEGFGPBI NotInterruptibleBy;

	[Tooltip("本状态进行中,勾选的输入仍然生效。")]
	public GHEOJHMLIIN InputAllowed;

	[JDIMOFDFJIA]
	[Tooltip("派生值 = 全部输入 − 输入生效。不手填。")]
	public GHEOJHMLIIN InputBlocked;

	[Tooltip("技能自带的 X 取消。其余状态无此概念,保持不勾。")]
	public bool CancelByX;

	[Tooltip("程序附加列,策划表无此列。弹出界面(设置页/背包等)时是否收掉本状态。\n与「X键打断」分开配:开界面是「暂停」,按 X 是玩家「主动取消」,两者语义不同。\n投掷/恢复道具/交互这类手上的瞬时操作该收;已经成立的技能不该收。")]
	public bool UiOverlayInterrupts;

	[Tooltip("处于本状态时能否切换干员。")]
	public bool CanSwapLeader;

	[Tooltip("切人时是否打断本状态的动作。主要针对技能,默认切回站立。")]
	public bool SwapInterrupts;

	[Tooltip("被打断后是否回到本状态继续。源表 K 列;当前仅登记,未接入执行。")]
	public bool ResumeAfterInterrupt;

	[Tooltip("程序附加列,策划表无此列。勾上表示本行的可被打断与输入生效只在自身可打断区间内成立。")]
	public bool PhaseGated;

	public MLOPDAPGEGH State;

	public CGNOBJICPKD Type;

	public DarKovBehaviorStateRow()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void PLKPCJDJGLJ()
	{
		StateName = KKLCDLIJPOO.HEAKDELLBPK(State);
		TypeName = JEMLDJCGGGK.HEAKDELLBPK(Type);
	}
}
