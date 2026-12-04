using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class UnitEffectBehaviour : PlayableBehaviour
{
	public string effectPath;

	public int selfDummy;

	public Vector3 shifting;

	public bool playBySimulate = true;

	public EVFXSpace followType = EVFXSpace.Local;

	public float defaultLength;

	private Transform _owner;

	private Transform _rootPoint;

	private double startTime = -1.0;

	private TimelineAssetInfo _timelineAssetInfo;

	private TimelineAssetInfo.TimelineGameObject _effectAsset;

	private Effect _effect;

	private bool _inLoading;

	public static ScriptPlayable<UnitEffectBehaviour> Create(PlayableGraph graph, GameObject gameObject)
	{
		if (gameObject == null)
		{
			return ScriptPlayable<UnitEffectBehaviour>.Null;
		}
		ScriptPlayable<UnitEffectBehaviour> result = ScriptPlayable<UnitEffectBehaviour>.Create(graph);
		UnitEffectBehaviour behaviour = result.GetBehaviour();
		behaviour._owner = gameObject.transform;
		Object referenceValue = graph.GetResolver().GetReferenceValue(1, out var idValid);
		if (idValid)
		{
			behaviour._timelineAssetInfo = (referenceValue as TimelineAssetInfoHandler).assetInfo;
		}
		return result;
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (!_rootPoint)
		{
			EntityDriver entityDriver = playerData as EntityDriver;
			if (entityDriver != null)
			{
				_rootPoint = entityDriver.transform;
			}
			else
			{
				_rootPoint = _owner;
			}
		}
		if (playable.GetDuration() - playable.GetTime() < 0.009999999776482582)
		{
			StopEffect();
		}
		else
		{
			if (!(startTime >= 0.0))
			{
				return;
			}
			if (_effect == null)
			{
				AddEffect();
				return;
			}
			double previousTime = playable.GetPreviousTime();
			if (playBySimulate)
			{
				_effect.Simulate(previousTime);
			}
			else if (previousTime < (double)_effect.curPlayTime)
			{
				_effect.Simulate(previousTime);
				_effect.Rusume();
			}
		}
	}

	public override void OnBehaviourPlay(Playable playable, FrameData info)
	{
		startTime = playable.GetTime();
	}

	public override void OnBehaviourPause(Playable playable, FrameData info)
	{
		base.OnBehaviourPause(playable, info);
		StopEffect();
	}

	private void StopEffect()
	{
		startTime = -1.0;
		Effect effect = _effect;
		TimelineAssetInfo.TimelineGameObject effectAsset = _effectAsset;
		TimelineAssetInfo timelineAssetInfo = _timelineAssetInfo;
		_effect = null;
		_effectAsset = null;
		ReleaseEffect(effect, effectAsset, timelineAssetInfo);
	}

	private void ReleaseEffect(Effect effect, TimelineAssetInfo.TimelineGameObject asset, TimelineAssetInfo owner)
	{
		try
		{
			if (effect != null)
			{
				effect.FreeController();
				ClassPool.Put(effect);
			}
		}
		finally
		{
			if (owner != null && asset != null && asset.info == owner)
			{
				owner.FreeGameObject(asset);
			}
		}
	}

	private void AddEffect()
	{
		if (_effect == null && !_inLoading)
		{
			CreateEffect().Forget();
		}
	}

	private async UniTaskVoid CreateEffect()
	{
		_inLoading = true;
		TimelineAssetInfo owner = _timelineAssetInfo;
		Effect rEffect = null;
		TimelineAssetInfo.TimelineGameObject rTimelineObj = null;
		try
		{
			if (string.IsNullOrEmpty(effectPath) || owner == null)
			{
				return;
			}
			rTimelineObj = await owner.FetchGameObject(effectPath);
			if (startTime < 0.0 || owner != _timelineAssetInfo || rTimelineObj == null || rTimelineObj.info != owner)
			{
				return;
			}
			if (rTimelineObj.gameObject == null)
			{
				LogGame.LogError("Timeline加载特效失败，特效路径：" + effectPath + "，Timeline : " + owner.AssetName);
				return;
			}
			Transform transform = rTimelineObj.gameObject.transform;
			if (startTime < 0.0 || !_rootPoint)
			{
				return;
			}
			Transform parent;
			if (selfDummy != 0)
			{
				parent = ((selfDummy != -1) ? BindPointUtil.GetBindPoint(selfDummy, _rootPoint) : ManagerCenter.UI.MainCamera.transform);
			}
			else
			{
				parent = _rootPoint.transform;
			}
			Vector3 targetPos = _rootPoint.position;
			if (defaultLength > 0f)
			{
				Vector3 forward = _rootPoint.forward;
				targetPos = _rootPoint.position + forward * defaultLength;
			}
			EVFXSpace vfxSpace = EVFXSpace.Local;
			if (followType != EVFXSpace.Auto)
			{
				vfxSpace = followType;
			}
			EffectInitParam initParam = new EffectInitParam(effectPath, parent, shifting, Quaternion.identity, targetPos, null, 1f, isLoop: false, vfxSpace, null, playByManager: false);
			rEffect = ClassPool<Effect>.Get();
			if (rEffect.SetPlayParam(transform, initParam) && !(startTime < 0.0) && (bool)transform && (rTimelineObj == null || rTimelineObj.info == owner))
			{
				rEffect.Play(initParam);
				if (!(startTime < 0.0) && (bool)transform && (rTimelineObj == null || rTimelineObj.info == owner))
				{
					_effect = rEffect;
					_effectAsset = rTimelineObj;
					rEffect = null;
					rTimelineObj = null;
				}
			}
		}
		finally
		{
			try
			{
				ReleaseEffect(rEffect, rTimelineObj, owner);
			}
			finally
			{
				_inLoading = false;
			}
		}
	}
}
