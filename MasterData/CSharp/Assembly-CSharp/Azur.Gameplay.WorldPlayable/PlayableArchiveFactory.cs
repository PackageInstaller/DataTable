using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework;

namespace Azur.Gameplay.WorldPlayable;

public static class PlayableArchiveFactory
{
	private delegate IPlayableArchiveContributor ProduceContributor();

	private delegate IPlayableArchiveInfo ProduceArchiveInfo(EArchiveCleanMode cleanMode);

	private static readonly Dictionary<EArchiveInfoType, ProduceContributor> ContributorInfoTypeProducerDic = new Dictionary<EArchiveInfoType, ProduceContributor>
	{
		{
			EArchiveInfoType.PlayableStep,
			ProduceStepContributor
		},
		{
			EArchiveInfoType.HeroTransform,
			ProduceHeroTransformContributor
		},
		{
			EArchiveInfoType.ObjectInstanceCreateState,
			ProduceObjectInstanceCreateStateContributor
		},
		{
			EArchiveInfoType.ObjectTransform,
			ProduceObjectTransformContributor
		},
		{
			EArchiveInfoType.ObjectState,
			ProduceObjectStateContributor
		},
		{
			EArchiveInfoType.PlayableBoolean,
			ProduceBooleanContributor
		},
		{
			EArchiveInfoType.PuzzleJenga,
			ProduceJengaContributor
		},
		{
			EArchiveInfoType.CrashedAirship,
			ProduceCrashedAirshipContributor
		}
	};

	private static readonly Dictionary<EArchiveInfoType, ProduceArchiveInfo> ArchiveInfoTypeProducerDic = new Dictionary<EArchiveInfoType, ProduceArchiveInfo>
	{
		{
			EArchiveInfoType.PlayableStep,
			ProduceStepArchiveInfo
		},
		{
			EArchiveInfoType.HeroTransform,
			ProduceHeroTransformArchiveInfo
		},
		{
			EArchiveInfoType.ObjectInstanceCreateState,
			ProduceObjectInstanceCreateStateArchiveInfo
		},
		{
			EArchiveInfoType.ObjectTransform,
			ProduceObjectTransformArchiveInfo
		},
		{
			EArchiveInfoType.ObjectState,
			ProduceObjectStateArchiveInfo
		},
		{
			EArchiveInfoType.PlayableBoolean,
			ProduceBooleanArchiveInfo
		},
		{
			EArchiveInfoType.PuzzleJenga,
			ProduceJengaArchiveInfo
		},
		{
			EArchiveInfoType.CrashedAirship,
			ProduceCrashedAirshipArchiveInfo
		}
	};

	private static IPlayableArchiveContributor ProduceStepContributor()
	{
		return ClassManager.Get<StepArchiveContributor>();
	}

	private static IPlayableArchiveContributor ProduceHeroTransformContributor()
	{
		return ClassManager.Get<HeroTransformArchiveContributor>();
	}

	private static IPlayableArchiveContributor ProduceObjectInstanceCreateStateContributor()
	{
		return ClassManager.Get<ObjectCreateArchiveContributor>();
	}

	private static IPlayableArchiveContributor ProduceObjectTransformContributor()
	{
		return ClassManager.Get<ObjectTransformArchiveContributor>();
	}

	private static IPlayableArchiveContributor ProduceObjectStateContributor()
	{
		return null;
	}

	private static IPlayableArchiveContributor ProduceBooleanContributor()
	{
		return ClassManager.Get<BooleanArchiveContributor>();
	}

	private static IPlayableArchiveContributor ProduceJengaContributor()
	{
		return ClassManager.Get<JengaArchiveContributor>();
	}

	private static IPlayableArchiveContributor ProduceCrashedAirshipContributor()
	{
		return ClassManager.Get<CrashedAirshipArchiveContributor>();
	}

	public static IPlayableArchiveContributor ProduceArchiveContributor(EArchiveInfoType infoType)
	{
		if (ContributorInfoTypeProducerDic.TryGetValue(infoType, out var value))
		{
			return value?.Invoke();
		}
		return null;
	}

	private static IPlayableArchiveInfo ProduceStepArchiveInfo(EArchiveCleanMode cleanMode)
	{
		return ClassManager.Get<StepArchiveInfo>();
	}

	private static IPlayableArchiveInfo ProduceHeroTransformArchiveInfo(EArchiveCleanMode cleanMode)
	{
		return ClassManager.Get<HeroTransformArchiveInfo>();
	}

	private static IPlayableArchiveInfo ProduceObjectInstanceCreateStateArchiveInfo(EArchiveCleanMode cleanMode)
	{
		return ClassManager.Get<ObjectInstanceCreateArchiveInfo>();
	}

	private static IPlayableArchiveInfo ProduceObjectTransformArchiveInfo(EArchiveCleanMode cleanMode)
	{
		return ClassManager.Get<ObjectTransformArchiveInfo>();
	}

	private static IPlayableArchiveInfo ProduceObjectStateArchiveInfo(EArchiveCleanMode cleanMode)
	{
		return null;
	}

	private static IPlayableArchiveInfo ProduceBooleanArchiveInfo(EArchiveCleanMode cleanMode)
	{
		return ClassManager.Get<BooleanArchiveInfo>();
	}

	private static IPlayableArchiveInfo ProduceJengaArchiveInfo(EArchiveCleanMode cleanMode)
	{
		return ClassManager.Get<JengaArchiveInfo>();
	}

	private static IPlayableArchiveInfo ProduceCrashedAirshipArchiveInfo(EArchiveCleanMode cleanMode)
	{
		return ClassManager.Get<CrashedAirshipArchiveInfo>();
	}

	public static IPlayableArchiveInfo ProduceArchiveArchiveInfo(int playableId, int archiveId, EArchiveInfoType infoType, EArchiveCleanMode cleanMode)
	{
		if (ArchiveInfoTypeProducerDic.TryGetValue(infoType, out var value))
		{
			IPlayableArchiveInfo playableArchiveInfo = value?.Invoke(cleanMode);
			if (playableArchiveInfo != null)
			{
				if (cleanMode == EArchiveCleanMode.Never && !(playableArchiveInfo is IPlayableArchivePersistence))
				{
					MJLog.LogError("玩法存档配置错误,类型:{0} 不支持持久化,playableId:{1},archiveId:{2}", infoType, playableId, archiveId, ELogModule.Playable);
				}
				playableArchiveInfo.playableId = playableId;
				playableArchiveInfo.archiveId = archiveId;
				return playableArchiveInfo;
			}
		}
		return null;
	}

	public static PlayableEmptyArchiveInfo ProduceEmptyArchiveInfo(int playableId, int archiveId)
	{
		PlayableEmptyArchiveInfo playableEmptyArchiveInfo = ClassManager.Get<PlayableEmptyArchiveInfo>();
		playableEmptyArchiveInfo.playableId = playableId;
		playableEmptyArchiveInfo.archiveId = archiveId;
		return playableEmptyArchiveInfo;
	}
}
