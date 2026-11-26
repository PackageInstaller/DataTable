using System;
using System.Collections.Generic;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.Tools.BattleConfig;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class PetCatchingEffect : ICatchEffectt
{
	[Rename("捕捉线特效(Max)")]
	public GameObject catchingLineMaxEffect;

	[Rename("捕捉线特效(Max)路径")]
	public string catchingLineMaxEffectPath;

	[Rename("捕捉线特效(Middle)")]
	public GameObject catchingLineMiddleEffect;

	[Rename("捕捉线特效(Middle)路径")]
	public string catchingLineMiddleEffectPath;

	[Rename("捕捉线特效(Little)")]
	public GameObject catchingLineLittleEffect;

	[Rename("捕捉线特效(Little)路径")]
	public string catchingLineLittleEffectPath;

	[Rename("捕捉星特效1")]
	public GameObject catchingStarEffect1;

	[Rename("捕捉星特效1路径")]
	public string catchingStarEffect1Path;

	[Rename("捕捉星特效2")]
	public GameObject catchingStarEffect2;

	[Rename("捕捉星特效2路径")]
	public string catchingStarEffect2Path;

	[Rename("捕捉星特效3")]
	public GameObject catchingStarEffect3;

	[Rename("捕捉星特效3路径")]
	public string catchingStarEffect3Path;

	private Dictionary<string, EffectPool.EffectHandleRef> curDynamicEffectDict = new Dictionary<string, EffectPool.EffectHandleRef>();

	public void Init()
	{
	}

	public void Stop()
	{
		foreach (KeyValuePair<string, EffectPool.EffectHandleRef> item in curDynamicEffectDict)
		{
			EffectManager.FreeEffectHandleRef(item.Value, 1);
		}
		curDynamicEffectDict.Clear();
	}

	public void Play(Transform camera, Transform monster, int lineType, bool isStar)
	{
		Quaternion rotation = Quaternion.identity;
		if (null != monster)
		{
			rotation = monster.rotation;
		}
		Vector3 position = Vector3.zero;
		if (CameraManager.GetTactics() is PetCatchTacticsManager petCatchTacticsManager)
		{
			position = petCatchTacticsManager.GetPetCatchLookAtPosNoOffset();
		}
		if (isStar)
		{
			switch (lineType)
			{
			case 0:
				catchingStarEffect1.SetActive(value: true);
				PlayDynamicEffect(catchingStarEffect1.transform, catchingStarEffect1Path);
				break;
			case 1:
				catchingStarEffect2.SetActive(value: true);
				PlayDynamicEffect(catchingStarEffect2.transform, catchingStarEffect2Path);
				break;
			case 2:
				catchingStarEffect3.SetActive(value: true);
				PlayDynamicEffect(catchingStarEffect3.transform, catchingStarEffect3Path);
				break;
			}
			return;
		}
		switch (lineType)
		{
		case 0:
			catchingLineMaxEffect.transform.position = position;
			catchingLineMaxEffect.transform.rotation = rotation;
			catchingLineMaxEffect.SetActive(value: true);
			PlayDynamicEffect(catchingLineMaxEffect.transform, catchingLineMaxEffectPath);
			break;
		case 1:
			catchingLineMiddleEffect.transform.position = position;
			catchingLineMiddleEffect.transform.rotation = rotation;
			catchingLineMiddleEffect.SetActive(value: true);
			PlayDynamicEffect(catchingLineMiddleEffect.transform, catchingLineMiddleEffectPath);
			break;
		case 2:
			catchingLineLittleEffect.transform.position = position;
			catchingLineLittleEffect.transform.rotation = rotation;
			catchingLineLittleEffect.SetActive(value: true);
			PlayDynamicEffect(catchingLineLittleEffect.transform, catchingLineLittleEffectPath);
			break;
		}
	}

	private void PlayDynamicEffect(Transform trans, string effectPath)
	{
		if (!curDynamicEffectDict.TryGetValue(effectPath, out var value))
		{
			value = EffectManager.GetEffectHandleRef(effectPath, isAsync: false, (IEffect go, EffectPool.EffectHandleRef effectRef) =>
			{
				go.transform.SetParent(trans);
				go.transform.localPosition = Vector3.zero;
				go.transform.localRotation = Quaternion.identity;
				go.Play();
			});
			curDynamicEffectDict.set_Item(effectPath, value);
		}
	}
}
