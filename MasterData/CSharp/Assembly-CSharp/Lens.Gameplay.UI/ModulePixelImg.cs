using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModulePixelImg : UIModule
{
	public enum EImg_Type
	{
		IMG_PIXEL,
		IMG_PIXEL_SHADOW
	}

	private const string IMG_PIXEL = "IMG_PIXEL";

	private const string IMG_PIXEL_SHADOW = "img_pixel_shadow";

	public LImage m_img_icon;

	public LImage m_img_icon_shadow;

	private string m_rootImgPath;

	private string m_fileExtension;

	private int m_maxFrameIndex = 1;

	private int m_currentFrame;

	private float m_frameInterval = 0.1f;

	private bool m_isPlaying;

	private TimerComponent m_Timer;

	private const string PLAY_TIMER_NAME = "pixelImgPlayTimer";

	private List<string> m_frameList = new List<string>();

	private List<string> m_frameList_shadow = new List<string>();

	public override void Created()
	{
		m_Timer = AddComponent<TimerComponent>();
		m_img_icon = bind.Get<LImage>("IMG_PIXEL") ?? bind.GetComponent<LImage>("IMG_PIXEL");
		m_img_icon_shadow = bind.Get<LImage>("img_pixel_shadow") ?? bind.GetComponent<LImage>("img_pixel_shadow");
	}

	public void SetEndImg(string img)
	{
		int num = img.LastIndexOf('.');
		if (num == -1)
		{
			return;
		}
		m_fileExtension = img.Substring(num);
		string text = img.Substring(0, num);
		int num2 = text.LastIndexOf('_');
		if (num2 != -1 && int.TryParse(text.Substring(num2 + 1), out m_maxFrameIndex) && m_maxFrameIndex >= 1)
		{
			m_rootImgPath = text.Substring(0, num2);
			m_currentFrame = 0;
			string path = m_rootImgPath + "_1" + m_fileExtension;
			m_img_icon.LoadSprite(path);
			if ((bool)m_img_icon_shadow)
			{
				m_img_icon_shadow.LoadSprite(path);
			}
			PreloadFrames();
		}
	}

	public void SetShadowVisible(bool isVisible = false)
	{
		m_img_icon_shadow.gameObject.SetActive(isVisible);
	}

	private void PreloadFrames()
	{
		m_frameList.Clear();
		m_frameList_shadow.Clear();
		for (int i = 1; i <= m_maxFrameIndex; i++)
		{
			string item = $"{m_rootImgPath}_{i}{m_fileExtension}";
			m_frameList.Add(item);
			m_frameList_shadow.Add(item);
		}
	}

	public void SetFrameInterval(float interval)
	{
		m_frameInterval = Mathf.Max(0.01f, interval);
	}

	public void Play()
	{
		if (!m_isPlaying && m_frameList.Count > 1 && !string.IsNullOrEmpty(m_rootImgPath))
		{
			m_isPlaying = true;
			m_currentFrame = 0;
			m_Timer.AddTimer("pixelImgPlayTimer", OnPlayTimerCallback, m_frameInterval);
		}
	}

	public void Stop()
	{
		m_isPlaying = false;
		if (m_Timer.FindTimer("pixelImgPlayTimer"))
		{
			m_Timer.RemoveTimer("pixelImgPlayTimer");
		}
		m_currentFrame = 0;
		if (!string.IsNullOrEmpty(m_rootImgPath) && !string.IsNullOrEmpty(m_fileExtension))
		{
			m_img_icon.LoadSprite(m_rootImgPath + "_1" + m_fileExtension);
			if ((bool)m_img_icon_shadow)
			{
				m_img_icon_shadow.LoadSprite(m_rootImgPath + "_1" + m_fileExtension);
			}
		}
	}

	private void OnPlayTimerCallback(float deltaTime)
	{
		if (m_isPlaying && m_frameList.Count != 0)
		{
			m_img_icon.LoadSprite(m_frameList.get_Item(m_currentFrame));
			if ((bool)m_img_icon_shadow)
			{
				m_img_icon_shadow.LoadSprite(m_frameList_shadow.get_Item(m_currentFrame));
			}
			m_currentFrame++;
			if (m_currentFrame >= m_frameList.Count)
			{
				m_currentFrame = 0;
			}
		}
	}

	public bool IsPlaying()
	{
		return m_isPlaying;
	}

	public int GetFrameCount()
	{
		return m_frameList.Count;
	}

	public int GetMaxFrameIndex()
	{
		return m_maxFrameIndex;
	}

	public override void Destroy()
	{
		Stop();
		m_frameList.Clear();
		m_frameList_shadow.Clear();
		if (m_Timer != null && m_Timer.FindTimer("pixelImgPlayTimer"))
		{
			m_Timer.RemoveTimer("pixelImgPlayTimer");
		}
		base.Destroy();
	}
}
