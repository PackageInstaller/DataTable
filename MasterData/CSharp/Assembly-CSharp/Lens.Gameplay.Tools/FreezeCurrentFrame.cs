using System.Collections;
using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Gameplay.Tools;

[ExecuteInEditMode]
public class FreezeCurrentFrame : MonoBehaviour
{
	public static bool m_Freezing = false;

	private static Texture2D m_Texture;

	private static bool firstFrame = true;

	private void LateUpdate()
	{
		if (m_Freezing)
		{
			if (firstFrame)
			{
				m_Texture = null;
				StartCoroutine(CaptureScreenShot());
			}
		}
		else
		{
			firstFrame = true;
		}
	}

	private static void ClearStaticState()
	{
		if (m_Texture != null)
		{
			AssetManager.Instance.DestroyNewAsset(m_Texture);
			m_Texture = null;
		}
		m_Freezing = false;
		firstFrame = true;
	}

	private static IEnumerator CaptureScreenShot()
	{
		yield return new WaitForEndOfFrame();
		m_Texture = AssetManager.Instance.NewTexture2D("FreezeCurrentFrame", Screen.width, Screen.height);
		m_Texture.ReadPixels(new Rect(0f, 0f, Screen.width, Screen.height), 0, 0);
		m_Texture.Apply();
		firstFrame = false;
	}

	private void OnGUI()
	{
		if (m_Freezing)
		{
			GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), m_Texture, ScaleMode.ScaleToFit);
		}
	}

	private void OnDestroy()
	{
		ClearStaticState();
	}
}
