namespace UnityEngine.Rendering.Universal
{
	internal class PolyTree : PolyNode
	{
		internal List<PolyNode> m_AllPolys = new List<PolyNode>();

		public int Total
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(274))
				{
					return WrappersManagerImpl.GetPatch(274).__Gen_Wrap_12(this);
				}
				int num = m_AllPolys.Count;
				if (num > 0 && m_Childs[0] != m_AllPolys[0])
				{
					num--;
				}
				return num;
			}
		}

		public void Clear()
		{
			if (WrappersManagerImpl.IsPatched(272))
			{
				WrappersManagerImpl.GetPatch(272).__Gen_Wrap_1(this);
				return;
			}
			for (int i = 0; i < m_AllPolys.Count; i++)
			{
				m_AllPolys[i] = null;
			}
			m_AllPolys.Clear();
			m_Childs.Clear();
		}

		public PolyNode GetFirst()
		{
			if (WrappersManagerImpl.IsPatched(273))
			{
				return WrappersManagerImpl.GetPatch(273).__Gen_Wrap_89(this);
			}
			if (m_Childs.Count > 0)
			{
				return m_Childs[0];
			}
			return null;
		}
	}
}
