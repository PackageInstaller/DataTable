using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.FarmOneStroke;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("播种农田一笔画 主模块", 0)]
[Category("世界/玩法")]
[Description("播种农田（一笔画）玩法主模块")]
public class PlayableFarmOneStrokeMainNode : BasePlayableFlowNode
{
	private static readonly int2 NoAGrid = new int2(-1, -1);

	[Name("格子配置串", 0)]
	[Description("x,y,tag,fieldType,blocked,sowable")]
	public BBParameter<string> cellCfgStr;

	[Name("起点格", 0)]
	[Description("格式: x,y")]
	public BBParameter<string> startGridStr;

	[Name("A地块", 0)]
	[Description("格式: x,y；-1,-1或空表示不启用A点")]
	public BBParameter<string> aGridStr;

	[Name("终点格", 0)]
	[Description("格式: x,y")]
	public BBParameter<string> endGridStr;

	[Name("铲子交互ID(废弃)", 0)]
	[Description("仅兼容旧蓝图，运行时忽略；无需填写")]
	public BBParameter<int> shovelInteractId;

	[Name("铲除按钮文本(可空)", 0)]
	[Description("玩法专用铲除按钮文案，空则使用默认本地化")]
	public BBParameter<string> shovelInteractBtnName;

	[Name("铲除UI水平偏移(像素)", 0)]
	[Description("正值向屏幕右侧移动，负值向左；不填或填0保持原位置")]
	public BBParameter<float> shovelUiHorizontalOffsetPixels;

	[Name("开始俯视机位ID", 0)]
	public BBParameter<int> cameraStartId;

	[Name("A地块俯视机位ID", 0)]
	public BBParameter<int> cameraAId;

	[Name("开始机位过渡时长", 0)]
	public BBParameter<float> cameraStartBlend;

	[Name("A机位过渡时长", 0)]
	public BBParameter<float> cameraABlend;

	[Name("镜头过渡类型", 0)]
	public WorldCameraConst.EBlendStyle cameraBlendStyle = WorldCameraConst.EBlendStyle.EaseInOut;

	[Name("开始机位锚点Tag(可空)", 0)]
	public BBParameter<string> cameraStartAnchorTag;

	[Name("A机位锚点Tag(可空)", 0)]
	public BBParameter<string> cameraAAnchorTag;

	[Name("相机触发范围配置", 0)]
	[Description("格式: startX,startY,startRadius;aX,aY,aRadius，由种田一笔画编辑器写入")]
	public BBParameter<string> cameraCircleCfgStr;

	[Name("结束演出每格间隔时间", 0)]
	public BBParameter<float> showInterval;

	[Name("跟随奇波配置ID(Q1)", 0)]
	[Description("指定奇波配置ID，0表示不启用；可与奇波Tag二选一")]
	public BBParameter<int> followPetConfigId;

	[Name("跟随奇波Tag(可空)", 0)]
	[Description("玩法内预置奇波Tag，configId为0时使用")]
	public BBParameter<string> followPetTag;

	[Name("奇波跟随距离", 0)]
	public BBParameter<float> followPetDistance;

	[Name("奇波跟随移动速度", 0)]
	public BBParameter<float> followPetMoveSpeed;

	[Name("奇波播种移动速度", 0)]
	public BBParameter<float> followPetSowMoveSpeed;

	[Name("水属性解谜Timeline(可空)", 0)]
	[Description("奇波对格心释放水系解谜表现，空则走占位时长")]
	public BBParameter<string> waterPuzzleTimelineName;

	[Name("水系解谜占位时长", 0)]
	public BBParameter<float> waterPuzzleFallbackSeconds;

	[Name("水系解谜后幼苗延迟", 0)]
	[Description("Q1释放水系解谜技能后，等待多少秒播放种子变幼苗动画")]
	public BBParameter<float> seedToGrowDelayAfterWaterSkillSeconds;

	[Name("作物种子表ID", 0)]
	[Description("TDHomeSeeds 表 id，用于家园 GPU 种子/幼苗表现")]
	public BBParameter<int> cropSeedId;

	[Name("种子变幼苗表现兜底时长", 0)]
	[Description("GPU Grow 动画读不到时长时使用（秒）")]
	public BBParameter<float> seedToGrowVisualFallbackSeconds;

	[Name("幼苗变成熟表现兜底时长", 0)]
	[Description("终点演出 GPU Grow 读不到时长时使用（秒）；0 则与种子变幼苗一致")]
	public BBParameter<float> growToMatureVisualFallbackSeconds;

	[Name("木系奇波配置ID(Q2)", 0)]
	[Description("玩法开始时创建，并按interact对象与配置偏移定位；成功时先对fin_tar释放木系解谜")]
	public BBParameter<int> woodPetConfigId;

	[Name("Q2奇波创建相对interact偏移", 0)]
	[Description("Q2创建成功后，以interact Tag对象为基准的本地坐标偏移")]
	public BBParameter<Vector3> woodPetSpawnLocalOffset;

	[Name("Q2奇波创建自身Y轴角度", 0)]
	[Description("Q2创建成功后设置的世界坐标Y轴欧拉角")]
	public BBParameter<int> woodPetSpawnRotationY;

	[Name("交互入口NPC Tag", 0)]
	[Description("Playable子对象Tag；NPC移动由蓝图控制，模块仅记录并在失败或重置时恢复位姿")]
	public BBParameter<string> entryNpcTag;

	[Name("终点技能受击目标Tag", 0)]
	[Description("木系解谜受击绑定的 Spawner Tag，默认 fin_tar")]
	public BBParameter<string> finTarTag;

	[Name("木系解谜后成熟延迟", 0)]
	[Description("Q2释放木系解谜特效后，等待多少秒播放所有嫩苗成熟动画")]
	public BBParameter<float> growToMatureDelayAfterWoodSkillSeconds;

	[Name("水系奇波解谜技能特效倍数", 0)]
	public float effectScale_Q1;

	private FlowOutput m_OnSuccessConfirmed;

	private FlowOutput m_OnSuccess;

	private FlowOutput m_OnFail;

	private FlowOutput m_OnCancel;

	private FarmOneStroke m_Module;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("初始化", OnInitInput);
		AddFlowInput("开始", OnStartInput);
		AddFlowInput("停止", OnStopInput);
		m_OnSuccessConfirmed = AddFlowOutput("成功判定");
		m_OnSuccess = AddFlowOutput("成功");
		m_OnFail = AddFlowOutput("失败");
		m_OnCancel = AddFlowOutput("取消");
	}

	protected override void OnStart()
	{
		base.OnStart();
		PlayableUnit playable = Playable;
		if (playable == null)
		{
			MJLog.LogError("[播种一笔画] Node OnStart失败: Playable为空", ELogModule.Playable);
			return;
		}
		PlayableModuleComponent component = playable.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			MJLog.LogError("[播种一笔画] Node OnStart失败: PlayableModuleComponent为空", ELogModule.Playable);
			return;
		}
		m_Module = component.AddPlayableModule<FarmOneStroke>();
		m_Module?.RegisterOnSuccessConfirmedEvent(OnSuccessConfirmed);
	}

	protected override void OnStop()
	{
		m_Module?.UnregisterOnSuccessConfirmedEvent(OnSuccessConfirmed);
		m_Module = null;
		base.OnStop();
	}

	private void OnSuccessConfirmed(IPlayableModule module)
	{
		if (module == m_Module)
		{
			m_OnSuccessConfirmed?.Call(default);
		}
	}

	private void OnInitInput(Flow flow)
	{
		if (m_Module == null)
		{
			return;
		}
		List<FarmOneStrokeCellInit> list = ParseCells(cellCfgStr?.value);
		if (list.Count == 0)
		{
			MJLog.LogError("[播种一笔画] 初始化失败: cellCfg为空或格式错误", ELogModule.Playable);
			return;
		}
		bool flag = TryFindKeyPoint(list, "start", out var grid);
		bool flag2 = TryFindKeyPoint(list, "end", out var grid2);
		if (!flag && !TryParseGrid(startGridStr?.value, out grid))
		{
			MJLog.LogError("[播种一笔画] 初始化失败: startGrid格式错误", ELogModule.Playable);
			return;
		}
		int2 grid3 = NoAGrid;
		string text = aGridStr?.value;
		if (!string.IsNullOrWhiteSpace(text) && !TryParseGrid(text, out grid3))
		{
			MJLog.LogError("[播种一笔画] 初始化失败: A地块格式错误", ELogModule.Playable);
			return;
		}
		if (!IsNoAGrid(grid3) && !IsNonNegativeGrid(grid3))
		{
			MJLog.LogError("[播种一笔画] 初始化失败: A地块必须为非负坐标或-1,-1", ELogModule.Playable);
			return;
		}
		bool flag3 = IsNonNegativeGrid(grid3);
		if (!flag2 && !TryParseGrid(endGridStr?.value, out grid2))
		{
			if (!flag3)
			{
				MJLog.LogError("[播种一笔画] 初始化失败: endGrid格式错误且未配置A地块", ELogModule.Playable);
				return;
			}
			grid2 = grid3;
		}
		FarmOneStrokeCameraCircleConfig cameraCircleConfig = ParseCameraCircleConfig(cameraCircleCfgStr?.value);
		if (!flag3)
		{
			cameraCircleConfig.enabled = false;
			cameraCircleConfig.aCameraGrid = NoAGrid;
			cameraCircleConfig.aCameraRadius = 0f;
		}
		FarmOneStrokeInitData initData = new FarmOneStrokeInitData
		{
			cells = list,
			startGrid = grid,
			endGrid = grid2,
			triggerAGrid = grid3,
			shovelInteractId = (shovelInteractId?.value ?? 0),
			shovelInteractBtnName = shovelInteractBtnName?.value,
			shovelUiHorizontalOffsetPixels = (shovelUiHorizontalOffsetPixels?.value ?? 0f),
			cameraConfigIdStart = (cameraStartId?.value ?? 0),
			cameraConfigIdA = (cameraAId?.value ?? 0),
			cameraBlendStart = (cameraStartBlend?.value ?? 0.2f),
			cameraBlendA = (cameraABlend?.value ?? 0.2f),
			cameraBlendStyle = cameraBlendStyle,
			cameraAnchorStartTag = cameraStartAnchorTag?.value,
			cameraAnchorATag = cameraAAnchorTag?.value,
			cameraCircleConfig = cameraCircleConfig,
			followPetConfigId = (followPetConfigId?.value ?? 0),
			followPetTag = followPetTag?.value,
			followPetDistance = (followPetDistance?.value ?? 1.8f),
			followPetMoveSpeed = (followPetMoveSpeed?.value ?? 6f),
			followPetSowMoveSpeed = (followPetSowMoveSpeed?.value ?? 5f),
			waterPuzzleTimelineName = waterPuzzleTimelineName?.value,
			waterPuzzleFallbackSeconds = (waterPuzzleFallbackSeconds?.value ?? 1.2f),
			effectScale_Q1 = ((effectScale_Q1 > 0f) ? effectScale_Q1 : 1f),
			seedToGrowDelayAfterWaterSkillSeconds = Mathf.Max(0f, seedToGrowDelayAfterWaterSkillSeconds?.value ?? 0f),
			cropSeedId = (uint)Mathf.Max(0, cropSeedId?.value ?? 0),
			seedToGrowVisualFallbackSeconds = (seedToGrowVisualFallbackSeconds?.value ?? 1.5f),
			growToMatureVisualFallbackSeconds = (growToMatureVisualFallbackSeconds?.value ?? 0f),
			woodPetConfigId = (woodPetConfigId?.value ?? 0),
			woodPetSpawnLocalOffset = (woodPetSpawnLocalOffset?.value ?? Vector3.zero),
			woodPetSpawnRotationY = (woodPetSpawnRotationY?.value ?? 0),
			entryNpcTag = entryNpcTag?.value,
			finTarTag = (string.IsNullOrEmpty(finTarTag?.value) ? "fin_tar" : finTarTag.value),
			growToMatureDelayAfterWoodSkillSeconds = Mathf.Max(0f, growToMatureDelayAfterWoodSkillSeconds?.value ?? 0f),
			onSuccess = () =>
			{
				m_OnSuccess?.Call(default);
			},
			onFail = () =>
			{
				m_OnFail?.Call(default);
			},
			onCancel = () =>
			{
				m_OnCancel?.Call(default);
			}
		};
		m_Module.Init(initData);
	}

	private void OnStartInput(Flow flow)
	{
		if (m_Module != null)
		{
			if (!m_Module.Initialized && !m_Module.StartPending)
			{
				OnInitInput(flow);
			}
			m_Module.StartGame();
		}
	}

	private void OnStopInput(Flow flow)
	{
		m_Module?.StopGame(finished: false);
	}

	private static List<FarmOneStrokeCellInit> ParseCells(string cfg)
	{
		List<FarmOneStrokeCellInit> list = new List<FarmOneStrokeCellInit>();
		if (string.IsNullOrEmpty(cfg))
		{
			return list;
		}
		string[] array = cfg.Split(';');
		foreach (string text in array)
		{
			if (!string.IsNullOrWhiteSpace(text))
			{
				string[] array2 = text.Split(',');
				if (array2.Length >= 5 && int.TryParse(array2[0], out var result) && int.TryParse(array2[1], out var result2))
				{
					string text2 = array2[2];
					bool flag = array2.Length >= 6;
					EFarmFieldType fieldType = ((!flag) ? EFarmFieldType.NormalField : ParseFieldType(array2[3]));
					bool blocked = ParseBool01(flag ? array2[4] : array2[3]);
					bool sowable = ParseBool01(flag ? array2[5] : array2[4]);
					list.Add(new FarmOneStrokeCellInit
					{
						grid = new int2(result, result2),
						tag = text2,
						fieldType = fieldType,
						blocked = blocked,
						sowable = sowable
					});
				}
			}
		}
		return list;
	}

	private static bool TryParseGrid(string s, out int2 grid)
	{
		grid = int2.zero;
		if (string.IsNullOrEmpty(s))
		{
			return false;
		}
		string[] array = s.Split(',');
		if (array.Length < 2)
		{
			return false;
		}
		if (!int.TryParse(array[0], out var result))
		{
			return false;
		}
		if (!int.TryParse(array[1], out var result2))
		{
			return false;
		}
		grid = new int2(result, result2);
		return true;
	}

	private static bool IsNoAGrid(int2 grid)
	{
		if (grid.x == NoAGrid.x)
		{
			return grid.y == NoAGrid.y;
		}
		return false;
	}

	private static bool IsNonNegativeGrid(int2 grid)
	{
		if (grid.x >= 0)
		{
			return grid.y >= 0;
		}
		return false;
	}

	private static FarmOneStrokeCameraCircleConfig ParseCameraCircleConfig(string cfg)
	{
		FarmOneStrokeCameraCircleConfig result = default;
		if (string.IsNullOrEmpty(cfg))
		{
			return result;
		}
		string[] array = cfg.Split(';');
		if (array.Length < 2)
		{
			return result;
		}
		if (!TryParseCameraCircle(array[0], out result.startCameraGrid, out result.startCameraRadius))
		{
			return default;
		}
		if (!TryParseCameraCircle(array[1], out result.aCameraGrid, out result.aCameraRadius))
		{
			return default;
		}
		result.startCameraRadius = Mathf.Max(0f, result.startCameraRadius);
		result.aCameraRadius = Mathf.Max(0f, result.aCameraRadius);
		if (!IsNonNegativeGrid(result.aCameraGrid))
		{
			result.aCameraRadius = 0f;
		}
		result.enabled = IsNonNegativeGrid(result.startCameraGrid) && IsNonNegativeGrid(result.aCameraGrid) && result.startCameraRadius > 0f && result.aCameraRadius > 0f;
		return result;
	}

	private static bool TryParseCameraCircle(string s, out int2 grid, out float radius)
	{
		grid = int2.zero;
		radius = 0f;
		if (string.IsNullOrEmpty(s))
		{
			return false;
		}
		string[] array = s.Split(',');
		if (array.Length < 3)
		{
			return false;
		}
		if (!int.TryParse(array[0], out var result))
		{
			return false;
		}
		if (!int.TryParse(array[1], out var result2))
		{
			return false;
		}
		if (!float.TryParse(array[2], out radius))
		{
			return false;
		}
		grid = new int2(result, result2);
		return true;
	}

	private static bool ParseBool01(string s)
	{
		if (!(s == "1"))
		{
			if (!string.IsNullOrEmpty(s))
			{
				return s.Equals("true", StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
		return true;
	}

	private static EFarmFieldType ParseFieldType(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return EFarmFieldType.NormalField;
		}
		if (s.Equals("DecorateField", StringComparison.OrdinalIgnoreCase))
		{
			return EFarmFieldType.DecorateField;
		}
		if (s.Equals("NormalField", StringComparison.OrdinalIgnoreCase))
		{
			return EFarmFieldType.NormalField;
		}
		if (s.Equals("KeyPoint", StringComparison.OrdinalIgnoreCase))
		{
			return EFarmFieldType.KeyPoint;
		}
		if (int.TryParse(s, out var result))
		{
			return result switch
			{
				0 => EFarmFieldType.DecorateField, 
				2 => EFarmFieldType.KeyPoint, 
				_ => EFarmFieldType.NormalField, 
			};
		}
		return EFarmFieldType.NormalField;
	}

	private static bool TryFindKeyPoint(List<FarmOneStrokeCellInit> cells, string marker, out int2 grid)
	{
		grid = int2.zero;
		if (cells == null || string.IsNullOrEmpty(marker))
		{
			return false;
		}
		for (int i = 0; i < cells.Count; i++)
		{
			FarmOneStrokeCellInit farmOneStrokeCellInit = cells.get_Item(i);
			if (farmOneStrokeCellInit.fieldType == EFarmFieldType.KeyPoint && !string.IsNullOrEmpty(farmOneStrokeCellInit.tag) && farmOneStrokeCellInit.tag.Equals(marker, StringComparison.OrdinalIgnoreCase))
			{
				grid = farmOneStrokeCellInit.grid;
				return true;
			}
		}
		return false;
	}
}
