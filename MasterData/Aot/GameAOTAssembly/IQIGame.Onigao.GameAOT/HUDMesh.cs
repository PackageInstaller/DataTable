using System;
using UnityEngine;

namespace IQIGame.Onigao.GameAOT;

public class HUDMesh
{
	public Mesh m_Mesh;

	public Material m_mat;

	public BetterList<Vector3> mVerts = new BetterList<Vector3>();

	public BetterList<Vector2> mOffset = new BetterList<Vector2>();

	public BetterList<Vector2> mUvs = new BetterList<Vector2>();

	public BetterList<Color32> mCols = new BetterList<Color32>();

	public BetterList<int> mIndices = new BetterList<int>();

	public float m_Scale = 1f;

	private int m_nOldSpriteNumb;

	private Texture tex;

	private BetterList<HUDVertex> m_SpriteVertex = new BetterList<HUDVertex>();

	private bool mDirty;

	private bool mHaveNullVertex;

	public static float s_fCameraScaleX = 1f;

	public static float s_fCameraScaleY = 1f;

	public static float s_fNumberScale = 1f;

	public static Func<string, Shader> shaderLoad;

	public Texture Texture => tex;

	public int SpriteNumb => m_SpriteVertex.size;

	public int OldSpriteNumb => m_nOldSpriteNumb;

	public void SetTexture(Texture tex)
	{
		this.tex = tex;
		if (m_mat == null)
		{
			if (shaderLoad == null)
			{
				return;
			}
			Shader shader = shaderLoad("HUD/HUDSprite");
			if (shader == null)
			{
				Debug.LogError("[HUDMesh] shader load failed: HUD/HUDSprite");
				return;
			}
			m_mat = new Material(shader);
		}
		m_mat.SetTexture("_MainTex", tex);
	}

	private float GetReserveY()
	{
		if (Application.platform == RuntimePlatform.IPhonePlayer)
		{
			return -1f;
		}
		return 1f;
	}

	public void Release()
	{
		CleanAllVertex();
		if (m_Mesh != null)
		{
			UnityEngine.Object.Destroy(m_Mesh);
			m_Mesh = null;
		}
		if (m_mat != null)
		{
			UnityEngine.Object.Destroy(m_mat);
			m_mat = null;
		}
	}

	public void CleanAllVertex()
	{
		mDirty = true;
		mHaveNullVertex = false;
		m_SpriteVertex.Clear();
		tex = null;
		if (m_mat != null)
		{
			m_mat.SetTexture("_MainTex", null);
		}
	}

	public void FastClearVertex()
	{
		mDirty = true;
		mHaveNullVertex = false;
		m_SpriteVertex.Clear();
	}

	public void PushHUDVertex(HUDVertex v)
	{
		mDirty = true;
		v.m_hudVertexIndex = m_SpriteVertex.size;
		m_SpriteVertex.Add(v);
	}

	public void EraseHUDVertex(HUDVertex v)
	{
		int hudVertexIndex = v.m_hudVertexIndex;
		if (hudVertexIndex >= 0 && hudVertexIndex < m_SpriteVertex.size && m_SpriteVertex[hudVertexIndex] != null && v.ID == m_SpriteVertex[hudVertexIndex].ID)
		{
			mDirty = true;
			mHaveNullVertex = true;
			m_SpriteVertex[hudVertexIndex] = null;
			return;
		}
		for (int num = m_SpriteVertex.size - 1; num >= 0; num--)
		{
			if (m_SpriteVertex[num] != null && m_SpriteVertex[num].ID == v.ID)
			{
				mDirty = true;
				mHaveNullVertex = true;
				m_SpriteVertex[num] = null;
				break;
			}
		}
	}

	public void VertexDirty()
	{
		mDirty = true;
	}

	public bool IsDirty()
	{
		return mDirty;
	}

	public void UpdateLogic()
	{
		if (mDirty)
		{
			mDirty = false;
			if (mHaveNullVertex)
			{
				mHaveNullVertex = false;
				m_SpriteVertex.ClearNullItem();
			}
			UpdateMesh();
			m_nOldSpriteNumb = m_SpriteVertex.size;
		}
	}

	private void FillVertex()
	{
		PrepareWrite(m_SpriteVertex.size * 4);
		Vector2 zero = Vector2.zero;
		float num = 1f;
		float num2 = 1f;
		float num3 = s_fCameraScaleX;
		float num4 = s_fCameraScaleY;
		int i = 0;
		for (int size = m_SpriteVertex.size; i < size; i++)
		{
			HUDVertex hUDVertex = m_SpriteVertex[i];
			hUDVertex.m_hudVertexIndex = i;
			mVerts.Add(hUDVertex.WorldPos);
			mVerts.Add(hUDVertex.WorldPos);
			mVerts.Add(hUDVertex.WorldPos);
			mVerts.Add(hUDVertex.WorldPos);
			num = num3 * hUDVertex.Scale;
			num2 = num4 * hUDVertex.Scale;
			zero = hUDVertex.vecRU;
			zero += hUDVertex.Offset;
			zero.x *= num;
			zero.y *= num2;
			zero += hUDVertex.Move;
			mOffset.Add(zero);
			zero = hUDVertex.vecRD;
			zero += hUDVertex.Offset;
			zero.x *= num;
			zero.y *= num2;
			zero += hUDVertex.Move;
			mOffset.Add(zero);
			zero = hUDVertex.vecLD;
			zero += hUDVertex.Offset;
			zero.x *= num;
			zero.y *= num2;
			zero += hUDVertex.Move;
			mOffset.Add(zero);
			zero = hUDVertex.vecLU;
			zero += hUDVertex.Offset;
			zero.x *= num;
			zero.y *= num2;
			zero += hUDVertex.Move;
			mOffset.Add(zero);
			mUvs.Add(hUDVertex.uvRU);
			mUvs.Add(hUDVertex.uvRD);
			mUvs.Add(hUDVertex.uvLD);
			mUvs.Add(hUDVertex.uvLU);
			mCols.Add(hUDVertex.clrRD);
			mCols.Add(hUDVertex.clrRU);
			mCols.Add(hUDVertex.clrLU);
			mCols.Add(hUDVertex.clrLD);
		}
	}

	private void PrepareWrite(int nVertexNumb)
	{
		mVerts.CleanPreWrite(nVertexNumb);
		mOffset.CleanPreWrite(nVertexNumb);
		mUvs.CleanPreWrite(nVertexNumb);
		mCols.CleanPreWrite(nVertexNumb);
	}

	private void UpdateMesh()
	{
		int size = mVerts.size;
		FillVertex();
		int num = mVerts.size - 1;
		int num2 = mVerts.buffer.Length;
		int size2 = mVerts.size;
		if (num >= 0)
		{
			Vector3[] buffer = mVerts.buffer;
			Vector2[] buffer2 = mUvs.buffer;
			Vector2[] buffer3 = mOffset.buffer;
			Color32[] buffer4 = mCols.buffer;
			int i = mVerts.size;
			for (int num3 = mVerts.buffer.Length; i < num3; i++)
			{
				buffer[i] = buffer[num];
				buffer2[i] = buffer2[num];
				buffer3[i] = buffer3[num];
				buffer4[i] = buffer4[num];
			}
		}
		mVerts.size = num2;
		mUvs.size = num2;
		mCols.size = num2;
		mOffset.size = num2;
		bool flag = size != num2;
		if (flag)
		{
			AdjustIndexs(size2);
		}
		if (m_Mesh == null)
		{
			m_Mesh = new Mesh();
			m_Mesh.hideFlags = HideFlags.DontSave;
			m_Mesh.name = "hud_mesh";
			m_Mesh.MarkDynamic();
		}
		else if (flag || m_Mesh.vertexCount != mVerts.size)
		{
			m_Mesh.Clear();
		}
		if (m_Mesh != null)
		{
			m_Mesh.vertices = mVerts.buffer;
			m_Mesh.uv = mUvs.buffer;
			m_Mesh.uv2 = mOffset.buffer;
			m_Mesh.colors32 = mCols.buffer;
			m_Mesh.triangles = mIndices.buffer;
		}
	}

	private void AdjustIndexs(int nVertexCount)
	{
		_ = mIndices.size;
		_ = mVerts.size / 4;
		mIndices.CleanPreWrite(nVertexCount / 4 * 6);
		int num = mIndices.buffer.Length;
		int[] buffer = mIndices.buffer;
		int num2 = 0;
		for (int i = 0; i < nVertexCount; i += 4)
		{
			buffer[num2++] = i;
			buffer[num2++] = i + 1;
			buffer[num2++] = i + 2;
			buffer[num2++] = i + 2;
			buffer[num2++] = i + 3;
			buffer[num2++] = i;
		}
		int num3 = nVertexCount - 1;
		while (num2 < num)
		{
			buffer[num2++] = num3;
			buffer[num2++] = num3;
			buffer[num2++] = num3;
			buffer[num2++] = num3;
			buffer[num2++] = num3;
			buffer[num2++] = num3;
		}
		mIndices.size = num2;
	}
}
