using System;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackJack.ProjectU.Battle;

[Serializable]
public class WithDrawSnapShot : IDisposable
{
	public int ScreenShotWidth;

	public int ScreenShotHeight;

	[JsonIgnore]
	public byte[] ScreenShot;

	[JsonIgnore]
	private Texture2D m_sreenShotTexture;

	public WithDrawSnapShotTurnData TurnData;

	public Texture2D GetScreenShotTexture()
	{
		if (!m_sreenShotTexture)
		{
			m_sreenShotTexture = new Texture2D(ScreenShotWidth, ScreenShotHeight);
			m_sreenShotTexture.LoadImage(ScreenShot);
		}
		return m_sreenShotTexture;
	}

	public void Dispose()
	{
		if ((bool)m_sreenShotTexture)
		{
			UnityEngine.Object.Destroy(m_sreenShotTexture);
			m_sreenShotTexture = null;
		}
	}
}
