using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class QualityMaterial : MonoBehaviour, IQualityInterface
{
	private Renderer _0024AyA;

	public Material[] mMaterials = new Material[3];

	public void ChangeQuality(int _1)
	{
		if (mMaterials != null && _1 < mMaterials.Length && mMaterials[_1] != null)
		{
			_0024AyA.material = mMaterials[_1];
		}
	}

	public void RegisterQualityChange()
	{
		Singleton<EventManager>.Instance._0024QNb<int>(EventID.Quality_Change, ChangeQuality);
	}

	public void RemoveQualityChange()
	{
		Singleton<EventManager>.Instance._0024tNb<int>(EventID.Quality_Change, ChangeQuality);
	}

	private void Awake()
	{
		_0024AyA = GetComponent<Renderer>();
		if (_0024AyA != null)
		{
			RegisterQualityChange();
			ChangeQuality((int)Singleton<QualityManager>.Instance.CurrentQuality);
		}
	}

	private void OnDestroy()
	{
		if (_0024AyA != null)
		{
			RemoveQualityChange();
		}
	}
}
