using System.Collections.Generic;
using System.Reflection;
using SoftMasking;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(SoftMask), typeof(Graphic))]
public sealed class LRendererGroupSoftMaskAutoProvider : LRendererGroupSoftMask
{
	private static readonly FieldInfo s_UsePropertyBlockField = typeof(LRendererGroupSoftMask).GetField("m_UsePropertyBlock", BindingFlags.Instance | BindingFlags.NonPublic);

	private static readonly int s_SoftMaskDepth = Shader.PropertyToID("_SoftMask_Depth");

	private static readonly int s_SoftMaskEffect = Shader.PropertyToID("_SoftMask_Effect");

	private static readonly int s_SoftMaskUIST = Shader.PropertyToID("_SoftMask_UIST");

	private static MaterialPropertyBlock s_PropertyBlock;

	private readonly HashSet<LRendererMaskBridge> m_Receivers = new HashSet<LRendererMaskBridge>();

	private static MaterialPropertyBlock PropertyBlock => s_PropertyBlock ?? (s_PropertyBlock = new MaterialPropertyBlock());

	protected override void Awake()
	{
		EnablePropertyBlockMode();
		base.Awake();
	}

	protected override void OnEnable()
	{
		EnablePropertyBlockMode();
		base.OnEnable();
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		foreach (Renderer renderer in Renderers)
		{
			if (!(renderer == null))
			{
				renderer.AZGetPropertyBlock("LRendererGroupSoftMaskAutoProvider", PropertyBlock);
				PropertyBlock.SetFloat(s_SoftMaskDepth, -1f);
				PropertyBlock.SetFloat(s_SoftMaskEffect, 0f);
				PropertyBlock.SetVector(s_SoftMaskUIST, new Vector4(1f, 1f, 0f, 0f));
				renderer.AZSetPropertyBlock("LRendererGroupSoftMaskAutoProvider", PropertyBlock);
			}
		}
	}

	public void RegisterReceiver(LRendererMaskBridge receiver)
	{
		EnablePropertyBlockMode();
		if (!(receiver == null) && m_Receivers.Add(receiver))
		{
			SetRenderersDirty();
		}
	}

	public void UnregisterReceiver(LRendererMaskBridge receiver)
	{
		if (!(receiver == null) && m_Receivers.Remove(receiver))
		{
			SetRenderersDirty();
			if (m_Receivers.Count == 0 && Application.isPlaying)
			{
				Object.Destroy(this);
			}
		}
	}

	public void RefreshRenderers()
	{
		EnablePropertyBlockMode();
		SetRenderersDirty();
	}

	public static void EnsurePropertyBlockMode(LRendererGroupSoftMask provider)
	{
		if (!(provider == null) && !(s_UsePropertyBlockField == null))
		{
			s_UsePropertyBlockField.SetValue(provider, true);
		}
	}

	private void EnablePropertyBlockMode()
	{
		if (s_UsePropertyBlockField == null)
		{
			Debug.LogError("LRendererGroupSoftMaskAutoProvider: m_UsePropertyBlock field was not found.", this);
		}
		else
		{
			EnsurePropertyBlockMode(this);
		}
	}
}
