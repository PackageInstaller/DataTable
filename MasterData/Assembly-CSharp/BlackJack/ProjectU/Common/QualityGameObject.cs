using BlackJack.ProjectU.Scene;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class QualityGameObject : MonoBehaviour, IQualityInterface
{
	public QualityManager.EQuality mOpenQuality;

	public int mMapIndex;

	private MapType _0024syA;

	private bool _0024SyA;

	public void ChangeQuality(int p1)
	{
		if (_0024SyA || BattleSceneTask.Instance == null || (_0024syA == BattleSceneTask.Instance.m_currentScene && (!BattleSceneTask.Instance.IsMultiScene || mMapIndex == BattleSceneTask.Instance.CurMapIndex)))
		{
			if (p1 >= (int)mOpenQuality)
			{
				gameObject.SetActiveSafely(p2: true);
			}
			else
			{
				gameObject.SetActiveSafely(p2: false);
			}
		}
	}

	public void _0024zpb(MapType p1)
	{
		if (_0024syA == p1)
		{
			ChangeQuality((int)Singleton<QualityManager>.Instance.CurrentQuality);
		}
	}

	public void RegisterQualityChange()
	{
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.Quality_Change, ChangeQuality);
		Singleton<EventManager>.Instance._0024Wob(EventID.Change_BattleScene, (MapType p1) =>
		{
			if (_0024syA == p1)
			{
				ChangeQuality((int)Singleton<QualityManager>.Instance.CurrentQuality);
			}
		});
	}

	public void RemoveQualityChange()
	{
		Singleton<EventManager>.Instance._0024zob<int>(EventID.Quality_Change, ChangeQuality);
		Singleton<EventManager>.Instance._0024zob(EventID.Change_BattleScene, (MapType p1) =>
		{
			if (_0024syA == p1)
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
			_0024SyA = true;
			return;
		}
		_0024SyA = false;
		if (gameObject.scene.name.Contains("_Battle"))
		{
			_0024syA = MapType.E_BATTLE;
		}
		else
		{
			_0024syA = MapType.E_MAIN;
		}
	}

	private void OnDestroy()
	{
		RemoveQualityChange();
	}
}
