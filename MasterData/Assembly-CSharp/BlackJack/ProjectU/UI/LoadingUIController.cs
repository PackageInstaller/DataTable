using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class LoadingUIController : UIControllerBase
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_root;

	public virtual void ShowLoadingUI(Action<bool> p1, object p2 = null, object p3 = null)
	{
		m_root.SetActiveSafely(p2: true);
		p1?.Invoke(obj: true);
	}

	public virtual void HideLoadingUI(Action<bool> p1)
	{
		m_root.SetActiveSafely(p2: false);
		p1?.Invoke(obj: true);
	}
}
