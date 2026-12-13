using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class QualityMaterial : MonoBehaviour, IQualityInterface
{
	private Renderer _0024JwA;

	public Material[] mMaterials = new Material[3];

	public void ChangeQuality(int _1)
	{
		if (mMaterials != null && _1 < mMaterials.Length && mMaterials[_1] != null)
		{
			_0024JwA.material = mMaterials[_1];
		}
	}

	public void RegisterQualityChange()
	{
		Singleton<EventManager>.Instance._0024nNb<int>(EventID.Quality_Change, ChangeQuality);
	}

	public void RemoveQualityChange()
	{
		Singleton<EventManager>.Instance._0024PNb<int>(EventID.Quality_Change, ChangeQuality);
	}

	private void Awake()
	{
		_0024JwA = GetComponent<Renderer>();
		if (_0024JwA != null)
		{
			RegisterQualityChange();
			ChangeQuality((int)Singleton<QualityManager>.Instance.CurrentQuality);
		}
	}

	private void OnDestroy()
	{
		if (_0024JwA != null)
		{
			RemoveQualityChange();
		}
	}
}
