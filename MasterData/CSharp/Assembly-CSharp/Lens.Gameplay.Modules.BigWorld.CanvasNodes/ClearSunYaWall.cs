using System;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("销毁苏亚化区域")]
[Name("销毁苏亚化区域", 0)]
public class ClearSunYaWall : ActionTask
{
	[Name("(get)苏亚预制体", 0)]
	public BBParameter<GameObject> boradWallGo;

	[Name("清除苏亚化时间", 0)]
	public float sunYaTime;

	private float curTime;

	private SunyaVolume m_sunyaVolume;

	protected override string info => "销毁苏亚化区域";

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
		if (boradWallGo == null || boradWallGo.value.IsNull())
		{
			EndAction(success: true);
			return;
		}
		m_sunyaVolume = boradWallGo.value.GetComponent<SunyaVolume>();
		curTime = sunYaTime;
		if (sunYaTime == 0f)
		{
			m_sunyaVolume.range = 0f;
			ExternalManager.Destroy(boradWallGo.value);
			EndAction(success: true);
		}
	}

	protected override void OnUpdate()
	{
		if (m_sunyaVolume != null && sunYaTime > 0f)
		{
			curTime -= TimeManager.globalDeltaTime;
			curTime = Math.Min(curTime, sunYaTime);
			if (curTime <= 0f)
			{
				m_sunyaVolume.range = 0f;
				ExternalManager.Destroy(boradWallGo.value);
				EndAction(success: true);
			}
			else
			{
				m_sunyaVolume.range = curTime / sunYaTime;
			}
		}
	}

	protected override void OnStop()
	{
	}
}
