using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Client.Flows;

[Name("引导监听武器子弹消耗", 0)]
[Category("客户端/引导条件")]
[Color("4a86e8")]
public class Flow_Guide_Condition_ListenWeaponAmmo : Flow_Guide_Condition_Base
{
	[ParadoxNotion.Design.Header("武器id")]
	public int weaponId;

	[ParadoxNotion.Design.Header("消耗数量")]
	public int consumeCount;

	private int currentConsume;

	public override string name => $"监听武器子弹消耗 \n  武器id:{weaponId},消耗数量:{consumeCount}" + GetJumpPoint();

	protected override void InitMessageListener()
	{
		base.InitMessageListener();
		Signals.Get<FlowGuideWeaponAmmoConsumeListenSignal>().AddListener(CallBack);
	}

	protected override void ClearMessageListener()
	{
		base.ClearMessageListener();
		Signals.Get<FlowGuideWeaponAmmoConsumeListenSignal>().RemoveListener(CallBack);
	}

	private void CallBack(uint currentWeaponId, uint consume)
	{
		if (currentWeaponId != weaponId)
		{
			Debug.LogError($"不是当前武器{weaponId}");
		}
		else if (consumeCount == consume)
		{
			Signals.Get<FlowGuideWeaponAmmoConsumeListenSignal>().RemoveListener(CallBack);
			currentConsume = 0;
			OnSuccess();
		}
	}
}
