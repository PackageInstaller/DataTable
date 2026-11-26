using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.UI;

[ExecuteAlways]
public class LRendererGroupController : MonoBehaviour, ILRendererGroup
{
	public enum ValueBlendMode
	{
		Multiply,
		Override
	}

	[SerializeField]
	private bool m_Controllable;

	[SerializeField]
	private ValueBlendMode m_ValuesBlendMode;

	[Range(0f, 1f)]
	[SerializeField]
	private float m_AlphaValue = 1f;

	[NonSerialized]
	private float m_BridgedCanvasAlpha = 1f;

	private HashSet<ILRendererGroup> m_RendererGroups = new HashSet<ILRendererGroup>();

	public bool Controllable
	{
		get
		{
			return m_Controllable;
		}
		set
		{
			if (m_Controllable != value)
			{
				m_Controllable = value;
				RebindParent();
			}
		}
	}

	public LRendererGroupController Controller { get; private set; }

	public bool BeingControlled => Controller != null;

	public ValueBlendMode ValuesBlendMode
	{
		get
		{
			return m_ValuesBlendMode;
		}
		set
		{
			m_ValuesBlendMode = value;
			TryApplyValues();
		}
	}

	public float bridgedCanvasAlpha
	{
		get
		{
			return m_BridgedCanvasAlpha;
		}
		set
		{
			value = Mathf.Clamp01(value);
			if (!Mathf.Approximately(m_BridgedCanvasAlpha, value))
			{
				m_BridgedCanvasAlpha = value;
				ApplyValuesToLocalGroups();
			}
		}
	}

	public float controlValue
	{
		get
		{
			if (BeingControlled)
			{
				if (ValuesBlendMode == ValueBlendMode.Multiply)
				{
					return m_AlphaValue * Controller.controlValue;
				}
				return Controller.controlValue;
			}
			return m_AlphaValue;
		}
	}

	public float alphaValue
	{
		get
		{
			return m_BridgedCanvasAlpha * controlValue;
		}
		set
		{
			if (!Mathf.Approximately(m_AlphaValue, value))
			{
				m_AlphaValue = value;
				TryApplyValues();
			}
		}
	}

	private void Awake()
	{
	}

	private void OnEnable()
	{
		TryApplyValues();
	}

	private void OnDisable()
	{
		if ((bool)Controller)
		{
			Controller.RemoveRendererGroup(this);
			Controller = null;
		}
		ResetValues();
	}

	private void OnDidApplyAnimationProperties()
	{
		TryApplyValues();
	}

	private void OnTransformParentChanged()
	{
		if (isActiveAndEnabled)
		{
			RebindParent();
		}
	}

	public void RebindParent()
	{
		Transform parent = transform.parent;
		LRendererGroupController lRendererGroupController = null;
		if (isActiveAndEnabled && parent != null)
		{
			lRendererGroupController = parent.GetComponentInParent<LRendererGroupController>();
			if (lRendererGroupController != null && !m_Controllable && !ShouldInheritFromFold(lRendererGroupController, parent))
			{
				lRendererGroupController = null;
			}
		}
		if (!(Controller == lRendererGroupController))
		{
			if ((bool)Controller)
			{
				Controller.RemoveRendererGroup(this);
				Controller = null;
			}
			Controller = lRendererGroupController;
			if ((bool)Controller)
			{
				Controller.AddRendererGroup(this);
			}
			ApplyValues();
		}
	}

	private void CheckParentController()
	{
		if (Controller != null)
		{
			return;
		}
		Transform parent = transform.parent;
		if (!(parent == null))
		{
			LRendererGroupController componentInParent = parent.GetComponentInParent<LRendererGroupController>();
			if (!(componentInParent == null) && (m_Controllable || ShouldInheritFromFold(componentInParent, parent)))
			{
				Controller = componentInParent;
				Controller.AddRendererGroup(this);
			}
		}
	}

	private static bool ShouldInheritFromFold(LRendererGroupController parentController, Transform parent)
	{
		if (parentController.TryGetComponent<LScrollFoldCell>(out var _))
		{
			return true;
		}
		return parent.GetComponentInParent<LScrollFoldCell>() != null;
	}

	public void AddRendererGroup(ILRendererGroup rendererGroup)
	{
		if (rendererGroup != null)
		{
			m_RendererGroups.Add(rendererGroup);
			ApplyValuesToGroup(rendererGroup);
		}
	}

	public void RemoveRendererGroup(ILRendererGroup rendererGroup)
	{
		if (rendererGroup != null)
		{
			m_RendererGroups.Remove(rendererGroup);
		}
	}

	private void TryApplyValues()
	{
		CheckParentController();
		ApplyValues();
	}

	public void ApplyValues()
	{
		foreach (ILRendererGroup rendererGroup in m_RendererGroups)
		{
			ApplyValuesToGroup(rendererGroup);
		}
	}

	private void ApplyValuesToLocalGroups()
	{
		foreach (ILRendererGroup rendererGroup in m_RendererGroups)
		{
			if (rendererGroup != null && !(rendererGroup is LRendererGroupController))
			{
				rendererGroup.ApplyValues();
			}
		}
	}

	private void ApplyValuesToGroup(ILRendererGroup group)
	{
		group?.ApplyValues();
	}

	private void ResetValuesToGroup(ILRendererGroup group)
	{
		group?.ResetValues();
	}

	public void ResetValues()
	{
		foreach (ILRendererGroup rendererGroup in m_RendererGroups)
		{
			ResetValuesToGroup(rendererGroup);
		}
	}
}
