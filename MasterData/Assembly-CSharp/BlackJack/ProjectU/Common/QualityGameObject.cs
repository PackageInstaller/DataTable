using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class QualityGameObject : MonoBehaviour, IQualityInterface
{
	public QualityManager.EQuality mOpenQuality;

	public int mMapIndex;

	private MapType _0024DwA;

	private bool _0024ewA;

	public void ChangeQuality(int _1)
	{
		if (_0024ewA || BattleSceneTask.Instance == null || (_0024DwA == BattleSceneTask.Instance.m_currentScene && (!BattleSceneTask.Instance.IsMultiScene || mMapIndex == BattleSceneTask.Instance.CurMapIndex)))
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

	public void _0024oOb(MapType _1)
	{
		if (_0024DwA == _1)
		{
			ChangeQuality((int)Singleton<QualityManager>.Instance.CurrentQuality);
		}
	}

	public void RegisterQualityChange()
	{
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.Quality_Change, ChangeQuality);
		Singleton<EventManager>.Instance._0024nNb(EventID.Change_BattleScene, (MapType mapType) =>
		{
			if (_0024DwA == mapType)
			{
				ChangeQuality((int)Singleton<QualityManager>.Instance.CurrentQuality);
			}
		});
	}

	public void RemoveQualityChange()
	{
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.Quality_Change, ChangeQuality);
		Singleton<EventManager>.Instance._0024PNb(EventID.Change_BattleScene, (MapType mapType) =>
		{
			if (_0024DwA == mapType)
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
			_0024ewA = true;
			return;
		}
		_0024ewA = false;
		if (gameObject.scene.name.Contains("_Battle"))
		{
			_0024DwA = MapType.E_BATTLE;
		}
		else
		{
			_0024DwA = MapType.E_MAIN;
		}
	}

	private void OnDestroy()
	{
		RemoveQualityChange();
	}
}
