using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.Playables;

namespace BlackJack.ProjectU.UI;

public class KillEffectUI3DMonsterUIController : UIControllerBase
{
	public int m_currentPlayEffectId;

	public List<KillEffectData> m_effectObjPool = new List<KillEffectData>();

	public int m_poolSize = 8;

	[AutoBind("./PlatformRoot/Dummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_monsterDummy;

	[AutoBind("./Camera", AutoBindAttribute.InitState.NotInit, false)]
	public Camera m_camera;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/Monster3DPrefab.prefab";

	public void PlayKillEffect(int p1, bool p2)
	{
		TryStopOldEffect(p1);
		GameObject effectObj = GetEffectObj(p1, p2: true);
		if ((bool)effectObj && (p1 != m_currentPlayEffectId || p2))
		{
			m_currentPlayEffectId = p1;
			PlayEffectInternal(effectObj);
		}
	}

	public void HideKillEffect(int p1)
	{
		GetEffectObj(p1, p2: false).SetActiveSafely(p2: false);
	}

	public void ClearCache()
	{
		m_currentPlayEffectId = 0;
		foreach (KillEffectData item in m_effectObjPool)
		{
			Object.Destroy(item.EffectObj);
		}
		m_effectObjPool.Clear();
	}

	private void TryStopOldEffect(int p1)
	{
		if (m_currentPlayEffectId != p1 && m_currentPlayEffectId != 0)
		{
			HideKillEffect(m_currentPlayEffectId);
			m_currentPlayEffectId = 0;
		}
	}

	private void PlayEffectInternal(GameObject p1)
	{
		PlayableDirector component = p1.GetComponent<PlayableDirector>();
		if (!component)
		{
			Debug.LogError("PlayableDirector 为空");
			return;
		}
		p1.SetActiveSafely(p2: true);
		component.time = 0.0;
		component.Play();
	}

	private GameObject GetEffectObj(int p1, bool p2)
	{
		for (int i = 0; i < m_effectObjPool.Count; i++)
		{
			KillEffectData item = m_effectObjPool.get_Item(i);
			if (item.killEffectId == p1)
			{
				if (p2)
				{
					m_effectObjPool.RemoveAt(i);
					m_effectObjPool.Add(item);
				}
				return item.EffectObj;
			}
		}
		if (m_effectObjPool.Count >= m_poolSize)
		{
			KillEffectData killEffectData = m_effectObjPool.get_Item(0);
			m_effectObjPool.RemoveAt(0);
			Object.Destroy(killEffectData.EffectObj);
		}
		ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(p1);
		if (configDataCharacterKillEffectInfo == null)
		{
			Debug.LogError($"killEffectConfig==null killEffectId:{p1}");
			return null;
		}
		GameObject gameObject = Object.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>(configDataCharacterKillEffectInfo.ShowTimeinePath), m_monsterDummy.transform);
		gameObject.SetActiveSafely(p2: false);
		gameObject.SetLayer(LayerMask.NameToLayer("3DUI"));
		KillEffectData item2 = new KillEffectData
		{
			killEffectId = p1,
			EffectObj = gameObject
		};
		m_effectObjPool.Add(item2);
		return item2.EffectObj;
	}
}
