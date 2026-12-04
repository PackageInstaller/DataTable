using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.AI;

namespace CustomGamePlay;

public class MonsterAudioSystem : MonoUpdateSystemBase<Game>, ICleanupSystem, ISystem
{
	public const int EliteAndNormalAudioLimit = 3;

	public readonly BinaryHeap<FMonsterAudioWrapper> AudioHeap = new BinaryHeap<FMonsterAudioWrapper>(EBinaryHeapSortType.Maximum);

	public uint ClosestCullingEntityId;

	protected override uint ExecuteFrameInterval => GameExportDefine.ExecuteFrameIntervalArray[(int)GameExportDefine.CurrentQuality];

	public MonsterAudioSystem()
		: base((IMatcher)null)
	{
		m_Matcher = Matcher<Game>.AllOf<MonsterAudioComponent>();
	}

	public override void MonoUpdate(float deltaTime)
	{
		PendingAudio2Heap();
		PlayAudioLimited();
		TryClearAudioHeap();
	}

	private void PlayAudioLimited()
	{
		int num = 0;
		while (AudioHeap.Count > 0)
		{
			FMonsterAudioWrapper audioWrapper = AudioHeap.Dequeue();
			ITimeService service = GetWorld().GetService<ITimeService>(EServiceType.TimeService);
			if (audioWrapper.IsExpired(service.CurrentTime()))
			{
				continue;
			}
			bool flag = false;
			if (audioWrapper.bCulling)
			{
				if (audioWrapper.entityId == ClosestCullingEntityId)
				{
					flag = true;
				}
				continue;
			}
			if (audioWrapper.entityLevelType == LevelType.Boss)
			{
				flag = true;
			}
			else
			{
				LevelType entityLevelType = audioWrapper.entityLevelType;
				if ((uint)entityLevelType <= 1u)
				{
					num++;
					if (num > 3)
					{
						break;
					}
					flag = true;
				}
				else
				{
					flag = true;
				}
			}
			if (flag)
			{
				PostEvent(ref audioWrapper);
			}
		}
	}

	private void TryClearAudioHeap()
	{
		if (AudioHeap.Count > 30)
		{
			AudioHeap.Clear();
		}
	}

	private void PostEvent(ref FMonsterAudioWrapper audioWrapper)
	{
		if (!string.IsNullOrEmpty(audioWrapper.audioName))
		{
			if (audioWrapper.bIsWorldPositionAudio)
			{
				AudioUtil.PostEvent(GetWorld(), audioWrapper.audioName, audioWrapper.WorldPosition);
			}
			else
			{
				AudioUtil.PostEvent(GetWorld(), audioWrapper.entityId, audioWrapper.audioName);
			}
		}
	}

	private void PendingAudio2Heap()
	{
		float num = float.MaxValue;
		ClosestCullingEntityId = 0u;
		float3 worldCameraPosition = CameraUtil.GetWorldCameraPosition(GetWorld());
		ITimeService service = GetWorld().GetService<ITimeService>(EServiceType.TimeService);
		Entity[] entities = m_Context.GetGroup(m_Matcher).GetEntities();
		foreach (Entity entity in entities)
		{
			MonsterAudioComponent component = entity.GetComponent<MonsterAudioComponent, Game>();
			if (component == null)
			{
				break;
			}
			if (component.PendingAudioList.Count > 0)
			{
				float num2 = math.distancesq(worldCameraPosition, entity.GetComponent<TransformPositionComponent, Game>().LogicPosition);
				if (num2 < num)
				{
					num = num2;
					ClosestCullingEntityId = entity.ID;
				}
			}
			foreach (FMonsterPendingAudioWrapper pendingAudio in component.PendingAudioList)
			{
				AudioHeap.Enqueue(new FMonsterAudioWrapper(pendingAudio, IsCulling(entity), entity.ID, service.CurrentTime(), pendingAudio.audioName));
			}
			component.PendingAudioList.Clear();
		}
	}

	private bool IsCulling(Entity entity)
	{
		return false;
	}

	public void Cleanup()
	{
		AudioHeap?.Clear();
	}
}
