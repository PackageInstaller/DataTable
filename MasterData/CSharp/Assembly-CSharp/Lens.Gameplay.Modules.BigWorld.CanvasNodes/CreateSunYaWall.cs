using System;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("创建苏亚化区域")]
[Name("创建苏亚化区域", 0)]
public class CreateSunYaWall : ActionTask
{
	[Name("(set)苏亚预制体", 0)]
	public BBParameter<GameObject> boradWallGo;

	[Name("苏亚化时间", 0)]
	public float sunYaTime;

	private float curTime;

	private SunyaVolume m_sunyaVolume;

	protected override string info => "创建苏亚化效果";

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
		MJLog.LogError("CreateSuYaWall-已废弃!");
	}

	private void OnLoadEnd(UnityEngine.Object o, AssetOperation h)
	{
	}

	protected override void OnUpdate()
	{
		if (m_sunyaVolume != null)
		{
			curTime += TimeManager.globalDeltaTime;
			curTime = Math.Min(curTime, sunYaTime);
			m_sunyaVolume.range = curTime / sunYaTime;
			if (curTime == sunYaTime)
			{
				EndAction(success: true);
			}
		}
	}

	protected override void OnStop()
	{
	}
}
