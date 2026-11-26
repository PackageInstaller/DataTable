using System.Collections.Generic;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story.ResStream;
using UnityEngine;

[ExecuteInEditMode]
public class CharacterColorAdjust : SubEffectBase, ITImelineRetarget, ITImelineRetarget<MonoBehaviour>, IStreamRefHolder
{
	private struct PropSnapshot
	{
		public Color colorTint;

		public float saturation;

		public float contrast;

		public float brightness;

		public float backRimIntensity;

		public float backFresnelMin;

		public float backFresnelMax;

		public float darkFaceThreshold;

		public float darkFaceSmoothness;

		public Color brightFaceColor;

		public Color darkFaceColor;

		public float darkFaceIntensity;

		public Color outlineColor;

		public float outlineWidth;

		public void Capture(CharacterColorAdjust h)
		{
			colorTint = h.colorTint;
			saturation = h.saturation;
			contrast = h.contrast;
			brightness = h.brightness;
			backRimIntensity = h.backRimIntensity;
			backFresnelMin = h.backFresnelMin;
			backFresnelMax = h.backFresnelMax;
			darkFaceThreshold = h.darkFaceThreshold;
			darkFaceSmoothness = h.darkFaceSmoothness;
			brightFaceColor = h.brightFaceColor;
			darkFaceColor = h.darkFaceColor;
			darkFaceIntensity = h.darkFaceIntensity;
			outlineColor = h.outlineColor;
			outlineWidth = h.outlineWidth;
		}

		public bool IsChanged(CharacterColorAdjust h)
		{
			if (!(colorTint != h.colorTint) && saturation == h.saturation && contrast == h.contrast && brightness == h.brightness && backRimIntensity == h.backRimIntensity && backFresnelMin == h.backFresnelMin && backFresnelMax == h.backFresnelMax && darkFaceThreshold == h.darkFaceThreshold && darkFaceSmoothness == h.darkFaceSmoothness && !(brightFaceColor != h.brightFaceColor) && !(darkFaceColor != h.darkFaceColor) && darkFaceIntensity == h.darkFaceIntensity && !(outlineColor != h.outlineColor))
			{
				return outlineWidth != h.outlineWidth;
			}
			return true;
		}
	}

	private static readonly int UseScriptColorAdjust = Shader.PropertyToID("_UseScriptColorAdjust");

	private static readonly int TimelineColorTint = Shader.PropertyToID("_TimelineColorTint");

	private static readonly int BackRimIntensity = Shader.PropertyToID("_ScriptBackRimIntensity");

	private static readonly int BackFresnelMin = Shader.PropertyToID("_ScriptBackFresnelMin");

	private static readonly int BackFresnelMax = Shader.PropertyToID("_ScriptBackFresnelMax");

	private static readonly int DarkFaceThreshold = Shader.PropertyToID("_DarkFaceThreshold");

	private static readonly int DarkFaceSmoothness = Shader.PropertyToID("_DarkFaceSmoothness");

	private static readonly int BrightFaceColor = Shader.PropertyToID("_BrightFaceColor");

	private static readonly int DarkFaceColor = Shader.PropertyToID("_DarkFaceColor");

	private static readonly int ScriptOutlineColor = Shader.PropertyToID("_ScriptOutlineColor");

	private static readonly int ScriptOutlineWidth = Shader.PropertyToID("_ScriptOutlineWidth");

	public GameObject target;

	public Renderer[] targetRenderers;

	[Space(10f)]
	[ColorUsage(false, true)]
	public Color colorTint = Color.white;

	[Range(0f, 1.5f)]
	public float saturation = 1f;

	[Range(0f, 1.5f)]
	public float contrast = 1f;

	[Range(0f, 1.5f)]
	public float brightness = 1f;

	[Space(20f)]
	[Range(0f, 10f)]
	public float backRimIntensity = 1f;

	[Range(-0.5f, 1f)]
	public float backFresnelMin = 0.3f;

	[Range(0f, 1.5f)]
	public float backFresnelMax = 0.8f;

	[Space(20f)]
	[Tooltip("暗面范围阈值")]
	[Range(0f, 1f)]
	public float darkFaceThreshold = 1f;

	[Tooltip("明暗交界的平滑程度")]
	[Range(0f, 0.5f)]
	public float darkFaceSmoothness = 0.05f;

	[Tooltip("亮面/亮部颜色")]
	[ColorUsage(false, true)]
	public Color brightFaceColor = Color.white;

	[Tooltip("暗面/暗部颜色")]
	public Color darkFaceColor = Color.white;

	[Tooltip("暗面/暗部颜色")]
	[Range(0f, 3f)]
	public float darkFaceIntensity = 1f;

	[Space(20f)]
	[ColorUsage(true, true)]
	public Color outlineColor = new Color(0f, 0f, 0f, 0f);

	[Range(0f, 10f)]
	public float outlineWidth = 1f;

	private readonly List<Material> mTempSharedMaterials = new List<Material>(16);

	private readonly HashSet<Material> mWrittenMaterials = new HashSet<Material>();

	private PropSnapshot mAppliedSnapshot;

	private Renderer[] mAppliedRenderers;

	private readonly List<Material> mAppliedMaterials = new List<Material>(16);

	private bool mPropsApplied;

	private int _fxLayer = -1;

	public bool IsTimelineMainCharacter
	{
		get
		{
			if (target != null)
			{
				return target.name.Equals("pre_1_15_199002");
			}
			return false;
		}
	}

	private int fxLayer
	{
		get
		{
			if (_fxLayer < 0)
			{
				_fxLayer = LayerMask.NameToLayer("Fx");
			}
			return _fxLayer;
		}
	}

	public EStreamRefHolder HolderKind => EStreamRefHolder.CharacterColorAdjust;

	public void ReTarget(GameObject newTarget)
	{
		Disable();
		target = newTarget;
		targetRenderers = null;
		if (target != null)
		{
			GetRenderers(target.transform);
		}
	}

	public GameObject GetCharacterRoot()
	{
		return target;
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		GetRenderers();
		SetValue();
	}

	private void Update()
	{
		if (targetRenderers == null)
		{
			GetRenderers();
		}
		SetValue();
	}

	private void OnDisable()
	{
		Disable();
	}

	protected override void Bind(IModel model)
	{
		Disable();
		target = model.gameObject;
		targetRenderers = null;
		if (gameObject.activeSelf)
		{
			GetRenderers(target.transform);
		}
	}

	protected override void UnBind()
	{
		Disable();
	}

	public void SetValue()
	{
		if (targetRenderers != null)
		{
			bool flag = !mPropsApplied || mAppliedRenderers != targetRenderers || mAppliedSnapshot.IsChanged(this);
			if (!flag && !MaterialsUnchanged())
			{
				flag = true;
			}
			if (flag)
			{
				ApplyValues();
			}
		}
	}

	private void ApplyValues()
	{
		EffectUtility.TimelineColorAdjustArgs args = new EffectUtility.TimelineColorAdjustArgs
		{
			saturation = saturation,
			contrast = contrast,
			brightness = brightness
		};
		Color value = darkFaceColor * darkFaceIntensity;
		mAppliedMaterials.Clear();
		Renderer[] array = targetRenderers;
		foreach (Renderer renderer in array)
		{
			if (renderer == null)
			{
				continue;
			}
			mTempSharedMaterials.Clear();
			renderer.GetSharedMaterials(mTempSharedMaterials);
			if (mTempSharedMaterials.Count == 0)
			{
				continue;
			}
			foreach (Material mTempSharedMaterial in mTempSharedMaterials)
			{
				if (!(mTempSharedMaterial == null))
				{
					mTempSharedMaterial.SetColor(ScriptOutlineColor, outlineColor);
					mTempSharedMaterial.SetFloat(ScriptOutlineWidth, outlineWidth);
					mTempSharedMaterial.SetFloat(UseScriptColorAdjust, 1f);
					EffectUtility.SetTimelineColorAdjust(mTempSharedMaterial, in args);
					mTempSharedMaterial.SetColor(TimelineColorTint, colorTint);
					mTempSharedMaterial.SetFloat(BackRimIntensity, backRimIntensity);
					mTempSharedMaterial.SetFloat(BackFresnelMin, backFresnelMin);
					mTempSharedMaterial.SetFloat(BackFresnelMax, backFresnelMax);
					mTempSharedMaterial.SetFloat(DarkFaceSmoothness, darkFaceSmoothness);
					mTempSharedMaterial.SetFloat(DarkFaceThreshold, darkFaceThreshold);
					mTempSharedMaterial.SetColor(DarkFaceColor, value);
					mTempSharedMaterial.SetColor(BrightFaceColor, brightFaceColor);
					mWrittenMaterials.Add(mTempSharedMaterial);
					mAppliedMaterials.Add(mTempSharedMaterial);
				}
			}
		}
		mAppliedSnapshot.Capture(this);
		mAppliedRenderers = targetRenderers;
		mPropsApplied = true;
	}

	private bool MaterialsUnchanged()
	{
		List<Material> list = mAppliedMaterials;
		int num = 0;
		for (int i = 0; i < targetRenderers.Length; i++)
		{
			Renderer renderer = targetRenderers[i];
			if (renderer == null)
			{
				continue;
			}
			mTempSharedMaterials.Clear();
			renderer.GetSharedMaterials(mTempSharedMaterials);
			for (int j = 0; j < mTempSharedMaterials.Count; j++)
			{
				Material material = mTempSharedMaterials.get_Item(j);
				if (!(material == null))
				{
					if (num >= list.Count || list.get_Item(num) != material)
					{
						return false;
					}
					num++;
				}
			}
		}
		return num == list.Count;
	}

	public void Disable()
	{
		mPropsApplied = false;
		mAppliedRenderers = null;
		mAppliedMaterials.Clear();
		if (mWrittenMaterials.Count == 0)
		{
			return;
		}
		foreach (Material mWrittenMaterial in mWrittenMaterials)
		{
			if (mWrittenMaterial != null)
			{
				mWrittenMaterial.SetFloat(UseScriptColorAdjust, 0f);
			}
		}
		mWrittenMaterials.Clear();
	}

	public void GetRenderers(Transform trs = null)
	{
		Transform transform;
		if (trs == null)
		{
			transform = ((base.transform.gameObject.layer == fxLayer) ? base.transform.parent : base.transform);
		}
		else
		{
			transform = trs;
		}
		if (transform != null)
		{
			Renderer[] componentsInChildren = transform.GetComponentsInChildren<SkinnedMeshRenderer>();
			targetRenderers = componentsInChildren;
		}
		if (transform != null)
		{
			if (transform.parent != null && targetRenderers != null && targetRenderers.Length == 0)
			{
				transform = transform.parent;
			}
			if (targetRenderers.Length == 0)
			{
				Renderer[] componentsInChildren = transform.GetComponentsInChildren<SkinnedMeshRenderer>();
				targetRenderers = componentsInChildren;
			}
		}
	}

	public void CaptureStreamRefs(List<StreamRefSlot> outSlots)
	{
		if (!(target == null) && !(target == gameObject))
		{
			outSlots.Add(new StreamRefSlot
			{
				slot = 0,
				target = target.transform
			});
		}
	}

	public void RestoreStreamRef(int slot, Transform newTarget)
	{
		if (slot == 0)
		{
			ReTarget(newTarget.gameObject);
		}
	}
}
