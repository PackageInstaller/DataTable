using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class UIEffectBehaviour : PlayableBehaviour
{
	public string effectPath;

	public bool playBySimulate = true;

	private double startTime = -1.0;

	private TimelineAssetInfo _timelineAssetInfo;

	private TimelineAssetInfo.TimelineGameObject _effectAsset;

	private Effect _effect;

	private RectTransform _effectParent;

	private bool _loadingEffect;

	private ulong _effectLoadVersion;

	public static ScriptPlayable<UIEffectBehaviour> Create(PlayableGraph graph, GameObject gameObject)
	{
		if (gameObject == null)
		{
			return ScriptPlayable<UIEffectBehaviour>.Null;
		}
		ScriptPlayable<UIEffectBehaviour> result = ScriptPlayable<UIEffectBehaviour>.Create(graph);
		UIEffectBehaviour behaviour = result.GetBehaviour();
		Object referenceValue = graph.GetResolver().GetReferenceValue(1, out var idValid);
		if (idValid)
		{
			behaviour._timelineAssetInfo = (referenceValue as TimelineAssetInfoHandler).assetInfo;
		}
		return result;
	}

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (!_effectParent)
		{
			_effectParent = playerData as RectTransform;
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
		_effectLoadVersion++;
		startTime = -1.0;
		_loadingEffect = false;
		Effect effect = _effect;
		TimelineAssetInfo.TimelineGameObject effectAsset = _effectAsset;
		TimelineAssetInfo timelineAssetInfo = _timelineAssetInfo;
		_effect = null;
		_effectAsset = null;
		ReleaseEffect(effect, effectAsset, timelineAssetInfo);
	}

	private static void ReleaseEffect(Effect effect, TimelineAssetInfo.TimelineGameObject asset, TimelineAssetInfo owner)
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
		if (_effect == null && !_loadingEffect && (bool)_effectParent)
		{
			CreateEffect().Forget();
		}
	}

	private async UniTaskVoid CreateEffect()
	{
		ulong version = ++_effectLoadVersion;
		TimelineAssetInfo owner = _timelineAssetInfo;
		_loadingEffect = true;
		Effect rEffect = null;
		TimelineAssetInfo.TimelineGameObject asset = null;
		try
		{
			Transform effectParent = _effectParent;
			EffectInitParam rInitParam = new EffectInitParam(effectPath, effectParent, Vector3.zero, Quaternion.identity, Vector3.zero, null, 1f, isLoop: false, EVFXSpace.Local, null, playByManager: false);
			if (string.IsNullOrEmpty(effectPath) || owner == null)
			{
				return;
			}
			asset = await owner.FetchGameObject(effectPath);
			if (version != _effectLoadVersion || startTime < 0.0 || owner != _timelineAssetInfo || asset == null || asset.info != owner || !asset.gameObject)
			{
				return;
			}
			Transform transform = asset.gameObject.transform;
			if (version != _effectLoadVersion || startTime < 0.0)
			{
				return;
			}
			rEffect = ClassPool<Effect>.Get();
			if (rEffect.SetPlayParam(transform, rInitParam) && version == _effectLoadVersion)
			{
				rEffect.Play(rInitParam);
				if (version == _effectLoadVersion)
				{
					_effect = rEffect;
					_effectAsset = asset;
					rEffect = null;
					asset = null;
				}
			}
		}
		finally
		{
			if (version == _effectLoadVersion)
			{
				_loadingEffect = false;
			}
			ReleaseEffect(rEffect, asset, owner);
		}
	}
}
