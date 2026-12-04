using System;
using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class ExecMCStartSerialSpeechBubbleStory : BaseNonLevelExecution
{
	private Action _release => Release;

	public override bool autoRelease => false;

	protected override void OnExecute(CfgNonLevelExecution cfgExecution)
	{
		if (!(triggerEntity is MainCityNormalEntity mainCityNormalEntity))
		{
			LogGame.LogError("连续气泡剧情触发失败，触发实体不能是虚拟实体，且该执行必须由实体直接触发。");
			Release();
			return;
		}
		int num = cfgExecution.Params.get_Item(0);
		CfgSerialBubbleStory cfgSerialBubbleStory = TableCenter.serialBubbleStory.Get(num);
		if ((cfgSerialBubbleStory.CD == 0 && cfgSerialBubbleStory.AllowBreak) || mainCityNormalEntity.CheckSerialBubbleCD(num))
		{
			(triggerEntity as MainCityNormalEntity).ShowBubbleSeries(cfgSerialBubbleStory, _release);
		}
		else
		{
			Release();
		}
	}

	private void Release()
	{
		MainCityServiceFactory.ReleaseExecution(this);
	}

	protected override void OnPoolReset()
	{
	}
}
