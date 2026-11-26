using System;
using System.Collections.Generic;
using AK.Wwise;
using Lens.Framework;
using UnityEngine;

namespace Assets.Scripts.Gameplay.Modules.BigWorld.Core.AnimatorStateTimeLine;

public class FootAudioSourcePool : IClass
{
	public string audioEventName;

	public Queue<AudioSourceWrap> audioSourceWraps = new Queue<AudioSourceWrap>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public AudioSourceWrap Get(GameObject go)
	{
		if (audioSourceWraps.Count > 0)
		{
			AudioSourceWrap result = audioSourceWraps.Peek();
			if (result.EventIsEnd)
			{
				audioSourceWraps.Dequeue();
				return result;
			}
		}
		AudioSourceWrap result2 = AudioManager.CreateSource(audioEventName);
		result2.SetAudioGameObject(go);
		result2.SetAutoRelease(isAutoRelease: false);
		if (result2.MaxAttenuationDistance > 0f)
		{
			result2.SetPositionTransform(go.transform);
		}
		return result2;
	}

	public void Free(AudioSourceWrap audioSourceWrap)
	{
		audioSourceWraps.Enqueue(audioSourceWrap);
	}

	public void OnReset()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Enumerator<AudioSourceWrap> enumerator = audioSourceWraps.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				AudioManager.FreeSource(enumerator.Current);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		audioSourceWraps.Clear();
	}
}
