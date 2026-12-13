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

	public void PlayKillEffect(int _1, bool _1)
	{
		TryStopOldEffect(_1);
		GameObject effectObj = GetEffectObj(_1, _1: true);
		if ((bool)effectObj && (_1 != m_currentPlayEffectId || _1))
		{
			m_currentPlayEffectId = _1;
			PlayEffectInternal(effectObj);
		}
	}

	public void HideKillEffect(int _1)
	{
		GetEffectObj(_1, _1: false).SetActiveSafely(_1: false);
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

	private void TryStopOldEffect(int _1)
	{
		if (m_currentPlayEffectId != _1 && m_currentPlayEffectId != 0)
		{
			HideKillEffect(m_currentPlayEffectId);
			m_currentPlayEffectId = 0;
		}
	}

	private void PlayEffectInternal(GameObject _1)
	{
		PlayableDirector component = _1.GetComponent<PlayableDirector>();
		if (!component)
		{
			Debug.LogError("PlayableDirector 为空");
			return;
		}
		_1.SetActiveSafely(_1: true);
		component.time = 0.0;
		component.Play();
	}

	private GameObject GetEffectObj(int _1, bool _1)
	{
		for (int i = 0; i < m_effectObjPool.Count; i++)
		{
			KillEffectData item = m_effectObjPool.get_Item(i);
			if (item.killEffectId == _1)
			{
				if (_1)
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
		ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(_1);
		if (configDataCharacterKillEffectInfo == null)
		{
			Debug.LogError($"killEffectConfig==null killEffectId:{_1}");
			return null;
		}
		GameObject gameObject = Object.Instantiate(ResourceManager.Instance.LoadAssetSync<GameObject>(configDataCharacterKillEffectInfo.ShowTimeinePath), m_monsterDummy.transform);
		gameObject.SetActiveSafely(_1: false);
		gameObject.SetLayer(LayerMask.NameToLayer("3DUI"));
		KillEffectData item2 = new KillEffectData
		{
			killEffectId = _1,
			EffectObj = gameObject
		};
		m_effectObjPool.Add(item2);
		return item2.EffectObj;
	}
}
