using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Extension;
using Azur.Gameplay.Log;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

public class RotatePlateData
{
	public struct BlockData
	{
		public readonly int circle;

		public readonly int originPos;

		public int orientation;

		public readonly List<int> routes;

		public bool hasReward;

		public readonly float flowTime;

		public BlockData(int circle, int orientation, List<int> routes, bool hasReward, float flowTime)
		{
			this = default;
			this.circle = circle;
			this.orientation = orientation;
			originPos = orientation;
			this.routes = routes;
			this.hasReward = hasReward;
			this.flowTime = flowTime;
		}
	}

	private static readonly int UVFlowValue = Shader.PropertyToID("_UVFlowValue");

	private static readonly int UVReverse = Shader.PropertyToID("_UVReverse");

	private const int FlowStartPos = 8;

	private const string ConfigPath = "Config/World/Playable/Config/RotatePlateConfig.asset";

	private Dictionary<int, List<float>> m_FlowSpeedConfig = new Dictionary<int, List<float>>();

	public Dictionary<int, List<BlockData>> blockStates;

	public bool isFlowing;

	public int rewardCount;

	public int curCircle;

	private BlockData m_CurrentBlock;

	private int m_CurInDirection;

	private int m_CurOutDirection;

	public EFlowState flowState;

	public List<TweenerCore<Vector3, Vector3, VectorOptions>> runningTween;

	private List<Transform> m_SelectEffects = new List<Transform>();

	public Dictionary<int, List<List<MeshRenderer>>> blockRenderers = new Dictionary<int, List<List<MeshRenderer>>>();

	public Dictionary<int, List<Transform>> blockVFXs = new Dictionary<int, List<Transform>>();

	public List<Transform> centerRenderers = new List<Transform>();

	public int FlowEndPos { get; private set; }

	public BlockData CurrentBlock => m_CurrentBlock;

	public void InitConfig(List<List<string>> flowConfig, EntityHandle handle, List<string> subRoots, int centerTarget)
	{
		Entity entity = handle.entity;
		if (entity == null || !entity.IsValid())
		{
			return;
		}
		rewardCount = 0;
		blockStates = new Dictionary<int, List<BlockData>>();
		m_CurrentBlock = default;
		flowState = EFlowState.Init;
		isFlowing = false;
		FlowEndPos = centerTarget;
		InitConfigAsset();
		for (int i = 0; i < 3; i++)
		{
			List<BlockData> list = new List<BlockData>();
			for (int j = 0; j < 8; j++)
			{
				string text = flowConfig.get_Item(i).get_Item(j);
				if (text.Length < 5)
				{
					MJLog.LogError("龙人转盘 玩法配置错误", ELogModule.Playable);
					return;
				}
				List<int> list2 = new List<int>();
				for (int k = 0; k < 4; k++)
				{
					list2.Add(int.Parse(text.Substring(k, 1)));
				}
				bool hasReward = int.Parse(text.Substring(4, 1)) != 0;
				string name = entity.transform.gameObject.transform.Find($"{subRoots.get_Item(i)}/{3 - i}-{j + 1}").GetChild(0).name;
				int length = name.Length;
				int num = length - 4;
				int num2 = int.Parse(name.Substring(num, length - 3 - num));
				num = name.Length;
				length = num - 2;
				int num3 = int.Parse(name.Substring(length, num - length));
				float flowTime = m_FlowSpeedConfig.get_Item(3 - num2).get_Item(num3 - 1);
				BlockData item = new BlockData(i, j + 1, list2, hasReward, flowTime);
				list.Add(item);
			}
			blockStates.Add(i, list);
		}
		if (m_SelectEffects.Count == 0)
		{
			for (int l = 0; l < 3; l++)
			{
				m_SelectEffects.Add(entity.transform.gameObject.transform.Find(subRoots.get_Item(l) + "/pre_puzzle_tumtable_select_" + subRoots.get_Item(l)));
			}
		}
		if (blockRenderers.Count == 0)
		{
			for (int m = 0; m < 3; m++)
			{
				for (int n = 0; n < 8; n++)
				{
					Transform transform = entity.transform.gameObject.transform.Find($"{subRoots.get_Item(m)}/{3 - m}-{n + 1}");
					MeshRenderer[] array = transform?.GetComponentsInChildren<MeshRenderer>();
					blockRenderers.TryGetValue(m, out var value);
					if (value == null)
					{
						blockRenderers.Add(m, new List<List<MeshRenderer>>());
					}
					if (array != null)
					{
						blockRenderers.get_Item(m).Add(array.ToList());
					}
					else
					{
						blockRenderers.get_Item(m).Add(null);
					}
					Transform item2 = transform?.FindChildRecursive("VFX");
					blockVFXs.TryGetValue(m, out var value2);
					if (value2 == null)
					{
						blockVFXs.Add(m, new List<Transform>());
					}
					blockVFXs.get_Item(m).Add(item2);
				}
			}
		}
		if (centerRenderers.Count != 0)
		{
			return;
		}
		Transform[] componentsInChildren = entity.transform.gameObject.transform.Find("target").GetComponentsInChildren<Transform>(includeInactive: true);
		centerRenderers = new List<Transform>();
		for (int num4 = 0; num4 < componentsInChildren.Length; num4++)
		{
			if (componentsInChildren[num4].name == "VFX")
			{
				centerRenderers.Add(componentsInChildren[num4]);
			}
		}
	}

	private void InitConfigAsset()
	{
		if (m_FlowSpeedConfig.Count <= 0)
		{
			AssetOperation assetOperation = AssetManager.Instance.LoadAssetSync<RotatePlateConfig>("Config/World/Playable/Config/RotatePlateConfig.asset", EAssetOperationModule.World);
			RotatePlateConfig asset = assetOperation.GetAsset<RotatePlateConfig>();
			m_FlowSpeedConfig.Add(0, asset.speed_innie);
			m_FlowSpeedConfig.Add(1, asset.speed_mid);
			m_FlowSpeedConfig.Add(2, asset.speed_out);
			assetOperation.Dispose();
		}
	}

	public void ResetAllEffects()
	{
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		materialPropertyBlock.SetFloat(UVFlowValue, 0f);
		materialPropertyBlock.SetFloat(UVReverse, 0f);
		foreach (KeyValuePair<int, List<List<MeshRenderer>>> blockRenderer in blockRenderers)
		{
			foreach (List<MeshRenderer> item in blockRenderer.Value)
			{
				foreach (MeshRenderer item2 in item)
				{
					item2.AZSetPropertyBlock("RotatePlateData", materialPropertyBlock);
				}
			}
		}
		ResetCircleEffect();
		foreach (KeyValuePair<int, List<Transform>> blockVFX in blockVFXs)
		{
			foreach (Transform item3 in blockVFX.Value)
			{
				item3?.gameObject.SetActive(value: false);
			}
		}
		foreach (Transform centerRenderer in centerRenderers)
		{
			centerRenderer?.gameObject.SetActive(value: false);
		}
	}

	public void ResetCircleEffect()
	{
		foreach (Transform selectEffect in m_SelectEffects)
		{
			selectEffect?.gameObject.SetActive(value: false);
		}
	}

	public void OnRotate(int circle, bool direction)
	{
		List<BlockData> list = blockStates.get_Item(circle);
		for (int i = 0; i < list.Count; i++)
		{
			BlockData value = list.get_Item(i);
			int orientation = value.orientation;
			orientation = CalculateNewOrientation(orientation + (direction ? 1 : (-1)));
			value.orientation = orientation;
			list.set_Item(i, value);
		}
	}

	public void SelectCircle(ERotatePlateCircle selectCircle)
	{
		if (isFlowing)
		{
			return;
		}
		curCircle = (int)selectCircle;
		if (m_SelectEffects == null || m_SelectEffects.Count == 0)
		{
			return;
		}
		foreach (Transform selectEffect in m_SelectEffects)
		{
			selectEffect.gameObject.SetActive(value: false);
		}
		m_SelectEffects.get_Item(curCircle).gameObject.SetActive(value: true);
	}

	public void StopAllDoTween()
	{
		if (runningTween == null)
		{
			return;
		}
		foreach (TweenerCore<Vector3, Vector3, VectorOptions> item in runningTween)
		{
			if (item != null && item.IsPlaying() && item.active)
			{
				item.Kill();
			}
		}
		runningTween.Clear();
	}

	public bool StartFlow(out int rewards, out bool isReverse, out float flowTime)
	{
		bool flag = TryFlow(m_CurInDirection, m_CurrentBlock, out isReverse);
		flowTime = 0.3f;
		if (flag)
		{
			flowTime = m_CurrentBlock.flowTime;
		}
		GetDebugInfo(m_CurrentBlock);
		rewards = rewardCount;
		return flag;
	}

	private bool TryFlow(int inputDirection, BlockData block, out bool isReverse)
	{
		isReverse = false;
		int num = -1;
		int num2 = -1;
		if (block.routes.Count < 4)
		{
			return false;
		}
		for (int i = 0; i < 4; i++)
		{
			if (block.routes.get_Item(i) > 0)
			{
				if (num == -1)
				{
					num = i;
				}
				else if (num2 == -1)
				{
					num2 = i;
				}
			}
		}
		if (num != -1)
		{
			_ = -1;
		}
		if (num == inputDirection)
		{
			m_CurOutDirection = num2;
			if (inputDirection == 1 || (inputDirection == 0 && m_CurOutDirection == 3) || (inputDirection == 2 && m_CurOutDirection != 1))
			{
				isReverse = true;
			}
			if (block.hasReward)
			{
				rewardCount++;
			}
			return true;
		}
		if (num2 == inputDirection)
		{
			m_CurOutDirection = num;
			if (inputDirection == 1 || (inputDirection == 0 && m_CurOutDirection == 3) || (inputDirection == 2 && m_CurOutDirection != 1))
			{
				isReverse = true;
			}
			if (block.hasReward)
			{
				rewardCount++;
			}
			return true;
		}
		return false;
	}

	public int TryGetNextBlock()
	{
		bool flag = false;
		if (m_CurrentBlock.orientation == 0)
		{
			flag = true;
			m_CurOutDirection = 2;
			m_CurrentBlock = GetBlockByPos(ERotatePlateCircle.Outie, 8);
		}
		if (m_CurrentBlock.circle == 0 && m_CurOutDirection == 2 && m_CurrentBlock.orientation == FlowEndPos)
		{
			flowState = EFlowState.Success;
			return 3;
		}
		if (m_CurOutDirection == 0)
		{
			if (m_CurrentBlock.circle != 2)
			{
				m_CurrentBlock = GetBlockByPos((ERotatePlateCircle)(m_CurrentBlock.circle + 1), m_CurrentBlock.orientation);
				m_CurInDirection = Output2InputDirection(m_CurOutDirection);
				GetDebugInfo(m_CurrentBlock);
				flowState = EFlowState.FoundNext;
				return 1;
			}
		}
		else if (m_CurOutDirection == 2)
		{
			if (m_CurrentBlock.circle != 0)
			{
				int circle = m_CurrentBlock.circle - 1;
				if (flag)
				{
					circle = m_CurrentBlock.circle;
				}
				m_CurrentBlock = GetBlockByPos((ERotatePlateCircle)circle, m_CurrentBlock.orientation);
				m_CurInDirection = Output2InputDirection(m_CurOutDirection);
				GetDebugInfo(m_CurrentBlock);
				flowState = EFlowState.FoundNext;
				return 1;
			}
		}
		else
		{
			if (m_CurOutDirection == 3)
			{
				m_CurrentBlock = GetBlockByPos((ERotatePlateCircle)m_CurrentBlock.circle, CalculateNewOrientation(m_CurrentBlock.orientation - 1));
				m_CurInDirection = Output2InputDirection(m_CurOutDirection);
				GetDebugInfo(m_CurrentBlock);
				flowState = EFlowState.FoundNext;
				return 1;
			}
			if (m_CurOutDirection == 1)
			{
				m_CurrentBlock = GetBlockByPos((ERotatePlateCircle)m_CurrentBlock.circle, CalculateNewOrientation(m_CurrentBlock.orientation + 1));
				m_CurInDirection = Output2InputDirection(m_CurOutDirection);
				GetDebugInfo(m_CurrentBlock);
				flowState = EFlowState.FoundNext;
				return 1;
			}
		}
		GetDebugInfo(m_CurrentBlock);
		flowState = EFlowState.NoNext;
		return 2;
	}

	private BlockData GetBlockByPos(ERotatePlateCircle circle, int orientation)
	{
		foreach (BlockData item in blockStates.get_Item((int)circle))
		{
			if (item.orientation == orientation)
			{
				return item;
			}
		}
		MJLog.LogError("龙人转盘 查找块失败 圈{0} 位置{1}", circle, orientation, ELogModule.Playable);
		return default;
	}

	private int CalculateNewOrientation(int oldOrientation)
	{
		int i;
		for (i = oldOrientation % 8; i > 8; i %= 8)
		{
		}
		for (; i <= 0; i += 8)
		{
		}
		return i;
	}

	private int Output2InputDirection(int outputDirection)
	{
		switch (outputDirection)
		{
		case 2:
			return 0;
		case 0:
			return 2;
		case 3:
			return 1;
		case 1:
			return 3;
		default:
			MJLog.LogError("龙人转盘 流出方向错误", ELogModule.Playable);
			return -1;
		}
	}

	private string GetDebugInfo(BlockData block)
	{
		string arg = "";
		switch (block.circle)
		{
		case 0:
			arg = "内圈";
			break;
		case 1:
			arg = "中圈";
			break;
		case 2:
			arg = "外圈";
			break;
		}
		return $"{arg}第{block.orientation}块";
	}
}
