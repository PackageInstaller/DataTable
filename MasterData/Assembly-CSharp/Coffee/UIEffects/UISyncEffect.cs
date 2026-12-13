using UnityEngine;
using UnityEngine.UI;

namespace Coffee.UIEffects;

[ExecuteInEditMode]
public class UISyncEffect : BaseMaterialEffect
{
	[Tooltip("The target effect to synchronize.")]
	[SerializeField]
	private BaseMeshEffect m_TargetEffect;

	public BaseMeshEffect targetEffect
	{
		get
		{
			if (!(m_TargetEffect != this))
			{
				return null;
			}
			return m_TargetEffect;
		}
		set
		{
			if (!(m_TargetEffect == value))
			{
				m_TargetEffect = value;
				SetVerticesDirty();
				SetMaterialDirty();
				SetEffectParamsDirty();
			}
		}
	}

	protected override void OnEnable()
	{
		if ((bool)targetEffect)
		{
			targetEffect.syncEffects.Add(this);
		}
		base.OnEnable();
	}

	protected override void OnDisable()
	{
		if ((bool)targetEffect)
		{
			targetEffect.syncEffects.Remove(this);
		}
		base.OnDisable();
	}

	public override Hash128 GetMaterialHash(Material _1)
	{
		if (!isActiveAndEnabled)
		{
			return BaseMaterialEffect.k_InvalidHash;
		}
		BaseMaterialEffect baseMaterialEffect = targetEffect as BaseMaterialEffect;
		if (!baseMaterialEffect || !baseMaterialEffect.isActiveAndEnabled)
		{
			return BaseMaterialEffect.k_InvalidHash;
		}
		return baseMaterialEffect.GetMaterialHash(_1);
	}

	public override void ModifyMaterial(Material _1, Graphic _1)
	{
		if (isActiveAndEnabled)
		{
			BaseMaterialEffect baseMaterialEffect = targetEffect as BaseMaterialEffect;
			if ((bool)baseMaterialEffect && baseMaterialEffect.isActiveAndEnabled)
			{
				baseMaterialEffect.ModifyMaterial(_1, _1);
			}
		}
	}

	public override void ModifyMesh(VertexHelper _1, Graphic _1)
	{
		if (isActiveAndEnabled && (bool)targetEffect && targetEffect.isActiveAndEnabled)
		{
			targetEffect.ModifyMesh(_1, _1);
		}
	}
}
