using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageGatewayAnnouncementWindow")]
public class PageGatewayAnnouncementWindow : Page, IEscSystem, IUISystem, IModuleEventSystem<EModuleCommonTipEvent>
{
	private const string TITLE = "title";

	private LTextMeshProUGUIBinderWrap<string> m_title;

	private const string TXT_CONTENT = "txt_content";

	private const string MODULE_COMMON_TIP = "moduleCommonTip";

	private LRichTextMeshProUGUI m_txtContent;

	private RectTransform m_moduleCommonTipRect;

	private static readonly List<KeyValuePair<string, string>> _replaceTable = new List<KeyValuePair<string, string>>
	{
		new KeyValuePair<string, string>("&lt;", "<"),
		new KeyValuePair<string, string>("&gt;", ">"),
		new KeyValuePair<string, string>("&#34;", "\""),
		new KeyValuePair<string, string>("<br>", "\n"),
		new KeyValuePair<string, string>("style=\"\">", "style=\"\"/>")
	};

	private Action _onClickOkCallback;

	private Action _onClickCloseCallback;

	private string _resourceUrl;

	private Dictionary<string, string> _cacheData;

	private ModuleCommonTip m_moduleCommonTip;

	public override void BindComponent()
	{
		base.BindComponent();
		m_title = new LTextMeshProUGUIBinderWrap<string>("title", bind);
		m_txtContent = bind.GetComponent<LRichTextMeshProUGUI>("txt_content");
		m_moduleCommonTipRect = bind.GetComponent<RectTransform>("moduleCommonTip");
	}

	public override void Created()
	{
		_cacheData = new Dictionary<string, string>();
		m_moduleCommonTip = AddModule<ModuleCommonTip, GameObject>(this, m_moduleCommonTipRect.gameObject);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		InitOptions(options);
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
		_cacheData.Clear();
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
		_onClickCloseCallback?.Invoke();
	}

	private void OnClickConfirm()
	{
		UIManager.Close(name);
		_onClickOkCallback?.Invoke();
	}

	private void InitOptions(UIOptions options)
	{
		if (options == null)
		{
			options = ClassManager.Get<LuaUIOptions>();
		}
		LuaUIOptions luaUIOptions = options as LuaUIOptions;
		CommonTipParams param = new CommonTipParams
		{
			txtTitle = luaUIOptions.Get<string>("title"),
			txtConfirm = luaUIOptions.Get<string>("txtOK"),
			hideCancel = true
		};
		m_moduleCommonTip.InitModule(param);
		if (!string.IsNullOrEmpty(luaUIOptions.Get<string>("title")))
		{
			m_title.Value = luaUIOptions.Get<string>("title");
		}
		_onClickOkCallback = luaUIOptions.Get<Action>("onClickOkCallback");
		_onClickCloseCallback = luaUIOptions.Get<Action>("onClickCloseCallback");
		_resourceUrl = luaUIOptions.Get<string>("url");
		if (!string.IsNullOrEmpty(_resourceUrl))
		{
			InitData(_resourceUrl);
		}
		else
		{
			Debug.LogError("没有网关公告内容url");
		}
	}

	private void InitData(string url)
	{
		OnGetAnnounceCallback(isSuccess: true, url);
	}

	private void OnDownloadCallback(bool isSuccess, string data)
	{
		if (isSuccess)
		{
			List<Html2UnityRichApi.HtmlToUnityRichData> cList = Html2UnityRichApi.ToUnityRichText(FormatSrcString(data));
			string richText = ParseText(cList);
			m_txtContent.richText = richText;
		}
	}

	private string ParseText(List<Html2UnityRichApi.HtmlToUnityRichData> cList)
	{
		string text = "";
		if (cList == null || cList.Count == 0)
		{
			return text;
		}
		foreach (Html2UnityRichApi.HtmlToUnityRichData c in cList)
		{
			text += Html2UnityRichApi.ReplaceStartEnBlank(c.text);
		}
		return text;
	}

	private string FormatSrcString(string data)
	{
		if (string.IsNullOrEmpty(data))
		{
			return null;
		}
		foreach (KeyValuePair<string, string> item in _replaceTable)
		{
			data = data.Replace(item.Key, item.Value);
		}
		return data;
	}

	private string StripHtml(string htmlString)
	{
		if (string.IsNullOrEmpty(htmlString))
		{
			return "";
		}
		return Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(htmlString, "<style[^>]*>.*?</style>", "", RegexOptions.IgnoreCase | RegexOptions.Singleline), "<script[^>]*>.*?</script>", "", RegexOptions.IgnoreCase | RegexOptions.Singleline), "<br[^>]*>", "\n", RegexOptions.IgnoreCase), "</p>", "\n\n", RegexOptions.IgnoreCase), "<[^>]+>", "").Replace("&nbsp;", " ").Replace("&lt;", "<")
			.Replace("&gt;", ">")
			.Replace("&amp;", "&")
			.Replace("&quot;", "\"")
			.Replace("&#39;", "'");
	}

	private void ClearHtmlCache(string html)
	{
		if (_cacheData != null && _cacheData.ContainsKey(html))
		{
			_cacheData.Remove(html);
		}
	}

	private void OnGetAnnounceCallback(bool isSuccess, string data)
	{
		if (isSuccess)
		{
			if (_cacheData.ContainsKey(data))
			{
				OnDownloadCallback(isSuccess: true, _cacheData.get_Item(data));
			}
			else
			{
				DownloadTxt(data, OnDownloadCallback);
			}
		}
	}

	private void DownloadTxt(string url, Action<bool, string> callback)
	{
		CDNManager.GetObject(success: (byte[] bytes) =>
		{
			if (bytes == null || bytes.Length == 0)
			{
				callback?.Invoke(arg1: false, null);
				Debug.LogError("下载成功但数据为空：" + url);
			}
			else
			{
				string text = Encoding.UTF8.GetString(bytes);
				_cacheData.set_Item(url, text);
				callback?.Invoke(arg1: true, text);
			}
		}, failed: (string errorMsg) =>
		{
			callback?.Invoke(arg1: false, null);
			Debug.LogError("下载失败：" + url + "，错误信息：" + errorMsg);
		}, keyPath: url);
	}

	private string StripUrl(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return "";
		}
		if (url.Length < 32)
		{
			return url;
		}
		return url.Substring(31);
	}

	private void EscHandle()
	{
		UIManager.Close(name);
		_onClickCloseCallback?.Invoke();
	}

	public void OnEsc()
	{
		EscHandle();
	}

	public void OnModuleEvent(UIEntity sender, EModuleCommonTipEvent eventId, BaseModuleEventArgs args = null)
	{
		switch (eventId)
		{
		case EModuleCommonTipEvent.ClickConfirm:
			OnClickConfirm();
			break;
		case EModuleCommonTipEvent.ClickClose:
			OnClickClose();
			break;
		case EModuleCommonTipEvent.ClickBg:
			OnClickClose();
			break;
		case EModuleCommonTipEvent.ClickCancel:
			break;
		}
	}
}
