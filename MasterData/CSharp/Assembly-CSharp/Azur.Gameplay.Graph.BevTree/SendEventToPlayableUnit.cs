using Azur.Gameplay.Core;
using Azur.Gameplay.Graph.Blueprint;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("通用玩法 向玩法蓝图发送事件", 0)]
[Description("向指定id的玩法或entity所属的玩法主蓝图发送事件，旧玩法可用【通用玩法 接收内部事件】接收事件，新玩法用AzurWorld.PlayableUnitMgr注册事件监听")]
public class SendEventToPlayableUnit : CommonOneBaseAction
{
	[Name("玩法ID", 0)]
	[ShowIf("m_UsingNewTypePlayableStruct", 0, false)]
	public BBParameter<int> m_PlayableId;

	[Name("事件ID", 0)]
	[ShowIf("m_UsingNewTypePlayableStruct", 0, false)]
	public BBParameter<int> m_ValueEventId;

	[Name("DataInt", 0)]
	public BBParameter<int> m_DataInt;

	[Name("DataFloat", 0)]
	public BBParameter<float> m_DataFloat;

	[Name("DataStr", 0)]
	public BBParameter<string> m_DataStr;

	[Name("是否为新玩法结构(永远成功)", 0)]
	public BBParameter<bool> m_IsNewTypePlayableObject;

	[Name("新玩法结构事件名", 0)]
	[ShowIf("m_UsingNewTypePlayableStruct", 1, false)]
	public BBParameter<EPlayableEvent> m_NewTypeEvent;

	private bool m_UsingNewTypePlayableStruct => m_IsNewTypePlayableObject?.value ?? false;

	protected override string info
	{
		get
		{
			if (!m_UsingNewTypePlayableStruct)
			{
				return $"向玩法蓝图发送事件 [{m_ValueEventId.value}]";
			}
			return $"向玩法蓝图发送事件 [{m_NewTypeEvent.value}]";
		}
	}

	protected override bool OnPlay()
	{
		if (m_UsingNewTypePlayableStruct)
		{
			return DispatchEvent();
		}
		PlayableUnit playableUnit = null;
		BBParameter<int> playableId = m_PlayableId;
		if (playableId != null && playableId.value > 0)
		{
			playableUnit = AzurWorld.PlayableUnitMgr.GetUnit(m_PlayableId.value);
		}
		if (playableUnit == null && entity != null)
		{
			WorldEntity worldEntity = entity.GetEntity<WorldEntity>();
			if (worldEntity != null)
			{
				if (PlayableObjectHelper.TryGetEntityPlayableObject(worldEntity, out var iPlayableObject))
				{
					playableUnit = iPlayableObject.belongUnit;
				}
			}
			else
			{
				MonsterEntity monsterEntity = entity.GetEntity<MonsterEntity>();
				if (monsterEntity != null && PlayableObjectHelper.TryGetAzurUnitPlayableObject(monsterEntity.data.BelongGroup, out var iPlayableObject2))
				{
					playableUnit = iPlayableObject2.belongUnit;
				}
			}
		}
		if (playableUnit == null)
		{
			MJLog.LogError("SendEventToPlayableUnit 找不到目标玩法, 所属entity: {0},配置玩法id:{1}", entity, m_PlayableId?.value, ELogModule.Graph);
			return false;
		}
		PlayableGraphHelper.PlayableTriggerEvent(playableUnit, PlayableTargetType.PlayableUnit, m_ValueEventId.value, -1, m_DataInt.value, m_DataStr.value, m_DataFloat.value);
		return true;
	}

	private bool DispatchEvent()
	{
		AzurWorld.PlayableUnitMgr.Dispatch(m_NewTypeEvent.value, VarList.Get() < m_DataInt.value < m_DataFloat.value < (m_DataStr.value ?? ""));
		return true;
	}
}
