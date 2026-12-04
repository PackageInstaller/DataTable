#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class AISenseUpdateSystem : ExecuteSystemBase<Game>, IInitializeSystem, ISystem, ICleanupSystem, IPreExecuteSystem
{
	private AIPerceptionSingletonComponent GlobalPerceptionComp;

	private List<FAISenseSourceId> m_RemoveKey = new List<FAISenseSourceId>();

	private HashSet<FAISenseSourceId> removeOGameObjectPerceptionInfoKey = new HashSet<FAISenseSourceId>();

	public AISenseUpdateSystem()
		: base((IMatcher)Matcher<Game>.AllOf<AIPerceptionComponent>())
	{
	}

	public void Initialize()
	{
		GlobalPerceptionComp = GetWorld().GetSingletonComponent<AIPerceptionSingletonComponent>();
	}

	public void Cleanup()
	{
	}

	public void PreExecute()
	{
		foreach (KeyValuePair<PerceptionSourceType, AISense> sense in GlobalPerceptionComp.Senses)
		{
			sense.Value.PreExecute();
		}
	}

	public override void Execute()
	{
		base.Execute();
		UpdateSenseAndProcessStimuli(DeltaTime, GetWorld().CommandFrameTime);
	}

	protected override void Execute(Entity entity)
	{
		AIPerceptionComponent component = entity.GetComponent<AIPerceptionComponent, Game>();
		if (!GlobalPerceptionComp.ListenerContainer.ContainsKey(entity.ID))
		{
			return;
		}
		World world = GetWorld();
		AIPerceptionListenerComponent component2 = entity.GetComponent<AIPerceptionListenerComponent, Game>();
		MonsterInfoComponent component3 = entity.GetComponent<MonsterInfoComponent, Game>();
		foreach (KeyValuePair<PerceptionSourceType, AISense> sense in GlobalPerceptionComp.Senses)
		{
			if (AIPerceptionUtility.HasSense(component2, sense.Key))
			{
				component.ProcessStimuliInterval = component.ProcessStimuliInterval;
				sense.Value.OnListenerUpdate(entity.ID);
				component3.TickedAtFrame_AISense = world.CommandFrame;
			}
		}
	}

	public void UpdateSenseAndProcessStimuli(float deltaTime, float currentTime)
	{
		bool flag = false;
		if (GlobalPerceptionComp.NextStimulusTickTime <= currentTime)
		{
			flag = StepStimuliAge(GlobalPerceptionComp.StimulusTickInterval + (currentTime - GlobalPerceptionComp.NextStimulusTickTime));
			GlobalPerceptionComp.NextStimulusTickTime = currentTime + GlobalPerceptionComp.StimulusTickInterval;
		}
		bool flag2 = false;
		foreach (AISense value in GlobalPerceptionComp.Senses.Values)
		{
			flag2 |= value?.StepTime(deltaTime) ?? false;
		}
		if (flag2)
		{
			foreach (AISense value2 in GlobalPerceptionComp.Senses.Values)
			{
				value2.UpdateCheck(deltaTime);
			}
		}
		bool sort = flag2;
		bool flag3 = DeliverDelayedStimuli(sort);
		if (!(flag2 | flag3 | flag))
		{
			return;
		}
		foreach (KeyValuePair<uint, PerceptionSourceType> item in GlobalPerceptionComp.ListenerContainer)
		{
			Entity entity = GetWorld().GetEntity(item.Key);
			if (entity != null)
			{
				AIPerceptionComponent component = entity.GetComponent<AIPerceptionComponent, Game>();
				if (CanProcessStimuli(component, currentTime))
				{
					ProcessListenerStimuli(entity, component, currentTime, force: true);
				}
			}
		}
	}

	public void ProcessListenerStimuli(Entity entity, AIPerceptionComponent listener, float currentTime, bool force = false)
	{
		if (force)
		{
			ProcessComponentStimuli(entity, entity.GetComponent<AIPerceptionComponent, Game>());
			listener.HaveStimulusToProcess = false;
			listener.LastUpdateTime = GetWorld().CommandFrameTime;
		}
	}

	public bool CanProcessStimuli(AIPerceptionComponent listener, float currentTime)
	{
		if (listener.HaveStimulusToProcess)
		{
			return listener.LastUpdateTime + listener.ProcessStimuliInterval <= currentTime;
		}
		return false;
	}

	public bool StepStimuliAge(float stepInterval)
	{
		bool result = false;
		if (stepInterval <= 0f)
		{
			Log.Error("[AI]AIPerceptionSystem步进刺激的时间间隔小于等于0！");
			return false;
		}
		foreach (KeyValuePair<uint, PerceptionSourceType> item in GlobalPerceptionComp.ListenerContainer)
		{
			Entity entity = GetWorld().GetEntity(item.Key);
			if (entity != null)
			{
				AIPerceptionComponent component = entity.GetComponent<AIPerceptionComponent, Game>();
				if (StepAge(stepInterval, component))
				{
					component.MarkExpired();
					result = true;
				}
			}
			else
			{
				Log.Error($"[AI]StepStimuliAge！ entity null.  listener EntityId: {item.Key}");
			}
		}
		return result;
	}

	public bool StepAge(float stepInterval, AIPerceptionComponent perceptionComponent)
	{
		bool result = false;
		m_RemoveKey.Clear();
		foreach (KeyValuePair<FAISenseSourceId, AIPerceptionInfo> item in perceptionComponent.GameObjectPerceptionInfoContainer)
		{
			if (item.Value.SourceId == FAISenseSourceId.InvalidSource)
			{
				m_RemoveKey.Add(item.Key);
				continue;
			}
			for (int i = 0; i < item.Value.SenseLastSensedStimuli.Count; i++)
			{
				AIStimulus aIStimulus = item.Value.SenseLastSensedStimuli[i];
				if (aIStimulus.Initialized)
				{
					if ((aIStimulus.ActiveAndSuccessfullySensed || aIStimulus.NotifyOnlyValueChange) && !aIStimulus.StepAge(stepInterval) && item.Value.SourceId != FAISenseSourceId.InvalidSource && perceptionComponent.ForgetTargetWhenNoStimulusForTarget)
					{
						aIStimulus.MarkExpired();
						AIPerceptionUtility.RegisterStimulus(item.Value.SourceId, aIStimulus, perceptionComponent);
						result = true;
					}
					item.Value.SenseLastSensedStimuli[i] = aIStimulus;
				}
			}
		}
		foreach (FAISenseSourceId item2 in m_RemoveKey)
		{
			perceptionComponent.GameObjectPerceptionInfoContainer.Remove(item2);
		}
		return result;
	}

	public bool DeliverDelayedStimuli(bool sort)
	{
		if (GlobalPerceptionComp.DelayedStimuli.Count <= 0)
		{
			return false;
		}
		if (sort)
		{
			GlobalPerceptionComp.DelayedStimuli.Sort();
		}
		int num = 0;
		float commandFrameTime = GetWorld().CommandFrameTime;
		while (num < GlobalPerceptionComp.DelayedStimuli.Count && GlobalPerceptionComp.DelayedStimuli[num].deliveryTime <= commandFrameTime)
		{
			AIStimulusDelayed aIStimulusDelayed = GlobalPerceptionComp.DelayedStimuli[num];
			if (aIStimulusDelayed.instigatorId == FAISenseSourceId.InvalidSource)
			{
				num++;
				continue;
			}
			if (aIStimulusDelayed.stimulus.SenseSourceType != PerceptionSourceType.kSenseNone && GlobalPerceptionComp.ListenerContainer.ContainsKey(aIStimulusDelayed.listenerID))
			{
				_ = GlobalPerceptionComp.ListenerContainer[aIStimulusDelayed.listenerID];
				Entity entity = GetWorld().GetEntity(aIStimulusDelayed.listenerID);
				if (entity != null)
				{
					AIPerceptionUtility.RegisterStimulusToListener(aIStimulusDelayed.instigatorId, entity.GetComponent<AIPerceptionComponent, Game>(), ref aIStimulusDelayed.stimulus);
				}
				else
				{
					Log.Error("[AI]StepStimuliAge！ entity null");
				}
			}
			num++;
		}
		GlobalPerceptionComp.DelayedStimuli.RemoveRange(0, num);
		return num > 0;
	}

	public void ProcessComponentStimuli(Entity entity, AIPerceptionComponent perceptionComponent)
	{
		if (perceptionComponent.StimulusToProcess.Count <= 0)
		{
			Log.Error($"[AI]AIPerceptionComponent.ProcessStimuli在没有刺激需要处理的时候被调用 id:{entity.ID}");
			return;
		}
		List<FAISenseSourceId> list = CollectionPool<List<FAISenseSourceId>, FAISenseSourceId>.Get();
		List<FAISenseSourceId> list2 = CollectionPool<List<FAISenseSourceId>, FAISenseSourceId>.Get();
		removeOGameObjectPerceptionInfoKey.Clear();
		foreach (FAISenseSourceId waitForgetSourceId in perceptionComponent.WaitForgetSourceIds)
		{
			list2.Add(waitForgetSourceId);
		}
		perceptionComponent.WaitForgetSourceIds.Clear();
		for (int i = 0; i < perceptionComponent.StimulusToProcess.Count; i++)
		{
			AIStimulusToProcess aIStimulusToProcess = perceptionComponent.StimulusToProcess[i];
			if (aIStimulusToProcess.SourceID == FAISenseSourceId.InvalidSource)
			{
				continue;
			}
			if (aIStimulusToProcess.Stimulus.SenseSourceType == PerceptionSourceType.kSenseNone)
			{
				Log.Error("【AI】刺激的SenseID为非法，需要检查SenseID的来源");
				return;
			}
			FAISenseSourceId sourceID = aIStimulusToProcess.SourceID;
			if (!perceptionComponent.GameObjectPerceptionInfoContainer.TryGetValue(sourceID, out AIPerceptionInfo value))
			{
				if (!aIStimulusToProcess.Stimulus.SuccessfullySensed)
				{
					continue;
				}
				value = CommonObjectPool.Instance().GetOneObject<AIPerceptionInfo>();
				value.InitAIPerceptionInfo(sourceID);
				value.IsHostile = TeamUtils.IsHostile(GetWorld(), entity.ID, sourceID.EntityId);
				perceptionComponent.GameObjectPerceptionInfoContainer.Add(sourceID, value);
			}
			AIStimulus value2 = value.SenseLastSensedStimuli[aIStimulusToProcess.Stimulus.SenseID.Index];
			bool successfullySensed = value2.SuccessfullySensed;
			bool flag = !aIStimulusToProcess.Stimulus.NotifyOnlyValueChange || aIStimulusToProcess.Stimulus.SuccessfullySensed != successfullySensed;
			if (aIStimulusToProcess.Stimulus.SuccessfullySensed)
			{
				RefreshStimulus(value, aIStimulusToProcess.Stimulus);
			}
			else if (!value2.Expired)
			{
				if (flag)
				{
					value2.MarkNoLongerSensed();
					value2.SetStimulusAge(0f, out var _);
					value.SenseLastSensedStimuli[aIStimulusToProcess.Stimulus.SenseID.Index] = value2;
				}
			}
			else if (perceptionComponent.ForgetTargetWhenNoStimulusForTarget && !value.HasAnyKnownStimulus() && !list2.Contains(value.SourceId))
			{
				list2.Add(value.SourceId);
			}
			if (flag)
			{
				if (FAISenseSourceId.InvalidSource == value.SourceId)
				{
					removeOGameObjectPerceptionInfoKey.Add(sourceID);
				}
				else if (!list.Contains(value.SourceId))
				{
					list.Add(value.SourceId);
				}
			}
			if (flag || aIStimulusToProcess.Stimulus.SenseSourceType == PerceptionSourceType.kGlobalSenseSight)
			{
				perceptionComponent.OnSourcePerceptionInfoUpdatedDelegate?.Invoke(perceptionComponent, new AIPerceptionUpdateInfo(value.SourceId, aIStimulusToProcess.Stimulus));
			}
		}
		perceptionComponent.StimulusToProcess.Clear();
		World world = GetWorld();
		foreach (FAISenseSourceId item in list2)
		{
			AIPerceptionUtility.ForgetSource(world, item, perceptionComponent, entity.ID);
		}
		foreach (FAISenseSourceId item2 in removeOGameObjectPerceptionInfoKey)
		{
			perceptionComponent.GameObjectPerceptionInfoContainer.Remove(item2);
		}
		list.Clear();
		list2.Clear();
		CollectionPool<List<FAISenseSourceId>, FAISenseSourceId>.Release(list);
		CollectionPool<List<FAISenseSourceId>, FAISenseSourceId>.Release(list2);
	}

	public void RefreshStimulus(AIPerceptionInfo perceptionInfo, AIStimulus newStimulus)
	{
		int index = (int)newStimulus.SenseID.m_Index;
		AIStimulus aIStimulus = perceptionInfo.SenseLastSensedStimuli[index];
		if (aIStimulus.Age >= newStimulus.Age || aIStimulus.Strength < newStimulus.Strength)
		{
			perceptionInfo.SenseLastSensedStimuli[index] = newStimulus;
		}
	}
}
