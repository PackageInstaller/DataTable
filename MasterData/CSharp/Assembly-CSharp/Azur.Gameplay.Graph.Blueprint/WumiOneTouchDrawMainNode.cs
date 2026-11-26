using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Unity.Mathematics;
using UnityEngine.Pool;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("乌咪一笔画玩法 主模块", 0)]
[Category("世界/玩法")]
[Description("乌咪一笔画玩法 玩法主要模块 用以初始化和提供玩法中事件回调")]
public class WumiOneTouchDrawMainNode : BasePlayableFlowNode
{
	[Name("棋盘行数", 0)]
	[Description("沿左右方向为一行")]
	public BBParameter<int> boardHeight;

	[Name("棋盘列数", 0)]
	[Description("沿上下方向为一列")]
	public BBParameter<int> boardWidth;

	[Name("空格子配置字符串", 0)]
	public BBParameter<string> hollowBoardPartCfgStr;

	[Name("起始乌咪配置字符串", 0)]
	public BBParameter<string> startWumiBodyCfgStr;

	private FlowOutput m_OnModuleCancel;

	private FlowOutput m_OnModuleSuccess;

	private WumiOneTouchDraw m_WumiOneTouchDraw;

	private bool m_IsSuccess;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("初始化", OnInitInput);
		m_OnModuleCancel = AddFlowOutput("玩法取消时");
		m_OnModuleSuccess = AddFlowOutput("成功时");
	}

	protected override void OnStart()
	{
		base.OnStart();
		m_IsSuccess = false;
		if (Playable == null)
		{
			MJLog.LogError("乌咪一笔画玩法 蓝图节点 onStart找不到所属的玩法unit,这个节点只能被使用在玩法蓝图内!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		PlayableModuleComponent component = Playable.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			MJLog.LogError("乌咪一笔画玩法 蓝图节点 onStart获取不到PlayableModuleComponent,添加玩法module失败!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
		}
		else
		{
			m_WumiOneTouchDraw = component.AddPlayableModule<WumiOneTouchDraw>();
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_WumiOneTouchDraw = null;
	}

	private void OnInitInput(Flow flow)
	{
		if (m_WumiOneTouchDraw == null || m_WumiOneTouchDraw.isInitialized)
		{
			return;
		}
		List<int2> list = CollectionPool<List<int2>, int2>.Get();
		list.Clear();
		if (!string.IsNullOrEmpty(startWumiBodyCfgStr.value))
		{
			string[] array = startWumiBodyCfgStr.value.Split(";");
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(",");
				if (array2.Length >= 2 && int.TryParse(array2[0], out var result) && int.TryParse(array2[1], out var result2))
				{
					list.Add(new int2(result, result2));
				}
			}
		}
		List<int2> list2 = CollectionPool<List<int2>, int2>.Get();
		list2.Clear();
		if (!string.IsNullOrEmpty(hollowBoardPartCfgStr.value))
		{
			string[] array = hollowBoardPartCfgStr.value.Split(";");
			for (int i = 0; i < array.Length; i++)
			{
				string[] array3 = array[i].Split(",");
				if (array3.Length >= 2 && int.TryParse(array3[0], out var result3) && int.TryParse(array3[1], out var result4))
				{
					list2.Add(new int2(result3, result4));
				}
			}
		}
		WumiOneTouchDrawInitData controllerInitData = new WumiOneTouchDrawInitData
		{
			boardWidth = boardWidth.value,
			boardHeight = boardHeight.value,
			wumiBodyStartPartList = list,
			hollowBoardPartList = list2
		};
		WumiOneTouchDrawModuleInitData initData = new WumiOneTouchDrawModuleInitData
		{
			controllerInitData = controllerInitData,
			autoSetPlayableState = false,
			onSuccess = OnModuleSuccess,
			onCancel = OnModuleCancel
		};
		m_WumiOneTouchDraw.Initialized(initData);
	}

	private void OnModuleSuccess()
	{
		m_IsSuccess = true;
		m_OnModuleSuccess.Call(default);
	}

	private void OnModuleCancel()
	{
		m_OnModuleCancel.Call(default);
	}
}
