using System.Collections.Generic;
using Lens.Gameplay.Managers.CostumeChangeManager;
using UnityEngine;

namespace Lens.Gameplay.Story;

public static class StoryLodChangeQueue
{
	private struct LodChangeEntry
	{
		public CharacterActor characterActor;

		public PartAsset.LodLv lodLv;

		public bool lockLod;
	}

	private struct AvatarLodState
	{
		public float lastProcessTime;

		public StoryAvatar avatar;

		public PartAsset.LodLv lastLodLv;

		public bool lastLockLod;
	}

	private static readonly List<LodChangeEntry> s_Queue = new List<LodChangeEntry>();

	private static readonly Dictionary<CharacterActor, AvatarLodState> s_AvatarStates = new Dictionary<CharacterActor, AvatarLodState>();

	public const float PROCESS_INTERVAL = 0.1f;

	private static float s_lastProcessTime = -999f;

	public static int pendingCount => s_Queue.Count;

	public static void Enqueue(CharacterActor characterActor, PartAsset.LodLv lodLv, bool lockLod)
	{
		if (characterActor == null)
		{
			return;
		}
		for (int num = s_Queue.Count - 1; num >= 0; num--)
		{
			if (s_Queue.get_Item(num).characterActor == characterActor)
			{
				s_Queue.RemoveAt(num);
			}
		}
		if (s_AvatarStates.TryGetValue(characterActor, out var value) && value.avatar == characterActor.avatar && value.lastLodLv == lodLv && value.lastLockLod == lockLod)
		{
			characterActor.ReBindBlendShape();
			return;
		}
		s_Queue.Add(new LodChangeEntry
		{
			characterActor = characterActor,
			lodLv = lodLv,
			lockLod = lockLod
		});
	}

	public static void RecordApplied(CharacterActor characterActor, PartAsset.LodLv lodLv, bool lockLod)
	{
		if (!(characterActor == null))
		{
			s_AvatarStates.set_Item(characterActor, new AvatarLodState
			{
				lastProcessTime = Time.time,
				avatar = characterActor.avatar,
				lastLodLv = lodLv,
				lastLockLod = lockLod
			});
		}
	}

	public static void Update()
	{
		if (s_Queue.Count == 0 || Time.time - s_lastProcessTime < 0.1f)
		{
			return;
		}
		int num = 0;
		while (num < s_Queue.Count)
		{
			LodChangeEntry lodChangeEntry = s_Queue.get_Item(num);
			if (lodChangeEntry.characterActor == null || lodChangeEntry.characterActor.avatar?.biologyAvatar == null)
			{
				s_Queue.RemoveAt(num);
				num--;
				num++;
				continue;
			}
			s_Queue.RemoveAt(num);
			s_AvatarStates.set_Item(lodChangeEntry.characterActor, new AvatarLodState
			{
				lastProcessTime = Time.time,
				avatar = lodChangeEntry.characterActor.avatar,
				lastLodLv = lodChangeEntry.lodLv,
				lastLockLod = lodChangeEntry.lockLod
			});
			s_lastProcessTime = Time.time;
			lodChangeEntry.characterActor.ExecuteLodChange(lodChangeEntry.lodLv, lodChangeEntry.lockLod);
			break;
		}
	}

	public static void Clear()
	{
		_ = s_Queue.Count;
		_ = 0;
		s_Queue.Clear();
		s_AvatarStates.Clear();
		s_lastProcessTime = -999f;
	}
}
