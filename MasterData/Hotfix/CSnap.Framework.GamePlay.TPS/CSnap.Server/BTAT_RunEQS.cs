using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Server;

[Name("运行EQS", 0)]
[Description("选择一个EQS运行，配置其参数")]
[Category("行为树/技能")]
public class BTAT_RunEQS : BT_ActionTask
{
	[EnvQueryWrapper]
	[SerializeField]
	[Name("EQS模板配置", 0)]
	public EnvQueryWrapper wrapper;

	[Name("开启调试", 0)]
	public bool EnableDebug;

	[Name("排除后处理方法", 0)]
	public List<EEnvQueryPostModifyMethod> ExcludePostModifyMethods = new List<EEnvQueryPostModifyMethod>();

	[Name("查询前释放区域和掩体", 0)]
	public BBParameter<bool> ReleaseAreaAndWaypoint = false;

	private bool m_Success;

	[Name("存储位置到黑板", 0)]
	public BBParameter<Vector3> StoreLocation;

	public override void OnCreate(ITaskSystem ownerSystem)
	{
		base.OnCreate(ownerSystem);
		wrapper = new EnvQueryWrapper(blackboard);
	}

	protected override void OnExecute()
	{
		base.OnExecute();
		m_Success = false;
		_ = ReleaseAreaAndWaypoint.value;
		m_Success = wrapper.StartQuery(Context);
		if (m_Success)
		{
			if (Context.OwnerEntity.GetComponent<MonsterInfoComponent, Game>().InstanceInfo.EQSLimitDis)
			{
				FilterItemsByDisengageDistance();
			}
			EEnvQueryPostModifyMethod eEnvQueryPostModifyMethod = EEnvQueryPostModifyMethod.None;
			foreach (EEnvQueryPostModifyMethod excludePostModifyMethod in ExcludePostModifyMethods)
			{
				eEnvQueryPostModifyMethod |= excludePostModifyMethod;
			}
			wrapper.QueryBase.ExcludePostModifyMethods = eEnvQueryPostModifyMethod;
			wrapper.QueryBase.UpdateQuery();
			if (StoreLocation != null && wrapper.QueryBase.BestResult != null)
			{
				if (wrapper.QueryBase.Generator.GetType() == typeof(EnvQueryGeneratorWaypoint))
				{
					StoreLocation.value = wrapper.QueryBase.BestResult.GetWorldPositionNoProjection();
				}
				else
				{
					StoreLocation.value = wrapper.QueryBase.BestResult.GetWorldPosition();
				}
			}
			wrapper.QueryBase.Clear();
		}
		EndAction(m_Success);
	}

	private void FilterItemsByDisengageDistance()
	{
		EnvQuery envQuery = wrapper.QueryBase as EnvQuery;
		if (envQuery == null || envQuery.envQueryItems == null)
		{
			return;
		}
		Vector3 referencePoint = GetReferencePoint();
		float maxDistance = GetMaxDistance();
		if (maxDistance <= 0f)
		{
			return;
		}
		float num = maxDistance * maxDistance;
		foreach (EnvQueryItem envQueryItem2 in envQuery.envQueryItems)
		{
			if (envQueryItem2 != null && (envQueryItem2.GetWorldPosition() - referencePoint).sqrMagnitude > num)
			{
				envQueryItem2.IsValid = false;
			}
		}
		bool flag = false;
		foreach (EnvQueryItem envQueryItem3 in envQuery.envQueryItems)
		{
			if (envQueryItem3 != null && envQueryItem3.IsValid)
			{
				flag = true;
				break;
			}
		}
		if (flag || envQuery.envQueryItems.Count <= 0)
		{
			return;
		}
		EnvQueryItem envQueryItem = null;
		float num2 = float.MaxValue;
		foreach (EnvQueryItem envQueryItem4 in envQuery.envQueryItems)
		{
			if (envQueryItem4 != null)
			{
				float sqrMagnitude = (envQueryItem4.GetWorldPosition() - referencePoint).sqrMagnitude;
				if (sqrMagnitude < num2)
				{
					num2 = sqrMagnitude;
					envQueryItem = envQueryItem4;
				}
			}
		}
		if (envQueryItem != null)
		{
			envQueryItem.IsValid = true;
		}
	}

	private Vector3 GetReferencePoint()
	{
		return Context.OwnerEntity.GetComponent<MonsterInfoComponent, Game>().SpawnInfo.SpawnPos.ToVector3();
	}

	private float GetMaxDistance()
	{
		Context.OwnerEntity.GetComponent<AICombatComponent, Game>();
		return Context.OwnerEntity.GetComponent<MonsterInfoComponent, Game>().BaseProperty.DisengagementDistance;
	}
}
