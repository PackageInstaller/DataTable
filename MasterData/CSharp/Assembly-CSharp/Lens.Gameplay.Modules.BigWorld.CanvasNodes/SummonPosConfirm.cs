using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cinemachine.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Lens.Gameplay.Modules.BigWorld.KiBoVersus.Ai;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("KiBo")]
[Description("召唤位置赋值")]
[Name("确定召唤地点", 0)]
public class SummonPosConfirm : ActionTask
{
	public enum SummonType
	{
		[InspectorName("最靠近我方本阵的敌方奇波位置前方N米")]
		nearstToBaseTowner = 1,
		[InspectorName("我方本阵附近")]
		nearbyBaseTowner = 2,
		[InspectorName("我方受到攻击的对战设施附近")]
		nearbyTowner = 4,
		[InspectorName("我方召唤区域前沿")]
		summonAreaForward = 8
	}

	[Name("召唤策略", 0)]
	public SummonType summonType;

	[Name("前方N米,前方指向本阵", 0)]
	[ShowIf("summonType", 1, false)]
	public BBParameter<float> nearstToBaseTownerOffset;

	[Name("偏移", 0)]
	[ShowIf("summonType", 6, true)]
	public BBParameter<Vector2> posOffset;

	[Name("对战设施位置", 0)]
	[ShowIf("summonType", 12, true)]
	public BBParameter<Vector3> townerPos;

	[Name("是否最近(没有塔的不要勾选，比如擂台)", 0)]
	[ShowIf("summonType", 8, false)]
	public BBParameter<bool> isShortest;

	[Name("横向N米偏差值", 0)]
	[ShowIf("summonType", 8, false)]
	public BBParameter<float> summonAreaForwardOffset;

	[Name("召唤位置", 0)]
	public BBParameter<Vector3> summonPos = Vector3.positiveInfinity;

	private List<EntityHandle> kibos;

	private EntityHandle selfBaseTowerEntity;

	private EntityHandle enemyBaseTowerEntity;

	private List<Vector3> linePosList;

	protected override void OnExecute()
	{
		SummonType summonType = this.summonType;
		if ((uint)(summonType - 1) <= 1u || summonType == SummonType.nearbyTowner)
		{
			GetBaseTowner();
		}
		Vector3 value = CalculatePos(this.summonType);
		summonPos.value = value;
	}

	protected override void OnUpdate()
	{
		ECampType campType = ECampType.Red;
		switch (KiboDuelAPI.kiboDuelType)
		{
		case ClientKiboDuelType.KiboDuel_PVE:
			campType = ECampType.Red;
			break;
		case ClientKiboDuelType.NestCoop_PVE:
		case ClientKiboDuelType.KiboRing_PVE:
			campType = entity.entity.data.campType;
			break;
		case ClientKiboDuelType.KiboDuel_PVP:
		case ClientKiboDuelType.NestCoop_PVP:
		case ClientKiboDuelType.KiboRing_PVP:
			campType = entity.entity.data.campType;
			break;
		}
		EndAction(summonPos.value != Vector3.positiveInfinity && KiboDuelAPI.IsInSummonArea(campType, summonPos.value));
	}

	private void GetBaseTowner()
	{
		if (kibos == null)
		{
			kibos = new List<EntityHandle>();
		}
		else
		{
			kibos.Clear();
		}
		ECampType eCampType = ECampType.Red;
		switch (KiboDuelAPI.kiboDuelType)
		{
		case ClientKiboDuelType.KiboDuel_PVE:
			eCampType = ECampType.Red;
			break;
		case ClientKiboDuelType.KiboDuel_PVP:
			eCampType = entity.entity.data.campType;
			break;
		case ClientKiboDuelType.NestCoop_PVE:
		case ClientKiboDuelType.NestCoop_PVP:
			eCampType = entity.entity.data.campType;
			break;
		case ClientKiboDuelType.KiboRing_PVE:
		case ClientKiboDuelType.KiboRing_PVP:
			MJLog.LogError("擂台玩法没有对战设施，策划行为树配置错误，请检查");
			break;
		}
		EntityManager.GetKiBoList(kibos, EEntityType.BaseTower);
		foreach (EntityHandle kibo in kibos)
		{
			if (kibo.entity.data.campType == eCampType)
			{
				selfBaseTowerEntity = kibo;
			}
			else
			{
				enemyBaseTowerEntity = kibo;
			}
		}
	}

	private Vector3 CalculatePos(SummonType type)
	{
		Vector3 result = Vector3.positiveInfinity;
		switch (type)
		{
		case SummonType.nearstToBaseTowner:
		{
			if (selfBaseTowerEntity == null || !selfBaseTowerEntity.IsValid())
			{
				return result;
			}
			if (kibos == null)
			{
				kibos = new List<EntityHandle>();
			}
			else
			{
				kibos.Clear();
			}
			EntityManager.GetKiBoList(kibos, EEntityType.KiBo);
			Vector3 vector3 = Vector3.positiveInfinity;
			float num8 = float.MaxValue;
			ECampType eCampType = ECampType.Blue;
			switch (KiboDuelAPI.kiboDuelType)
			{
			case ClientKiboDuelType.KiboDuel_PVE:
				eCampType = ECampType.Blue;
				break;
			case ClientKiboDuelType.NestCoop_PVE:
			{
				EntityHandle kiBoBoss = EntityManager.GetKiBoBoss();
				kibos.Add(kiBoBoss);
				if (entity.entity.data.campType == ECampType.Blue)
				{
					eCampType = ECampType.Red;
				}
				else if (entity.entity.data.campType == ECampType.Red)
				{
					eCampType = ECampType.Blue;
				}
				break;
			}
			case ClientKiboDuelType.KiboDuel_PVP:
			case ClientKiboDuelType.NestCoop_PVP:
			case ClientKiboDuelType.KiboRing_PVP:
				eCampType = ((entity.entity.data.campType == KiboDuelDefine.SelfCamp) ? KiboDuelDefine.EnemyCamp : KiboDuelDefine.SelfCamp);
				break;
			}
			foreach (EntityHandle kibo in kibos)
			{
				if (kibo.entity.data.campType == eCampType)
				{
					float num9 = Vector3.Distance(selfBaseTowerEntity.entity.transform.position, kibo.entity.transform.position);
					if (num9 < num8 && !kibo.entity.transform.position.IsInfinityOrNaN())
					{
						num8 = num9;
						vector3 = kibo.entity.transform.position;
					}
				}
			}
			if (vector3 == Vector3.positiveInfinity)
			{
				return vector3;
			}
			result = vector3 + (selfBaseTowerEntity.entity.transform.position - vector3).normalized * nearstToBaseTownerOffset.value;
			break;
		}
		case SummonType.nearbyBaseTowner:
		{
			if (selfBaseTowerEntity == null || !selfBaseTowerEntity.IsValid())
			{
				return result;
			}
			Vector3 vector4 = Vector3.zero;
			switch (KiboDuelAPI.kiboDuelType)
			{
			case ClientKiboDuelType.KiboDuel_PVE:
			case ClientKiboDuelType.KiboDuel_PVP:
				if (enemyBaseTowerEntity == null)
				{
					return result;
				}
				vector4 = (enemyBaseTowerEntity.entity.transform.position - selfBaseTowerEntity.entity.transform.position).toXZ().normalized;
				break;
			case ClientKiboDuelType.NestCoop_PVE:
			{
				Vector3 endPos = KiboDuelAPI.GetMapData().GetEndPos(ECampType.Blue);
				Vector3 endPos2 = KiboDuelAPI.GetMapData().GetEndPos(ECampType.Red);
				vector4 = ((entity.entity.data.campType != ECampType.Blue) ? (endPos2 - endPos).toXZ().normalized : (endPos - endPos2).toXZ().normalized);
				break;
			}
			}
			Vector3 normalized3 = Vector3.Cross(vector4, Vector3.up).normalized;
			result = selfBaseTowerEntity.entity.transform.position + posOffset.value.x * vector4 + posOffset.value.y * normalized3;
			break;
		}
		case SummonType.nearbyTowner:
		{
			Vector3 zero = Vector3.zero;
			zero = ((enemyBaseTowerEntity == null || !enemyBaseTowerEntity.IsValid()) ? KiboDuelAPI.GetMapData().GetEndPos(entity.entity.data.campType) : enemyBaseTowerEntity.entity.transform.position);
			Vector3 normalized = (zero - townerPos.value).toXZ().normalized;
			Vector3 normalized2 = Vector3.Cross(normalized, Vector3.up).normalized;
			result = townerPos.value + posOffset.value.x * normalized + posOffset.value.y * normalized2;
			break;
		}
		case SummonType.summonAreaForward:
		{
			if (linePosList == null)
			{
				linePosList = new List<Vector3>();
			}
			else
			{
				linePosList.Clear();
			}
			switch (KiboDuelAPI.kiboDuelType)
			{
			case ClientKiboDuelType.KiboDuel_PVE:
				AzurWorld.KiBoDuelSceneMgr.GetSummonAreaLinePosList(ECampType.Red, linePosList);
				break;
			case ClientKiboDuelType.NestCoop_PVE:
			case ClientKiboDuelType.NestCoop_PVP:
				AzurWorld.NestCoopKiboDuelMgr.GetSummonAreaLinePosList(entity.entity.data.campType, linePosList);
				break;
			case ClientKiboDuelType.KiboRing_PVE:
				if (entity.entity.data.entityType == EEntityType.Hero)
				{
					TDKiboDuelMap tdKiboDuelMap = KiboDuelAPI.GetMapData().tdKiboDuelMap;
					return TDWorldPosPathTable.GetData(tdKiboDuelMap.prefabID, tdKiboDuelMap.summonPos1.get_Item(1), tdKiboDuelMap.summonPos1.get_Item(2)).posPoint.ToVec3();
				}
				AzurWorld.kiboRingSimulatorSceneMgr.GetSummonAreaLinePosList(entity.entity.data.campType, linePosList);
				break;
			case ClientKiboDuelType.KiboDuel_PVP:
				AzurWorld.KiBoDuelSceneMgr.GetSummonAreaLinePosList(entity.entity.data.campType, linePosList);
				break;
			case ClientKiboDuelType.KiboRing_PVP:
				AzurWorld.KiboDuelArenaMgr.GetSummonAreaLinePosList(entity.entity.data.campType, linePosList);
				break;
			}
			if (linePosList.Count <= 1)
			{
				break;
			}
			float num = Vector3.Distance(linePosList.get_Item(0), linePosList.get_Item(1));
			if (num < 0.0001f)
			{
				return result;
			}
			float num2 = 2f / num;
			float num3 = 1f - num2;
			if (isShortest.value)
			{
				float num4 = float.MaxValue;
				float num5 = 0f;
				for (int i = 1; i < linePosList.Count; i++)
				{
					Vector3 vector = linePosList.get_Item(i - 1);
					Vector3 vector2 = linePosList.get_Item(i);
					Vector3 value = townerPos.value;
					float num6 = value.ClosestPointOnSegment(vector, vector2);
					float num7 = Vector3.SqrMagnitude(Vector3.Lerp(vector, vector2, num6) - value);
					if (num7 < num4)
					{
						num4 = num7;
						num5 = num6;
					}
				}
				result = ((KiboVersusAIUtility.lastSummonLerp == 0f) ? Vector3.Lerp(t: KiboVersusAIUtility.lastSummonLerp = Mathf.Clamp(num2, num3, num5), a: linePosList.get_Item(0), b: linePosList.get_Item(1)) : ConstraintSpace(num, num5, num2, num3));
			}
			else if (KiboVersusAIUtility.lastSummonLerp != 0f)
			{
				float closestLerp = Random.Range(num2, num3);
				result = ConstraintSpace(num, closestLerp, num2, num3);
			}
			else
			{
				result = Vector3.Lerp(t: KiboVersusAIUtility.lastSummonLerp = Random.Range(num2, num3), a: linePosList.get_Item(0), b: linePosList.get_Item(1));
			}
			break;
		}
		}
		return result;
	}

	private Vector3 ConstraintSpace(float lineLength, float closestLerp, float start, float end)
	{
		Vector3 positiveInfinity = Vector3.positiveInfinity;
		float num = summonAreaForwardOffset.value / lineLength;
		if (closestLerp >= KiboVersusAIUtility.lastSummonLerp)
		{
			if (closestLerp - KiboVersusAIUtility.lastSummonLerp >= num && start <= closestLerp && closestLerp <= end)
			{
				KiboVersusAIUtility.lastSummonLerp = closestLerp;
				return Vector3.Lerp(linePosList.get_Item(0), linePosList.get_Item(1), closestLerp);
			}
			float num2 = KiboVersusAIUtility.lastSummonLerp + num;
			if (num2 > end)
			{
				float num3 = end - KiboVersusAIUtility.lastSummonLerp;
				return Vector3.Lerp(t: KiboVersusAIUtility.lastSummonLerp = start + num - num3, a: linePosList.get_Item(0), b: linePosList.get_Item(1));
			}
			KiboVersusAIUtility.lastSummonLerp = num2;
			return Vector3.Lerp(linePosList.get_Item(0), linePosList.get_Item(1), num2);
		}
		if (KiboVersusAIUtility.lastSummonLerp - closestLerp >= num && start <= closestLerp && closestLerp <= end)
		{
			KiboVersusAIUtility.lastSummonLerp = closestLerp;
			return Vector3.Lerp(linePosList.get_Item(0), linePosList.get_Item(1), closestLerp);
		}
		float num4 = KiboVersusAIUtility.lastSummonLerp - num;
		if (num4 < start)
		{
			float num5 = KiboVersusAIUtility.lastSummonLerp - start;
			return Vector3.Lerp(t: KiboVersusAIUtility.lastSummonLerp = end - (num - num5), a: linePosList.get_Item(0), b: linePosList.get_Item(1));
		}
		KiboVersusAIUtility.lastSummonLerp = num4;
		return Vector3.Lerp(linePosList.get_Item(0), linePosList.get_Item(1), num4);
	}
}
