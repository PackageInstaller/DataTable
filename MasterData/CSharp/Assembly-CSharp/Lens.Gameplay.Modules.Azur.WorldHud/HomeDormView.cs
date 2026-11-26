using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class HomeDormView : HudViewHandler
{
	protected HudHomeDormComponent hudComp;

	public WorldHudDefine.IUserTokenData userToken => m_DataHandler.UserToken;

	public override void OnReset()
	{
		base.OnReset();
		hudComp?.Reset2Cache();
		hudComp = null;
	}

	public override void OnGameObjectLoadDone(GameObject gameObject)
	{
		GameObject defaultRoot = AzurWorld.HUDMgr.GetDefaultRoot();
		if (defaultRoot != null)
		{
			gameObject.transform.SetParent(defaultRoot.transform);
			gameObject.transform.SetScale(1f, 1f, 1f);
		}
		base.OnGameObjectLoadDone(gameObject);
		hudComp = gameObject.GetComponentInChildren<HudHomeDormComponent>();
		hudComp?.Init(this);
	}

	public override void RefreshView()
	{
		base.RefreshView();
		hudComp?.Refresh();
	}

	public void SetVisible(bool visible, WorldHudDefine.EHudHideReason resson = WorldHudDefine.EHudHideReason.Common)
	{
		m_DataHandler.SetVisible(visible, resson);
	}

	protected override void SetActive(bool active)
	{
		base.SetActive(active);
		if (hudComp != null)
		{
			hudComp.gameObject.SetActive(active);
		}
	}

	public override void CaculateTransform()
	{
		if (!(m_gameObject == null))
		{
			if (m_DataHandler.AttachedInfo.Target != null)
			{
				m_gameObject.transform.position = m_DataHandler.AttachedInfo.Target.position + m_DataHandler.AttachedInfo.PosOffset;
				m_gameObject.transform.rotation = m_DataHandler.AttachedInfo.RotOffset * m_DataHandler.AttachedInfo.Target.rotation;
			}
			else
			{
				m_gameObject.transform.position = m_DataHandler.AttachedInfo.PosOffset;
				m_gameObject.transform.rotation = m_DataHandler.AttachedInfo.RotOffset;
			}
		}
	}

	public void UpdateAlpha(float alphaValue)
	{
		if (!(hudComp == null) && !(hudComp.m_canvasGroup == null))
		{
			hudComp.UpdateCanvasGroupAlpha(alphaValue);
		}
	}
}
