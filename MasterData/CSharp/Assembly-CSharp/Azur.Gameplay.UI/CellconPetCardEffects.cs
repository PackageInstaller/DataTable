using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.UI;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellconPetCardEffects : UIModule
{
	protected const string GO_SHINING_FLASH_FX = "go_ShiningFlashFX";

	protected GameObjectBinderWrapBool m_goShiningFlashFx;

	protected const string SHINING_FLASH_FX_ROOT = "ShiningFlashFX_Root";

	protected LDynamicChild m_shiningFlashFxRoot;

	private RectTransform m_effectRoot;

	private string m_effectPrefab;

	private GameObject m_effectInstance;

	private const string FLASH_ANIMATION = "anim_petbox_shiningfx_opt";

	private const string STAR_COLOR_ANIMATION = "anim_petbox_flashfx_opt";

	private const string FLASH_STAR_COLOR_ANIMATION = "anim_petbox_shiningflashfx_opt";

	private string m_currentEffectAnimation;

	private bool m_isOccluded;

	private Dictionary<int, string> _typeToAnimation = new Dictionary<int, string>
	{
		[1] = "anim_petbox_shiningfx_opt",
		[2] = "anim_petbox_flashfx_opt",
		[3] = "anim_petbox_shiningflashfx_opt"
	};

	public override void BindComponent()
	{
		base.BindComponent();
		m_effectRoot = bind.GetComponent<RectTransform>("ShiningFlashFX_Root");
		if (m_effectRoot != null)
		{
			m_effectPrefab = uiBinding.GetBindStringValue("effectPrefab");
		}
		else
		{
			m_shiningFlashFxRoot = bind.GetComponent<LDynamicChild>("ShiningFlashFX_Root");
		}
		m_goShiningFlashFx = new GameObjectBinderWrapBool("go_ShiningFlashFX", bind);
	}

	public override void Created()
	{
		if (m_shiningFlashFxRoot != null)
		{
			m_shiningFlashFxRoot.AddLoadCompleteListener(OnShiningFlashFxLoaded);
		}
		m_goShiningFlashFx.Value = false;
	}

	public void SetGuid(ulong guid)
	{
		PetData pet = StoreManager.GetStore<PetStore>().GetPet(guid);
		bool isFlash = pet?.HasFlashGene() ?? false;
		bool isStarColor = pet != null && pet.colorMatId != 0;
		SetEffects(isFlash, isStarColor);
	}

	public void SetEffects(bool isFlash, bool isStarColor)
	{
		string effectAnimation = null;
		if (isFlash)
		{
			effectAnimation = (isStarColor ? "anim_petbox_shiningflashfx_opt" : "anim_petbox_shiningfx_opt");
		}
		else if (isStarColor)
		{
			effectAnimation = "anim_petbox_flashfx_opt";
		}
		SetEffectAnimation(effectAnimation);
	}

	public void SetEffectsByType(int type)
	{
		if (_typeToAnimation.TryGetValue(type, out var value))
		{
			SetEffectAnimation(value);
		}
		else
		{
			SetEffectAnimation(null);
		}
	}

	public void SetOccluded(bool occluded)
	{
		if (m_isOccluded != occluded)
		{
			m_isOccluded = occluded;
			m_goShiningFlashFx.Value = !occluded && !string.IsNullOrEmpty(m_currentEffectAnimation);
		}
	}

	private void SetEffectAnimation(string animationName)
	{
		if (animationName == null)
		{
			m_currentEffectAnimation = null;
			m_goShiningFlashFx.Value = false;
			UnloadEffect();
		}
		else
		{
			m_currentEffectAnimation = animationName;
			m_goShiningFlashFx.Value = false;
			UnloadEffect();
			LoadEffect();
			m_goShiningFlashFx.Value = !m_isOccluded;
		}
	}

	private void LoadEffect()
	{
		if (m_effectRoot == null)
		{
			m_shiningFlashFxRoot.LoadPrefab(LDynamicChild.LodType.None);
			return;
		}
		m_effectInstance = UIManager.uiLoader.Spawn(m_effectPrefab, m_effectRoot, defaultActive: true, EAssetOperationModule.UI);
		if (m_effectInstance != null)
		{
			m_effectInstance.transform.localPosition = Vector3.zero;
			m_effectInstance.name = "ShiningFlashFX_Lod2";
			OnShiningFlashFxLoaded();
		}
	}

	private void UnloadEffect()
	{
		if (m_effectRoot == null)
		{
			m_shiningFlashFxRoot.UnLoadPrefab();
		}
		else if (!(m_effectInstance == null))
		{
			PrefabManager.Instance?.RecycleByLoader(m_effectInstance);
			m_effectInstance = null;
		}
	}

	public override void UnBindComponent()
	{
		if (m_effectRoot != null)
		{
			UnloadEffect();
		}
		base.UnBindComponent();
	}

	private void OnShiningFlashFxLoaded()
	{
		if (!string.IsNullOrEmpty(m_currentEffectAnimation) && !TrySetEffectAnimationClip(m_currentEffectAnimation))
		{
			m_currentEffectAnimation = null;
			m_goShiningFlashFx.Value = false;
		}
	}

	private bool TrySetEffectAnimationClip(string animationName)
	{
		Animation animation;
		if (m_effectRoot != null)
		{
			animation = ((m_effectInstance != null) ? m_effectInstance.GetComponent<Animation>() : null);
		}
		else
		{
			animation = m_shiningFlashFxRoot.childAnim;
		}
		AnimationClip animationClip = ((animation != null) ? animation.GetClip(animationName) : null);
		if (animationClip == null)
		{
			return false;
		}
		animation.Stop();
		animation.clip = animationClip;
		animation.Play(animationName);
		return true;
	}
}
