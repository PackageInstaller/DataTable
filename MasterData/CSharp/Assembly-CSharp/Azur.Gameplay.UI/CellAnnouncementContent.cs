using System;
using System.Collections.Generic;
using System.IO;
using Azur.Gameplay.Log;
using Azur.Gameplay.Modules.AzurSystem;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.UI;
using MJUnionSDK;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using XLua;

namespace Azur.Gameplay.UI;

public class CellAnnouncementContent : UIModule
{
	private const string GO_IMAGE = "go_image";

	private const string GO_TEXT = "go_text";

	private const string SPACE_SIZE = "space_size";

	private const string GO_BG = "go_bg";

	private const string IMG_BG = "img_bg";

	private const string IMG_HEAD = "imgHead";

	private const string GO_TITLE_SPACE = "go_titleSpace";

	private GameObjectBinderWrapBool m_goImage;

	private GameObjectBinderWrapBool m_goText;

	private RectTransformBinderWrapVector2 m_spaceSize;

	private GameObjectBinderWrapBool m_goBg;

	private LImageBinderWrapBool m_imgBg;

	private LImageBinderWrap<Sprite> m_imgHead;

	private GameObjectBinderWrapBool m_goTitleSpace;

	private const string TEXT_CALLBACK = "TextCallback";

	private const string BG_CALL_BACK = "BgCallBack";

	private const string BG_GO = "BgGo";

	private const string IMAGE = "Image";

	private const string DOTLINES = "dotlines";

	private const string TEXT_CONTENT = "textContent";

	private LTextCallback m_textCallback;

	private LTextCallback m_bgCallBack;

	private RectTransform m_bgGo;

	private LImage m_image;

	private LList m_dotlines;

	private LRichTextMeshProUGUI m_textContent;

	private const string IMG_CDN_PATH = "project-3/announcement/";

	private static readonly string IMG_SAVE_PATH = Path.Combine(Application.persistentDataPath, "photo/announcement/");

	private const string DEFAULT_FONT_COLOR = "#4F525D";

	private const float DELAY_REFRESH_TIME = 0.1f;

	private const float PARENT_WIDTH = 1040f;

	private float announcementSpaceSize;

	private bool announcementBg;

	private string announcementText;

	private TextAnchor alignment;

	private string announcementFontColor;

	private Action textShowDoneCb;

	private TimerComponent m_timerComp;

	private Action m_onDirtyLayoutCallback;

	private Texture2D m_texture;

	private string m_name;

	private Sprite m_sprite;

	private Action m_callBack;

	private List<float> m_tmp = new List<float>();

	private TableComponent<CellAnnouncementDotline> m_dotlineTable;

	private int m_newsId;

	public string announcementUrl;

	public override void BindComponent()
	{
		base.BindComponent();
		m_textCallback = bind.GetComponent<LTextCallback>("TextCallback");
		m_bgCallBack = bind.GetComponent<LTextCallback>("BgCallBack");
		m_bgGo = bind.GetComponent<RectTransform>("BgGo");
		m_image = bind.GetComponent<LImage>("Image");
		m_goImage = new GameObjectBinderWrapBool("go_image", bind);
		m_goText = new GameObjectBinderWrapBool("go_text", bind);
		m_spaceSize = new RectTransformBinderWrapVector2("space_size", bind);
		m_goBg = new GameObjectBinderWrapBool("go_bg", bind);
		m_imgBg = new LImageBinderWrapBool("img_bg", bind);
		m_imgHead = new LImageBinderWrap<Sprite>("imgHead", bind);
		m_goTitleSpace = new GameObjectBinderWrapBool("go_titleSpace", bind);
		m_textContent = bind.GetComponent<LRichTextMeshProUGUI>("textContent");
		m_dotlines = bind.GetComponent<LList>("dotlines");
	}

	public override void Created()
	{
		m_timerComp = AddComponent<TimerComponent>();
		m_dotlineTable = AddComponent<TableComponent<CellAnnouncementDotline>>();
		m_goImage.Value = false;
		m_goText.Value = false;
		m_spaceSize.Value = new Vector2(100f, 0f);
		m_goBg.Value = true;
		m_imgBg.Value = false;
		m_goTitleSpace.Value = false;
		LList dotlines = m_dotlines;
		dotlines.onAddHandler = (Action<GameObject, int, bool>)System.Delegate.Combine(dotlines.onAddHandler, new Action<GameObject, int, bool>(OnRefreshDotlines));
		if (m_onDirtyLayoutCallback == null)
		{
			m_onDirtyLayoutCallback = DelayRefreshDotline;
		}
		m_textCallback.modifyCallback = m_onDirtyLayoutCallback;
	}

	private void OnRefreshDotlines(GameObject obj, int index, bool anim)
	{
		if (m_tmp.Count > 0)
		{
			m_dotlineTable.Spawn(obj).Refresh(m_tmp.get_Item(index));
		}
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
		m_textContent.OnNavTargetsInitedDelegate -= OnNavTargetsInited;
		LList dotlines = m_dotlines;
		dotlines.onDeleteHandler = (Action<GameObject, int, bool>)System.Delegate.Remove(dotlines.onDeleteHandler, new Action<GameObject, int, bool>(OnRefreshDotlines));
		if (m_timerComp.FindTimer("DelayRefreshDotline"))
		{
			m_timerComp.RemoveTimer("DelayRefreshDotline");
		}
		m_timerComp.ClearTimer();
		textShowDoneCb = null;
		m_textCallback.modifyCallback = null;
		if (m_texture != null)
		{
			PhotoManager.ReleaseTexture(m_texture);
			m_texture = null;
		}
		m_name = null;
		m_sprite = null;
		m_callBack = null;
		m_onDirtyLayoutCallback = null;
	}

	internal void CancelTextShowDone()
	{
		textShowDoneCb = null;
		m_timerComp.RemoveTimer("DelayRefreshDotline");
	}

	public void Refresh(AnnouncementContentItemData data = null)
	{
		CancelTextShowDone();
		m_textContent.SetNavTargetsEnabled(enabled: false);
		if (data != null)
		{
			announcementUrl = data.announcementUrl;
			announcementSpaceSize = data.announcementSpaceSize;
			announcementBg = data.announcementBg;
			announcementFontColor = ((data.announcementFontColor == "white001") ? "#ffffff" : data.announcementFontColor);
			announcementText = data.announcementText;
			alignment = data.alignment;
			textShowDoneCb = data.textShowDoneCb;
			m_newsId = data.newsId;
		}
		string name = announcementUrl;
		if (announcementSpaceSize > 0f)
		{
			SetImgName(null);
			m_goText.Value = false;
			m_spaceSize.Value = new Vector2(100f, announcementSpaceSize);
			m_goBg.Value = false;
			m_textContent.lineSpacing = 0f;
			TriggerTextShowDone();
			return;
		}
		m_spaceSize.Value = new Vector2(100f, 0f);
		m_goBg.Value = true;
		m_textContent.lineSpacing = 50f;
		if (!string.IsNullOrEmpty(announcementText) && announcementText == "\n")
		{
			m_spaceSize.Value = new Vector2(100f, 20f);
		}
		SetImgName(name);
		m_imgBg.Value = announcementBg;
		m_goTitleSpace.Value = announcementBg;
		string text = announcementText;
		if (string.IsNullOrEmpty(text))
		{
			m_goText.Value = false;
			TriggerTextShowDone();
			return;
		}
		m_textContent.SetAlignment(alignment);
		m_goText.Value = true;
		string richText = (announcementBg ? text.Substring(1) : text);
		m_textContent.richText = richText;
		string text2 = m_textContent.text;
		TMP_FontAsset font = m_textContent.font;
		MJLog.LogImportant("[临时公告诊断][普通公告显示][id:{0}][文本:{1}][字体:{2}]", m_newsId, (text2 != null && text2.Length > 128) ? text2.Substring(0, 128) : text2, (font == null) ? "<null>" : font.name, ELogModule.Announcement);
		m_textContent.ForceMeshUpdate();
		m_textContent.onClick.RemoveAllListeners();
		m_textContent.onClick.AddListener((string url) =>
		{
			if (!string.IsNullOrEmpty(url))
			{
				url = url.Replace("\"", "");
				if (m_newsId > 0)
				{
					Singleton<AnnouncementManager>.Instance.RedirectStaticPoint(m_newsId, AnnouncementManager.StaticPointNewsType.ExternalLinkJump, "", url);
				}
				LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
				luaTable.Set("title", TDWordsTable.GetValue("ui_common_openweb_title"));
				luaTable.Set("url", url);
				luaTable.Set("showLoading", value: true);
				UIManager.Open("pageCommonWeb", ClassManager.Get<LuaUIOptions>().SetTable(luaTable));
			}
		});
		m_textContent.onClickMjsdk.RemoveAllListeners();
		m_textContent.onClickMjsdk.AddListener((int sceneId) =>
		{
			if (m_newsId > 0)
			{
				Singleton<AnnouncementManager>.Instance.RedirectStaticPoint(m_newsId, AnnouncementManager.StaticPointNewsType.SdkLinkJump, "", "", sceneId);
			}
			MJSDKManager.ShowWeixinMiniPrograms(sceneId);
		});
		Color color2;
		if (!string.IsNullOrEmpty(announcementFontColor))
		{
			if (ColorUtility.TryParseHtmlString(announcementFontColor, out var color))
			{
				m_textContent.color = color;
			}
		}
		else if (ColorUtility.TryParseHtmlString("#4F525D", out color2))
		{
			m_textContent.color = color2;
		}
		m_textContent.OnNavTargetsInitedDelegate += OnNavTargetsInited;
	}

	private void DelayRefreshDotline()
	{
		if (m_timerComp.FindTimer("DelayRefreshDotline"))
		{
			m_timerComp.RemoveTimer("DelayRefreshDotline");
		}
		LayoutRebuilder.MarkLayoutForRebuild(m_bgGo);
		m_timerComp.AddTimerOnce("DelayRefreshDotline", (float delta) =>
		{
			LayoutRebuilder.MarkLayoutForRebuild(m_bgGo);
			RefreshDotline();
			TriggerTextShowDone();
		}, 0.1f);
	}

	private void TriggerTextShowDone()
	{
		textShowDoneCb?.Invoke();
	}

	private void RefreshDotline()
	{
		m_tmp.Clear();
		float y = m_bgGo.sizeDelta.y;
		TMP_LineInfo[] lineInfo = m_textContent.textInfo.lineInfo;
		int lineCount = m_textContent.textInfo.lineCount;
		float num = 0f;
		float num2 = ((lineCount > 1) ? Mathf.Abs(lineInfo[0].baseline - lineInfo[1].baseline) : (y / (float)lineCount));
		for (int i = 0; i < lineCount; i++)
		{
			if (lineInfo[i].firstCharacterIndex != 0)
			{
				num = (0f - num2) * (float)(i + 1);
				m_tmp.Add(num + m_textContent.lineSpacing * 0.15f);
			}
		}
		m_dotlines.totalCount = 0;
		if (announcementBg)
		{
			m_dotlines.ReloadData();
			return;
		}
		m_dotlines.totalCount = m_tmp.Count;
		m_dotlines.ReloadData();
	}

	private void SetImg()
	{
		if (m_texture == null)
		{
			CreateTexWithName(m_name);
		}
		else
		{
			RefreshImg();
		}
	}

	private void RefreshImg()
	{
		if (m_sprite != null)
		{
			m_imgHead.Value = m_sprite;
			if (m_image != null)
			{
				ScaleImageFitWidth(m_image);
			}
			m_goImage.Value = true;
		}
		m_callBack?.Invoke();
		m_callBack = null;
	}

	private void ScaleImageFitWidth(LImage image)
	{
		if (!(image == null) && !(image.sprite == null))
		{
			RectTransform rectTransform = image.rectTransform;
			Rect rect = image.sprite.rect;
			float width = rect.width;
			float height = rect.height;
			if (width > 1040f)
			{
				float num = 1040f / width;
				rectTransform.sizeDelta = new Vector2(width * num, height * num);
			}
			else
			{
				rectTransform.sizeDelta = new Vector2(width, height);
			}
		}
	}

	public void SetImgName(string name, Action callBack = null)
	{
		if (string.IsNullOrEmpty(name))
		{
			m_name = null;
			HideCurrentImage();
			return;
		}
		m_callBack = callBack;
		if (m_name == name)
		{
			RefreshImg();
			return;
		}
		HideCurrentImage();
		m_name = name;
		SetImg();
	}

	private void HideCurrentImage()
	{
		m_goImage.Value = false;
		m_imgHead.Value = null;
		if (m_sprite != null)
		{
			UnityEngine.Object.Destroy(m_sprite);
			m_sprite = null;
		}
		if (m_texture != null)
		{
			PhotoManager.ReleaseTexture(m_texture);
			m_texture = null;
		}
	}

	private void GetScreenShotHead(string url, Action<bool, Texture2D> callback)
	{
		Action<Texture2D> success = (Texture2D tex) =>
		{
			callback?.Invoke(arg1: true, tex);
		};
		Action<string> failed = (string key) =>
		{
			MJLog.LogImportant("[临时公告诊断][普通公告图片失败][id:{0}][原因:{1}]", m_newsId, (key != null && key.Length > 128) ? key.Substring(0, 128) : key, ELogModule.Announcement);
			callback?.Invoke(arg1: false, null);
		};
		CDNManager.DownloadToTex(url, success, failed);
	}

	private void LoadHeadTex(string name, Action<Texture2D> callback)
	{
		string path = IMG_SAVE_PATH;
		string[] array = name.Split('_');
		if (array.Length > 1 && !string.IsNullOrEmpty(array[1]))
		{
			path = Path.Combine(IMG_SAVE_PATH, array[1]);
		}
		string imgFilePath = Path.Combine(path, name + ".png");
		bool isExists = File.Exists(imgFilePath);
		Action<bool, Texture2D> getCallback = (bool flag, Texture2D tex) =>
		{
			if (flag && tex != null && !isExists)
			{
				PhotoManager.SaveTexture2DByPath(imgFilePath, tex);
			}
			callback?.Invoke(tex);
		};
		if (isExists)
		{
			PhotoManager.GetTexture2DByPath(imgFilePath, (Texture2D tex) =>
			{
				getCallback(arg1: true, tex);
			});
		}
		else
		{
			GetScreenShotHead(name, getCallback);
		}
	}

	private void CreateTexWithName(string name)
	{
		LoadHeadTex(name, (Texture2D tex) =>
		{
			if (m_name != name)
			{
				if (tex != null)
				{
					PhotoManager.ReleaseTexture(tex);
				}
			}
			else if (!(tex == null))
			{
				if (m_texture != null && m_texture != tex)
				{
					PhotoManager.ReleaseTexture(m_texture);
				}
				m_texture = tex;
				if (m_sprite != null)
				{
					UnityEngine.Object.Destroy(m_sprite);
					m_sprite = null;
				}
				Rect rect = new Rect(0f, 0f, tex.width, tex.height);
				Vector2 pivot = Vector2.one * 0.5f;
				m_sprite = Sprite.Create(tex, rect, pivot);
				RefreshImg();
			}
		});
	}

	private void OnNavTargetsInited()
	{
		m_textContent.SetNavTargetsEnabled(enabled: true);
	}
}
