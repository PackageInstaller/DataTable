using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

[RequireComponent(typeof(ActorMorphAnimator))]
public class ActorMorphMouthController : MonoBehaviour
{
	[SerializeField]
	private ActorMorphMouthInfo m_defaultInfo = new ActorMorphMouthInfo();

	[SerializeField]
	private float m_mouthPeriod = 0.5f;

	[SerializeField]
	private float m_mouthPeriodRandomRange = 0.3f;

	[SerializeField]
	private List<ActorMorphMouthInfo> m_customInfoList = new List<ActorMorphMouthInfo>();

	private ActorMorphFadePool m_factorFadePool = new ActorMorphFadePool();

	private ActorMorphMouthInfo m_curInfo;

	private ActorMorphMouthInfo m_preInfo;

	private ActorMorphAnimator m_anim;

	private ActorMorphMouthShapeInfo m_preShapeInfo;

	private ActorSoundChecker m_soundChecker = new ActorSoundChecker();

	private bool m_isStopping;

	private bool m_isRunning;

	private bool m_isInitialized;

	private bool m_needMouthAnimation;

	private bool m_ignoreSound;

	protected virtual void Awake()
	{
		Init();
	}

	public void Init()
	{
		if (!m_isInitialized)
		{
			m_isInitialized = true;
			m_anim = GetComponent<ActorMorphAnimator>();
			m_anim.eventOnAnimStartPlay += OnAnimStartPlay;
			m_curInfo = m_defaultInfo;
			m_factorFadePool.actionOnFinish = OnFadeFinish;
			m_soundChecker.Init(OnPlayMouthAnimBySoundChecker);
		}
	}

	private void OnFadeFinish(int p1, float p2)
	{
		m_anim.SetOverrideValue(p1, 100f, p2);
	}

	private void OnAnimStartPlay(ActorMorphAnimClipInfo p1, float p2, ActorMorphLayer p3)
	{
		ActorMorphMouthInfo actorMorphMouthInfo = null;
		if (p1 != null)
		{
			for (int i = 0; i < m_customInfoList.Count; i++)
			{
				if (m_customInfoList.get_Item(i).clipName == p1.name)
				{
					actorMorphMouthInfo = m_customInfoList.get_Item(i);
					break;
				}
			}
		}
		if (actorMorphMouthInfo == null)
		{
			actorMorphMouthInfo = m_defaultInfo;
		}
		if (actorMorphMouthInfo != m_curInfo)
		{
			m_preInfo = m_curInfo;
			m_curInfo = actorMorphMouthInfo;
		}
	}

	public void StartTalk(bool p1 = true, bool p2 = true, string p3 = null)
	{
		m_isStopping = false;
		m_needMouthAnimation = p1;
		m_ignoreSound = p2;
		if (m_ignoreSound)
		{
			StartTalkInternal();
		}
		if (m_needMouthAnimation && !m_ignoreSound)
		{
			m_soundChecker.Start(p3);
		}
	}

	public void StopTalk()
	{
		m_needMouthAnimation = false;
		m_soundChecker.Stop();
		StopTalkInternal();
	}

	private void StartTalkInternal()
	{
		m_isStopping = false;
		m_isRunning = true;
	}

	private void StopTalkInternal()
	{
		AddMouthInfo(null);
		m_isStopping = true;
	}

	private void OnPlayMouthAnimBySoundChecker(bool p1)
	{
		if (p1)
		{
			StartTalkInternal();
		}
		else
		{
			StopTalkInternal();
		}
	}

	private void AddMouthInfo(ActorMorphMouthShapeInfo p1)
	{
		int num = -1;
		if (p1 != null)
		{
			num = m_anim.GetBlendShapeIndex(p1.blendShapeName);
			if (num < 0)
			{
				return;
			}
		}
		float p2 = m_mouthPeriod + Random.RandomRange(-0.5f, 0.5f) * m_mouthPeriodRandomRange;
		if (m_preShapeInfo != null)
		{
			int blendShapeIndex = m_anim.GetBlendShapeIndex(m_preShapeInfo.blendShapeName);
			if (blendShapeIndex >= 0)
			{
				ActorMorphFadeHandler fadeHandler = m_factorFadePool.GetFadeHandler(blendShapeIndex, p2: false);
				if (fadeHandler == null)
				{
					fadeHandler = m_factorFadePool.GetFadeHandler(blendShapeIndex, p2: true);
					fadeHandler.Start(blendShapeIndex, m_preShapeInfo.value, 0f, p2);
				}
				else
				{
					fadeHandler.Start(blendShapeIndex, fadeHandler.curValue, 0f, p2);
				}
			}
		}
		if (p1 != null)
		{
			ActorMorphFadeHandler fadeHandler2 = m_factorFadePool.GetFadeHandler(num, p2: false);
			if (fadeHandler2 == null)
			{
				fadeHandler2 = m_factorFadePool.GetFadeHandler(num, p2: true);
				fadeHandler2.Start(num, 0f, p1.value, p2);
			}
			else
			{
				fadeHandler2.Start(num, fadeHandler2.curValue, p1.value, p2);
			}
		}
		m_preShapeInfo = p1;
	}

	private ActorMorphMouthShapeInfo GetRandomShapeInfo()
	{
		if (m_curInfo.shapeList.Count > 0)
		{
			for (int i = 0; i < 50; i++)
			{
				ActorMorphMouthShapeInfo actorMorphMouthShapeInfo = null;
				if (!(Random.value > 0.5f))
				{
					int index = Random.Range(0, m_curInfo.shapeList.Count);
					actorMorphMouthShapeInfo = m_curInfo.shapeList.get_Item(index);
				}
				if (actorMorphMouthShapeInfo != m_preShapeInfo)
				{
					return actorMorphMouthShapeInfo;
				}
			}
		}
		return null;
	}

	private void Update()
	{
		m_soundChecker.Tick(Time.deltaTime);
		if (!m_isRunning)
		{
			return;
		}
		m_factorFadePool.Update(Time.deltaTime);
		for (int i = 0; i < m_factorFadePool.fadeList.Count; i++)
		{
			ActorMorphFadeHandler actorMorphFadeHandler = m_factorFadePool.fadeList.get_Item(i);
			if (actorMorphFadeHandler != null)
			{
				m_anim.SetOverrideValue(actorMorphFadeHandler.index, 100f, actorMorphFadeHandler.curValue);
			}
		}
		if (m_factorFadePool.fadeList.Count == 0)
		{
			if (m_isStopping)
			{
				m_isStopping = false;
				m_isRunning = false;
			}
			else
			{
				ActorMorphMouthShapeInfo randomShapeInfo = GetRandomShapeInfo();
				AddMouthInfo(randomShapeInfo);
			}
		}
	}
}
