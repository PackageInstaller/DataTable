using System.IO;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.PlayerModule;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class CellGachaInfoRoleItem : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string LIST_STAR = "list_star";

	protected const string IMG_BG = "img_bg";

	protected const string GO_ROLE = "go_role";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LListBinderModuleWrap<CellIconUnitStar> m_listStar;

	protected LRawImageBinderWrap<string> m_imgBg;

	protected GameObjectBinderWrapBool m_goRole;

	protected const string IMG_ROLE = "img_Role";

	protected LImage m_imgRole;

	private const string CDN_IMAGE_SAVE_PATH = "photo/gachaInfoRoleV2";

	private Texture2D m_loadedTexture;

	private bool m_isFromPhotoManager;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgRole = bind.GetComponent<LImage>("img_Role");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_listStar = new LListBinderModuleWrap<CellIconUnitStar>("list_star", bind, this);
		m_imgBg = new LRawImageBinderWrap<string>("img_bg", bind);
		m_goRole = new GameObjectBinderWrapBool("go_role", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listStar.Dispose();
	}

	public override void Created()
	{
		m_goRole.Value = false;
	}

	public override void Destroy()
	{
		base.Destroy();
		if (m_imgRole.sprite != null)
		{
			Object.Destroy(m_imgRole.sprite);
			m_imgRole.sprite = null;
		}
		if (m_loadedTexture != null)
		{
			if (m_isFromPhotoManager)
			{
				PhotoManager.ReleaseTexture(m_loadedTexture);
			}
			else
			{
				AssetManager.Instance.DestroyNewAsset(m_loadedTexture);
			}
			m_loadedTexture = null;
		}
	}

	public void SetData(UpTargetObject data, int star)
	{
		m_txtName.Value = data.name;
		m_listStar.Count = star;
		m_imgBg.Value = ((star == 5) ? "UI/Texture/GachaBg/GachaDetail/tex_gachadetails_bg_05.png" : "UI/Texture/GachaBg/GachaDetail/tex_gachadetails_bg_04.png");
		string imgFilePath = GetCdnImageFilePath(data.cdnImage);
		if (File.Exists(imgFilePath))
		{
			PhotoManager.GetTexture2DByPath(imgFilePath, (Texture2D tex) =>
			{
				m_loadedTexture = tex;
				m_isFromPhotoManager = true;
				SetRoleTexture(tex);
			}, linear: false);
			return;
		}
		CDNManager.DownloadToTex(data.cdnImage, (Texture2D tex) =>
		{
			PhotoManager.SaveTexture2DByPath(imgFilePath, tex, linear: false);
			m_loadedTexture = tex;
			m_isFromPhotoManager = false;
			SetRoleTexture(tex);
		});
	}

	private void SetRoleTexture(Texture2D tex)
	{
		if (!(tex == null))
		{
			Rect rect = new Rect(0f, 0f, tex.width, tex.height);
			Vector2 pivot = Vector2.one * 0.5f;
			Sprite sprite = Sprite.Create(tex, rect, pivot);
			m_imgRole.sprite = sprite;
			m_imgRole.SetNativeSize();
			m_goRole.Value = true;
		}
	}

	private static string GetCdnImageFilePath(string cdnImage)
	{
		string text = cdnImage.Replace('\\', '/');
		int num = text.IndexOf('?');
		if (num >= 0)
		{
			text = text.Substring(0, num);
		}
		text = Path.GetFileName(text);
		if (string.IsNullOrEmpty(Path.GetExtension(text)))
		{
			text += ".png";
		}
		return Path.Combine(Application.persistentDataPath, "photo/gachaInfoRoleV2", text);
	}
}
