using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/Lib/UI/DicingImage")]
[ExecuteInEditMode]
[RequireComponent(typeof(RectTransform), typeof(CanvasRenderer))]
public class DicingImage : MaskableGraphic, ICanvasRaycastFilter
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass35_0
	{
		public VertexHelper vh;

		public Color color32;

		public int index;

		public _003C_003Ec__DisplayClass35_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003COnPopulateMesh_003Eb__0(Rect r, Rect uv)
		{
			vh.AddVert(new Vector3(r.xMin, r.yMin), color32, new Vector2(uv.xMin, uv.yMin));
			vh.AddVert(new Vector3(r.xMin, r.yMax), color32, new Vector2(uv.xMin, uv.yMax));
			vh.AddVert(new Vector3(r.xMax, r.yMax), color32, new Vector2(uv.xMax, uv.yMax));
			vh.AddVert(new Vector3(r.xMax, r.yMin), color32, new Vector2(uv.xMax, uv.yMin));
			vh.AddTriangle(index, index + 1, index + 2);
			vh.AddTriangle(index + 2, index + 3, index);
			index += 4;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass38_0
	{
		public bool isHit;

		public Vector2 localPosition;

		public _003C_003Ec__DisplayClass38_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003CHitTest_003Eb__0(Rect r, Rect uv)
		{
			isHit |= r.Contains(localPosition);
		}
	}

	[SerializeField]
	private DicingTextures dicingData;

	[SerializeField]
	[StringPopupFunction("GetPattenNameList")]
	private string pattern;

	private Dictionary<string, string> patternOption = new Dictionary<string, string>();

	private DicingTextureData patternData;

	[SerializeField]
	private bool skipTransParentCell = true;

	[SerializeField]
	private Rect uvRect = new Rect(0f, 0f, 1f, 1f);

	private Texture m_Texture;

	public DicingTextures DicingData
	{
		get
		{
			return dicingData;
		}
		set
		{
			dicingData = value;
			pattern = "";
			OnChangePattern();
			SetAllDirty();
		}
	}

	private string Pattern
	{
		get
		{
			return pattern;
		}
		set
		{
			if (!DicingData.Exists(value))
			{
				Debug.LogError(value + " is not find in " + DicingData.name);
				return;
			}
			pattern = value;
			OnChangePattern();
			SetAllDirty();
		}
	}

	public string MainPattern { get; private set; }

	public DicingTextureData PatternData => patternData;

	public bool SkipTransParentCell
	{
		get
		{
			return skipTransParentCell;
		}
		set
		{
			skipTransParentCell = value;
		}
	}

	public Rect UvRect
	{
		get
		{
			return uvRect;
		}
		set
		{
			uvRect = value;
			SetAllDirty();
		}
	}

	public override Texture mainTexture
	{
		get
		{
			if (m_Texture == null)
			{
				if (material != null && material.mainTexture != null)
				{
					return material.mainTexture;
				}
				return Graphic.s_WhiteTexture;
			}
			return m_Texture;
		}
	}

	public void ChangePattern(string pattern)
	{
		MainPattern = pattern;
		patternOption.Clear();
		Pattern = pattern;
	}

	public bool TryChangePatternWithOption(string mainPattern, string optionTag, string option)
	{
		MainPattern = mainPattern;
		patternOption.set_Item(optionTag, option);
		string text = MakePatternWithOption();
		if (DicingData.Exists(text))
		{
			Pattern = text;
			return true;
		}
		if (DicingData.Exists(option))
		{
			Pattern = option;
			return true;
		}
		Pattern = MainPattern;
		return false;
	}

	public string MakePatternWithOption()
	{
		string text = MainPattern;
		foreach (KeyValuePair<string, string> item in new SortedDictionary<string, string>(patternOption))
		{
			text += item.Value;
		}
		return text;
	}

	private List<string> GetPattenNameList()
	{
		if (dicingData == null)
		{
			return null;
		}
		return dicingData.GetPattenNameList();
	}

	private void OnChangePattern()
	{
		if (DicingData == null || string.IsNullOrEmpty(pattern))
		{
			m_Texture = Graphic.s_WhiteTexture;
			return;
		}
		patternData = DicingData.GetTextureData(Pattern);
		if (patternData == null)
		{
			Debug.LogError(Pattern + " is not find in " + DicingData.name);
		}
		else
		{
			m_Texture = DicingData.GetTexture(patternData.AtlasName);
		}
	}

	public override void SetNativeSize()
	{
		if (PatternData != null)
		{
			rectTransform.anchorMax = rectTransform.anchorMin;
			rectTransform.sizeDelta = GetNaitiveSize();
		}
	}

	internal List<DicingTextureData.QuadVerts> GetVerts(DicingTextureData patternData)
	{
		return DicingData.GetVerts(patternData);
	}

	private Vector2 GetNaitiveSize()
	{
		return new Vector2(uvRect.width * (float)PatternData.Width, uvRect.height * (float)PatternData.Height);
	}

	protected override void OnPopulateMesh(VertexHelper vh)
	{
		_003C_003Ec__DisplayClass35_0 CS_0024_003C_003E8__locals21 = new _003C_003Ec__DisplayClass35_0();
		CS_0024_003C_003E8__locals21.vh = vh;
		OnChangePattern();
		if (PatternData != null)
		{
			CS_0024_003C_003E8__locals21.color32 = color;
			CS_0024_003C_003E8__locals21.vh.Clear();
			CS_0024_003C_003E8__locals21.index = 0;
			ForeachVertexList((Rect r, Rect uv) =>
			{
				CS_0024_003C_003E8__locals21.vh.AddVert(new Vector3(r.xMin, r.yMin), CS_0024_003C_003E8__locals21.color32, new Vector2(uv.xMin, uv.yMin));
				CS_0024_003C_003E8__locals21.vh.AddVert(new Vector3(r.xMin, r.yMax), CS_0024_003C_003E8__locals21.color32, new Vector2(uv.xMin, uv.yMax));
				CS_0024_003C_003E8__locals21.vh.AddVert(new Vector3(r.xMax, r.yMax), CS_0024_003C_003E8__locals21.color32, new Vector2(uv.xMax, uv.yMax));
				CS_0024_003C_003E8__locals21.vh.AddVert(new Vector3(r.xMax, r.yMin), CS_0024_003C_003E8__locals21.color32, new Vector2(uv.xMax, uv.yMin));
				CS_0024_003C_003E8__locals21.vh.AddTriangle(CS_0024_003C_003E8__locals21.index, CS_0024_003C_003E8__locals21.index + 1, CS_0024_003C_003E8__locals21.index + 2);
				CS_0024_003C_003E8__locals21.vh.AddTriangle(CS_0024_003C_003E8__locals21.index + 2, CS_0024_003C_003E8__locals21.index + 3, CS_0024_003C_003E8__locals21.index);
				CS_0024_003C_003E8__locals21.index += 4;
			});
		}
	}

	protected void ForeachVertexList(Action<Rect, Rect> function)
	{
		Rect pixelAdjustedRect = GetPixelAdjustedRect();
		PatternData.ForeachVertexList(pixelAdjustedRect, uvRect, skipTransParentCell, DicingData, function);
	}

	public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, sp, eventCamera, out var localPoint);
		return HitTest(localPoint);
	}

	public bool HitTest(Vector2 localPosition)
	{
		_003C_003Ec__DisplayClass38_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass38_0();
		CS_0024_003C_003E8__locals6.localPosition = localPosition;
		if (!GetPixelAdjustedRect().Contains(CS_0024_003C_003E8__locals6.localPosition))
		{
			return false;
		}
		if (PatternData == null)
		{
			return false;
		}
		CS_0024_003C_003E8__locals6.isHit = false;
		ForeachVertexList((Rect r, Rect uv) =>
		{
			CS_0024_003C_003E8__locals6.isHit |= r.Contains(CS_0024_003C_003E8__locals6.localPosition);
		});
		return CS_0024_003C_003E8__locals6.isHit;
	}
}
