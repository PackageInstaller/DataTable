using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class BubbleIcon : HudSysView
{
	private RectTransform m_Root;

	private LImage m_Icon;

	private LImage m_Background;

	private BubbleIconToken m_Token => (BubbleIconToken)m_DataHandler.UserToken;

	public override void OnReset()
	{
		base.OnReset();
		m_Icon = null;
		m_Background = null;
		m_Root = null;
	}

	public override void OnGameObjectLoadDone(GameObject gameObject)
	{
		base.OnGameObjectLoadDone(gameObject);
		m_Icon = gameObject.transform.Find("Icon").GetComponent<LImage>();
		m_Background = gameObject.transform.Find("Background").GetComponent<LImage>();
		m_Root = gameObject.transform.GetComponent<RectTransform>();
		if (!string.IsNullOrEmpty(m_Token.backgroundPath))
		{
			m_Background.LoadSprite(m_Token.backgroundPath, isAtlas: true, ELImageLoadType.ForceSync);
			m_Background.SetNativeSize();
		}
		if (!string.IsNullOrEmpty(m_Token.iconPath))
		{
			m_Icon.LoadSprite(m_Token.iconPath);
		}
		m_Root.SetUISize(m_Background.rectTransform.sizeDelta.x, m_Background.rectTransform.sizeDelta.y);
	}

	private void OnServerSync(EWorldEvent ev, VarList args)
	{
	}

	public override void RefreshView()
	{
		base.RefreshView();
	}

	public override void CaculateTransform()
	{
		if (m_DataHandler.HudType == GetHudType())
		{
			base.CaculateTransform();
		}
	}

	protected virtual WorldHudDefine.EWorldHudType GetHudType()
	{
		return WorldHudDefine.EWorldHudType.BubbleIcon;
	}
}
