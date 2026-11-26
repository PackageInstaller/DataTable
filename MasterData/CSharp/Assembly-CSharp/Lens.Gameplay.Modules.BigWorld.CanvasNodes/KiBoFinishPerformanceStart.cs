using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Misc;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo/KiBoPVE/Action")]
[Description("奇波战场结算表现开始")]
[Name("奇波战场结算表现开始", 0)]
public class KiBoFinishPerformanceStart : ActionTask
{
	private const string TIMELINE_PATH = "Timeline/SkillTimeline/500314_Camera@Skill1.prefab";

	private const int IMMUNE_ELEMENT_ID = 10971;

	[Name("结束方式", 0)]
	public EBattlerServerFinishType finishType;

	private float m_time;

	private AssetOperation m_timelineHandle;

	private ITimeline m_timeline;

	protected override string info => "奇波战场结算表现开始";

	protected override void OnExecute()
	{
		m_time = 0f;
		Transform parent = null;
		switch (finishType)
		{
		case EBattlerServerFinishType.Win:
		{
			parent = EntityManager.GetBaseTower(KiboDuelDefine.EnemyCamp).entity.transform.GetRawTransform();
			EntityHandle baseTower2 = EntityManager.GetBaseTower(KiboDuelDefine.SelfCamp);
			AliveElementSystem.InjectElement(10971, 0, baseTower2.entity.data.entityId, baseTower2.entity.data.entityId, AddElementStruct.DEFAULT, new CustomBattleVerifyInfo
			{
				skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem,
				source_id = 13L,
				opTime = (ulong)TimeUtility.NowMillisecond
			}, null, 0, null, 0, 0uL);
			break;
		}
		case EBattlerServerFinishType.Defeat:
		{
			parent = EntityManager.GetBaseTower(KiboDuelDefine.SelfCamp).entity.transform.GetRawTransform();
			EntityHandle baseTower = EntityManager.GetBaseTower(KiboDuelDefine.EnemyCamp);
			AliveElementSystem.InjectElement(10971, 0, baseTower.entity.data.entityId, baseTower.entity.data.entityId, AddElementStruct.DEFAULT, new CustomBattleVerifyInfo
			{
				skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem,
				source_id = 13L,
				opTime = (ulong)TimeUtility.NowMillisecond
			}, null, 0, null, 0, 0uL);
			break;
		}
		}
		m_timelineHandle = AssetManager.Instance.LoadAssetSync<GameObject>("Timeline/SkillTimeline/500314_Camera@Skill1.prefab", EAssetOperationModule.Battle);
		if (m_timelineHandle.Success)
		{
			GameObject result = AzurAssets.Instantiate(m_timelineHandle.GetAsset<GameObject>(), isAsync: false, parent).Result;
			result.transform.SetParent(null);
			KiboDuelAPI.SetPerformanceObj(result);
			m_timeline = result.GetComponent<TimelineControl>();
			if (m_timeline == null)
			{
				EndAction(success: false);
			}
		}
		else
		{
			EndAction(success: false);
		}
		foreach (EntityHandle kiBo in EntityManager.GetKiBoList(EEntityType.KiBo))
		{
			kiBo.GetEntity<AliveEntity>().ai.StopBehaviour();
		}
		AliveEntity obj = EntityManager.ControllingHeroEntity.entity as AliveEntity;
		obj.data.controlProperty.SetCanMove(canMove: false);
		obj.data.controlProperty.SetCanRotate(canRotate: false);
		obj.data.controlProperty.SetCanAttack(canAttack: false);
		obj.data.controlProperty.SetCanSkill(canSkill: false);
		EntityManager.MainPlayer.entity.Transmit(ETransmitType.KiBoSummonCancel, null);
		WorldAdapter.HideKiboDuelPage();
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		m_time += ownerSystem.deltaTime;
		if (m_time < m_timeline.duration)
		{
			m_timeline.SetTime(m_time);
			return;
		}
		m_timelineHandle.Dispose();
		m_timelineHandle = default;
		m_timeline = null;
		EndAction(success: true);
	}
}
