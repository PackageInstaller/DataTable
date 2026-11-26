using Lens.Gameplay.Modules.Azur.WorldHud;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudSubBaseComponent : MonoBehaviour
{
	protected HudSysView m_View;

	public bool cacheFlag { get; set; }

	protected WorldHudDefine.IUserTokenData m_UserToken => m_View.userToken;

	public virtual void Reset2Cache()
	{
		m_View = null;
	}

	public virtual void Init(HudSysView view)
	{
		m_View = view;
	}

	public virtual void Refresh()
	{
	}

	public virtual bool UpdateOffscreenState()
	{
		return false;
	}

	public virtual void OnAttachToParent(GameObject parentObj)
	{
	}
}
