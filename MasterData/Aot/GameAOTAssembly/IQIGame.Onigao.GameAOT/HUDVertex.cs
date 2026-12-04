using UnityEngine;
using UnityEngine.Sprites;

namespace IQIGame.Onigao.GameAOT;

public class HUDVertex
{
	public Vector2 vecRU;

	public Vector2 vecRD;

	public Vector2 vecLD;

	public Vector2 vecLU;

	public Vector2 uvRD;

	public Vector2 uvRU;

	public Vector2 uvLU;

	public Vector2 uvLD;

	public Color32 clrRD;

	public Color32 clrRU;

	public Color32 clrLU;

	public Color32 clrLD;

	internal Color32 baseColor;

	public Vector3 WorldPos;

	public Vector2 Offset;

	public Vector2 Move;

	public float Scale;

	public Sprite NumSprite;

	public char ch;

	public short width;

	public short height;

	public HUDMesh hudMesh;

	public int m_hudVertexIndex;

	private static readonly bool m_UVStartsAtTop = SystemInfo.graphicsUVStartsAtTop;

	private HUDVertex m_pNext;

	private int m_nID;

	private static HUDVertex s_InvalidList;

	private static int s_nInvalidCount = 0;

	private static int s_nVertexID = 0;

	public int ID => m_nID;

	public static Rect ConvertToTexCoords(Rect rect, int width, int height)
	{
		Rect result = rect;
		if ((float)width != 0f && (float)height != 0f)
		{
			result.xMin = rect.xMin / (float)width;
			result.xMax = rect.xMax / (float)width;
			result.yMin = 1f - rect.yMax / (float)height;
			result.yMax = 1f - rect.yMin / (float)height;
		}
		return result;
	}

	public static Vector4 GetOuterUV(Sprite sp)
	{
		Rect textureRect = sp.textureRect;
		int num = sp.texture.width;
		int num2 = sp.texture.height;
		float x = textureRect.xMin / (float)num;
		float z = textureRect.xMax / (float)num;
		float w;
		float y;
		if (m_UVStartsAtTop)
		{
			w = textureRect.yMax / (float)num2;
			y = textureRect.yMin / (float)num2;
		}
		else
		{
			y = textureRect.yMax / (float)num2;
			w = textureRect.yMin / (float)num2;
		}
		return new Vector4(x, y, z, w);
	}

	public void InitSprite(Color color, int nWidth = 0, int nHeight = 0)
	{
		ch = '\0';
		if (!(NumSprite == null))
		{
			Rect textureRect = NumSprite.textureRect;
			width = ((nWidth <= 0) ? ((short)(textureRect.width + 0.5f)) : ((short)nWidth));
			height = ((nHeight <= 0) ? ((short)(textureRect.height + 0.5f)) : ((short)nHeight));
			Scale = 1f;
			Vector4 outerUV = DataUtility.GetOuterUV(NumSprite);
			float newX = 0f;
			float newY = 0f;
			float newX2 = textureRect.width;
			float newY2 = textureRect.height;
			vecRU.Set(newX2, newY);
			vecRD.Set(newX2, newY2);
			vecLD.Set(newX, newY2);
			vecLU.Set(newX, newY);
			uvRU.Set(outerUV.z, outerUV.y);
			uvRD.Set(outerUV.z, outerUV.w);
			uvLD.Set(outerUV.x, outerUV.w);
			uvLU.Set(outerUV.x, outerUV.y);
			baseColor = color;
			clrLD = (clrLU = (clrRD = (clrRU = baseColor)));
		}
	}

	public void SlicedFill(int nWidth, int nHeight, float fOffsetX, float fOffsetY, float uvL, float uvT, float uvR, float uvB)
	{
		ch = '\0';
		Scale = 1f;
		float newX = fOffsetX + (float)nWidth;
		float newY = fOffsetY + (float)nHeight;
		vecRU.Set(newX, fOffsetY);
		vecRD.Set(newX, newY);
		vecLD.Set(fOffsetX, newY);
		vecLU.Set(fOffsetX, fOffsetY);
		uvRU.Set(uvR, uvT);
		uvRD.Set(uvR, uvB);
		uvLD.Set(uvL, uvB);
		uvLU.Set(uvL, uvT);
		baseColor = Color.white;
		clrLD = (clrLU = (clrRD = (clrRU = baseColor)));
		if (hudMesh != null)
		{
			hudMesh.VertexDirty();
		}
	}

	public static HUDVertex QueryVertex()
	{
		HUDVertex hUDVertex = s_InvalidList;
		if (hUDVertex != null)
		{
			s_InvalidList = hUDVertex.m_pNext;
			s_nInvalidCount--;
			hUDVertex.m_pNext = null;
		}
		if (hUDVertex == null)
		{
			hUDVertex = new HUDVertex();
			hUDVertex.m_nID = ++s_nVertexID;
		}
		return hUDVertex;
	}

	public static void ReleaseVertex(HUDVertex p)
	{
		if (p != null)
		{
			p.m_pNext = s_InvalidList;
			s_InvalidList = p;
			s_nInvalidCount++;
		}
	}
}
