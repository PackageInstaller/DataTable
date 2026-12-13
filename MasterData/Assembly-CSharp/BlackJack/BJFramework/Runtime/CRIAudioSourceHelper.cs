using System.Collections;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime;

public class CRIAudioSourceHelper : MonoBehaviour
{
	private CRIProvider m_CRIProvider;

	[Header("播放延时")]
	public float m_delayTime;

	public bool m_playOnWake;

	public bool m_playOnEnable;

	public string m_criCueName = string.Empty;

	public string m_criEndCueName = string.Empty;

	public string m_criCueParamName = string.Empty;

	[Header("音效播放的选择-立即/冲突/替换")]
	public PlaySoundOption m_playSoundOption;

	[Header("是否循环")]
	public bool m_isLoop;

	private CRIProvider CRIProvider
	{
		get
		{
			if (m_CRIProvider == null)
			{
				m_CRIProvider = AudioManager4CRI.Instance.GetCRIProvider();
			}
			return m_CRIProvider;
		}
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
		StopAll();
	}

	private void OnDestroy()
	{
		StopAll();
	}

	public void Play()
	{
	}

	public void PlayEnd()
	{
	}

	public void PlaySoundByName(string _1, PlaySoundOption _1, bool _1)
	{
	}

	public void StopAll()
	{
	}

	public void Stop(string _1)
	{
	}

	public void SetSoundParameter(string _1, float _1)
	{
	}

	protected IEnumerator PlayWithDelay()
	{
		if (m_delayTime > 0f)
		{
			yield return new WaitForSeconds(m_delayTime);
		}
		if (m_criCueName != string.Empty)
		{
			PlaySoundByName(m_criCueName, m_playSoundOption, m_isLoop);
		}
	}

	private bool IsSourceReady()
	{
		return false;
	}
}
