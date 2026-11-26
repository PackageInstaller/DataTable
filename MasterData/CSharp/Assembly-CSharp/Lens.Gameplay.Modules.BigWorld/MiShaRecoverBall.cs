using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.ItemBehaviour;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class MiShaRecoverBall : ItemEntity
{
	private long m_entityTypeFilter;

	private bool m_dieWithSkill;

	private bool m_dieWithInject;

	private Vector3 m_boxSize = Vector3.one;

	private Vector3 m_boxOffset = new Vector3(0f, 0.5f, 0f);

	private float m_updateTime;

	private bool m_dead;

	private float m_dyingTime = 0.5f;

	private ECampTypeFilter m_eCampType;

	private List<int> m_injectElements = new List<int>();

	private int m_effectID = -1;

	private Vector3 m_effectOffset = Vector3.zero;

	private Vector3 m_effectScale = Vector3.one;

	public override void OnReset()
	{
		base.OnReset();
		if (data.isMainControl)
		{
			m_dead = false;
			m_updateTime = 0f;
			m_entityTypeFilter = 0L;
			m_effectID = -1;
			if (m_dieWithSkill)
			{
				handler.skillEventHandler.RemoveSkillStopHandler(OnSkillStopEvent);
			}
			m_injectElements.Clear();
		}
	}

	public override void OnBorn()
	{
		base.OnBorn();
	}

	protected override void LoadConfig()
	{
		base.LoadConfig();
		m_effectOffset.x = data.behaviourData?.GetValue<float>("EffectOffsetX") ?? 0f;
		m_effectOffset.y = data.behaviourData?.GetValue<float>("EffectOffsetY") ?? 0f;
		m_effectOffset.z = data.behaviourData?.GetValue<float>("EffectOffsetZ") ?? 0f;
		m_effectScale.x = data.behaviourData?.GetValue<float>("EffectScale") ?? 1f;
		m_effectScale.y = data.behaviourData?.GetValue<float>("EffectScale") ?? 1f;
		m_effectScale.z = data.behaviourData?.GetValue<float>("EffectScale") ?? 1f;
		string value = data.behaviourData.GetValue<string>("MediaPackName");
		if (TDMediaPackTable.GetMediaPack(value) != null)
		{
			EntityHandle bindHandle = _bindHandle;
			Vector3 effectOffset = m_effectOffset;
			Vector3? customScale = m_effectScale;
			m_effectID = MediaPackUtility.MediaPackPlay(value, bindHandle, -1f, EEffectBindType.Local, "", effectOffset, EEffectBindTarget.Self, isUseWorldEffectScale: false, default, customScale);
		}
		if (!data.isMainControl)
		{
			return;
		}
		int value2 = ((data.itemConfig.skillList.Count > 0) ? 1 : 0);
		data.behaviourData.SetValue("skillSlot", value2);
		data.behaviourData.SetValue("skillCastPos", _bindHandle.entity.transform.position);
		ETargetType targetCampType = (ETargetType)(data.behaviourData?.GetValue<float>("TargetType")).Value;
		m_eCampType = LockUtility.GetTargetCampType(_bindHandle.GetData<AliveData>().campType, targetCampType);
		m_dieWithSkill = data.behaviourData.GetValue<float>("DieWithSkill") == 1f;
		m_dieWithInject = data.behaviourData.GetValue<float>("DieWithInject") == 1f;
		if (m_dieWithSkill)
		{
			handler.skillEventHandler.RegisterSkillStopHandler(OnSkillStopEvent);
		}
		m_dyingTime = data.behaviourData.GetValue<float>("DyingTime");
		_bindHandle.entity.data.SetCorpseTime(m_dyingTime);
		string[] array = data.behaviourData.GetValue<string>("EntityType")?.Split("_");
		if (array != null)
		{
			string[] array2 = array;
			foreach (string s in array2)
			{
				m_entityTypeFilter |= 1L << int.Parse(s);
			}
		}
		m_boxSize.x = data.behaviourData?.GetValue<float>("BoxSizeX") ?? 1f;
		m_boxSize.y = data.behaviourData?.GetValue<float>("BoxSizeY") ?? 1f;
		m_boxSize.z = data.behaviourData?.GetValue<float>("BoxSizeZ") ?? 1f;
		m_boxOffset.x = data.behaviourData?.GetValue<float>("BoxOffsetX") ?? 0f;
		m_boxOffset.y = data.behaviourData?.GetValue<float>("BoxOffsetY") ?? 0f;
		m_boxOffset.z = data.behaviourData?.GetValue<float>("BoxOffsetZ") ?? 0f;
		string[] array3 = data.behaviourData.GetValue<string>("InjectElements")?.Split("_");
		if (array3 != null)
		{
			string[] array2 = array3;
			foreach (string s2 in array2)
			{
				m_injectElements.Add(int.Parse(s2));
			}
		}
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		if (!m_hasLoadedConfig || !data.isMainControl || m_dead)
		{
			return;
		}
		m_updateTime += data.deltaTime;
		if (m_updateTime < 0.1f)
		{
			return;
		}
		m_updateTime = 0f;
		List<EntityHandle> allEntitiesByCampMask = EntityManager.GetAllEntitiesByCampMask(m_eCampType);
		for (int i = 0; i < allEntitiesByCampMask.Count; i++)
		{
			AliveEntity entity = allEntitiesByCampMask.get_Item(i).GetEntity<AliveEntity>();
			if (entity == null || entity.data.aliveState != EEntityAliveState.Alive || !entity.data.banishProperty.canBeSelected || !entity.data.active || (m_entityTypeFilter & (1L << (int)entity.data.entityType)) == 0L || !IsBoxIntersectWithCapsule(entity))
			{
				continue;
			}
			ItemBehaviourUtil.CastSkill(this);
			foreach (int injectElement in m_injectElements)
			{
				ConfigObject element = SkillConfigManager.GetElement(injectElement);
				if (!(element == null))
				{
					CustomBattleVerifyInfo verifyInfo = new CustomBattleVerifyInfo
					{
						skillVerifyType = SkillVerifyType.SkillVerifyTypeSkill,
						source_id = data.configId,
						opTime = (ulong)TimeUtility.NowMillisecond
					};
					IElement element2 = ElementRuntimeTypeMap.ParseToElement(element);
					element2.SetExecutor(_bindHandle.GetData<AliveData>().owner, entity.BindHandle, _bindHandle.GetData<AliveData>().owner);
					element2?.Parse(element, new SkillSourceStruct(data.ownSkillId, 0, BuffService.BuildSourceParam(ElemSourceBehaviorType.ElemSourceBehaviorTypeNone, data.configId)), verifyInfo);
					entity.Execute(element2);
				}
			}
			if (m_dieWithInject)
			{
				data.summonProperty?.summonAgent?.DieWithKilled();
			}
			break;
		}
	}

	public override void StartDie(CommonSummonAgent.ESummonDieType summonDieType)
	{
		if (!m_dead)
		{
			m_dead = true;
			if (m_effectID > 0)
			{
				MediaPackUtility.MediaPackRemove(_bindHandle, m_effectID);
			}
			m_effectID = -1;
		}
	}

	private bool IsBoxIntersectWithCapsule(AliveEntity entity)
	{
		float radius = entity.characterMovement.radius;
		Vector3 vector = entity.data.transform.position + entity.data.transform.rotation * entity.characterMovement.rootTransformOffset;
		Vector3 point = vector + Vector3.up * radius;
		Vector3 point2 = vector + Vector3.up * (entity.characterMovement.height - radius);
		Vector3 vector2 = transform.InverseTransformPoint(point) - m_boxOffset;
		Vector3 vector3 = transform.InverseTransformPoint(point2) - m_boxOffset;
		Vector3 vector4 = m_boxSize * 0.5f + new Vector3(radius, radius, radius);
		if (Mathf.Abs(vector2.x) <= vector4.x && Mathf.Abs(vector2.y) <= vector4.y && Mathf.Abs(vector2.z) <= vector4.z)
		{
			return true;
		}
		if (Mathf.Abs(vector3.x) <= vector4.x && Mathf.Abs(vector3.y) <= vector4.y && Mathf.Abs(vector3.z) <= vector4.z)
		{
			return true;
		}
		Vector3 vector5 = vector3 - vector2;
		float num = 0f;
		float num2 = 1f;
		for (int i = 0; i < 3; i++)
		{
			float num3 = vector5.get_Item(i);
			float num4 = vector2.get_Item(i);
			float num5 = vector4.get_Item(i);
			if (Mathf.Abs(num3) < 1E-06f)
			{
				if (num4 < 0f - num5 || num4 > num5)
				{
					return false;
				}
				continue;
			}
			float num6 = 1f / num3;
			float num7 = (0f - num5 - num4) * num6;
			float num8 = (num5 - num4) * num6;
			if (num7 > num8)
			{
				float num9 = num7;
				num7 = num8;
				num8 = num9;
			}
			num = Mathf.Max(num, num7);
			num2 = Mathf.Min(num2, num8);
			if (num > num2)
			{
				return false;
			}
		}
		return true;
	}

	private void OnSkillStopEvent(SkillStopInfo info)
	{
		handler.skillEventHandler.RemoveSkillStopHandler(OnSkillStopEvent);
		data.summonProperty?.summonAgent?.DieWithKilled();
	}
}
