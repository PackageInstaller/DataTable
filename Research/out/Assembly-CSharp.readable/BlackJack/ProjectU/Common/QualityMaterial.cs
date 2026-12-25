using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class QualityMaterial : MonoBehaviour, IQualityInterface
{
	private Renderer _0024yyA;

	public Material[] mMaterials = new Material[3];

	public void ChangeQuality(int p1)
	{
		if (mMaterials != null && p1 < mMaterials.Length && mMaterials[p1] != null)
		{
			_0024yyA.material = mMaterials[p1];
		}
	}

	public void RegisterQualityChange()
	{
		Singleton<EventManager>.Instance._0024Wob<int>(EventID.Quality_Change, ChangeQuality);
	}

	public void RemoveQualityChange()
	{
		Singleton<EventManager>.Instance._0024zob<int>(EventID.Quality_Change, ChangeQuality);
	}

	private void Awake()
	{
		_0024yyA = GetComponent<Renderer>();
		if (_0024yyA != null)
		{
			RegisterQualityChange();
			ChangeQuality((int)Singleton<QualityManager>.Instance.CurrentQuality);
		}
	}

	private void OnDestroy()
	{
		if (_0024yyA != null)
		{
			RemoveQualityChange();
		}
	}
}
