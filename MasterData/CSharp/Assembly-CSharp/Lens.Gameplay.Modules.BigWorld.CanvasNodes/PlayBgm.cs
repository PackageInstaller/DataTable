using System;
using AK.Wwise;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("播放指定BGM")]
[Name("播放指定BGM", 0)]
public class PlayBgm : ActionTask
{
	[Name("BGM名", 0)]
	public BBParameter<string> bgmStageEventName;

	protected override string info => $"播放BGM---{bgmStageEventName}";

	protected override string OnInit()
	{
		return base.OnInit();
	}

	public override void OnCreate(ITaskSystem ownerSystem)
	{
		base.OnCreate(ownerSystem);
	}

	protected override void OnExecute()
	{
		try
		{
			AudioManager.Play(BattleConfigManager.Data.bgmEnumDic[bgmStageEventName.value]);
		}
		catch (Exception arg)
		{
			MJLog.LogError("bgm 播放异常 配置问题 {0}", arg);
			throw;
		}
		EndAction(success: true);
	}
}
