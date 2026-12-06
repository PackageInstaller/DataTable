using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/ADV/AdvUguiMessageWindowFaceIcon")]
public class AdvUguiMessageWindowFaceIcon : MonoBehaviour
{
	protected enum IconGraphicType
	{
		Default,
		Dicing,
		RenderTexture,
		NotSupport
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public AdvUguiMessageWindowFaceIcon _003C_003E4__this;

		public AssetFile file;

		public _003C_003Ec__DisplayClass15_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003CSetIconImage_003Eb__0(AssetFile x)
		{
			RawImage rawImage = _003C_003E4__this.ChangeIconComponent<RawImage>();
			rawImage.material = null;
			Texture2D texture = x.Texture;
			rawImage.texture = texture;
			rawImage.uvRect = new Rect(0f, 0f, 1f, 1f);
			_003C_003E4__this.ChangeReference(file, rawImage.gameObject);
		}
	}

	[SerializeField]
	protected AdvEngine engine;

	[SerializeField]
	protected bool autoHideIconCharacterOff;

	protected AdvGraphicObject targetObject;

	protected GameObject iconRoot;

	public AdvEngine Engine => LHNGKALMHLN.ENMIJANAJOB(this, ref engine);

	public bool AutoHideIconCharacterOff
	{
		get
		{
			return autoHideIconCharacterOff;
		}
		set
		{
			autoHideIconCharacterOff = value;
		}
	}

	protected virtual void Awake()
	{
		Engine.Page.OnChangeText.AddListener(OnChangeText);
		Engine.MessageWindowManager.OnReset.AddListener(OnReset);
	}

	protected virtual void Update()
	{
		if (targetObject == null && autoHideIconCharacterOff)
		{
			HideIcon();
		}
	}

	protected virtual void OnReset(AdvMessageWindowManager window)
	{
		if (iconRoot != null)
		{
			Object.Destroy(iconRoot);
			iconRoot = null;
		}
	}

	protected virtual void OnChangeText(AdvPage page)
	{
		if (!TyrSetIcon(page))
		{
			targetObject = null;
			HideIcon();
		}
	}

	protected virtual void HideIcon()
	{
		if (iconRoot != null && iconRoot.activeSelf)
		{
			iconRoot.SetActive(value: false);
		}
	}

	protected virtual bool TyrSetIcon(AdvPage page)
	{
		targetObject = null;
		AdvCharacterInfo characterInfo = page.CharacterInfo;
		if (characterInfo == null || characterInfo.Graphic == null || characterInfo.Graphic.Main == null)
		{
			return false;
		}
		AdvGraphicInfo main = characterInfo.Graphic.Main;
		if (!(main.SettingData is AdvCharacterSettingData { Icon: var icon }))
		{
			return false;
		}
		if (icon.IconType == AdvFaceIconInfo.Type.None)
		{
			return false;
		}
		targetObject = Engine.GraphicManager.FindObject(characterInfo.Label);
		switch (icon.IconType)
		{
		case AdvFaceIconInfo.Type.IconImage:
			SetIconImage(icon.File);
			return true;
		case AdvFaceIconInfo.Type.DicingPattern:
			SetIconDicingPattern(icon.File, icon.IconSubFileName);
			return true;
		case AdvFaceIconInfo.Type.RectImage:
			switch (ParseIconGraphicType(main, characterInfo.Label))
			{
			case IconGraphicType.Default:
				SetIconRectImage(main, icon.IconRect);
				return true;
			case IconGraphicType.Dicing:
				SetIconDicing(main, icon.IconRect);
				return true;
			case IconGraphicType.RenderTexture:
				SetIconRenderTexture(icon.IconRect);
				return true;
			default:
				return false;
			}
		default:
			return false;
		}
	}

	protected virtual void SetIconImage(AssetFile file)
	{
		_003C_003Ec__DisplayClass15_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass15_0();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.file = file;
		AssetFileManager.Load(CS_0024_003C_003E8__locals6.file, (AssetFile x) =>
		{
			RawImage rawImage = CS_0024_003C_003E8__locals6._003C_003E4__this.ChangeIconComponent<RawImage>();
			rawImage.material = null;
			Texture2D texture = x.Texture;
			rawImage.texture = texture;
			rawImage.uvRect = new Rect(0f, 0f, 1f, 1f);
			CS_0024_003C_003E8__locals6._003C_003E4__this.ChangeReference(CS_0024_003C_003E8__locals6.file, rawImage.gameObject);
		});
	}

	protected virtual void SetIconDicingPattern(AssetFile file, string pattern)
	{
		DicingImage dicingImage = ChangeIconComponent<DicingImage>();
		DicingTextures dicingData = file.UnityObject as DicingTextures;
		dicingImage.DicingData = dicingData;
		dicingImage.ChangePattern(pattern);
		dicingImage.UvRect = new Rect(0f, 0f, 1f, 1f);
		ChangeReference(file, dicingImage.gameObject);
	}

	protected virtual IconGraphicType ParseIconGraphicType(AdvGraphicInfo info, string characterLabel)
	{
		string fileType = info.FileType;
		switch (fileType)
		{
		default:
			if (fileType.Length != 0)
			{
				break;
			}
			goto case "2D";
		case "Dicing":
			return IconGraphicType.Dicing;
		case "2D":
			return IconGraphicType.Default;
		case null:
			break;
		}
		AdvGraphicObject advGraphicObject = Engine.GraphicManager.FindObject(characterLabel);
		if (advGraphicObject != null && advGraphicObject.EnableRenderTexture)
		{
			return IconGraphicType.RenderTexture;
		}
		return IconGraphicType.NotSupport;
	}

	protected virtual void SetIconRectImage(AdvGraphicInfo graphic, Rect rect)
	{
		RawImage rawImage = ChangeIconComponent<RawImage>();
		rawImage.material = null;
		Texture2D texture2D = (Texture2D)(rawImage.texture = graphic.File.Texture);
		float iEPEBCKJHKF = texture2D.width;
		float pMLLAOBEDGB = texture2D.height;
		rawImage.uvRect = LHNGKALMHLN.EHDEHIFMPHE(rect, iEPEBCKJHKF, pMLLAOBEDGB);
		ChangeReference(graphic.File, rawImage.gameObject);
	}

	protected virtual void SetIconDicing(AdvGraphicInfo graphic, Rect rect)
	{
		DicingImage dicingImage = ChangeIconComponent<DicingImage>();
		DicingTextures dicingData = graphic.File.UnityObject as DicingTextures;
		string subFileName = graphic.SubFileName;
		dicingImage.DicingData = dicingData;
		dicingImage.ChangePattern(subFileName);
		float iEPEBCKJHKF = dicingImage.PatternData.Width;
		float pMLLAOBEDGB = dicingImage.PatternData.Height;
		dicingImage.UvRect = LHNGKALMHLN.EHDEHIFMPHE(rect, iEPEBCKJHKF, pMLLAOBEDGB);
		ChangeReference(graphic.File, dicingImage.gameObject);
	}

	protected virtual void SetIconRenderTexture(Rect rect)
	{
		AdvGraphicObject advGraphicObject = targetObject;
		if (!(advGraphicObject.RenderTextureSpace == null))
		{
			RawImage rawImage = ChangeIconComponent<RawImage>();
			if (advGraphicObject.RenderTextureSpace.RenderTextureType == AdvRenderTextureMode.Image)
			{
				rawImage.material = new Material(ShaderManager.DrawByRenderTexture);
			}
			Texture texture = (rawImage.texture = advGraphicObject.RenderTextureSpace.RenderTexture);
			float iEPEBCKJHKF = texture.width;
			float pMLLAOBEDGB = texture.height;
			Transform transform = advGraphicObject.TargetObject.transform;
			float x = transform.localScale.x;
			float y = transform.localScale.y;
			rect.position = new Vector2(rect.position.x * x, rect.position.y * y);
			rect.size = new Vector2(rect.size.x * x, rect.size.y * y);
			rawImage.uvRect = LHNGKALMHLN.EHDEHIFMPHE(rect, iEPEBCKJHKF, pMLLAOBEDGB);
		}
	}

	protected virtual T ChangeIconComponent<T>() where T : Component
	{
		T val = null;
		if (iconRoot != null)
		{
			val = iconRoot.GetComponent<T>();
			if (val != null)
			{
				iconRoot.SetActive(value: true);
				return val;
			}
		}
		if (iconRoot != null)
		{
			Object.Destroy(iconRoot);
		}
		val = LHNGKALMHLN.DOGLFBDIPAA<T>(transform, "Icon");
		iconRoot = val.gameObject;
		RectTransform rectTransform = iconRoot.transform as RectTransform;
		if (rectTransform != null)
		{
			LHNGKALMHLN.JNBLJPKPKDA(rectTransform);
		}
		return val;
	}

	protected virtual void ChangeReference(AssetFile file, GameObject go)
	{
		LHNGKALMHLN.PEOMINCKAIK<AssetFileReference>(go);
		file.AddReferenceComponent(go);
	}

	public AdvUguiMessageWindowFaceIcon()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
