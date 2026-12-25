using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

[RequireComponent(typeof(ActorMorphAnimator))]
public class ActorMorphEyeController : MonoBehaviour
{
	private struct EyeBlickInfo
	{
		public int index;

		public float maxValue;
	}

	[SerializeField]
	private ActorMorphEyeInfo m_defaultInfo = new ActorMorphEyeInfo();

	[SerializeField]
	private float m_eyeBlinkPeriod = 0.4f;

	[SerializeField]
	private float m_eyeBlinkWaitTime = 6f;

	[SerializeField]
	private float m_eyeBlinkWaitRange = 3f;

	[SerializeField]
	private List<ActorMorphEyeInfo> m_customInfoList = new List<ActorMorphEyeInfo>();

	[SerializeField]
	private AnimationCurve m_eyeBlinkCurve = AnimationCurve.Linear(0f, 0f, 1f, 0f);

	[SerializeField]
	private string m_eyeLeftBlendShapeName = "Eye_Left";

	[SerializeField]
	private string m_eyeRightBlendShapeName = "Eye_Right";

	[SerializeField]
	private string m_eyeUpBlendShapeName = "Eye_Up";

	[SerializeField]
	private string m_eyeDownBlendShapeName = "Eye_Down";

	private ActorMorphFadePool m_factorFadePool = new ActorMorphFadePool();

	private ActorMorphEyeInfo m_curInfo;

	private ActorMorphEyeInfo m_preInfo;

	private ActorMorphAnimator m_anim;

	private List<EyeBlickInfo> m_eyeBlinkInfoList = new List<EyeBlickInfo>();

	private Vector2 m_lookDir;

	private Vector2 m_shakeOffset;

	private bool m_isRunning;

	private bool m_isWaiting;

	private float m_curTime;

	private bool m_needShakeEye;

	private float m_shakeTime;

	private int m_shortCount;

	private bool m_isInitialized;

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
			m_isRunning = true;
			m_curInfo = m_defaultInfo;
			m_factorFadePool.actionOnFinish = OnFadeFinish;
			StartShake();
		}
	}

	public void StartShake()
	{
		m_needShakeEye = true;
		m_shakeTime = GetShakeTime();
	}

	private void OnFadeFinish(int p1, float p2)
	{
		m_anim.SetOverrideValue(p1, 100f, p2);
	}

	private void OnAnimStartPlay(ActorMorphAnimClipInfo p1, float p2, ActorMorphLayer p3)
	{
		ActorMorphEyeInfo actorMorphEyeInfo = null;
		if (p1 != null)
		{
			for (int i = 0; i < m_customInfoList.Count; i++)
			{
				if (m_customInfoList.get_Item(i).clipName == p1.name)
				{
					actorMorphEyeInfo = m_customInfoList.get_Item(i);
					break;
				}
			}
		}
		if (actorMorphEyeInfo == null)
		{
			actorMorphEyeInfo = m_defaultInfo;
		}
		if (actorMorphEyeInfo == m_curInfo)
		{
			return;
		}
		m_preInfo = m_curInfo;
		m_curInfo = actorMorphEyeInfo;
		if (!m_isWaiting)
		{
			string p4 = string.Empty;
			string p5 = string.Empty;
			string text = string.Empty;
			string text2 = string.Empty;
			if (m_preInfo != null)
			{
				p4 = m_preInfo.leftEyeBlendShapeName;
				p5 = m_preInfo.rightEyeBlendShapeName;
			}
			if (m_curInfo != null)
			{
				text = m_curInfo.leftEyeBlendShapeName;
				text2 = m_curInfo.rightEyeBlendShapeName;
				AddEyeBlinkInfo(text, m_defaultInfo.leftEyeBlendShapeName, m_curInfo.leftEyeMax);
				AddEyeBlinkInfo(text2, m_defaultInfo.rightEyeBlendShapeName, m_curInfo.rightEyeMax);
			}
			HandleActorFade(p4, text, m_defaultInfo.leftEyeBlendShapeName, p2);
			HandleActorFade(p5, text2, m_defaultInfo.rightEyeBlendShapeName, p2);
		}
	}

	private void HandleActorFade(string p1, string p2, string p3, float p4)
	{
		int blendShapeIndex = m_anim.GetBlendShapeIndex(p1);
		if (blendShapeIndex < 0)
		{
			blendShapeIndex = m_anim.GetBlendShapeIndex(p3);
		}
		int blendShapeIndex2 = m_anim.GetBlendShapeIndex(p2);
		if (blendShapeIndex2 < 0)
		{
			blendShapeIndex2 = m_anim.GetBlendShapeIndex(p3);
		}
		if (blendShapeIndex2 != blendShapeIndex)
		{
			if (blendShapeIndex >= 0)
			{
				ActorMorphFadeHandler fadeHandler = m_factorFadePool.GetFadeHandler(blendShapeIndex, p2: true);
				fadeHandler.Start(blendShapeIndex, fadeHandler.curValue, 0f, p4);
			}
			if (blendShapeIndex2 >= 0)
			{
				ActorMorphFadeHandler fadeHandler2 = m_factorFadePool.GetFadeHandler(blendShapeIndex2, p2: true);
				fadeHandler2.Start(blendShapeIndex2, fadeHandler2.curValue, 1f, p4);
			}
		}
	}

	private void AddEyeBlinkInfo(string p1, string p2, float p3)
	{
		int blendShapeIndex = m_anim.GetBlendShapeIndex(p1);
		if (blendShapeIndex < 0)
		{
			blendShapeIndex = m_anim.GetBlendShapeIndex(p2);
			if (blendShapeIndex < 0)
			{
				return;
			}
		}
		for (int i = 0; i < m_eyeBlinkInfoList.Count; i++)
		{
			if (m_eyeBlinkInfoList.get_Item(i).index == blendShapeIndex)
			{
				return;
			}
		}
		EyeBlickInfo item = new EyeBlickInfo
		{
			index = blendShapeIndex,
			maxValue = p3
		};
		m_eyeBlinkInfoList.Add(item);
	}

	private float GetWaitTime()
	{
		float num = m_eyeBlinkWaitTime;
		if (m_eyeBlinkWaitRange > float.Epsilon)
		{
			num += Random.Range(-0.5f, 0.5f) * m_eyeBlinkWaitRange;
		}
		return num;
	}

	private float GetShakeTime()
	{
		float num = m_curInfo.shakeInterval;
		if (m_curInfo.shakeRandom > float.Epsilon)
		{
			num += Random.Range(-0.5f, 0.5f) * m_curInfo.shakeRandom;
		}
		return num;
	}

	private float GetShakeShortTime()
	{
		float num = m_curInfo.shakeShortInterval;
		if (m_curInfo.shakeShortRandom > float.Epsilon)
		{
			num += Random.Range(-0.5f, 0.5f) * m_curInfo.shakeShortRandom;
		}
		return num;
	}

	private void Update()
	{
		if (!m_isRunning)
		{
			return;
		}
		m_factorFadePool.Update(Time.deltaTime);
		if (m_needShakeEye)
		{
			m_shakeTime -= Time.deltaTime;
			if (m_shakeTime < 0f)
			{
				m_shakeOffset = Random.insideUnitCircle * m_curInfo.shakeRange;
				if (m_shortCount >= m_curInfo.shakeShortCount)
				{
					m_shakeTime = GetShakeTime();
					m_shortCount = 0;
				}
				else
				{
					m_shakeTime = GetShakeShortTime();
					m_shortCount++;
				}
			}
		}
		m_anim.SetOverrideValue(m_anim.GetBlendShapeIndex(m_eyeUpBlendShapeName), (m_lookDir + m_shakeOffset).y * 100f, 1f);
		m_anim.SetOverrideValue(m_anim.GetBlendShapeIndex(m_eyeDownBlendShapeName), (0f - (m_lookDir + m_shakeOffset).y) * 100f, 1f);
		m_anim.SetOverrideValue(m_anim.GetBlendShapeIndex(m_eyeRightBlendShapeName), (m_lookDir + m_shakeOffset).x * 100f, 1f);
		m_anim.SetOverrideValue(m_anim.GetBlendShapeIndex(m_eyeLeftBlendShapeName), (0f - (m_lookDir + m_shakeOffset).x) * 100f, 1f);
		if (m_isWaiting)
		{
			m_curTime -= Time.deltaTime;
			if (m_curTime < 0f)
			{
				m_isWaiting = false;
				m_curTime = 0f;
				if (m_curInfo.leftEyeNeedBlink)
				{
					AddEyeBlinkInfo(m_curInfo.leftEyeBlendShapeName, m_defaultInfo.leftEyeBlendShapeName, m_curInfo.leftEyeMax);
				}
				if (m_curInfo.rightEyeNeedBlink)
				{
					AddEyeBlinkInfo(m_curInfo.rightEyeBlendShapeName, m_defaultInfo.rightEyeBlendShapeName, m_curInfo.rightEyeMax);
				}
			}
			return;
		}
		m_curTime += Time.deltaTime;
		float time = m_curTime / m_eyeBlinkPeriod;
		bool flag = m_curTime > m_eyeBlinkPeriod;
		if (flag)
		{
			time = 1f;
		}
		float num = m_eyeBlinkCurve.Evaluate(time);
		for (int i = 0; i < m_eyeBlinkInfoList.Count; i++)
		{
			EyeBlickInfo eyeBlickInfo = m_eyeBlinkInfoList.get_Item(i);
			ActorMorphFadeHandler fadeHandler = m_factorFadePool.GetFadeHandler(eyeBlickInfo.index, p2: false);
			float num2 = num;
			if (fadeHandler != null)
			{
				num2 *= fadeHandler.curValue;
			}
			m_anim.SetOverrideValue(eyeBlickInfo.index, 100f, Mathf.Lerp(0f, eyeBlickInfo.maxValue, num2));
		}
		if (flag)
		{
			m_curTime = GetWaitTime();
			m_isWaiting = true;
			m_eyeBlinkInfoList.Clear();
		}
	}
}
