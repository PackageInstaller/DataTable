using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("千代行艺演玩法 初始化", 0)]
[Category("世界/玩法")]
[Description("初始化千代行艺演玩法")]
public class ChiyoPerformanceInitNode : WorldFlowNode
{
	public BBParameter<ChiyoPerformance> chiyoPerformance;

	private FlowInput m_FlowInput;

	private FlowOutput m_Out;

	public bool isDebug;

	public ValueInput<int> rootEntityId;

	public BBParameter<string> waveConfigIdListStr;

	public BBParameter<string> startPointStr;

	public BBParameter<string> startVelocityStr;

	public BBParameter<float> prepareTime;

	public BBParameter<float> loseDelayTime;

	public BBParameter<int> waveScore;

	protected override void RegisterPorts()
	{
		m_FlowInput = AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("Out");
		rootEntityId = AddValueInput<int>("rootEntityId");
	}

	private void OnFlowInput(Flow f)
	{
		if (this.chiyoPerformance == null || this.chiyoPerformance.value == null)
		{
			MJLog.LogError("千代行艺演 初始化节点初始化失败,没有配置玩法数据块!", ELogModule.Playable);
			m_Out.Call(f);
			return;
		}
		ChiyoPerformance value = this.chiyoPerformance.value;
		ChiyoPerformance chiyoPerformance = value;
		if (chiyoPerformance.waveConfigIdList == null)
		{
			chiyoPerformance.waveConfigIdList = new BBParameter<List<int>>();
		}
		BBParameter<List<int>> waveConfigIdList = value.waveConfigIdList;
		if (waveConfigIdList.value == null)
		{
			List<int> list = (waveConfigIdList.value = new List<int>());
		}
		if (value.waveConfigIdList.value.Count == 0 && !string.IsNullOrEmpty(waveConfigIdListStr?.value))
		{
			waveConfigIdListStr.value.ToListInt(value.waveConfigIdList.value);
		}
		if (value.waveConfigIdList.value.Count == 0)
		{
			MJLog.LogError("千代行艺演 初始化节点初始化失败,波次id list为空!", ELogModule.Playable);
			m_Out.Call(f);
			return;
		}
		chiyoPerformance = value;
		if (chiyoPerformance.rootTransformEntity == null)
		{
			chiyoPerformance.rootTransformEntity = new BBParameter<EntityWrap>();
		}
		if (value.rootTransformEntity.value.entity == null)
		{
			EntityHandle entityHandle = EntityManager.GetAliveEntity(rootEntityId.value);
			AliveEntity aliveEntity = null;
			if (rootEntityId != null)
			{
				aliveEntity = entityHandle.GetEntity<AliveEntity>();
			}
			if (aliveEntity == null)
			{
				MJLog.LogError("千代行艺演 初始化节点初始化失败,没有配置根entity!", ELogModule.Playable);
				m_Out.Call(f);
				return;
			}
			value.rootTransformEntity.value = new EntityWrap
			{
				entity = entityHandle
			};
		}
		Vector2 startPoint = Vector2.zero;
		if (!string.IsNullOrEmpty(startPointStr?.value))
		{
			startPoint = TableHelper.ToVector2(startPointStr.value);
		}
		Vector2 startVelocity = Vector2.zero;
		if (!string.IsNullOrEmpty(startVelocityStr?.value))
		{
			startVelocity = TableHelper.ToVector2(startVelocityStr.value);
		}
		ChiyoInitData initData = new ChiyoInitData
		{
			startPoint = startPoint,
			startVelocity = startVelocity,
			prepareTime = (prepareTime?.value ?? 0f),
			loseDelayTime = (loseDelayTime?.value ?? 0f),
			waveScore = (waveScore?.value ?? 0)
		};
		ChiyoDebugViewInitData chiyoDebugViewInitData = ClassManager.Get<ChiyoDebugViewInitData>();
		value.Init(chiyoDebugViewInitData, initData);
		ClassManager.Free(chiyoDebugViewInitData);
		m_Out.Call(f);
	}
}
