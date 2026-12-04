using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

[RequireComponent(typeof(Graphic))]
public class BackGroundMaskComponent : UIComponentBase
{
	private const string MaterialPath = "Assets/GameRes/Shader/Texture/mt_UI_Fade_Mask.mat";

	private const string TextureBasePath = "Assets/GameRes/Shader/Texture";

	[SerializeField]
	private Material _customMaterial;

	[SerializeField]
	private MaskTextureType _maskType = MaskTextureType.Bottom;

	[SerializeField]
	private Texture2D _maskTexture;

	[Range(0f, 1f)]
	public float minMask;

	[Range(0.5f, 5f)]
	public float maskPower = 0.5f;

	private IMaskable maskableComponent;

	private Material material;

	public Material CustomMaterial
	{
		get
		{
			return _customMaterial;
		}
		set
		{
			_customMaterial = value;
			InitializeMaskableComponent();
			UpdateMask();
		}
	}

	public MaskTextureType MaskType
	{
		get
		{
			return _maskType;
		}
		set
		{
			_maskType = value;
			UpdateMaskTexture();
		}
	}

	public Texture2D MaskTexture
	{
		get
		{
			return _maskTexture;
		}
		set
		{
			_maskTexture = value;
			UpdateMask();
		}
	}

	protected override void Awake()
	{
	}

	public override void OnClose()
	{
		if (material != null)
		{
			Object.Destroy(material);
			material = null;
		}
	}

	private void InitializeMaskableComponent()
	{
		Graphic component = GetComponent<Graphic>();
		if (component == null)
		{
			Debug.LogError("MultiMaskBlender requires a Graphic component (such as Image or RawImage).");
			return;
		}
		if (component is Image)
		{
			maskableComponent = new ImageMaskable(component as Image);
		}
		else
		{
			if (!(component is RawImage))
			{
				Debug.LogError("Unsupported Graphic type. MultiMaskBlender supports Image and RawImage.");
				return;
			}
			maskableComponent = new RawImageMaskable(component as RawImage);
		}
		_ = _customMaterial == null;
		if (material != null)
		{
			Object.Destroy(material);
			material = null;
		}
		if (_customMaterial != null)
		{
			material = new Material(_customMaterial);
		}
		else
		{
			material = new Material(component.material);
		}
		maskableComponent.material = material;
	}

	private void UpdateMaskTexture()
	{
		if (_maskType != MaskTextureType.Custom)
		{
			if (string.IsNullOrEmpty(_maskType switch
			{
				MaskTextureType.Bottom => "Assets/GameRes/Shader/Texture/Img_Match_Back_bottom.png", 
				MaskTextureType.Left => "Assets/GameRes/Shader/Texture/Img_Match_Back_left.png", 
				MaskTextureType.Backback => "Assets/GameRes/Shader/Texture/Img_Match_Backback.png", 
				_ => null, 
			}))
			{
				_maskTexture = null;
			}
			UpdateMask();
		}
	}

	private void UpdateMask()
	{
		if (material == null || _maskType == MaskTextureType.None)
		{
			if (maskableComponent == null)
			{
				return;
			}
			maskableComponent.material = null;
		}
		material.SetTexture("_MaskTex", _maskTexture);
		if (!(_maskTexture == null) && _maskType != MaskTextureType.None)
		{
			material.SetFloat("_MinMask", minMask);
			material.SetFloat("_MaskPower", maskPower);
		}
	}

	public void UpdateMaskFromEditor()
	{
		InitializeMaskableComponent();
		UpdateMaskTexture();
		UpdateMask();
	}
}
