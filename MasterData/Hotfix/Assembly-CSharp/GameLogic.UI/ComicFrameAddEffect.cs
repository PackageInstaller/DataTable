using System;
using Framework.Helper;
using Framework.Resource;
using UnityEngine;

namespace GameLogic.UI;

[Serializable]
public class ComicFrameAddEffect
{
	[SerializeField]
	public string Path;

	public Vector3 position = Vector3.zero;

	public Vector3 rotation = Vector3.zero;

	public Vector3 scale = Vector3.one;

	public float ShowDelay;

	private GameObject effect;

	public GameObject Effect => effect;

	public void InitData(GameObject parent)
	{
		if (effect == null)
		{
			GameObject gameObject = Singleton<AssetsManager>.Get().Load<GameObject>(Path);
			if (gameObject != null)
			{
				effect = UnityEngine.Object.Instantiate(gameObject, parent.transform);
				effect.transform.localPosition = position;
				effect.transform.localRotation = Quaternion.Euler(rotation);
				effect.transform.localScale = scale;
				Misc.SetLayer(effect, parent.layer);
			}
		}
	}

	public void PlayEffect()
	{
		if (effect == null)
		{
			return;
		}
		effect.SetActive(value: false);
		if (ShowDelay > 0f)
		{
			GameTimer.CreateOnce(effect.name + "_effects", ShowDelay, null, () =>
			{
				if (effect != null)
				{
					effect.SetActive(value: true);
				}
			});
		}
		else
		{
			effect.SetActive(value: true);
		}
	}

	public void StopEffect()
	{
		if (!(effect == null))
		{
			effect.SetActive(value: false);
		}
	}

	public void SaveData()
	{
		if (!(effect == null))
		{
			position = effect.transform.localPosition;
			rotation = effect.transform.localRotation.eulerAngles;
			scale = effect.transform.localScale;
		}
	}
}
