using System.Collections.Generic;
using Lens.Gameplay.Managers.I18NManager;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld.CanvasCore;
using TMPro;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudNameComponent : HudSubBaseComponent
{
	private struct NameHudMode
	{
		public bool showPing;

		public bool hideNameText;
	}

	private static readonly Dictionary<EntityHandle, NameHudMode> s_NameHudModeMap = new Dictionary<EntityHandle, NameHudMode>();

	public TextMeshProUGUI nameText;

	public GameObject pingObject;

	public GameObject disConnected;

	public GameObject signBest;

	public GameObject signNormal;

	public GameObject signTerrible;

	public static void SetNameHudMode(EntityHandle owner, bool showPing, bool hideNameText)
	{
		if (owner != null && owner.IsValid())
		{
			s_NameHudModeMap.set_Item(owner, new NameHudMode
			{
				showPing = showPing,
				hideNameText = hideNameText
			});
		}
	}

	public override void Reset2Cache()
	{
		if (m_UserToken is NameBarToken { owner: not null } nameBarToken)
		{
			s_NameHudModeMap.Remove(nameBarToken.owner);
		}
		I18NManager.UnregisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChanged);
		base.Reset2Cache();
	}

	public override void Init(HudSysView view)
	{
		base.Init(view);
		RefreshText();
		I18NManager.UnregisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChanged);
		I18NManager.RegisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChanged);
	}

	public void SetAlpha(float alpha)
	{
		if (nameText != null)
		{
			Color color = nameText.color;
			color.a = alpha;
			nameText.color = color;
		}
	}

	public override void Refresh()
	{
		base.Refresh();
		RefreshText();
	}

	private void OnLanguageChanged(EI18NEvent evt, object param)
	{
		RefreshText();
	}

	private void RefreshText()
	{
		if (m_UserToken is NameBarToken nameBarToken)
		{
			nameText.text = nameBarToken.text;
			bool active = false;
			bool flag = false;
			if (nameBarToken.owner != null && s_NameHudModeMap.TryGetValue(nameBarToken.owner, out var value))
			{
				active = value.showPing;
				flag = value.hideNameText;
			}
			if (pingObject != null)
			{
				pingObject.SetActive(active);
			}
			if (nameText != null)
			{
				nameText.gameObject.SetActive(!flag);
			}
		}
		else if (m_UserToken is NameBarTokenLangString nameBarTokenLangString)
		{
			string text = nameBarTokenLangString.text.Value;
			if (nameBarTokenLangString.col != null)
			{
				text = ColorUtils.GetColorStr(text, nameBarTokenLangString.col);
			}
			nameText.text = text;
			if (pingObject != null)
			{
				pingObject.SetActive(value: false);
			}
			if (nameText != null)
			{
				nameText.gameObject.SetActive(value: true);
			}
		}
	}
}
