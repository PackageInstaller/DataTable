using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.Tools.BattleConfig;
using Lens.RenderPipeline;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class PetCatchChooseEffect : ICatchEffectt
{
	[Rename("选中特效")]
	public GameObject root;

	[Rename("选中音效")]
	public string audioEvent;

	[Rename("EffectMaterialHelperList")]
	public List<EffectMaterialHelper> matHelpers = new List<EffectMaterialHelper>();

	[Rename("FadeClipHelperList")]
	public List<FadeClipHelper> effectFadeClipHelpers = new List<FadeClipHelper>();

	[Rename("PetCatchEffectHelper")]
	public PetCatchEffectHelper petCatchHelper;

	[Rename("DecalParticle")]
	public DecalParticle m_decal;

	public void Init()
	{
	}

	public void Stop()
	{
		for (int i = 0; i < matHelpers.Count; i++)
		{
			matHelpers.get_Item(i)?.OnFree();
		}
		for (int j = 0; j < effectFadeClipHelpers.Count; j++)
		{
			effectFadeClipHelpers.get_Item(j)?.OnFree();
		}
		petCatchHelper?.OnFree();
	}

	public void Show()
	{
		root.SetActive(value: true);
		m_decal.ForceUpdate();
	}

	public void Hide()
	{
		root.SetActive(value: false);
	}

	public void HideRimEffet()
	{
		petCatchHelper?.HideOrShowRimEffect(_isShow: false);
	}

	public void SetTarget(IModel model)
	{
		root.transform.position = model.transform.position;
		Show();
		petCatchHelper?.SetModel(model);
	}

	public void SetOwner(IModel owner)
	{
		for (int i = 0; i < matHelpers.Count; i++)
		{
			matHelpers.get_Item(i)?.SetModel(owner);
		}
		for (int j = 0; j < effectFadeClipHelpers.Count; j++)
		{
			effectFadeClipHelpers.get_Item(j)?.SetModel(owner);
		}
	}
}
