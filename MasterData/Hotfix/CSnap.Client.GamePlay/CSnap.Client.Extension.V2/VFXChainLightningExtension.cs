using CSnap.Core;
using CustomGamePlay;
using UnityEngine;
using cfg.common;

namespace CSnap.Client.Extension.V2;

[DisallowMultipleComponent]
[AddComponentMenu("VFX/Extensions/VFXChainLightningExtension")]
public class VFXChainLightningExtension : VFXExtensionBase, IVFXExtensionUpdate
{
	public ChainLightningItem[] items;

	public void Init(World world, FNotifyChainJumpInfo info, ChainLightningConfig config)
	{
		if (items != null)
		{
			ChainLightningItem[] array = items;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Init(world, info, config);
			}
		}
	}

	public override void OnInit(VFXBase owner, VFXBaseSpawnParam spawnParam)
	{
		base.OnInit(owner, spawnParam);
		if (items != null)
		{
			ChainLightningItem[] array = items;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnInit(owner, spawnParam);
			}
		}
	}

	public override void OnDispose()
	{
		if (items != null)
		{
			ChainLightningItem[] array = items;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnDispose();
			}
		}
	}

	public void OnUpdate(float delta)
	{
		if (items != null)
		{
			ChainLightningItem[] array = items;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnUpdate(delta);
			}
		}
	}
}
