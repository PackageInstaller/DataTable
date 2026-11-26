using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Modules.BigWorld.UI;
using Unity.Profiling;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class DamageTextManager : Singleton<DamageTextManager>
{
	public static List<DamageTextData> damageTextDatas = new List<DamageTextData>(16);

	public static List<SpacingCompensation> spacingCompensations;

	public static EventListHandler<EntityHandle, int, int, bool> stackEventHandler = new EventListHandler<EntityHandle, int, int, bool>();

	public static bool enableDamageText = true;

	public static bool gmBlockDamageText = false;

	private static float s_heroDamageTextOpacity = 1f;

	private static float s_kiboDamageTextOpacity = 1f;

	private static float s_allyDamageTextOpacity = 1f;

	private static float s_enemyDamageTextOpacity = 1f;

	private const string DAMAGE_TEXT_ASSET = "Config/Battle/DamageText/damage_text_asset.asset";

	private static AssetOperation m_DamageTextAsset;

	private static Dictionary<ETextColorType, DamageTextColorConfig> m_damageTextFontColor;

	private static Dictionary<int, DamageTextCombinationConfig> m_damageTextCombination;

	private static Dictionary<int, DamageTextAnimationRuntimeBakedConfig> m_damageTextAnimationRuntimeBakedData;

	private static ProfilerMarker k_TextManagerGetDefinitionMarker = new ProfilerMarker("TextManagerGetDefinitionMarker.Load");

	private const string s_damageHitPoint = "HitPoint";

	protected static readonly Dictionary<int, ElementEffectType> s_elementEffects = new Dictionary<int, ElementEffectType>
	{
		{
			0,
			ElementEffectType.None
		},
		{
			52,
			ElementEffectType.Shield
		},
		{
			56,
			ElementEffectType.SuperArmor
		},
		{
			57,
			ElementEffectType.Invincible
		},
		{
			21,
			ElementEffectType.Heal
		},
		{
			58,
			ElementEffectType.ReduceCD
		},
		{
			100,
			ElementEffectType.Bleeding
		},
		{
			101,
			ElementEffectType.Poisoning
		},
		{
			102,
			ElementEffectType.Frozen
		},
		{
			103,
			ElementEffectType.Vertigo
		},
		{
			104,
			ElementEffectType.Mockery
		},
		{
			105,
			ElementEffectType.Bound
		}
	};

	public static void SetHeroDamageTextOpacity(float value)
	{
		s_heroDamageTextOpacity = value;
	}

	public static void SetKiboDamageTextOpacity(float value)
	{
		s_kiboDamageTextOpacity = value;
	}

	public static void SetAllyDamageTextOpacity(float value)
	{
		s_allyDamageTextOpacity = value;
	}

	public static void SetEnemyDamageTextOpacity(float value)
	{
		s_enemyDamageTextOpacity = value;
	}

	public static float GetDamageTextOpacity(EDamageSourceType sourceType)
	{
		return sourceType switch
		{
			EDamageSourceType.Hero => s_heroDamageTextOpacity, 
			EDamageSourceType.Kibo => s_kiboDamageTextOpacity, 
			EDamageSourceType.Ally => s_allyDamageTextOpacity, 
			EDamageSourceType.Enemy => s_enemyDamageTextOpacity, 
			_ => 1f, 
		};
	}

	public static EDamageSourceType ClassifyDamageSource(AliveData attacker)
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid())
		{
			return EDamageSourceType.Enemy;
		}
		if (attacker.campType == KiboDuelDefine.SelfCamp)
		{
			return EDamageSourceType.Kibo;
		}
		if (attacker.campType == KiboDuelDefine.EnemyCamp)
		{
			return EDamageSourceType.Enemy;
		}
		if (attacker.campType == ECampType.Monster || attacker.campType == ECampType.Monster2)
		{
			return EDamageSourceType.Enemy;
		}
		if (attacker.campType == ECampType.Player)
		{
			if (!attacker.isMainControl)
			{
				return EDamageSourceType.Ally;
			}
			if (attacker.entityType == EEntityType.Hero && attacker.entityId == controllingEntity.entity.data.entityId)
			{
				return EDamageSourceType.Hero;
			}
			if (attacker.entityType == EEntityType.Pet || attacker.entityType == EEntityType.Mount)
			{
				return EDamageSourceType.Kibo;
			}
			return EDamageSourceType.Hero;
		}
		return EDamageSourceType.Hero;
	}

	public override void Initialize(Options options = null)
	{
		m_damageTextFontColor = new Dictionary<ETextColorType, DamageTextColorConfig>();
		m_damageTextCombination = new Dictionary<int, DamageTextCombinationConfig>();
		m_damageTextAnimationRuntimeBakedData = new Dictionary<int, DamageTextAnimationRuntimeBakedConfig>();
		spacingCompensations = new List<SpacingCompensation>();
		if (!AzurAssets.CheckLocationValid("Config/Battle/DamageText/damage_text_asset.asset"))
		{
			Debug.LogError(string.Format("{0}战斗跳字配置不存在", "Config/Battle/DamageText/damage_text_asset.asset"));
		}
		m_DamageTextAsset = AssetManager.Instance.LoadAssetSync<Object>("Config/Battle/DamageText/damage_text_asset.asset", EAssetOperationModule.Battle);
		if (m_DamageTextAsset.Success)
		{
			DamageTextConfig asset = m_DamageTextAsset.GetAsset<DamageTextConfig>();
			if (asset == null)
			{
				Debug.LogError("Config/Battle/DamageText/damage_text_asset.asset为空！");
			}
			else
			{
				DamageTextConfigIso damageTextConfigIso = new DamageTextConfigIso(asset);
				m_DamageTextAsset.Dispose();
				if (damageTextConfigIso.animationBakedDatas != null)
				{
					for (int i = 0; i < damageTextConfigIso.animationBakedDatas.Length; i++)
					{
						DamageTextAnimationBakedData damageTextAnimationBakedData = damageTextConfigIso.animationBakedDatas[i];
						if (!m_damageTextAnimationRuntimeBakedData.ContainsKey(damageTextAnimationBakedData.id))
						{
							DamageTextAnimationRuntimeBakedConfig damageTextAnimationRuntimeBakedConfig = new DamageTextAnimationRuntimeBakedConfig();
							damageTextAnimationRuntimeBakedConfig.Parse(damageTextConfigIso.animationBakedDatas[i]);
							m_damageTextAnimationRuntimeBakedData.Add(damageTextAnimationBakedData.id, damageTextAnimationRuntimeBakedConfig);
						}
					}
				}
				if (damageTextConfigIso.combinationConfigs != null)
				{
					for (int j = 0; j < damageTextConfigIso.combinationConfigs.Length; j++)
					{
						if (!m_damageTextCombination.ContainsKey((int)damageTextConfigIso.combinationConfigs[j].type))
						{
							m_damageTextCombination.Add((int)damageTextConfigIso.combinationConfigs[j].type, damageTextConfigIso.combinationConfigs[j]);
						}
					}
				}
				if (damageTextConfigIso.damageTextColorConfigs != null)
				{
					for (int k = 0; k < damageTextConfigIso.damageTextColorConfigs.Length; k++)
					{
						if (!m_damageTextFontColor.ContainsKey(damageTextConfigIso.damageTextColorConfigs[k].textColorType))
						{
							m_damageTextFontColor.Add(damageTextConfigIso.damageTextColorConfigs[k].textColorType, damageTextConfigIso.damageTextColorConfigs[k]);
						}
					}
				}
				if (damageTextConfigIso.spacingCompensations != null)
				{
					for (int l = 0; l < damageTextConfigIso.spacingCompensations.Length; l++)
					{
						spacingCompensations.Add(damageTextConfigIso.spacingCompensations[l]);
					}
				}
			}
		}
		base.Initialize(options);
	}

	public override void ExitGame()
	{
		base.ExitGame();
		DamageTextDistributionUtil.Reset();
	}

	public static ETextColorType GetTextColorType(DamageTextData data, bool isweak_)
	{
		ETextColorType result = ETextColorType.Attack;
		switch (data.type)
		{
		case EDamageTextType.DamageFromMainHero:
		case EDamageTextType.DamageFromHero:
		case EDamageTextType.DamageFromSolider:
		case EDamageTextType.OnExecuteStackElementDamage:
		case EDamageTextType.KiBoVersusDamageFromBlue:
			result = ((!isweak_) ? ((data.restraintValue < 0f) ? ETextColorType.BeRestraint : ETextColorType.Attack) : ETextColorType.Break);
			break;
		case EDamageTextType.MainHeroReceiveDamage:
		case EDamageTextType.FriendUnderAttack:
		case EDamageTextType.OnReceiveStackElementDamage:
		case EDamageTextType.KiBoVersusDamageFromRed:
			result = ETextColorType.Hit;
			break;
		case EDamageTextType.HeroReceiveElementEffect:
		case EDamageTextType.OthereceiveElementEffect:
			result = ((data.elementEffectType >= ElementEffectType.Bleeding) ? ETextColorType.Reducebenefits : ETextColorType.Gain);
			break;
		}
		return result;
	}

	private static IDamageTextColor GetDamageTextColor(ETextColorType colorType)
	{
		if (m_damageTextFontColor.TryGetValue(colorType, out var value))
		{
			switch (colorType)
			{
			case ETextColorType.Attack:
				return value.textColorConfig;
			case ETextColorType.BeRestraint:
				return value.textColorConfig;
			case ETextColorType.Break:
				return value.textColorConfig;
			case ETextColorType.Hit:
				return value.textColorConfig;
			case ETextColorType.Heath:
				return value.textColorConfig;
			case ETextColorType.Dodge:
				return value.textColorConfig;
			case ETextColorType.Immune:
				return value.textColorConfig;
			case ETextColorType.Gain:
				return value.textColorConfig;
			case ETextColorType.Reducebenefits:
				return value.textColorConfig;
			}
		}
		return null;
	}

	public static void OnReceiveDamage(AliveData attacker, AliveData unitData, float damage, Vector3 position, int elementId, bool isCritical, float restraintValue, bool isLink = false)
	{
		using (new ProfilerScopeName("DamageTextManager::OnReceiveDamage"))
		{
			if (ACF.HasFlag(Macro.OPEN_BloackBattleUIMask, 2))
			{
				return;
			}
			EntityHandle controllingEntity = EntityManager.ControllingEntity;
			if (controllingEntity == null || !controllingEntity.IsValid() || (unitData is ItemData && !unitData.damageRecordProperty.risingDamageText) || !unitData.controlProperty.show)
			{
				return;
			}
			using (new ProfilerScopeName("DTM.OnReceiveDamage.attackerResolve"))
			{
				if (attacker.summonProperty != null)
				{
					EntityHandle owner = attacker.summonProperty.owner;
					if (owner != null)
					{
						AliveEntity entity = owner.GetEntity<AliveEntity>();
						if (entity != null)
						{
							attacker = entity.data;
						}
					}
				}
			}
			using (new ProfilerScopeName("DTM.OnReceiveDamage.overdriveBranch"))
			{
				TDBattleDamagetext data = TDBaseTable<TDBattleDamagetextTable, TDBattleDamagetext, int>.GetData(elementId, showErrorTips: false);
				if (data.overdrive)
				{
					EntityHandle aliveEntity = EntityManager.GetAliveEntity(unitData.entityId);
					EntityHandle aliveEntity2 = EntityManager.GetAliveEntity(attacker.entityId);
					OnExecuteStackElement(aliveEntity, aliveEntity2, (EDamageElementalType)data.element, Mathf.RoundToInt(damage), 0, isCritical);
					return;
				}
			}
			if (!enableDamageText)
			{
				return;
			}
			DamageTextData damageTextData;
			int key;
			int priority;
			bool isweak_;
			using (new ProfilerScopeName("DTM.OnReceiveDamage.dataBuild"))
			{
				damageTextData = new DamageTextData
				{
					value = Mathf.RoundToInt(damage)
				};
				int unitId = IdUtility.GetUnitId(unitData);
				float maxInclusive = 1f;
				if (unitData.entityType != EEntityType.Item && unitId > 0)
				{
					maxInclusive = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(unitId).floatingTextRange;
				}
				Vector3 vector = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f));
				vector.Normalize();
				damageTextData.hitPoint = position + vector * Random.Range(0f, maxInclusive);
				damageTextData.type = GetDamageTextType(attacker, unitData, elementId);
				key = 0;
				priority = 0;
				isweak_ = unitData.controlProperty != null && unitData.controlProperty.inWeakState;
			}
			using (new ProfilerScopeName("m_damageTextCombination.TryGetValue"))
			{
				if (m_damageTextCombination.TryGetValue((int)damageTextData.type, out var value))
				{
					if (isLink)
					{
						int animationBakeConfigId = value.damageLinkConfig.animationBakeConfigId;
						if (animationBakeConfigId > 0)
						{
							key = animationBakeConfigId;
							priority = value.damageLinkConfig.priority;
						}
					}
					else if (isCritical)
					{
						DamageTextCombination critConfig = value.critConfig;
						key = critConfig?.animationBakeConfigId ?? 0;
						priority = critConfig?.priority ?? 0;
						if (restraintValue < 0f)
						{
							int animationBakeConfigId2 = value.beCritDamageRestineConfig.animationBakeConfigId;
							if (animationBakeConfigId2 > 0)
							{
								key = animationBakeConfigId2;
								priority = value.beCritDamageRestineConfig.priority;
							}
						}
						else if (restraintValue > 0f)
						{
							int animationBakeConfigId3 = value.critDamageRestineConfig.animationBakeConfigId;
							if (animationBakeConfigId3 > 0)
							{
								key = animationBakeConfigId3;
								priority = value.critDamageRestineConfig.priority;
							}
						}
					}
					else
					{
						DamageTextCombination dmgConfig = value.dmgConfig;
						key = dmgConfig?.animationBakeConfigId ?? 0;
						priority = dmgConfig?.priority ?? 0;
						if (restraintValue < 0f)
						{
							int animationBakeConfigId4 = value.beDamageRestineConfig.animationBakeConfigId;
							if (animationBakeConfigId4 > 0)
							{
								key = animationBakeConfigId4;
								priority = value.beDamageRestineConfig.priority;
							}
						}
						else if (restraintValue > 0f)
						{
							int animationBakeConfigId5 = value.damageRestineConfig.animationBakeConfigId;
							if (animationBakeConfigId5 > 0)
							{
								key = animationBakeConfigId5;
								priority = value.damageRestineConfig.priority;
							}
						}
					}
				}
				using (new ProfilerScopeName("m_damageTextAnimationRuntimeBakedData.TryGetValue"))
				{
					if (!m_damageTextAnimationRuntimeBakedData.TryGetValue(key, out var value2))
					{
						m_damageTextAnimationRuntimeBakedData.TryGetValue(1, out value2);
					}
					ETextColorType textColorType = GetTextColorType(damageTextData, isweak_);
					damageTextData.damageTextColor = GetDamageTextColor(textColorType);
					if (elementId > 0)
					{
						IConfigTDamageElementParams element;
						using (SkillConfigManager.GetElementInterfaceHandle<IConfigTDamageElementParams>(elementId, out element))
						{
							if (element != null)
							{
								damageTextData.damageElementalType = element.damageElementalType;
							}
						}
					}
					damageTextData.animationRuntimeBakedConfig = value2;
					damageTextData.priority = priority;
					damageTextData.receiverEntityId = unitData.entityId;
					damageTextData.restraintValue = restraintValue;
					if (isLink)
					{
						damageTextData.damageSourceType = EDamageSourceType.Hero;
					}
					else
					{
						damageTextData.damageSourceType = ClassifyDamageSource(attacker);
					}
					damageTextDatas?.Add(damageTextData);
				}
			}
		}
	}

	public static void OnExecuteStackElement(EntityHandle entity, EntityHandle attacker, EDamageElementalType elementType, int damage = 0, int layer = 0, bool isCritical = false)
	{
		if (attacker?.GetData<AliveData>()?.isMainControl == true)
		{
			using ModuleBattleTextInfoDamageArgs moduleBattleTextInfoDamageArgs = ClassManager.Get<ModuleBattleTextInfoDamageArgs>();
			moduleBattleTextInfoDamageArgs.damage = damage;
			moduleBattleTextInfoDamageArgs.type = elementType;
			moduleBattleTextInfoDamageArgs.layer = layer;
			ExternalManager.DispatchEvent(EExternalEventType.RefreshBattleTextModuleDamage, moduleBattleTextInfoDamageArgs);
		}
		if (entity != null)
		{
			stackEventHandler?.Invoke(entity, (int)elementType, damage, isCritical);
		}
	}

	public static void OnElementEffect(AliveData execute, List<int> tags)
	{
		if (tags == null)
		{
			return;
		}
		for (int i = 0; i < tags.Count; i++)
		{
			if (s_elementEffects.TryGetValue(tags.get_Item(i), out var value))
			{
				OnElementEffect(execute, value);
			}
		}
	}

	public static void OnElementEffect(AliveData execute, ElementEffectType type)
	{
		if (!enableDamageText || type == ElementEffectType.None || execute == null || execute.aliveState != EEntityAliveState.Alive || !execute.controlProperty.show)
		{
			return;
		}
		EDamageTextType eDamageTextType;
		if (execute.entityType == EEntityType.Hero)
		{
			eDamageTextType = EDamageTextType.HeroReceiveElementEffect;
		}
		else
		{
			if (execute.entityType != EEntityType.Pet && execute.entityType != EEntityType.Monster)
			{
				return;
			}
			eDamageTextType = EDamageTextType.OthereceiveElementEffect;
		}
		int key = 0;
		int priority = 0;
		if (m_damageTextCombination.TryGetValue((int)eDamageTextType, out var value))
		{
			if (type < ElementEffectType.Bleeding)
			{
				key = value.gainConfig.animationBakeConfigId;
				priority = value.gainConfig.priority;
			}
			else
			{
				key = value.reducebenefitsConfig.animationBakeConfigId;
				priority = value.reducebenefitsConfig.priority;
			}
		}
		if (!m_damageTextAnimationRuntimeBakedData.TryGetValue(key, out var value2))
		{
			return;
		}
		DamageTextData item = default;
		Entity entity = EntityManager.GetEntity(execute.entityId).entity;
		if (entity == null || !entity.IsValid())
		{
			return;
		}
		if (entity is AliveEntity aliveEntity)
		{
			Transform transform = aliveEntity.model.GetTransform("HitPoint");
			if (transform != null)
			{
				item.hitPoint = transform.position;
			}
		}
		item.animationRuntimeBakedConfig = value2;
		item.priority = priority;
		item.elementEffectType = type;
		item.receiverEntityId = execute.entityId;
		item.type = eDamageTextType;
		if (type < ElementEffectType.Bleeding)
		{
			item.damageTextColor = GetDamageTextColor(ETextColorType.Gain);
		}
		else
		{
			item.damageTextColor = GetDamageTextColor(ETextColorType.Reducebenefits);
		}
		damageTextDatas?.Add(item);
	}

	public static void OnDodgeTextEffect(AliveData execute)
	{
		if (!enableDamageText || execute == null || execute.aliveState != EEntityAliveState.Alive || !execute.controlProperty.show)
		{
			return;
		}
		EDamageTextType eDamageTextType;
		if (execute.entityType == EEntityType.Hero)
		{
			eDamageTextType = EDamageTextType.HeroReceiveElementEffect;
		}
		else
		{
			if (execute.entityType != EEntityType.Pet && execute.entityType != EEntityType.Monster)
			{
				return;
			}
			eDamageTextType = EDamageTextType.OthereceiveElementEffect;
		}
		int key = 0;
		int priority = 0;
		if (m_damageTextCombination.TryGetValue((int)eDamageTextType, out var value))
		{
			key = value.dodgeConfig.animationBakeConfigId;
			priority = value.dodgeConfig.priority;
		}
		if (!m_damageTextAnimationRuntimeBakedData.TryGetValue(key, out var value2))
		{
			return;
		}
		DamageTextData item = default;
		Entity entity = EntityManager.GetEntity(execute.entityId).entity;
		if (entity == null || !entity.IsValid())
		{
			return;
		}
		if (entity is AliveEntity aliveEntity)
		{
			Transform transform = aliveEntity.model.GetTransform("HitPoint");
			if (transform != null)
			{
				item.hitPoint = transform.position;
			}
		}
		item.type = eDamageTextType;
		item.animationRuntimeBakedConfig = value2;
		item.priority = priority;
		item.receiverEntityId = execute.entityId;
		item.damageTextColor = GetDamageTextColor(ETextColorType.Dodge);
		damageTextDatas?.Add(item);
	}

	public static void OnReceiveHeal(AliveData source, EntityHandle unit, MyFloat value)
	{
		if (!enableDamageText || !unit.IsValid() || (unit.entity is AliveEntity aliveEntity && !aliveEntity.data.controlProperty.show))
		{
			return;
		}
		DamageTextData item = new DamageTextData
		{
			value = value.ToInt(),
			hitPoint = unit.entity.transform.position
		};
		if (unit.entity is AliveEntity aliveEntity2)
		{
			if (!aliveEntity2.data.controlProperty.show)
			{
				return;
			}
			Transform transform = aliveEntity2.model.GetTransform("HitPoint");
			if (transform != null)
			{
				item.hitPoint = transform.position;
			}
		}
		EDamageTextType healTextType = GetHealTextType(source, unit);
		int key = 0;
		int priority = 0;
		if (m_damageTextCombination.TryGetValue((int)healTextType, out var value2))
		{
			key = value2.healConfig.animationBakeConfigId;
			priority = value2.healConfig.priority;
		}
		if (!m_damageTextAnimationRuntimeBakedData.TryGetValue(key, out var value3))
		{
			m_damageTextAnimationRuntimeBakedData.TryGetValue(1, out value3);
		}
		item.animationRuntimeBakedConfig = value3;
		item.priority = priority;
		item.receiverEntityId = unit.entity.data.entityId;
		item.damageTextColor = GetDamageTextColor(ETextColorType.Heath);
		damageTextDatas?.Add(item);
	}

	public static void OnImmue(EntityHandle unit)
	{
		if (!enableDamageText)
		{
			return;
		}
		DamageTextData item = new DamageTextData
		{
			value = 0
		};
		if (unit == null || !unit.IsValid())
		{
			return;
		}
		if (unit.entity is AliveEntity aliveEntity)
		{
			if (!aliveEntity.data.controlProperty.show)
			{
				return;
			}
			Transform transform = aliveEntity.model.GetTransform("HitPoint");
			if (transform != null)
			{
				item.hitPoint = transform.position;
			}
		}
		BaseData data = unit.entity.data;
		EDamageTextType eDamageTextType = EDamageTextType.HeroReceiveElementEffect;
		if (data.entityType == EEntityType.Hero)
		{
			eDamageTextType = EDamageTextType.HeroReceiveElementEffect;
		}
		else if (data.entityType == EEntityType.Pet || data.entityType == EEntityType.Monster)
		{
			eDamageTextType = EDamageTextType.OthereceiveElementEffect;
		}
		int key = 0;
		int priority = 0;
		if (m_damageTextCombination.TryGetValue((int)eDamageTextType, out var value))
		{
			key = value.immuneConfig.animationBakeConfigId;
			priority = value.immuneConfig.priority;
		}
		if (!m_damageTextAnimationRuntimeBakedData.TryGetValue(key, out var value2))
		{
			m_damageTextAnimationRuntimeBakedData.TryGetValue(1, out value2);
		}
		item.type = eDamageTextType;
		item.animationRuntimeBakedConfig = value2;
		item.priority = priority;
		item.receiverEntityId = unit.entity.data.entityId;
		item.damageTextColor = GetDamageTextColor(ETextColorType.Immune);
		damageTextDatas?.Add(item);
	}

	public static void SetDamageTextScale(int fontSize)
	{
		DamageTextUtil.SetFontSizeType((EFontSizeType)fontSize);
		SetDamageTextEnable(enable: true);
	}

	public static void SetDamageTextEnable(bool enable)
	{
		enableDamageText = enable;
		if (!enable)
		{
			damageTextDatas?.Clear();
		}
	}

	private static EDamageTextType GetHealTextType(AliveData attacker, EntityHandle receiver)
	{
		if (attacker == null || receiver == null)
		{
			return EDamageTextType.DamageFromMainHero;
		}
		if (attacker.campType == KiboDuelDefine.SelfCamp)
		{
			return EDamageTextType.KiBoVersusDamageFromBlue;
		}
		if (attacker.campType == KiboDuelDefine.EnemyCamp)
		{
			return EDamageTextType.KiBoVersusDamageFromRed;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null)
		{
			return EDamageTextType.DamageFromHero;
		}
		if (receiver.entity.data.entityId == controllingEntity.entity.data.entityId)
		{
			return EDamageTextType.MainHeroReceiveDamage;
		}
		if (attacker.entityId == controllingEntity.entity.data.entityId)
		{
			return EDamageTextType.DamageFromMainHero;
		}
		if (attacker.campType == ECampType.Monster)
		{
			return EDamageTextType.DamageFromHero;
		}
		return EDamageTextType.FriendUnderAttack;
	}

	private static EDamageTextType GetDamageTextType(AliveData attacker, AliveData receiver, int elementId)
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || !controllingEntity.IsValid())
		{
			return EDamageTextType.DamageFromHero;
		}
		TDBattleDamagetext data = TDBaseTable<TDBattleDamagetextTable, TDBattleDamagetext, int>.GetData(elementId, showErrorTips: false);
		if (attacker.campType == KiboDuelDefine.SelfCamp)
		{
			return EDamageTextType.KiBoVersusDamageFromBlue;
		}
		if (attacker.campType == KiboDuelDefine.EnemyCamp)
		{
			return EDamageTextType.KiBoVersusDamageFromRed;
		}
		if (receiver.entityType != EEntityType.Hero && attacker.entityId == 0)
		{
			attacker = controllingEntity.GetEntity<AliveEntity>().data;
		}
		if (attacker.entityType == EEntityType.Hero)
		{
			if (attacker.entityId == controllingEntity.entity.data.entityId)
			{
				if (data != null)
				{
					return EDamageTextType.OnExecuteStackElementDamage;
				}
				if (receiver is HeroData)
				{
					return EDamageTextType.MainHeroReceiveDamage;
				}
				return EDamageTextType.DamageFromMainHero;
			}
			if (receiver is HeroData)
			{
				return EDamageTextType.MainHeroReceiveDamage;
			}
			if (attacker.isMainControl)
			{
				return EDamageTextType.DamageFromSolider;
			}
			return EDamageTextType.DamageFromHero;
		}
		if (attacker.entityType == EEntityType.Pet || attacker.entityType == EEntityType.Mount)
		{
			if (receiver is HeroData)
			{
				return EDamageTextType.MainHeroReceiveDamage;
			}
			return EDamageTextType.DamageFromMainPet;
		}
		if (receiver.entityType == EEntityType.Hero)
		{
			if (data != null)
			{
				return EDamageTextType.OnReceiveStackElementDamage;
			}
			return EDamageTextType.MainHeroReceiveDamage;
		}
		if (attacker.campType == ECampType.Player)
		{
			return EDamageTextType.DamageFromSolider;
		}
		if (attacker.campType == ECampType.Monster && attacker.entityType == EEntityType.Item)
		{
			if (data != null)
			{
				return EDamageTextType.OnReceiveStackElementDamage;
			}
			return EDamageTextType.DamageFromSolider;
		}
		return EDamageTextType.FriendUnderAttack;
	}

	public static DamageTextAnimationRuntimeBakedConfig GetBakeConfig(int configId)
	{
		if (!m_damageTextAnimationRuntimeBakedData.TryGetValue(configId, out var value))
		{
			m_damageTextAnimationRuntimeBakedData.TryGetValue(1, out value);
		}
		return value;
	}
}
