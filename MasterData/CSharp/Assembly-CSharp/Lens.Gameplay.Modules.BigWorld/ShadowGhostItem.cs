using Lens.Framework.Avatar;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.WorldScene;
using Lens.Gameplay.Modules.BigWorld.ItemBehaviour;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class ShadowGhostItem : ItemEntity
{
	private bool m_NeedMove;

	private const float accelerate = 125f;

	private const float maxSpeed = 50f;

	private const float maxMoveDistance = 10f;

	private float curSpeed;

	private float m_MoveDistance;

	public override void OnReset()
	{
		base.OnReset();
		handler?.boardCastEventHandler.Remove(OnReceiveBroadCastEvent);
		m_NeedMove = false;
		curSpeed = 0f;
		m_MoveDistance = 0f;
	}

	public override void OnBorn()
	{
		base.OnBorn();
		if (data.isMainControl)
		{
			handler.boardCastEventHandler.Add(OnReceiveBroadCastEvent);
			model.agentProxy.Get<RenderBevAgent>().ApplyLayerIndex(7, ERenderLayer.Default);
			Entity entity = data.owner?.entity?.data.lockTarget?.entity;
			string stateName = "Skill3";
			m_NeedMove = false;
			if (entity != null && (entity.data.GetPosition() - transform.position).sqrMagnitude >= 81f)
			{
				stateName = "Skill3_Front";
				m_NeedMove = true;
			}
			Animator animator = model.Get<Animator>();
			if (animator != null)
			{
				animator.CrossFade(stateName, 0f);
			}
			if (!m_NeedMove)
			{
				ItemBehaviourUtil.CastSkill(this);
			}
		}
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
		if (!m_hasLoadedConfig || !data.isMainControl || !m_NeedMove)
		{
			return;
		}
		Entity entity = data.owner?.entity?.data.lockTarget?.entity;
		if (entity == null)
		{
			m_NeedMove = false;
			ItemBehaviourUtil.CastSkill(this);
			return;
		}
		Vector3 position = entity.transform.position;
		Vector3 position2 = transform.position;
		WorldSceneManager.GetPositionHeight(position, out var height, out var waterDepth);
		if (waterDepth > 0f)
		{
			position.y = height + waterDepth;
		}
		else
		{
			position.y = height;
		}
		Vector3 vector = position - position2;
		_ = vector.magnitude;
		if (curSpeed < 50f)
		{
			curSpeed += 125f * data.deltaTime;
		}
		curSpeed = math.min(curSpeed, 50f);
		Vector3 velocity = vector.normalized * curSpeed;
		m_MoveDistance += velocity.magnitude * data.deltaTime;
		if (m_MoveDistance >= 10f)
		{
			m_NeedMove = false;
			ItemBehaviourUtil.CastSkill(this);
		}
		else
		{
			Translate(velocity);
		}
	}

	protected override void LoadConfig()
	{
		base.LoadConfig();
		data.behaviourData.SetValue("skillSlot", 1);
	}

	private void OnReceiveBroadCastEvent(EBoardCastEventType type, int value)
	{
		if (type == EBoardCastEventType.PetSkillFire)
		{
			switch (value)
			{
			case 48014402:
				data.summonProperty?.summonAgent?.DieWithBluePrint();
				break;
			case 999:
				model.agentProxy.Get<RenderBevAgent>().ApplyLayerIndex(13, ERenderLayer.Default);
				break;
			}
		}
	}
}
