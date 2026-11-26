using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Live2D.Cubism.Rendering;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageNetCommonTip")]
public class PageNetCommonTip : PageCommonTip
{
	private const string LayerName_UIPersistent = "UI_PersistentLayer";

	private bool m_uiActionEnabled;

	public override void OnPreOpen()
	{
		LBlurBackground component = bind.GetComponent<LBlurBackground>(Const.blurbackground);
		if (component != null)
		{
			component.enabled = true;
		}
		base.OnPreOpen();
		SetWorldHidden(hidden: true);
	}

	public override void OnShow()
	{
		base.OnShow();
		SetWorldHidden(hidden: true);
	}

	public override void OnHide()
	{
		SetWorldHidden(hidden: false);
		base.OnHide();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		int layer = LayerMask.NameToLayer("UI_PersistentLayer");
		SetLayer(gameObject, layer, isAllCanvas: true);
		m_uiActionEnabled = InputManager.GetUIActionEnabled();
		if (!m_uiActionEnabled)
		{
			InputManager.SetUIActionEnabled(v: true);
		}
	}

	public override void OnClose()
	{
		SetWorldHidden(hidden: false);
		base.OnClose();
		if (!m_uiActionEnabled)
		{
			InputManager.SetUIActionEnabled(m_uiActionEnabled);
		}
	}

	private void SetWorldHidden(bool hidden)
	{
		UISceneManager.SetSceneVisibleTag(hidden, name);
		UISceneManager.SetSceneVisible();
	}

	private void SetLayer(GameObject go, int layer, bool isAllCanvas = false)
	{
		if (isAllCanvas)
		{
			Canvas[] componentsInChildren = go.GetComponentsInChildren<Canvas>(includeInactive: true);
			CubismRenderer[] componentsInChildren2 = go.GetComponentsInChildren<CubismRenderer>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].gameObject.layer = layer;
			}
			for (int j = 0; j < componentsInChildren2.Length; j++)
			{
				componentsInChildren2[j].gameObject.layer = layer;
			}
		}
		else
		{
			go.layer = layer;
		}
	}
}
