using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlackJack.ProjectU.Drama;

public class DramaHideSceneGameObject : DramaBase
{
	private string m_sceneGameObjectPath;

	private float m_duration;

	private GameObject m_sceneGameObject;

	private bool m_wasActive;

	public override bool TryGet(string p1, ref float p2)
	{
		if (p1 == "Duration")
		{
			p2 = m_duration;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override void Set(string p1, float p2)
	{
		if (p1 == "Duration")
		{
			m_duration = p2;
		}
		base.Set(p1, p2);
	}

	public override bool ParseData()
	{
		bool result = TryGet("SceneGameObjectPath", ref m_sceneGameObjectPath);
		TryGet("Duration", ref m_duration);
		base.ParseData();
		return result;
	}

	protected override void OnStart()
	{
		m_sceneGameObject = FindSceneGameObject();
		if (m_sceneGameObject == null)
		{
			mbCheckEnd = true;
			Debug.LogWarningFormat("[DramaHideSceneGameObject] Scene GameObject not found. Scene:{0}, Path:{1}", SceneManager.GetActiveScene().name, m_sceneGameObjectPath);
		}
		else
		{
			m_wasActive = m_sceneGameObject.activeSelf;
			m_sceneGameObject.SetActiveSafely(p2: false);
		}
		base.OnStart();
	}

	protected override void OnTick(float p1)
	{
		if (!IsEnd())
		{
			m_duration -= p1;
			if (m_duration <= 0f)
			{
				mbCheckEnd = true;
			}
		}
	}

	protected override void OnEnd()
	{
		RestoreSceneGameObject();
		base.OnEnd();
	}

	public override void Stop()
	{
		RestoreSceneGameObject();
		base.Stop();
	}

	public override void Release()
	{
		RestoreSceneGameObject();
		base.Release();
	}

	private GameObject FindSceneGameObject()
	{
		if (string.IsNullOrEmpty(m_sceneGameObjectPath))
		{
			return null;
		}
		UnityEngine.SceneManagement.Scene activeScene = SceneManager.GetActiveScene();
		if (!activeScene.IsValid() || !activeScene.isLoaded)
		{
			return null;
		}
		string text = m_sceneGameObjectPath.Trim('/');
		int num = text.IndexOf('/');
		string text2 = ((num < 0) ? text : text.Substring(0, num));
		GameObject[] rootGameObjects = activeScene.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			if (!(gameObject.name != text2))
			{
				if (num < 0)
				{
					return gameObject;
				}
				Transform transform = gameObject.transform.Find(text.Substring(num + 1));
				if (!(transform != null))
				{
					return null;
				}
				return transform.gameObject;
			}
		}
		return null;
	}

	private void RestoreSceneGameObject()
	{
		if (!(m_sceneGameObject == null))
		{
			m_sceneGameObject.SetActiveSafely(m_wasActive);
			m_sceneGameObject = null;
		}
	}
}
