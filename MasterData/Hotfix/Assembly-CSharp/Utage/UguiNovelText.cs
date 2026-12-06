using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/Lib/UI/UguiNovelText")]
[RequireComponent(typeof(UguiNovelTextGenerator))]
public class UguiNovelText : Text
{
	public static UguiNovelTextSettings s_UguiNovelTextSettings;

	protected UguiNovelTextGenerator textGenerator;

	private readonly UIVertex[] m_TempVerts = new UIVertex[4];

	public int LengthOfView
	{
		get
		{
			return TextGenerator.LengthOfView;
		}
		set
		{
			TextGenerator.LengthOfView = value;
		}
	}

	public UguiNovelTextGenerator TextGenerator
	{
		get
		{
			if (textGenerator == null)
			{
				textGenerator = gameObject.GGIKAPJFCNL<UguiNovelTextGenerator>();
			}
			if (textGenerator.TextSettings == null && s_UguiNovelTextSettings != null && Application.isPlaying)
			{
				textGenerator.TextSettings = s_UguiNovelTextSettings;
			}
			return textGenerator;
		}
	}

	public Vector3 EndPosition => TextGenerator.EndPosition;

	public Vector3 CurrentEndPosition
	{
		get
		{
			TextGenerator.RefreshEndPosition();
			return TextGenerator.EndPosition;
		}
	}

	public override string text
	{
		get
		{
			return m_Text;
		}
		set
		{
			if (UguiNovelTextHelper.NeedU200BBreakPoint() && value != null)
			{
				value = value.Replace(" ", " \u200b");
			}
			if (string.IsNullOrEmpty(value))
			{
				if (!string.IsNullOrEmpty(m_Text))
				{
					m_Text = "";
					SetVerticesDirty();
				}
			}
			else if (m_Text != value)
			{
				m_Text = value;
				SetVerticesDirty();
				SetLayoutDirty();
			}
		}
	}

	public override float preferredHeight => TextGenerator.PreferredHeight;

	public override float preferredWidth => TextGenerator.PreferredWidth;

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		if (font == null)
		{
			return;
		}
		List<UIVertex> list = ListPool<UIVertex>.Get();
		TextGenerator.CreateVertex(list);
		vh.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			int num = i & 3;
			m_TempVerts[num] = list.get_Item(i);
			if (num == 3)
			{
				vh.AddUIVertexQuad(m_TempVerts);
			}
		}
		ListPool<UIVertex>.Release(list);
	}

	protected override void Awake()
	{
		base.Awake();
		m_OnDirtyVertsCallback = (UnityAction)Delegate.Combine(m_OnDirtyVertsCallback, new UnityAction(OnDirtyVerts));
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		Font.textureRebuilt += OnTextureRebuild;
	}

	protected override void OnDisable()
	{
		Font.textureRebuilt -= OnTextureRebuild;
		TextGenerator.ChangeAll();
		base.OnDisable();
	}

	private void OnTextureRebuild(Font font)
	{
		if (!(this == null) && IsActive())
		{
			TextGenerator.OnTextureRebuild(font);
			if (CanvasUpdateRegistry.IsRebuildingGraphics() || CanvasUpdateRegistry.IsRebuildingLayout())
			{
				base.UpdateGeometry();
			}
			else
			{
				SetVerticesDirty();
			}
		}
	}

	public override void SetAllDirty()
	{
		TextGenerator.ChangeAll();
		base.SetAllDirty();
	}

	internal void RemakeVerts()
	{
		TextGenerator.RemakeVerts();
		base.SetVerticesDirty();
	}

	internal void SetVerticesOnlyDirty()
	{
		TextGenerator.ChangeVertsOnly();
		base.SetVerticesDirty();
	}

	public override void SetVerticesDirty()
	{
		TextGenerator.ChangeAll();
		base.SetVerticesDirty();
	}

	private void OnDirtyVerts()
	{
		TextGenerator.OnDirtyVerts();
	}

	public int GetTotalLineHeight(int fontSize)
	{
		return Mathf.CeilToInt((float)fontSize * (lineSpacing + 0.2f));
	}
}
