using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class MainCityBaseEntity : TViewReusableEntity, IConditionEntityPropTypeFetcher, IQuadTreeObject, IBVHObject2D
{
	public readonly struct OccupationScope : IDisposable
	{
		private readonly MainCityBaseEntity _entity;

		private readonly ulong _occupationId;

		internal OccupationScope(MainCityBaseEntity entity, ulong occupationId)
		{
			_entity = entity;
			_occupationId = occupationId;
		}

		public void Dispose()
		{
			ReleaseAndResumeActions();
		}

		public void ReleaseAndResumeActions()
		{
			_entity?.ReleaseOccupation(_occupationId, resumeActions: true);
		}

		public void ReleaseWithoutResumingActions()
		{
			_entity?.ReleaseOccupation(_occupationId, resumeActions: false);
		}
	}

	protected bool _isBornComplete;

	protected CfgPhysicalEntity _cfgEntity;

	private readonly Dictionary<ulong, MainCityOccupation> _occupations = new Dictionary<ulong, MainCityOccupation>(4);

	[ClassPoolCheckIgnore]
	private ulong _nextOccupationId;

	private int _actionPauseCount;

	public override int id => dynEntity.id;

	public override int mcid => dynEntity.mcid;

	public override int mapUIEntityCid => dynEntity.mapUIEntityCid;

	public override IReadOnlyList<int> offeredQuests => dynEntity.offeredQuests;

	public BVHBounds2D bvhBounds { get; set; }

	public uint bvhQueryId { get; set; }

	public Vector2 quadTreePos { get; set; }

	public virtual BaseDynMainCityEntity dynEntity { get; protected set; }

	public override Vector3 unityPosOfData => GameMathUtil.LogicPos2UnityPos(dynEntity.position);

	public override Quaternion unityRotationOfData => dynEntity.rotation;

	public override CfgPhysicalEntity cfgEntity => _cfgEntity;

	public override TNavigationController navigationCtrl => Singleton<MainCityModule>.Instance.mainController.regionCtrl.navigationCtrl;

	public override bool isPlayerAvatarEntity => false;

	public MainCityRegionCtrl regionCtrl => Singleton<MainCityModule>.Instance.mainController.regionCtrl;

	public virtual bool isMannualTrackable => false;

	public override bool isActionPaused => _actionPauseCount > 0;

	public int FetchConditionProp(ConditionBlackboard blackboard, ConditionEntityPropType type, IReadOnlyList<int> curValueParams)
	{
		if (type == ConditionEntityPropType.EntitySerialBubbleCid)
		{
			if (!(this is MainCityNormalEntity mainCityNormalEntity))
			{
				return 0;
			}
			return mainCityNormalEntity.serialBubbleCid;
		}
		LogicLog.LogFatal($"主城暂不支持的条件类型：3 - {type}。");
		return 0;
	}

	public abstract ServiceNonLevel TryTriggerService(MainCityTriggerType triggerType, out bool anyExecDone, object dynamicObjParam = null, TrigValueTypeParam dynamicValueTypePram = default(TrigValueTypeParam));

	public virtual void OnEntityBirth()
	{
	}

	public virtual void RefreshQuestState()
	{
	}

	public virtual void OnOutofPlayersView()
	{
	}

	public virtual UniTask OnEnterPlayersView()
	{
		if (!_isBornComplete)
		{
			_isBornComplete = true;
			OnEntityBirth();
		}
		return UniTask.CompletedTask;
	}

	public OccupationScope OccupiedBy(MainCityOccupation occupation)
	{
		ulong num = ++_nextOccupationId;
		_occupations.Add(num, occupation);
		if (ShouldPauseActionsForOccupation(occupation) && ++_actionPauseCount == 1)
		{
			PauseOrResumeActions(pause: true);
		}
		return new OccupationScope(this, num);
	}

	private void ReleaseOccupation(ulong occupationId, bool resumeActions)
	{
		if (_occupations.TryGetValue(occupationId, out var value))
		{
			_occupations.Remove(occupationId);
			if (ShouldPauseActionsForOccupation(value) && ((--_actionPauseCount == 0) & resumeActions))
			{
				PauseOrResumeActions(pause: false);
			}
		}
	}

	private static bool ShouldPauseActionsForOccupation(MainCityOccupation occupation)
	{
		if (occupation != MainCityOccupation.DialogQuestInteraction)
		{
			return occupation == MainCityOccupation.SpeechBubble;
		}
		return true;
	}

	private void PauseOrResumeActions(bool pause)
	{
		List<IInterruptibleComponent> list = ListPool<IInterruptibleComponent>.Get();
		try
		{
			foreach (KeyValuePair<ETComponentType, TComponent> item2 in componentMap)
			{
				if (item2.Value is IInterruptibleComponent item)
				{
					list.Add(item);
				}
			}
			foreach (IInterruptibleComponent item3 in list)
			{
				if (pause)
				{
					item3.Pause();
				}
				else
				{
					item3.Resume();
				}
			}
		}
		finally
		{
			ListPool<IInterruptibleComponent>.Put(list);
		}
	}

	private void ClearOccupations()
	{
		_occupations.Clear();
		_actionPauseCount = 0;
	}

	public override void OnReset()
	{
		ClearOccupations();
		base.OnReset();
	}

	public override void Dispose()
	{
		ClearOccupations();
		base.Dispose();
	}

	public override void OnPoolReset()
	{
		ClearOccupations();
		dynEntity = null;
		bvhBounds = default;
		bvhQueryId = 0u;
		quadTreePos = default;
		_cfgEntity = null;
		_isBornComplete = false;
	}
}
