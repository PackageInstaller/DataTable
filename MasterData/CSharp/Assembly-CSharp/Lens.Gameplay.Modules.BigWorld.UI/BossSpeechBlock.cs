using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class BossSpeechBlock : MonoBehaviour, IBlock
{
	public LText nameText;

	public LText contentText;

	public LImage percentImage;

	private float m_duration;

	private float m_time;

	private bool isPlaying;

	void IBlock.Initialize()
	{
		if (gameObject.activeSelf)
		{
			gameObject.SetActive(value: false);
		}
	}

	public void OnStart()
	{
		isPlaying = false;
	}

	void IBlock.OnUpdate()
	{
	}

	void IBlock.MonoUpdate()
	{
		if (WorldProxy.IsInitDone() && isPlaying)
		{
			percentImage.fillAmount = m_time / m_duration;
			m_time -= Time.deltaTime;
			if (m_time < 0f)
			{
				gameObject.SetActive(value: false);
				isPlaying = false;
			}
		}
	}

	public void OnReset()
	{
		if (gameObject.activeSelf)
		{
			gameObject.SetActive(value: false);
		}
	}

	public void Dispose()
	{
	}
}
