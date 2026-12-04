using System.Collections.Generic;
using System.Net;
using System.Text.RegularExpressions;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIBulletins : UIInteractTaskWindow<bool>
{
	protected class UIB_UIBulletins
	{
		public ExButton btn_Close { get; protected set; }

		public ExHrefText textContent { get; protected set; }

		public GameObject toggleTab { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btn_Close", out var value);
			btn_Close = value;
			__binding.TryGetVariableValue<ExHrefText>("textContent", out var value2);
			textContent = value2;
			__binding.TryGetVariableValue<GameObject>("toggleTab", out var value3);
			toggleTab = value3;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIBulletins",
		layer = EUILayer.Normal
	};

	private ListScrollAdapter<UIN_BulletinsTitle> _titleList;

	private List<BulletinInfo> _bulletins;

	private static readonly Regex HtmlTagRegex = new Regex("<\\s*(/?)\\s*([a-zA-Z][a-zA-Z0-9]*)\\b[^>]*>", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIBulletins ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIBulletins();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_titleList = InitListScroll<UIN_BulletinsTitle>(ui.toggleTab, OnBulletinTitleChanged);
		_titleList.InitSelector(UnitSelectType.ByExToggle, OnBulletinSelected);
		ui.textContent.AddHrefParser(HyperlinkParsing);
	}

	protected override void OnShow(UIBaseData data)
	{
		RefreshBulletins();
	}

	protected override void OnHide()
	{
		_bulletins = null;
	}

	protected override void AddUGUIListener()
	{
		ui.btn_Close.onClick.AddListener(OnCloseBtnClick);
		ui.textContent.AddClickListener(OnClickText);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		ui.textContent.RemoveHrefParser(HyperlinkParsing);
		ui.textContent.RemoveClickListener(OnClickText);
		_bulletins = null;
		_titleList = null;
	}

	private void OnCloseBtnClick()
	{
		CallTaskComplete(isOK: true, value: true, muteErr: true);
	}

	private void RefreshBulletins()
	{
		_bulletins = Singleton<LoginModule>.Instance.CurrentLoginBulletins?.data?.bulletins;
		int num = _bulletins?.Count ?? 0;
		if (num == 0)
		{
			_titleList.RefillCells(0);
			ui.textContent.text = string.Empty;
		}
		else
		{
			_titleList.RefillCells(num);
			ShowBulletinContent(0);
		}
	}

	private void OnBulletinTitleChanged(UIN_BulletinsTitle item, int index)
	{
		if (_bulletins == null || index < 0 || index >= _bulletins.Count)
		{
			item.Hide();
		}
		else
		{
			item.Show(_bulletins.get_Item(index));
		}
	}

	private void OnBulletinSelected(int index, UIN_BulletinsTitle item, bool isOn)
	{
		if (isOn)
		{
			ShowBulletinContent(index);
		}
	}

	private void ShowBulletinContent(int index)
	{
		if (_bulletins == null || index < 0 || index >= _bulletins.Count)
		{
			ui.textContent.text = string.Empty;
		}
		else
		{
			ui.textContent.text = _bulletins.get_Item(index)?.content ?? string.Empty;
		}
	}

	private string HyperlinkParsing(string strContent, ExHrefText exHrefText)
	{
		if (string.IsNullOrEmpty(strContent))
		{
			return string.Empty;
		}
		strContent = WebUtility.HtmlDecode(strContent);
		MatchCollection matchCollection = new Regex("url\\(([^,]+),([^)]+)\\)").Matches(strContent);
		string text = strContent;
		foreach (Match item in matchCollection)
		{
			if (item.Success)
			{
				string arg = item.Groups.get_Item(1).Value.Trim();
				string arg2 = item.Groups.get_Item(2).Value.Trim();
				string newValue = string.Format(HrefParseUtil.parseText, 1, arg2, arg);
				text = text.Replace(item.Value, newValue);
			}
		}
		return HtmlTagRegex.Replace(text, ConvertHtmlTag);
	}

	private string ConvertHtmlTag(Match match)
	{
		bool flag = match.Groups.get_Item(1).Value == "/";
		switch (match.Groups.get_Item(2).Value.ToLowerInvariant())
		{
		case "br":
			return "\n";
		case "p":
		case "div":
		case "li":
		case "h1":
		case "h2":
		case "h3":
		case "h4":
		case "h5":
		case "h6":
			if (!flag)
			{
				return string.Empty;
			}
			return "\n";
		case "strong":
		case "b":
			if (!flag)
			{
				return "<b>";
			}
			return "</b>";
		case "em":
		case "i":
			if (!flag)
			{
				return "<i>";
			}
			return "</i>";
		case "u":
			if (!flag)
			{
				return "<u>";
			}
			return "</u>";
		case "s":
		case "strike":
		case "del":
			if (!flag)
			{
				return "<s>";
			}
			return "</s>";
		case "href":
		case "color":
		case "size":
		case "material":
		case "quad":
			return match.Value;
		default:
			return string.Empty;
		}
	}

	private void OnClickText(ExHrefText text, int type, string param, Vector2 screenPosition)
	{
		if (type == 1)
		{
			Application.OpenURL(param);
		}
	}
}
