using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[Serializable]
public class DicingTextureData
{
	public class QuadVerts
	{
		public Vector4 v;

		public Rect uvRect;

		public bool isAllTransparent;

		public QuadVerts()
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
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass18_0
	{
		public Vector2 scale;

		public Rect position;

		public Action<Rect, Rect> function;

		public _003C_003Ec__DisplayClass18_0()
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

		internal void _003CForeachVertexList_003Eb__0(Rect r1, Rect r2)
		{
			r1.xMin *= scale.x;
			r1.xMax *= scale.x;
			r1.x += position.x;
			r1.yMin *= scale.y;
			r1.yMax *= scale.y;
			r1.y += position.y;
			function(r1, r2);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass19_0
	{
		public float scaleX;

		public Rect rect;

		public DicingTextureData _003C_003E4__this;

		public float fipOffsetX;

		public float scaleY;

		public float offsetY;

		public float fipOffsetY;

		public Action<Rect, Rect> function;

		public _003C_003Ec__DisplayClass19_0()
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
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass19_1
	{
		public float offsetX;

		public _003C_003Ec__DisplayClass19_0 CS_0024_003C_003E8__locals1;

		public Action<Rect, Rect> _003C_003E9__0;

		public _003C_003Ec__DisplayClass19_1()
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

		internal void _003CForeachVertexList_003Eb__0(Rect r1, Rect r2)
		{
			r1.xMin *= CS_0024_003C_003E8__locals1.scaleX;
			r1.xMax *= CS_0024_003C_003E8__locals1.scaleX;
			r1.x += (offsetX - CS_0024_003C_003E8__locals1.rect.xMin) * CS_0024_003C_003E8__locals1.scaleX * (float)CS_0024_003C_003E8__locals1._003C_003E4__this.Width + CS_0024_003C_003E8__locals1.fipOffsetX;
			r1.yMin *= CS_0024_003C_003E8__locals1.scaleY;
			r1.yMax *= CS_0024_003C_003E8__locals1.scaleY;
			r1.y += (CS_0024_003C_003E8__locals1.offsetY - CS_0024_003C_003E8__locals1.rect.yMin) * CS_0024_003C_003E8__locals1.scaleY * (float)CS_0024_003C_003E8__locals1._003C_003E4__this.Height + CS_0024_003C_003E8__locals1.fipOffsetY;
			CS_0024_003C_003E8__locals1.function(r1, r2);
		}
	}

	[SerializeField]
	private string name = "";

	[SerializeField]
	private string atlasName = "";

	[SerializeField]
	private int width;

	[SerializeField]
	private int height;

	[SerializeField]
	private List<int> cellIndexList = new List<int>();

	[SerializeField]
	private int transparentIndex;

	[NonSerialized]
	private List<QuadVerts> verts;

	public string Name => name;

	public string AtlasName => atlasName;

	public int Width => width;

	public int Height => height;

	internal List<QuadVerts> GetVerts(DicingTextures textures)
	{
		if (verts == null)
		{
			InitVerts(textures);
		}
		return verts;
	}

	private void InitVerts(DicingTextures atlas)
	{
		if (atlas == null)
		{
			return;
		}
		verts = new List<QuadVerts>();
		int cellSize = atlas.CellSize;
		int num = cellSize - atlas.Padding * 2;
		int num2 = Mathf.CeilToInt(1f * (float)Width / (float)num);
		int num3 = Mathf.CeilToInt(1f * (float)Height / (float)num);
		int num4 = atlas.GetTexture(AtlasName).width;
		int num5 = atlas.GetTexture(AtlasName).height;
		int num6 = Mathf.CeilToInt(1f * (float)num4 / (float)cellSize);
		int num7 = 0;
		for (int i = 0; i < num3; i++)
		{
			float num8 = i * num;
			float num9 = Mathf.Min(num8 + (float)num, Height);
			for (int j = 0; j < num2; j++)
			{
				QuadVerts quadVerts = new QuadVerts();
				float num10 = j * num;
				float num11 = Mathf.Min(num10 + (float)num, Width);
				quadVerts.v = new Vector4(num10, num8, num11, num9);
				int num12 = cellIndexList.get_Item(num7);
				quadVerts.isAllTransparent = num12 == transparentIndex;
				float num13 = num12 % num6 * cellSize;
				float num14 = num12 / num6 * cellSize;
				float x = 1f * (num13 + (float)atlas.Padding) / (float)num4;
				float y = 1f * (num14 + (float)atlas.Padding) / (float)num5;
				float num15 = 1f * (num11 - num10) / (float)num4;
				float num16 = 1f * (num9 - num8) / (float)num5;
				quadVerts.uvRect = new Rect(x, y, num15, num16);
				verts.Add(quadVerts);
				num7++;
			}
		}
	}

	public void ForeachVertexList(Rect position, Rect uvRect, bool skipTransParentCell, DicingTextures textures, Action<Rect, Rect> function)
	{
		_003C_003Ec__DisplayClass18_0 CS_0024_003C_003E8__locals12 = new _003C_003Ec__DisplayClass18_0();
		CS_0024_003C_003E8__locals12.position = position;
		CS_0024_003C_003E8__locals12.function = function;
		CS_0024_003C_003E8__locals12.scale = new Vector2(CS_0024_003C_003E8__locals12.position.width / (float)Width, CS_0024_003C_003E8__locals12.position.height / (float)Height);
		ForeachVertexList(uvRect, skipTransParentCell, textures, (Rect r1, Rect r2) =>
		{
			r1.xMin *= CS_0024_003C_003E8__locals12.scale.x;
			r1.xMax *= CS_0024_003C_003E8__locals12.scale.x;
			r1.x += CS_0024_003C_003E8__locals12.position.x;
			r1.yMin *= CS_0024_003C_003E8__locals12.scale.y;
			r1.yMax *= CS_0024_003C_003E8__locals12.scale.y;
			r1.y += CS_0024_003C_003E8__locals12.position.y;
			CS_0024_003C_003E8__locals12.function(r1, r2);
		});
	}

	public void ForeachVertexList(Rect uvRect, bool skipTransParentCell, DicingTextures textures, Action<Rect, Rect> function)
	{
		_003C_003Ec__DisplayClass19_0 obj = new _003C_003Ec__DisplayClass19_0();
		obj._003C_003E4__this = this;
		obj.function = function;
		if (uvRect.width == 0f || uvRect.height == 0f)
		{
			return;
		}
		if (uvRect.xMin < 0f)
		{
			uvRect.x += Mathf.CeilToInt(0f - uvRect.xMin);
		}
		if (uvRect.yMin < 0f)
		{
			uvRect.y += Mathf.CeilToInt(0f - uvRect.yMin);
		}
		bool flag = false;
		if (uvRect.width < 0f)
		{
			uvRect.width *= -1f;
			flag = true;
		}
		bool flag2 = false;
		if (uvRect.height < 0f)
		{
			uvRect.height *= -1f;
			flag2 = true;
		}
		obj.scaleX = 1f / uvRect.width;
		obj.fipOffsetX = 0f;
		if (flag)
		{
			obj.scaleX *= -1f;
			obj.fipOffsetX = Width;
		}
		obj.scaleY = 1f / uvRect.height;
		obj.fipOffsetY = 0f;
		if (flag2)
		{
			obj.scaleY *= -1f;
			obj.fipOffsetY = Height;
		}
		float num = uvRect.yMin % 1f;
		float num2 = uvRect.yMax % 1f;
		if (num2 == 0f)
		{
			num2 = 1f;
		}
		obj.offsetY = 0f;
		bool flag3 = true;
		bool flag4 = false;
		obj.rect = default;
		do
		{
			_003C_003Ec__DisplayClass19_1 CS_0024_003C_003E8__locals31 = new _003C_003Ec__DisplayClass19_1();
			CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1 = obj;
			CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.rect.yMin = (flag3 ? num : 0f);
			float num3 = CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.offsetY + 1f - CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.rect.yMin;
			flag4 = num3 >= uvRect.height || Mathf.Approximately(num3, uvRect.height);
			CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.rect.yMax = (flag4 ? num2 : 1f);
			float num4 = uvRect.xMin % 1f;
			float num5 = uvRect.xMax % 1f;
			if (num5 == 0f)
			{
				num5 = 1f;
			}
			CS_0024_003C_003E8__locals31.offsetX = 0f;
			bool flag5 = true;
			bool flag6 = false;
			do
			{
				CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.rect.xMin = (flag5 ? num4 : 0f);
				float num6 = CS_0024_003C_003E8__locals31.offsetX + 1f - CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.rect.xMin;
				flag6 = num6 >= uvRect.width || Mathf.Approximately(num6, uvRect.width);
				CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.rect.xMax = (flag6 ? num5 : 1f);
				ForeachVertexListSub(CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.rect, skipTransParentCell, textures, (Rect r1, Rect r2) =>
				{
					r1.xMin *= CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.scaleX;
					r1.xMax *= CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.scaleX;
					r1.x += (CS_0024_003C_003E8__locals31.offsetX - CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.rect.xMin) * CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.scaleX * (float)CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1._003C_003E4__this.Width + CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.fipOffsetX;
					r1.yMin *= CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.scaleY;
					r1.yMax *= CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.scaleY;
					r1.y += (CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.offsetY - CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.rect.yMin) * CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.scaleY * (float)CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1._003C_003E4__this.Height + CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.fipOffsetY;
					CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.function(r1, r2);
				});
				CS_0024_003C_003E8__locals31.offsetX += CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.rect.width;
				flag5 = false;
			}
			while (!flag6);
			CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.offsetY = CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.offsetY + CS_0024_003C_003E8__locals31.CS_0024_003C_003E8__locals1.rect.height;
			flag3 = false;
		}
		while (!flag4);
	}

	private void ForeachVertexListSub(Rect uvRect, bool skipTransParentCell, DicingTextures textures, Action<Rect, Rect> function)
	{
		Texture2D texture = textures.GetTexture(AtlasName);
		float num = texture.width;
		float num2 = texture.height;
		List<QuadVerts> list = GetVerts(textures);
		Rect rect = new Rect(uvRect.x * (float)Width, uvRect.y * (float)Height, uvRect.width * (float)Width, uvRect.height * (float)Height);
		for (int i = 0; i < list.Count; i++)
		{
			QuadVerts quadVerts = list.get_Item(i);
			if (skipTransParentCell && quadVerts.isAllTransparent)
			{
				continue;
			}
			float x = quadVerts.v.x;
			float num3 = quadVerts.v.z;
			float y = quadVerts.v.y;
			float num4 = quadVerts.v.w;
			Rect uvRect2 = quadVerts.uvRect;
			if (!(x > rect.xMax) && !(y > rect.yMax) && !(num3 < rect.x) && !(num4 < rect.y))
			{
				if (x < rect.x)
				{
					uvRect2.xMin += (rect.x - x) / num;
					x = rect.x;
				}
				if (num3 > rect.xMax)
				{
					uvRect2.xMax += (rect.xMax - num3) / num;
					num3 = rect.xMax;
				}
				if (y < rect.y)
				{
					uvRect2.yMin += (rect.y - y) / num2;
					y = rect.y;
				}
				if (num4 > rect.yMax)
				{
					uvRect2.yMax += (rect.yMax - num4) / num2;
					num4 = rect.yMax;
				}
				function(new Rect(x, y, num3 - x, num4 - y), uvRect2);
			}
		}
	}
}
