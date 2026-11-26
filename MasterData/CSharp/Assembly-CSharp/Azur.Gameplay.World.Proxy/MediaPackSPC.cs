using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.World.Proxy;

public class MediaPackSPC : SProxyComponent
{
	private HashSet<EffectPool.EffectHandleRef> m_EffectSet = new HashSet<EffectPool.EffectHandleRef>();

	private bool m_IsDisposed;

	protected override void OnCreate()
	{
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskPlayMediaPack, OnTaskPlayMediaPack);
	}

	protected override void OnDispose()
	{
		m_IsDisposed = true;
		foreach (EffectPool.EffectHandleRef item in m_EffectSet)
		{
			EffectManager.FreeEffectHandleRef(item);
		}
		m_EffectSet.Clear();
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskPlayMediaPack, OnTaskPlayMediaPack);
	}

	private void OnTaskPlayMediaPack(ETaskEvent id, VarList args)
	{
		if (args.count < 4)
		{
			return;
		}
		string mediaPackName = args.GetString(0);
		float duration = args.GetFloat(1);
		Vector3 position = args.GetV3(2);
		bool loopPlay = args.GetBool(3);
		if (!loopPlay && duration <= 0f)
		{
			return;
		}
		TDMediaPack mediaPack = TDMediaPackTable.GetMediaPack(mediaPackName);
		if (mediaPack == null)
		{
			return;
		}
		string vfxPrefab = mediaPack.GetVfxPrefab(0);
		if (string.IsNullOrEmpty(vfxPrefab))
		{
			return;
		}
		EffectManager.GetEffectHandleRef(vfxPrefab, Macro.EFFECT_ASYNC_INSTANTIATE, (IEffect effect, EffectPool.EffectHandleRef effectRef) =>
		{
			if (effectRef.IsValid())
			{
				if (m_IsDisposed)
				{
					EffectManager.FreeEffectHandleRef(effectRef);
				}
				else if (!m_EffectSet.Contains(effectRef))
				{
					m_EffectSet.Add(effectRef);
					effect.transform.SetParent(null);
					effect.transform.position = position;
					effect.transform.rotation = Quaternion.identity;
					effect.atomSourceWrap = MediaPackUtility.MediaPackPlayAudioByMediaPack(null, mediaPack, effect.transform);
					effect.Play();
					if (!loopPlay)
					{
						effectRef.effectHandle.RegisterFree((int handleIndex) =>
						{
							if (!m_IsDisposed)
							{
								m_EffectSet.Remove(effectRef);
							}
						});
						EffectManager.FreeEffectHandleRef(effectRef, (int)(duration * 1000f));
					}
				}
			}
		});
	}
}
