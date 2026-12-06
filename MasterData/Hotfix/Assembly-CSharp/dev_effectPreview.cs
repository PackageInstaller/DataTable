using System.Collections.Generic;
using Framework.Helper;
using UnityEngine;
using UnityEngine.UI;

public class dev_effectPreview : MonoBehaviour
{
	private static readonly int EFFECT_DELAY_TIME = 1;

	public Text text_effectName;

	public Text text_progress;

	public string[] effectPaths;

	private CommonEffect _effect;

	public void PlayAllEffect()
	{
		if (Application.isPlaying)
		{
			PlayEffect(new List<string>(effectPaths));
		}
	}

	public void PlayEffect(List<string> effectList)
	{
		if (!Application.isPlaying || effectList.Count <= 0)
		{
			return;
		}
		string effectName = effectList.get_Item(0);
		effectList.RemoveAt(0);
		PlayEffect(effectName);
		if (_effect != null)
		{
			float time = _effect.lifeTime + (float)EFFECT_DELAY_TIME;
			if (_effect.lifeTime == -1f)
			{
				time = 4f;
			}
			GameTimer.CreateOnce("dev_effectPreview", time, null, () =>
			{
				PlayEffect(effectList);
			});
		}
		else
		{
			PlayEffect(effectList);
		}
		if (text_progress != null)
		{
			text_progress.text = "当前进度：" + (effectPaths.Length - effectList.Count) + "/" + effectPaths.Length;
		}
	}

	public void PlayEffect(string effectName)
	{
		if (Application.isPlaying)
		{
			Clear();
			_effect = MonoSingleton<EffectMgr>.Get().PlayEffect(effectName, transform, string.Empty);
			if (_effect != null)
			{
				text_effectName.text = _effect.gameObject.name;
			}
		}
	}

	private void Clear()
	{
		if (_effect != null)
		{
			_effect.Destroy();
			Object.DestroyImmediate(_effect.gameObject);
			_effect = null;
		}
	}

	private void Update()
	{
		GameTimer.Update(Time.deltaTime);
	}
}
