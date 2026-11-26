using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.UI;

public class PageStoryModulePlotDialog : UIModule
{
	private class PrefabNames
	{
		public const string LeftAvatar = "LeftAvatarprefab";

		public const string LeftNoAvatar = "LeftNoAvatarprefab";
	}

	private class ColorStyle
	{
		public const string normal = "white001";

		public const string hero = "yellow01";

		public const string boss = "red002";
	}

	protected class Const
	{
		public const string dialogTween = "dialogTween";
	}

	private bool m_bInit;

	public override void Created()
	{
	}

	public override void OnClose()
	{
		if (m_bInit)
		{
			m_bInit = false;
			bind.GetComponent<DialogTween>("dialogTween").Clear();
		}
	}

	private void CreatePre(string type, out GameObject go, out LTextMeshProUGUI txt_name, out LTextMeshProUGUI txt_content, out LImage img_head)
	{
		go = null;
		txt_name = null;
		txt_content = null;
		img_head = null;
		if (!string.IsNullOrEmpty(type))
		{
			go = bind.GetComponent<DialogTween>("dialogTween").AddDialog(type);
			Transform transform = go.transform.Find("MovementRoot/AvartarRoot/Name");
			if (transform != null)
			{
				txt_name = transform.GetComponent<LTextMeshProUGUI>();
			}
			Transform transform2 = go.transform.Find("MovementRoot/ContentRoot/animroot/txtPro_content");
			if (transform2 != null)
			{
				txt_content = transform2.GetComponent<LTextMeshProUGUI>();
			}
			Transform transform3 = go.transform.Find("MovementRoot/AvartarRoot/animroot/img_mask/LeftAvatar_texIconHeroM");
			if (transform3 != null)
			{
				img_head = transform3.GetComponent<LImage>();
			}
		}
	}

	public void InitModulePlotDialog(int speakerId, string speakerContent, string speakerName)
	{
		m_bInit = true;
		string text = "";
		string text2 = "";
		string text3 = "";
		if (speakerId > 0)
		{
			text = $"UI/Atlas/HeroM/tex_icon_hero_m_{speakerId}.png";
			text2 = "LeftAvatarprefab";
			text3 = "";
		}
		else
		{
			text2 = "LeftNoAvatarprefab";
			text3 = speakerName;
		}
		CreatePre(text2, out var _, out var txt_name, out var txt_content, out var img_head);
		txt_name.text = text3;
		if (speakerId <= 0)
		{
			txt_name.color = new Color(1f, 202f / 255f, 1f / 15f, 1f);
		}
		txt_content.text = speakerContent;
		if (string.IsNullOrEmpty(text))
		{
			img_head?.gameObject?.SetActive(value: false);
			return;
		}
		img_head.gameObject.SetActive(value: true);
		if (speakerId == GameUtil.GetDefaultHeroId())
		{
			LuaTable t = LuaManager.GetLuaEnv().NewTable();
			LuaShitManager.GetTable("L_PhotoManager").DoAction("fillMainHead", t, img_head.gameObject, 0, 6);
			img_head.ClearLoadSpriteData();
		}
		else
		{
			img_head.LoadSprite(text);
		}
	}
}
