using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class BubbleIconRestoration : HudSysView
{
	private RectTransform m_Root;

	private LImage m_Icon;

	private LImage m_Background;

	private WildBuffBuildStore wildBuffBuildStore;

	private ExtendedBubbleIconToken m_Token => (ExtendedBubbleIconToken)m_DataHandler.UserToken;

	public override void OnReset()
	{
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.BubbleIconRestoration, OnServerSync);
		base.OnReset();
		m_Icon = null;
		m_Background = null;
		m_Root = null;
	}

	public override void OnGameObjectLoadDone(GameObject gameObject)
	{
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.BubbleIconRestoration, OnServerSync);
		base.OnGameObjectLoadDone(gameObject);
		m_Icon = gameObject.transform.Find("Icon").GetComponent<LImage>();
		m_Background = gameObject.transform.Find("Background").GetComponent<LImage>();
		m_Root = gameObject.transform.GetComponent<RectTransform>();
		WorldCollectBuildData worldCollectBuildData = StoreManager.GetStore<HomeStore>().WorldCollectModule.OnGetDataByCollectBuildId(m_Token.m_Guid);
		if (worldCollectBuildData != null)
		{
			if (TDBaseTable<TDHomeBuildingCollectionTable, TDHomeBuildingCollection, int>.GetData(worldCollectBuildData.BuildCollectionId) != null)
			{
				if (!string.IsNullOrEmpty(m_Token.backgroundPath))
				{
					m_Background.LoadSprite(m_Token.backgroundPath, isAtlas: true, ELImageLoadType.ForceSync);
					m_Background.SetNativeSize();
				}
				if (!string.IsNullOrEmpty(m_Token.iconRestorationPath))
				{
					m_Icon.LoadSprite(m_Token.iconRestorationPath);
				}
			}
		}
		else
		{
			if (!string.IsNullOrEmpty(m_Token.backgroundPath))
			{
				m_Background.LoadSprite(m_Token.backgroundPath, isAtlas: true, ELImageLoadType.ForceSync);
				m_Background.SetNativeSize();
			}
			if (!string.IsNullOrEmpty(m_Token.iconPath))
			{
				m_Icon.LoadSprite(m_Token.iconPath);
			}
		}
		m_Root.SetUISize(m_Background.rectTransform.sizeDelta.x, m_Background.rectTransform.sizeDelta.y);
	}

	private void OnServerSync(EWorldEvent id, VarList args)
	{
		if (args != null && args.GetInt(0) == m_Token.m_Guid && !string.IsNullOrEmpty(m_Token.iconRestorationPath))
		{
			m_Icon.LoadSprite(m_Token.iconRestorationPath);
		}
	}

	public override void RefreshView()
	{
		base.RefreshView();
	}

	public override void CaculateTransform()
	{
		if (m_DataHandler.HudType == WorldHudDefine.EWorldHudType.BubbleIconRestoration)
		{
			base.CaculateTransform();
		}
	}
}
