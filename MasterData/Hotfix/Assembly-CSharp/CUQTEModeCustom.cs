using GameLogic.Helper;
using Naninovel.UI;
using UnityEngine;
using UnityEngine.UI;

public class CUQTEModeCustom : CUQTEPanel
{
	public RawImage blackBg;

	public Transform node_parent;

	private float alpha;

	public bool NeedWait
	{
		get
		{
			if (!Visible)
			{
				return false;
			}
			for (int i = 0; i < node_parent.childCount; i++)
			{
				if (node_parent.GetChild(i).gameObject.activeSelf)
				{
					return true;
				}
			}
			return false;
		}
	}

	protected override void HandleVisibilityChanged(bool visible)
	{
		base.HandleVisibilityChanged(visible);
		if (!visible)
		{
			QTENodeBase[] componentsInChildren = node_parent.GetComponentsInChildren<QTENodeBase>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].OnExit();
			}
			GLMisc.HideAllChild(node_parent);
		}
	}

	public void InitQTE(string type, int posX, int posY, bool showBlackBg)
	{
		if (blackBg.color.a != 0f)
		{
			alpha = blackBg.color.a;
		}
		Color color = blackBg.color;
		color.a = (showBlackBg ? alpha : 0f);
		blackBg.color = color;
		GLMisc.HideAllChild(node_parent);
		Transform transform = node_parent.FindChildOfName(type);
		if (transform == null)
		{
			transform = node_parent.GetChild(0);
		}
		if (transform != null)
		{
			QTENodeBase component = transform.GetComponent<QTENodeBase>();
			if (component != null)
			{
				transform.gameObject.SetActive(value: true);
				component.InitParam(posX, posY);
			}
		}
	}
}
