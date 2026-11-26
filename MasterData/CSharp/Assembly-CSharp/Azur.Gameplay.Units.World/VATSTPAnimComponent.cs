using System;
using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.STP;
using Azur.Gameplay.World;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public class VATSTPAnimComponent : AzurUnitComponent
{
	private abstract class AnimGroupBase : IClass
	{
		protected VATSTPAnimComponent m_CompReference;

		protected string m_AnimName;

		protected float m_Timer;

		protected float m_MaxTime;

		private Action m_OnComplete;

		public uint objIndex { get; set; }

		public int version { get; set; }

		protected void InitInternal(VATSTPAnimComponent compReference, string animName, float maxTime, Action onComplete)
		{
			m_CompReference = compReference;
			m_AnimName = animName;
			m_MaxTime = ((maxTime == 0f) ? float.MaxValue : maxTime);
			m_Timer = 0f;
			m_OnComplete = onComplete;
		}

		public virtual void OnReset()
		{
			m_CompReference = null;
			m_AnimName = null;
			m_Timer = 0f;
			m_MaxTime = 0f;
			m_OnComplete = null;
		}

		protected abstract bool IsComplete();

		public void Start()
		{
			m_Timer = 0f;
			OnStart();
		}

		public void Update(float deltaTime)
		{
			m_Timer += deltaTime;
			OnUpdate();
			if (IsComplete())
			{
				m_OnComplete?.Invoke();
			}
		}

		protected abstract void OnStart();

		protected virtual void OnUpdate()
		{
		}
	}

	private class AnimGroupOnce : AnimGroupBase
	{
		private Action m_OnOnceAnimOver;

		public override void OnReset()
		{
			base.OnReset();
			m_OnOnceAnimOver = null;
		}

		public void Init(VATSTPAnimComponent compReference, string animName, float maxTime, Action onComplete, Action onOnceAnimOver)
		{
			InitInternal(compReference, animName, maxTime, onComplete);
			m_OnOnceAnimOver = onOnceAnimOver;
		}

		protected override bool IsComplete()
		{
			return m_Timer >= m_MaxTime;
		}

		protected override void OnStart()
		{
			m_CompReference.PlayAnim(m_AnimName, m_OnOnceAnimOver);
		}
	}

	private class AnimGroupLoop : AnimGroupBase
	{
		private bool m_IsComplete;

		private bool m_IsLooping;

		private Action m_OnStartOver;

		private Action m_OnEndOver;

		public void Init(VATSTPAnimComponent compReference, string animName, float maxTime, Action onComplete)
		{
			InitInternal(compReference, animName, maxTime, onComplete);
			m_OnStartOver = OnStartOver;
			m_OnEndOver = OnEndOver;
		}

		public override void OnReset()
		{
			base.OnReset();
			m_IsComplete = false;
			m_IsLooping = false;
			m_OnStartOver = null;
			m_OnEndOver = null;
		}

		protected override bool IsComplete()
		{
			return m_IsComplete;
		}

		protected override void OnStart()
		{
			m_IsComplete = false;
			if (m_OnStartOver == null)
			{
				m_OnStartOver = OnStartOver;
			}
			m_CompReference.PlayAnim(GetStartName(), m_OnStartOver);
		}

		protected override void OnUpdate()
		{
			if (m_IsLooping && m_Timer >= m_MaxTime)
			{
				m_IsLooping = false;
				if (m_OnEndOver == null)
				{
					m_OnEndOver = OnEndOver;
				}
				m_CompReference.PlayAnim(GetEndName(), m_OnEndOver);
			}
		}

		private void OnStartOver()
		{
			m_CompReference.PlayAnim(GetLoopName(), null);
			m_IsLooping = true;
		}

		private void OnEndOver()
		{
			m_IsComplete = true;
		}

		private string GetStartName()
		{
			return WorldAnimationConst.GetStartName(m_AnimName);
		}

		private string GetLoopName()
		{
			return WorldAnimationConst.GetLoopName(m_AnimName);
		}

		private string GetEndName()
		{
			return WorldAnimationConst.GetEndName(m_AnimName);
		}
	}

	private VATInstance m_Instance;

	private List<AnimGroupBase> m_RandomAnims;

	private int m_CurAnimGroupIndex;

	private bool m_IsRandom;

	private bool m_IsStarted;

	private Action m_Back2Idle;

	private Action m_NextAnim;

	protected override void OnCreate()
	{
		m_RandomAnims = AzurCollectionPool<List<AnimGroupBase>, AnimGroupBase>.Get();
		m_IsRandom = false;
		m_CurAnimGroupIndex = 0;
		m_IsStarted = false;
		m_NextAnim = NextAnim;
		m_Back2Idle = Back2Idle;
	}

	protected override void OnDispose()
	{
		AzurCollectionPool<List<AnimGroupBase>, AnimGroupBase>.Release(m_RandomAnims);
		m_IsRandom = false;
		m_CurAnimGroupIndex = 0;
		m_IsStarted = false;
		m_NextAnim = null;
		m_Back2Idle = null;
	}

	public void OnInstanceDestroy()
	{
		Stop();
		m_Instance = null;
	}

	public void SetInstance(VATInstance instance)
	{
		m_Instance = instance;
	}

	public void InitConfig(STPAsset stpAsset)
	{
		m_IsRandom = stpAsset.isRandomAction;
		for (int i = 0; i < stpAsset.stpActionList.Count; i++)
		{
			if (stpAsset.stpActionList.get_Item(i) is EntityPlayAnimationActionData entityPlayAnimationActionData)
			{
				if (IsOnceType(entityPlayAnimationActionData.animName))
				{
					AnimGroupOnce animGroupOnce = new AnimGroupOnce();
					animGroupOnce.Init(this, entityPlayAnimationActionData.animName, entityPlayAnimationActionData.defaultWaitTime, m_NextAnim, m_Back2Idle);
					m_RandomAnims.Add(animGroupOnce);
				}
				else
				{
					AnimGroupLoop animGroupLoop = new AnimGroupLoop();
					animGroupLoop.Init(this, entityPlayAnimationActionData.animName, entityPlayAnimationActionData.defaultWaitTime, m_NextAnim);
					m_RandomAnims.Add(animGroupLoop);
				}
			}
		}
		m_IsStarted = false;
	}

	public void UpdateSTPAnim(float dt)
	{
		if (m_IsStarted)
		{
			m_RandomAnims.get_Item(m_CurAnimGroupIndex).Update(dt);
		}
	}

	public void Start()
	{
		if (m_RandomAnims.Count != 0)
		{
			m_IsStarted = true;
			NextAnim();
		}
	}

	public void Stop()
	{
		m_IsStarted = false;
	}

	private void NextAnim()
	{
		if (m_IsRandom)
		{
			m_CurAnimGroupIndex = UnityEngine.Random.Range(0, m_RandomAnims.Count);
		}
		else
		{
			m_CurAnimGroupIndex = (m_CurAnimGroupIndex + 1) % m_RandomAnims.Count;
		}
		m_RandomAnims.get_Item(m_CurAnimGroupIndex).Start();
	}

	private void PlayAnim(string animName, Action completeCallback)
	{
		if (!m_Instance)
		{
			completeCallback?.Invoke();
		}
	}

	private void Back2Idle()
	{
		_ = (bool)m_Instance;
	}

	private bool IsOnceType(string animName)
	{
		if (!m_Instance)
		{
			return false;
		}
		return m_Instance.HasAnimation(animName);
	}
}
