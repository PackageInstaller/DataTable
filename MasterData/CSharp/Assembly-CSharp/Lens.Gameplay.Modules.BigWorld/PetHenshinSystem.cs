using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.BattleSimulator;
using Lens.Gameplay.UI;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetHenshinSystem : ISystem, IClass, ITransmit
{
	private int m_heroID;

	private ulong m_heroUID;

	private EntityHandle m_petEntityHandel;

	private EntityHandle m_hensinEntityHandel;

	private ConfigTPetHenshinElementParams m_elementConfig;

	private int m_targetPetConfigID;

	private int m_endSkillID;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "PetHenshinSystem";

	public bool isUpdateFrameAble { get; } = true;

	private PetEntity m_petEntity => m_petEntityHandel.GetEntity<PetEntity>();

	private PetEntity m_hensinEntity => m_hensinEntityHandel.GetEntity<PetEntity>();

	public void OnReset()
	{
		if (m_petEntity.data.isHenshinSource)
		{
			m_petEntity.data.isHenshinSource = false;
			m_hensinEntity.SetDisappear();
			EntityManager.TriggerDead(m_hensinEntity.data.entityId);
			OnHenshinEnd();
		}
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		m_petEntityHandel = entity;
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.PetHenshinStart:
		{
			if (!(args is PetHenshinTransmitArgs petHenshinTransmitArgs))
			{
				break;
			}
			HeroEntity entity = m_petEntity.data.heroEntity.GetEntity<HeroEntity>();
			int targetPetConfigID = petHenshinTransmitArgs.targetPetConfigID;
			m_heroID = entity.data.entityId;
			m_heroUID = entity.data.UUID;
			m_elementConfig = petHenshinTransmitArgs.elementConfig;
			m_targetPetConfigID = petHenshinTransmitArgs.targetPetConfigID;
			m_endSkillID = petHenshinTransmitArgs.endSkillID;
			if (Macro.IsBattleSimulator)
			{
				foreach (TeamHeroData value in BattleSimulatorManager.instance.battleTeam.currentTeam.Values)
				{
					if (value.id != entity.data.configId)
					{
						continue;
					}
					TeamPetData teamPetData = new TeamPetData();
					teamPetData.id = targetPetConfigID;
					teamPetData.skillList = new List<int>();
					teamPetData.smallSkill = new List<int>();
					TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(targetPetConfigID);
					foreach (List<int> signatureSkill in data.signatureSkillList)
					{
						teamPetData.skillList.Add(signatureSkill.get_Item(1));
					}
					foreach (List<int> blinkSkill in data.blinkSkillList)
					{
						teamPetData.skillList.Add(blinkSkill.get_Item(1));
					}
					foreach (List<int> skill in data.skillList)
					{
						teamPetData.smallSkill.Add(skill.get_Item(1));
						if (teamPetData.smallSkill.Count == data.skillListCount)
						{
							break;
						}
					}
					foreach (KeyValuePair<int, int> fPropertyskill in data.fPropertyskillList)
					{
						teamPetData.skillList.Add(fPropertyskill.Value);
					}
					foreach (List<int> rPropertyskill in data.rPropertyskillList)
					{
						teamPetData.skillList.Add(rPropertyskill.get_Item(1));
					}
					foreach (KeyValuePair<int, int> breakSkill in data.breakSkillList)
					{
						teamPetData.skillList.Add(breakSkill.Value);
					}
					foreach (KeyValuePair<int, int> fixedSkill in data.fixedSkillList)
					{
						teamPetData.skillList.Add(fixedSkill.Value);
					}
					value.teamPetData = teamPetData;
				}
				EntityManager.CreatePetData createPetData = new EntityManager.CreatePetData
				{
					configID = targetPetConfigID,
					heroId = entity.data.configId,
					position = m_petEntity.transform.position,
					rotation = m_petEntity.transform.rotation,
					mounted = false,
					isHenshin = true
				};
				OnCreateEntity(createPetData, entity.BindHandle);
			}
			else
			{
				CSPetTransformReq cSPetTransformReq = ProtoFactory.Get<CSPetTransformReq>();
				cSPetTransformReq.petGuid = m_petEntity.data.UUID;
				cSPetTransformReq.pettransformconfigId = (uint)m_targetPetConfigID;
				cSPetTransformReq.isAdd = true;
				NetManager.SendMessage(CSProtoIDType.CSProtoPetTransformReq, cSPetTransformReq, OnPetTransformNtf);
			}
			break;
		}
		case ETransmitType.PetHenshinEnd:
			if (args is PetHenshinTransmitArgs)
			{
				m_petEntity.data.isHenshinSource = false;
				if (m_hensinEntity != null && m_hensinEntity.data.aliveProperty.hp > 0f)
				{
					m_hensinEntity.handler.boardCastEventHandler.Remove(OnHenshinEntityDeadStart);
					m_hensinEntity.handler.boardCastEventHandler.Add(OnEndSkillEnd);
					SkillUtility.CastSkill(m_hensinEntity.BindHandle, m_endSkillID, isForce: true);
				}
			}
			break;
		}
	}

	private void OnPetTransformNtf(int _code, object _obj)
	{
		if (!(_obj is CSPetTransformRsq cSPetTransformRsq))
		{
			return;
		}
		foreach (TransformPet transformPet in cSPetTransformRsq.transformPets)
		{
			if (transformPet.petData != null && transformPet.petData.heroId == m_heroUID)
			{
				EntityHandle hero = EntityManager.GetHero(m_heroID);
				EntityManager.CreatePetData createPetData = new EntityManager.CreatePetData
				{
					configID = (int)transformPet.petData.configId,
					heroId = hero.GetEntity<AliveEntity>().data.configId,
					position = m_petEntity.transform.position,
					rotation = m_petEntity.transform.rotation,
					mounted = false,
					isHenshin = true
				};
				createPetData.petData = new InjectData.PetData();
				Lens.Gameplay.UI.PetData petData = new Lens.Gameplay.UI.PetData(transformPet.petData.guid);
				petData.Populate(transformPet.petData);
				petData.Populate(transformPet.petAttr);
				MyPlayerHelper.GetInjectPetData(createPetData.petData, petData);
				OnCreateEntity(createPetData, hero);
			}
		}
	}

	private void OnCreateEntity(EntityManager.CreatePetData createPetData, EntityHandle heroEntity)
	{
		EntityManager.CreatePetEntity(createPetData, (EntityHandle newPetEntity) =>
		{
			m_petEntity.Transmit(ETransmitType.PetStartExit, null);
			m_petEntity.data.SetIsStay(isStay: false);
			m_petEntity.data.SetIsManualStopBT(isStop: true);
			m_petEntity.data.SetPetState(0);
			m_petEntity.data.SetFluentBehaviorType(EFluentBehaviorType.None);
			m_petEntity.SetDisappear();
			m_petEntity.Transmit(ETransmitType.PetExitFinish, null);
			PetHenshinElement petHenshinElement = ClassManager.Get<PetHenshinElement>();
			petHenshinElement.SetExecutor(m_petEntity.BindHandle, newPetEntity, m_petEntity.BindHandle, m_petEntity.BindHandle);
			petHenshinElement.Parse(m_elementConfig.AsConfigObject(), SkillSourceStruct.s_default, new CustomBattleVerifyInfo
			{
				skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem,
				source_id = 10L,
				opTime = (ulong)TimeUtility.NowMillisecond
			});
			petHenshinElement.isCallback = true;
			newPetEntity.entity.Execute(petHenshinElement);
			m_petEntity.GetSystem<AliveElementSystem>().MoveTo(newPetEntity);
			m_petEntity.data.isHenshinSource = true;
			m_hensinEntityHandel = newPetEntity;
			m_hensinEntity.handler.boardCastEventHandler.Add(OnHenshinEntityDeadStart);
			heroEntity.GetEntity<HeroEntity>().data.SetPetEntity(newPetEntity);
			newPetEntity.GetEntity<PetEntity>().SetHeroEntity(heroEntity);
			newPetEntity.GetEntity<PetEntity>().data.isHenshinTarget = true;
			if (m_petEntity.state.GetBool(m_petEntity.state.globalData.InBattle))
			{
				newPetEntity.GetEntity<PetEntity>().EnterBattle();
			}
			newPetEntity.GetEntity<PetEntity>().data.transform.SetParent(AzurWorld.Instance.GetWorldNode("[World-PlayerPetNode]"));
			AzurWorld.Instance.SetEntityAttachToNode(newPetEntity, "[World-PlayerPetNode]");
			ExternalManager.DispatchEvent(EExternalEventType.RefreshPetSkill);
			heroEntity.GetEntity<HeroEntity>().data.petEntity.entity.Transmit(ETransmitType.PetStartEnter, null);
		});
	}

	private void OnHenshinEntityDeadStart(EBoardCastEventType eBoardCastEventType, int param)
	{
		if (eBoardCastEventType == EBoardCastEventType.OnDeadBehaviourStart)
		{
			m_petEntity.data.isHenshinSource = false;
			m_hensinEntity.handler.boardCastEventHandler.Remove(OnHenshinEntityDeadStart);
			m_hensinEntity.handler.boardCastEventHandler.Add(OnHenshinEntityDeadEnd);
		}
	}

	private void OnHenshinEntityDeadEnd(EBoardCastEventType eBoardCastEventType, int param)
	{
		if (eBoardCastEventType == EBoardCastEventType.OnDeadBehaviourEnd)
		{
			m_hensinEntity.handler.boardCastEventHandler.Remove(OnHenshinEntityDeadEnd);
			OnHenshinEnd();
			m_petEntity.SetDisappear();
			m_petEntity.data.aliveProperty.SetHp(0f);
		}
	}

	private void OnEndSkillEnd(EBoardCastEventType eBoardCastEventType, int skillID)
	{
		if (eBoardCastEventType == EBoardCastEventType.OnSkillEnd && skillID == m_endSkillID)
		{
			m_hensinEntity.handler.boardCastEventHandler.Remove(OnEndSkillEnd);
			m_hensinEntity.SetDisappear();
			EntityManager.TriggerDead(m_hensinEntity.data.entityId);
			OnHenshinEnd();
		}
	}

	private void OnHenshinEnd()
	{
		EntityHandle hero = EntityManager.GetHero(m_heroID);
		if (hero == null)
		{
			return;
		}
		if (Macro.IsBattleSimulator)
		{
			foreach (TeamHeroData value in BattleSimulatorManager.instance.battleTeam.currentTeam.Values)
			{
				if (value.id != hero.GetEntity<AliveEntity>().data.configId)
				{
					continue;
				}
				TeamPetData teamPetData = new TeamPetData();
				teamPetData.id = m_petEntity.data.configId;
				teamPetData.skillList = new List<int>();
				teamPetData.smallSkill = new List<int>();
				TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(m_petEntity.data.configId);
				foreach (List<int> signatureSkill in data.signatureSkillList)
				{
					teamPetData.skillList.Add(signatureSkill.get_Item(1));
				}
				foreach (List<int> blinkSkill in data.blinkSkillList)
				{
					teamPetData.skillList.Add(blinkSkill.get_Item(1));
				}
				foreach (List<int> skill in data.skillList)
				{
					teamPetData.smallSkill.Add(skill.get_Item(1));
					if (teamPetData.smallSkill.Count == data.skillListCount)
					{
						break;
					}
				}
				foreach (KeyValuePair<int, int> fPropertyskill in data.fPropertyskillList)
				{
					teamPetData.skillList.Add(fPropertyskill.Value);
				}
				foreach (List<int> rPropertyskill in data.rPropertyskillList)
				{
					teamPetData.skillList.Add(rPropertyskill.get_Item(1));
				}
				foreach (KeyValuePair<int, int> breakSkill in data.breakSkillList)
				{
					teamPetData.skillList.Add(breakSkill.Value);
				}
				foreach (KeyValuePair<int, int> fixedSkill in data.fixedSkillList)
				{
					teamPetData.skillList.Add(fixedSkill.Value);
				}
				value.teamPetData = teamPetData;
			}
		}
		m_petEntity.Transmit(ETransmitType.FreeAllElement, null);
		m_hensinEntity.GetSystem<AliveElementSystem>().MoveTo(m_petEntityHandel, containGene: true);
		m_petEntity.SafeSetPosition(m_hensinEntity.data.transform.position);
		m_petEntity.SetRotation(m_hensinEntity.data.transform.rotation);
		m_petEntity.Transmit(ETransmitType.PetStartEnter, null);
		m_petEntity.Transmit(ETransmitType.ResetVelocity, null);
		m_petEntity.SetShow();
		m_petEntity.data.SetIsStay(isStay: true);
		m_petEntity.data.SetIsManualStopBT(isStop: false);
		m_petEntity.Transmit(ETransmitType.PetEnterFinish, null);
		hero.GetEntity<HeroEntity>().data.SetPetEntity(m_petEntityHandel);
		m_petEntity.SetHeroEntity(hero);
		m_heroID = 0;
		m_heroUID = 0uL;
		m_hensinEntityHandel = null;
		m_elementConfig = default;
		m_targetPetConfigID = 0;
		m_endSkillID = 0;
		ExternalManager.DispatchEvent(EExternalEventType.RefreshPetSkill);
	}
}
