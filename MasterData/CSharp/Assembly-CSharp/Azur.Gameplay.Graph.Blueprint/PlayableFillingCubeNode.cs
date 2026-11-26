using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.FillingCube;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Color("007979")]
[Name("魔方拼接玩法 主模块", 0)]
[Category("世界/玩法")]
[Description("魔方拼接玩法 主模块 用以初始化和提供玩法中事件回调")]
public class PlayableFillingCubeNode : BasePlayableFlowNode
{
	[Name("立方体边长N", 0)]
	public BBParameter<int> cubeSize;

	[Name("Piece配置字符串", 0)]
	[Tooltip("JSON格式的Piece配置数据")]
	public BBParameter<string> piecesConfigStr;

	[Name("配置SO路径", 0)]
	public BBParameter<string> configPath;

	private FlowOutput m_DefaultOut;

	private FlowOutput m_OnSuccess;

	private FlowOutput m_OnStop;

	private PlayableFillingCubeModule m_Module;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("初始化", OnInitInput);
		AddFlowInput("玩法开始时", OnStartInput);
		m_DefaultOut = AddFlowOutput("DefaultOut");
		m_OnSuccess = AddFlowOutput("玩法成功时");
		m_OnStop = AddFlowOutput("玩法停止时");
	}

	protected override void OnStart()
	{
		base.OnStart();
		PlayableUnit playable = Playable;
		if (playable == null)
		{
			MJLog.LogError("PlayableFillingCubeNode OnStart找不到所属的玩法unit,这个节点只能被使用在玩法蓝图内!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		PlayableModuleComponent component = playable.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			MJLog.LogError("PlayableFillingCubeNode OnStart获取不到PlayableModuleComponent,添加玩法module失败!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
		}
		else
		{
			m_Module = component.AddPlayableModule<PlayableFillingCubeModule>();
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_Module = null;
	}

	private void OnInitInput(Flow f)
	{
		if (m_Module == null || m_Module.curState != PlayableFillingCubeModule.EState.None)
		{
			return;
		}
		FillingCubeConfig fillingCubeConfig = LoadFillingCubeConfig();
		FillingCubeInitData initData = new FillingCubeInitData
		{
			cubeSize = ((fillingCubeConfig != null) ? fillingCubeConfig.cubeSize : (cubeSize?.value ?? 3)),
			pieces = ((fillingCubeConfig != null) ? fillingCubeConfig.pieces : new List<FillingCubePieceData>()),
			removedVoxels = ((fillingCubeConfig != null) ? fillingCubeConfig.removedVoxels : new List<Vector3Int>()),
			onSuccess = OnModuleSuccess,
			onStop = OnModuleStop
		};
		m_Module.Init(initData);
		List<PlayableObjectBase> resultList = AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Get();
		Playable.TryGetPlayableObjects("sub", ref resultList);
		for (int i = 0; i < resultList.Count; i++)
		{
			FillingCubePieceData fillingCubePieceData = initData.pieces.get_Item(i);
			if (resultList.get_Item(i).TryGetWorldEntity(out var entityHandle))
			{
				(entityHandle.entity?.transform.GetRawTransform().GetComponent<FillingCubeSubObjectControl>())?.InitVoxels(fillingCubePieceData.voxelIndices, fillingCubePieceData.pivotIndex);
			}
		}
		AzurCollectionPool<List<PlayableObjectBase>, PlayableObjectBase>.Release(resultList);
		if (Playable.TryGetFirstPlayableObject("master", out var target) && target.TryGetWorldEntity(out var entityHandle2))
		{
			FillingCubeSubObjectControl fillingCubeSubObjectControl = entityHandle2.entity?.transform.GetRawTransform().GetComponent<FillingCubeSubObjectControl>();
			if ((object)fillingCubeSubObjectControl != null)
			{
				int num = initData.cubeSize;
				List<Vector3Int> list = new List<Vector3Int>();
				HashSet<Vector3Int> hashSet = new HashSet<Vector3Int>();
				for (int j = 0; j < initData.pieces.Count; j++)
				{
					for (int k = 0; k < initData.pieces.get_Item(j).voxelIndices.Count; k++)
					{
						hashSet.Add(initData.pieces.get_Item(j).voxelIndices.get_Item(k));
					}
				}
				if (initData.removedVoxels != null)
				{
					for (int l = 0; l < initData.removedVoxels.Count; l++)
					{
						hashSet.Add(initData.removedVoxels.get_Item(l));
					}
				}
				for (int m = 0; m < num; m++)
				{
					for (int n = 0; n < num; n++)
					{
						for (int num2 = 0; num2 < num; num2++)
						{
							Vector3Int item = new Vector3Int(m, n, num2);
							if (!hashSet.Contains(item))
							{
								list.Add(item);
							}
						}
					}
				}
				Vector3Int pivot = new Vector3Int(num / 2, num / 2, num / 2);
				fillingCubeSubObjectControl.InitVoxels(list, pivot);
			}
		}
		m_DefaultOut.Call(f);
		OnStartInput(f);
	}

	private void OnStartInput(Flow flow)
	{
		if (m_Module != null && m_Module.curState == PlayableFillingCubeModule.EState.Idle)
		{
			m_Module.Start();
		}
	}

	private void OnModuleSuccess()
	{
		m_OnSuccess.Call(default);
	}

	private void OnModuleStop()
	{
		m_OnStop.Call(default);
	}

	private FillingCubeConfig LoadFillingCubeConfig()
	{
		string text = configPath?.value;
		if (string.IsNullOrEmpty(text))
		{
			text = piecesConfigStr?.value;
		}
		if (string.IsNullOrEmpty(text))
		{
			MJLog.LogError("[魔方拼接] 初始化失败, configPath为空", ELogModule.Playable);
			return null;
		}
		FillingCubeConfig asset = AssetManager.Instance.LoadAssetSync<FillingCubeConfig>(text, EAssetOperationModule.World).GetAsset<FillingCubeConfig>();
		if (asset == null)
		{
			MJLog.LogError("[魔方拼接] 加载FillingCubeConfig失败, path:{0}", text, ELogModule.Playable);
			return null;
		}
		return asset;
	}
}
