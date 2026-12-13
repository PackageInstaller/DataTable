using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class LoadingUIController : UIControllerBase
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_root;

	public virtual void ShowLoadingUI(Action<bool> _1, object _1 = null, object _1 = null)
	{
		m_root.SetActiveSafely(_1: true);
		_1?.Invoke(obj: true);
	}

	public virtual void HideLoadingUI(Action<bool> _1)
	{
		m_root.SetActiveSafely(_1: false);
		_1?.Invoke(obj: true);
	}
}
