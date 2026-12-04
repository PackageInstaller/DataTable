using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(Graphic))]
public class UISoftMaskable : MonoBehaviour, IMaterialModifier
{
	public Material maskable;

	public bool isMaskEnabled = true;

	public UISoftMask softMask;

	private void OnEnable()
	{
		isMaskEnabled = true;
		softMask = NearestEnabledUISoftMask();
		if (maskable == null && softMask != null)
		{
			maskable = softMask.mat;
			((IMaterialModifier)this).GetModifiedMaterial((Material)null);
		}
	}

	private UISoftMask NearestEnabledUISoftMask()
	{
		UISoftMask[] componentsInParent = transform.parent.GetComponentsInParent<UISoftMask>(includeInactive: false);
		for (int i = 0; i < componentsInParent.Length; i++)
		{
			if (componentsInParent[i].isActiveAndEnabled)
			{
				return componentsInParent[i];
			}
		}
		return null;
	}

	private void OnDisable()
	{
		isMaskEnabled = false;
		maskable = null;
		softMask = null;
	}

	private void Update()
	{
		if (softMask == null)
		{
			softMask = NearestEnabledUISoftMask();
		}
		if (maskable == null && softMask != null)
		{
			maskable = softMask.mat;
			((IMaterialModifier)this).GetModifiedMaterial((Material)null);
		}
	}

	Material IMaterialModifier.GetModifiedMaterial(Material baseMaterial)
	{
		if (isMaskEnabled && maskable != null)
		{
			return maskable;
		}
		if (!(baseMaterial != null))
		{
			return Graphic.defaultGraphicMaterial;
		}
		return baseMaterial;
	}
}
