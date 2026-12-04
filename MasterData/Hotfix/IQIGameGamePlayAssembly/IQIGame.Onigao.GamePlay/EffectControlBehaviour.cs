using System;
using System.Collections.Generic;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class EffectControlBehaviour : MonoBehaviour
{
	public enum EffectControlType
	{
		None,
		Laser,
		Bullet,
		OtherDummy
	}

	public enum EEffectStageType
	{
		All,
		Start,
		Loop,
		End
	}

	[Serializable]
	public class ParticleControlData
	{
		public EffectControlType controlType;

		public EEffectStageType stageType;

		public ParticleSystem particle;

		public ParticleSystem[] particles;

		public LineRenderer LineRenderer;

		public int[] paramInt;

		public bool onlyRotateY;

		public float duration;
	}

	[SerializeField]
	public float startDuration;

	[SerializeField]
	public float loopDuration;

	[SerializeField]
	public float endDuration;

	[SerializeField]
	public float allDuration;

	[SerializeField]
	public bool threePart;

	[SerializeField]
	public bool loop;

	[SerializeField]
	public ParticleSystem mainParticle;

	[SerializeField]
	public PlayableDirector director;

	[SerializeField]
	public List<ParticleControlData> controlData;

	private BaseEntityBindPointComponent bindPointCom;

	private bool _isAutoUpdate;

	private EVFXSpace dummyFollowType;

	private bool _subTimelineIsPlaying;

	private EEffectStageType _curPlayStage;

	private float _startPlayTime => curPlayTime;

	private float _endPlayTime => curPlayTime - startDuration - loopDuration;

	private float _loopPlayTime => curPlayTime - startDuration;

	public float duration => Mathf.Max(allDuration, startDuration + loopDuration + endDuration);

	public bool isEnd
	{
		get
		{
			if (_curPlayStage == EEffectStageType.End)
			{
				if (!(endDuration <= 0f))
				{
					return _endPlayTime >= endDuration;
				}
				return true;
			}
			return false;
		}
	}

	public float curPlayTime { get; private set; }

	public Vector3 startPos { get; set; }

	public Vector3 targetPos { get; set; }

	public Vector3 targetScale { get; set; }

	public EEffectStageType curPlayStage
	{
		get
		{
			return _curPlayStage;
		}
		set
		{
			_curPlayStage = value;
			for (int i = 0; i < controlData.Count; i++)
			{
				ParticleControlData particleControlData = controlData.get_Item(i);
				if ((bool)particleControlData.particle)
				{
					particleControlData.particle.gameObject.SetActive(particleControlData.stageType == EEffectStageType.All || particleControlData.stageType == _curPlayStage);
				}
			}
			if (_curPlayStage == EEffectStageType.End && threePart)
			{
				curPlayTime = startDuration + loopDuration;
			}
		}
	}

	public void Hide()
	{
		gameObject.SetActive(value: false);
	}

	private void OnDisable()
	{
		if (_isAutoUpdate)
		{
			ManagerCenter.MonoDriver.updateEvent -= OnUpdate;
			_isAutoUpdate = false;
		}
	}

	public void PlayAutoUpdate(EEffectStageType startStage, BaseEntityBindPointComponent bindPointCom = null)
	{
		Play(startStage, bindPointCom, Vector3.zero, isAutoUpdate: true);
	}

	public void PlayAutoUpdate(EEffectStageType startStage, Vector3 worldPos)
	{
		Play(startStage, null, worldPos, isAutoUpdate: true);
	}

	public void Play(EEffectStageType startStage, BaseEntityBindPointComponent bindPointCom, Vector3 worldPos, bool isAutoUpdate = false)
	{
		startPos = transform.position;
		targetPos = worldPos;
		this.bindPointCom = bindPointCom;
		_isAutoUpdate = isAutoUpdate;
		gameObject.SetActive(value: true);
		switch (startStage)
		{
		case EEffectStageType.End:
			curPlayTime = startDuration + loopDuration;
			break;
		case EEffectStageType.Loop:
			curPlayTime = startDuration;
			break;
		default:
			curPlayTime = 0f;
			break;
		}
		ParticleSimulate(curPlayTime);
		if (!threePart)
		{
			if ((bool)mainParticle)
			{
				mainParticle.Play();
			}
			curPlayStage = ((startStage == EEffectStageType.End) ? EEffectStageType.End : EEffectStageType.All);
		}
		else
		{
			curPlayStage = EEffectStageType.Start;
		}
		if (_isAutoUpdate)
		{
			ManagerCenter.MonoDriver.updateEvent += OnUpdate;
		}
	}

	public void OnUpdate(float deltaTime, float unScaledDeltaTime)
	{
		if (!gameObject.activeInHierarchy)
		{
			return;
		}
		curPlayTime += deltaTime;
		switch (curPlayStage)
		{
		case EEffectStageType.Start:
			if (_startPlayTime >= startDuration)
			{
				if (loopDuration <= 0f)
				{
					curPlayStage = EEffectStageType.End;
				}
				else
				{
					curPlayStage = EEffectStageType.Loop;
				}
			}
			break;
		case EEffectStageType.Loop:
			if (loopDuration > 0f && _loopPlayTime >= loopDuration && !loop)
			{
				curPlayStage = EEffectStageType.End;
			}
			break;
		}
		OnFrameUpdate();
	}

	private void OnFrameUpdate()
	{
		for (int i = 0; i < controlData.Count; i++)
		{
			ParticleControlData particleControlData = controlData.get_Item(i);
			if (particleControlData.stageType != curPlayStage && particleControlData.stageType != EEffectStageType.All)
			{
				continue;
			}
			switch (particleControlData.controlType)
			{
			case EffectControlType.Laser:
				if (particleControlData.particles.Length != 0 && (bool)particleControlData.particles[0])
				{
					particleControlData.particles[0].transform.position = startPos;
				}
				if (particleControlData.particles.Length > 1 && (bool)particleControlData.particles[1])
				{
					particleControlData.particles[1].transform.position = targetPos;
				}
				if ((bool)particleControlData.LineRenderer)
				{
					particleControlData.LineRenderer.SetPosition(0, startPos);
					particleControlData.LineRenderer.SetPosition(1, targetPos);
				}
				break;
			case EffectControlType.Bullet:
				if ((bool)particleControlData.particle)
				{
					particleControlData.particle.transform.localPosition = targetPos;
					if (particleControlData.paramInt.Get(1) == 1)
					{
						particleControlData.particle.transform.localScale = targetScale;
					}
				}
				break;
			case EffectControlType.OtherDummy:
				if ((bool)particleControlData.particle && bindPointCom != null)
				{
					Transform transform = particleControlData.particle.transform;
					Transform bindPoint = bindPointCom.GetBindPoint(particleControlData.paramInt.Get(0));
					transform.position = bindPoint.position;
					if ((dummyFollowType & EVFXSpace.WorldRotation) != 0)
					{
						transform.rotation = bindPoint.rotation;
					}
				}
				break;
			}
			if (particleControlData.onlyRotateY)
			{
				Vector3 eulerAngles = base.transform.rotation.eulerAngles;
				eulerAngles.x = 0f;
				eulerAngles.z = 0f;
				Quaternion rotation = Quaternion.Euler(eulerAngles);
				particleControlData.particle.transform.rotation = rotation;
			}
		}
	}

	public void ParticleSimulate(float curTime)
	{
		curPlayTime = curTime;
		if (!threePart)
		{
			if ((bool)mainParticle)
			{
				if (curPlayTime > duration)
				{
					mainParticle.Simulate(0f, withChildren: true, restart: true);
					return;
				}
				mainParticle.Simulate(curPlayTime, withChildren: true, restart: true);
			}
			if ((bool)director && director.state != PlayState.Playing && !_subTimelineIsPlaying)
			{
				director.Play();
				_subTimelineIsPlaying = true;
			}
			return;
		}
		for (int i = 0; i < controlData.Count; i++)
		{
			ParticleControlData particleControlData = controlData.get_Item(i);
			if (particleControlData.stageType == curPlayStage)
			{
				float t = curPlayTime;
				switch (curPlayStage)
				{
				case EEffectStageType.Loop:
					t = _loopPlayTime % loopDuration;
					break;
				case EEffectStageType.Start:
					t = ((!(_startPlayTime > startDuration)) ? _startPlayTime : 0f);
					break;
				case EEffectStageType.End:
					t = ((!(_endPlayTime > endDuration)) ? _endPlayTime : 0f);
					break;
				}
				if ((bool)particleControlData.particle)
				{
					particleControlData.particle.Simulate(t, withChildren: true, restart: false);
				}
			}
		}
	}

	public float RestartLoop()
	{
		curPlayTime = startDuration;
		curPlayStage = EEffectStageType.Loop;
		if (threePart)
		{
			for (int i = 0; i < controlData.Count; i++)
			{
				ParticleControlData particleControlData = controlData.get_Item(i);
				switch (particleControlData.stageType)
				{
				case EEffectStageType.Loop:
					particleControlData.particle.time = 0f;
					particleControlData.particle.Simulate(curPlayTime);
					particleControlData.particle.Play();
					break;
				case EEffectStageType.All:
					particleControlData.particle.time = startDuration;
					particleControlData.particle.Simulate(curPlayTime);
					particleControlData.particle.Play();
					break;
				}
			}
		}
		else if ((bool)mainParticle && !mainParticle.main.playOnAwake)
		{
			mainParticle.time = 0f;
			mainParticle.Simulate(curPlayTime);
			mainParticle.Play();
		}
		return curPlayTime;
	}

	public void Rusume()
	{
		if (!threePart)
		{
			mainParticle.Play(withChildren: true);
		}
	}
}
