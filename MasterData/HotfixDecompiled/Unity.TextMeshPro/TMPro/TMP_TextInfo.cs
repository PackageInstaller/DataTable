namespace TMPro
{
	[Serializable]
	public class TMP_TextInfo
	{
		internal static Vector2 k_InfinityVectorPositive = new Vector2(32767f, 32767f);

		internal static Vector2 k_InfinityVectorNegative = new Vector2(-32767f, -32767f);

		public TMP_Text textComponent;

		public int characterCount;

		public int spriteCount;

		public int spaceCount;

		public int wordCount;

		public int linkCount;

		public int lineCount;

		public int pageCount;

		public int materialCount;

		public TMP_CharacterInfo[] characterInfo;

		public TMP_WordInfo[] wordInfo;

		public TMP_LinkInfo[] linkInfo;

		public TMP_LineInfo[] lineInfo;

		public TMP_PageInfo[] pageInfo;

		public TMP_MeshInfo[] meshInfo;

		private TMP_MeshInfo[] m_CachedMeshInfo;

		public TMP_TextInfo()
		{
			characterInfo = new TMP_CharacterInfo[8];
			wordInfo = new TMP_WordInfo[16];
			linkInfo = new TMP_LinkInfo[0];
			lineInfo = new TMP_LineInfo[2];
			pageInfo = new TMP_PageInfo[4];
			meshInfo = new TMP_MeshInfo[1];
		}

		internal TMP_TextInfo(int characterCount)
		{
			characterInfo = new TMP_CharacterInfo[characterCount];
			wordInfo = new TMP_WordInfo[16];
			linkInfo = new TMP_LinkInfo[0];
			lineInfo = new TMP_LineInfo[2];
			pageInfo = new TMP_PageInfo[4];
			meshInfo = new TMP_MeshInfo[1];
		}

		public TMP_TextInfo(TMP_Text textComponent)
		{
			this.textComponent = textComponent;
			characterInfo = new TMP_CharacterInfo[8];
			wordInfo = new TMP_WordInfo[4];
			linkInfo = new TMP_LinkInfo[0];
			lineInfo = new TMP_LineInfo[2];
			pageInfo = new TMP_PageInfo[4];
			meshInfo = new TMP_MeshInfo[1];
			meshInfo[0].mesh = textComponent.mesh;
			materialCount = 1;
		}

		public void Clear()
		{
			characterCount = 0;
			spaceCount = 0;
			wordCount = 0;
			linkCount = 0;
			lineCount = 0;
			pageCount = 0;
			spriteCount = 0;
			for (int i = 0; i < meshInfo.Length; i++)
			{
				meshInfo[i].vertexCount = 0;
			}
		}

		internal void ClearAllData()
		{
			characterCount = 0;
			spaceCount = 0;
			wordCount = 0;
			linkCount = 0;
			lineCount = 0;
			pageCount = 0;
			spriteCount = 0;
			characterInfo = new TMP_CharacterInfo[4];
			wordInfo = new TMP_WordInfo[1];
			lineInfo = new TMP_LineInfo[1];
			pageInfo = new TMP_PageInfo[1];
			linkInfo = new TMP_LinkInfo[0];
			materialCount = 0;
			meshInfo = new TMP_MeshInfo[1];
		}

		public void ClearMeshInfo(bool updateMesh)
		{
			for (int i = 0; i < meshInfo.Length; i++)
			{
				meshInfo[i].Clear(updateMesh);
			}
		}

		public void ClearAllMeshInfo()
		{
			for (int i = 0; i < meshInfo.Length; i++)
			{
				meshInfo[i].Clear(uploadChanges: true);
			}
		}

		public void ResetVertexLayout(bool isVolumetric)
		{
			for (int i = 0; i < meshInfo.Length; i++)
			{
				meshInfo[i].ResizeMeshInfo(0, isVolumetric);
			}
		}

		public void ClearUnusedVertices(MaterialReference[] materials)
		{
			for (int i = 0; i < meshInfo.Length; i++)
			{
				int startIndex = 0;
				meshInfo[i].ClearUnusedVertices(startIndex);
			}
		}

		public void ClearLineInfo()
		{
			if (lineInfo == null)
			{
				lineInfo = new TMP_LineInfo[2];
			}
			int num = lineInfo.Length;
			for (int i = 0; i < num; i++)
			{
				lineInfo[i].characterCount = 0;
				lineInfo[i].spaceCount = 0;
				lineInfo[i].wordCount = 0;
				lineInfo[i].controlCharacterCount = 0;
				lineInfo[i].width = 0f;
				lineInfo[i].ascender = k_InfinityVectorNegative.x;
				lineInfo[i].descender = k_InfinityVectorPositive.x;
				lineInfo[i].marginLeft = 0f;
				lineInfo[i].marginRight = 0f;
				lineInfo[i].lineExtents.min = k_InfinityVectorPositive;
				lineInfo[i].lineExtents.max = k_InfinityVectorNegative;
				lineInfo[i].maxAdvance = 0f;
			}
		}

		internal void ClearPageInfo()
		{
			if (pageInfo == null)
			{
				pageInfo = new TMP_PageInfo[2];
			}
			int num = pageInfo.Length;
			for (int i = 0; i < num; i++)
			{
				pageInfo[i].firstCharacterIndex = 0;
				pageInfo[i].lastCharacterIndex = 0;
				pageInfo[i].ascender = -32767f;
				pageInfo[i].baseLine = 0f;
				pageInfo[i].descender = 32767f;
			}
		}

		public TMP_MeshInfo[] CopyMeshInfoVertexData()
		{
			if (m_CachedMeshInfo == null || m_CachedMeshInfo.Length != meshInfo.Length)
			{
				m_CachedMeshInfo = new TMP_MeshInfo[meshInfo.Length];
				for (int i = 0; i < m_CachedMeshInfo.Length; i++)
				{
					int num = meshInfo[i].vertices.Length;
					m_CachedMeshInfo[i].vertices = new Vector3[num];
					m_CachedMeshInfo[i].uvs0 = new Vector2[num];
					m_CachedMeshInfo[i].uvs2 = new Vector2[num];
					m_CachedMeshInfo[i].colors32 = new Color32[num];
				}
			}
			for (int j = 0; j < m_CachedMeshInfo.Length; j++)
			{
				int num2 = meshInfo[j].vertices.Length;
				if (m_CachedMeshInfo[j].vertices.Length != num2)
				{
					m_CachedMeshInfo[j].vertices = new Vector3[num2];
					m_CachedMeshInfo[j].uvs0 = new Vector2[num2];
					m_CachedMeshInfo[j].uvs2 = new Vector2[num2];
					m_CachedMeshInfo[j].colors32 = new Color32[num2];
				}
				Array.Copy(meshInfo[j].vertices, m_CachedMeshInfo[j].vertices, num2);
				Array.Copy(meshInfo[j].uvs0, m_CachedMeshInfo[j].uvs0, num2);
				Array.Copy(meshInfo[j].uvs2, m_CachedMeshInfo[j].uvs2, num2);
				Array.Copy(meshInfo[j].colors32, m_CachedMeshInfo[j].colors32, num2);
			}
			return m_CachedMeshInfo;
		}

		public static void Resize<T>(ref T[] array, int size)
		{
			int newSize = ((size > 1024) ? (size + 256) : Mathf.NextPowerOfTwo(size));
			Array.Resize(ref array, newSize);
		}

		public static void Resize<T>(ref T[] array, int size, bool isBlockAllocated)
		{
			if (isBlockAllocated)
			{
				size = ((size > 1024) ? (size + 256) : Mathf.NextPowerOfTwo(size));
			}
			if (size != array.Length)
			{
				Array.Resize(ref array, size);
			}
		}
	}
}
