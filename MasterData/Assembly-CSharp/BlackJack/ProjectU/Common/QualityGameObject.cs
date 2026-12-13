using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class QualityGameObject : MonoBehaviour, IQualityInterface
{
	public QualityManager.EQuality mOpenQuality;

	public int mMapIndex;

	private MapType _0024UXA;

	private bool _0024vXA;

	public void ChangeQuality(int _1)
	{
		if (_0024vXA || BattleSceneTask.Instance == null || (_0024UXA == BattleSceneTask.Instance.m_currentScene && (!BattleSceneTask.Instance.IsMultiScene || mMapIndex == BattleSceneTask.Instance.CurMapIndex)))
		{
			if (_1 >= (int)mOpenQuality)
			{
				gameObject.SetActiveSafely(_1: true);
			}
			else
			{
				gameObject.SetActiveSafely(_1: false);
			}
		}
	}

	public void _0024ROb(MapType _1)
	{
		if (_0024UXA == _1)
		{
			ChangeQuality((int)Singleton<QualityManager>.Instance.CurrentQuality);
		}
	}

	public void RegisterQualityChange()
	{
		Singleton<EventManager>.Instance._0024QNb<int>(EventID.Quality_Change, ChangeQuality);
		Singleton<EventManager>.Instance._0024QNb(EventID.Change_BattleScene, (MapType mapType) =>
		{
			if (_0024UXA == mapType)
			{
				ChangeQuality((int)Singleton<QualityManager>.Instance.CurrentQuality);
			}
		});
	}

	public void RemoveQualityChange()
	{
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.Quality_Change, ChangeQuality);
		Singleton<EventManager>.Instance._0024tNb(EventID.Change_BattleScene, (MapType mapType) =>
		{
			if (_0024UXA == mapType)
			{
				ChangeQuality((int)Singleton<QualityManager>.Instance.CurrentQuality);
			}
		});
	}

	private void Awake()
	{
		RegisterQualityChange();
		ChangeQuality((int)Singleton<QualityManager>.Instance.CurrentQuality);
		if (gameObject.scene.name.Contains("Camp_"))
		{
			_0024vXA = true;
			return;
		}
		_0024vXA = false;
		if (gameObject.scene.name.Contains("_Battle"))
		{
			_0024UXA = MapType.E_BATTLE;
		}
		else
		{
			_0024UXA = MapType.E_MAIN;
		}
	}

	private void OnDestroy()
	{
		RemoveQualityChange();
	}
}
