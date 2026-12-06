using UnityEngine;
using UnityEngine.UI;

public class GlassPanelComponent : MonoBehaviour
{
	private int FBIAFNHKNLO;

	private int NDPBBJFKGAE;

	private Image POIAPGOCJLC;

	private void Start()
	{
		FBIAFNHKNLO = Screen.width;
		NDPBBJFKGAE = Screen.height;
		POIAPGOCJLC = GetComponent<Image>();
		if (POIAPGOCJLC != null)
		{
			POIAPGOCJLC.material = APEBDBONLFN.OJBEACEOCJG(HNLEPPBJLBO.eGlassUI);
			EJFFIFOECIK();
		}
	}

	public GlassPanelComponent()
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

	private void EJFFIFOECIK()
	{
		if (!(POIAPGOCJLC == null) && FBIAFNHKNLO > 0)
		{
			RenderTexture renderTexture = new RenderTexture(FBIAFNHKNLO / 32, NDPBBJFKGAE / 32, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
			Camera main = Camera.main;
			main.targetTexture = renderTexture;
			main.Render();
			RenderTexture.active = renderTexture;
			Texture2D texture2D = new Texture2D(FBIAFNHKNLO / 32, NDPBBJFKGAE / 32, TextureFormat.ARGB32, mipChain: false);
			texture2D.ReadPixels(new Rect(0f, 0f, FBIAFNHKNLO / 32, NDPBBJFKGAE / 32), 0, 0, recalculateMipMaps: false);
			texture2D.wrapMode = TextureWrapMode.Clamp;
			texture2D.Apply();
			main.targetTexture = null;
			RenderTexture.active = null;
			Object.Destroy(renderTexture);
			Sprite sprite = Sprite.Create(texture2D, new Rect(0f, 0f, FBIAFNHKNLO / 32, NDPBBJFKGAE / 32), Vector2.zero);
			POIAPGOCJLC.sprite = sprite;
		}
	}

	private void OnEnable()
	{
		EJFFIFOECIK();
	}
}
