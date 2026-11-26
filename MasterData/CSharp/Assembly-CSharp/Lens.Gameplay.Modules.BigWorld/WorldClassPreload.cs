using System;
using System.Collections.Generic;
using Azur.Core.VM;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Modules.BigWorld.Runtime;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldClassPreload : Singleton<WorldClassPreload>
{
	private struct GenerateBattleTypeInfo(Type generateType, int count)
	{
		public Type generateType = generateType;

		public int count = count;
	}

	public override void Initialize(Options options = null)
	{
		PreGeneratorBattleObject();
	}

	private void GetSubClass(List<GenerateBattleTypeInfo> subClass, Type baseClass)
	{
		Type[] types = VirtualMachineManager.GetTypes(WorldClassPreloadTypesGetter.GroupId);
		foreach (Type type in types)
		{
			if (type.IsSubclassOf(baseClass) && !type.IsGenericType && !type.IsAbstract)
			{
				MinStoreCountAttribute attribute = type.GetAttribute<MinStoreCountAttribute>();
				if (attribute != null)
				{
					subClass?.Add(new GenerateBattleTypeInfo(type, attribute.minCount));
				}
				else
				{
					subClass?.Add(new GenerateBattleTypeInfo(type, 20));
				}
			}
		}
	}

	private void PreGeneratorListObject<T>(int count, int capacity)
	{
		for (int i = 0; i < count; i++)
		{
			List<T> list = ListPool<T>.Get();
			list.Capacity = capacity;
			ListPool<T>.Release(list);
		}
	}

	private void PreGeneratorBattleObject()
	{
		ClassManager.Store<Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RuntimeAnimatorController>(20, () => new Lens.Gameplay.Modules.BigWorld.PlayableAnimator.RuntimeAnimatorController());
		ClassManager.Store<RuntimeAnimatorControllerLayer>(100, () => new RuntimeAnimatorControllerLayer());
		ClassManager.Store<RuntimeStateMotion>(1400, () => new RuntimeStateMotion());
		ClassManager.Store<RuntimeTransition>(2200, () => new RuntimeTransition());
		ClassManager.Store<RuntimeCondition>(3000, () => new RuntimeCondition());
		ClassManager.Store<RuntimeBlendTree>(20, () => new RuntimeBlendTree());
		ClassManager.Store<RuntimePoseSelectBlendTree>(20, () => new RuntimePoseSelectBlendTree());
		ClassManager.Store<RuntimeStatePose>(20, () => new RuntimeStatePose());
		ClassManager.Store<RuntimeClipMotion>(2700, () => new RuntimeClipMotion());
		ClassManager.Store<RuntimeToState>(20, () => new RuntimeToState());
		ClassManager.Store<StateNotifyEventArgs>(1400, () => new StateNotifyEventArgs());
		ClassManager.Store<InternalCrossFadeEventArgs>(1400, () => new InternalCrossFadeEventArgs());
		ClassManager.Store<FsmStateRuntimeData>(800, () => new FsmStateRuntimeData());
		ClassManager.Store<FsmRuntimeTransition>(1300, () => new FsmRuntimeTransition());
		ClassManager.Store<FsmRuntimeCondition>(1500, () => new FsmRuntimeCondition());
		ClassManager.Store<BulletData>(100, () => new BulletData());
		ClassManager.Store<BulletEntity>(100, () => new BulletEntity());
		ClassManager.Store<BulletMoveSystem>(100, () => new BulletMoveSystem());
		ClassManager.Store<BulletLogicSystem>(100, () => new BulletLogicSystem());
		ClassManager.Store<BulletAliveSystem>(100, () => new BulletAliveSystem());
		ClassManager.Store<BulletConditionHitInfo>(100, () => new BulletConditionHitInfo());
		ClassManager.Store<BulletHitParameter>(200, () => new BulletHitParameter());
		ClassManager.Store<BulletLogic>(500, () => new BulletLogic());
		ClassManager.Store<BulletActionActuator>(200, () => new BulletActionActuator());
		List<GenerateBattleTypeInfo> list = new List<GenerateBattleTypeInfo>(512);
		GetSubClass(list, typeof(SkillBehaviorBase));
		GetSubClass(list, typeof(BaseElement));
		GetSubClass(list, typeof(BulletTriggerBase));
		GetSubClass(list, typeof(BulletConditionBase));
		GetSubClass(list, typeof(BulletBaseMove));
		ClassManager.RegisterCreateFunc(typeof(EventBridgeBehavior), () => new EventBridgeBehavior());
		ClassManager.RegisterCreateFunc(typeof(FxBehavior), () => new FxBehavior());
		ClassManager.RegisterCreateFunc(typeof(SpecialStateBehavior), () => new SpecialStateBehavior());
		ClassManager.RegisterCreateFunc(typeof(AnimationBehavior), () => new AnimationBehavior());
		ClassManager.RegisterCreateFunc(typeof(RotateBehavior), () => new RotateBehavior());
		ClassManager.RegisterCreateFunc(typeof(CreateBulletBehavior), () => new CreateBulletBehavior());
		ClassManager.RegisterCreateFunc(typeof(CameraBehavior), () => new CameraBehavior());
		ClassManager.RegisterCreateFunc(typeof(InjectToTargetKeyFrameBehavior), () => new InjectToTargetKeyFrameBehavior());
		ClassManager.RegisterCreateFunc(typeof(InjectToOwnElementBehavior), () => new InjectToOwnElementBehavior());
		foreach (GenerateBattleTypeInfo item in list)
		{
			ClassManager.Store(item.generateType, item.count);
		}
		list.Clear();
		ClassManager.Store<EffectBehavior>(180, () => new EffectBehavior());
		ClassManager.Store<AudioBehavior>(120, () => new AudioBehavior());
		ClassManager.Store<BattlePropertyData>(3280, () => new BattlePropertyData());
		ClassManager.Store<SkillPlayer>(200, () => new SkillPlayer());
		ClassManager.Store<SubSkillPlayer>(200, () => new SubSkillPlayer());
		ClassManager.Store<PassiveSubSkillPlayer>(200, () => new PassiveSubSkillPlayer());
		ClassManager.Store<SkillProperty.Skill>(600, () => new SkillProperty.Skill());
		ClassManager.Store<SkillProperty.PassiveSkill>(300, () => new SkillProperty.PassiveSkill());
		ClassManager.Store<SkillTargetRecord>(100, () => new SkillTargetRecord());
		ClassManager.Store<SkillValidityConditionArrayObject>(100, () => new SkillValidityConditionArrayObject());
		ClassManager.Store<SkillValidityConditionHeroObject>(200, () => new SkillValidityConditionHeroObject());
		ClassManager.Store<AudioGroupData>(400, () => new AudioGroupData());
		ClassManager.Store<AudioGroupName>(800, () => new AudioGroupName());
		ClassManager.Store<RequestSearchArgs>(100, () => new RequestSearchArgs());
		PreGeneratorListObject<ISkillBehavior>(10000, 50);
		PreGeneratorListObject<AttrInfo>(32, 200);
		for (int num = 0; num < 64; num++)
		{
			List<EntityHandle> list2 = CollectionPool<List<EntityHandle>, EntityHandle>.Get();
			list2.Capacity = 32;
			CollectionPool<List<EntityHandle>, EntityHandle>.Release(list2);
		}
		ClassManager.Store<DamageTextDistribution>(16, () => new DamageTextDistribution());
		ClassManager.Store<DamageText>(100, () => new DamageText());
		ClassManager.Store<RenderDamageText>(100, () => new RenderDamageText());
		ClassManager.Store<DamageTextDataInfo>(100, () => new DamageTextDataInfo());
		ClassManager.Store<DamageTextCharacter>(300, () => new DamageTextCharacter());
		ClassManager.Store<DamageTextCowInfo>(300, () => new DamageTextCowInfo());
		ClassManager.Store<AliveSkillSystem>(20, () => new AliveSkillSystem());
		ClassManager.Store<DoMoveSystem>(20, () => new DoMoveSystem());
		ClassManager.Store<AliveElementSystem>(20, () => new AliveElementSystem());
		ClassManager.Store<RenderSystem>(20, () => new RenderSystem());
		ClassManager.Store<EffectSystem>(20, () => new EffectSystem());
		ClassManager.Store<AliveGraphSystem>(20, () => new AliveGraphSystem());
		ClassManager.Store<ObjectSetter<Renderer, float, ERenderLayer>>(2000, () => new ObjectSetter<Renderer, float, ERenderLayer>());
		ConditionFactory.Warmup();
		EffectExecutorFactory.Warmup();
		BattleClassWarmup.Warmup();
	}
}
