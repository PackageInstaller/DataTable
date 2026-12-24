namespace UnityEngine.Rendering.Universal
{
	internal class PolyNode
	{
		internal PolyNode m_Parent;

		internal List<IntPoint> m_polygon = new List<IntPoint>();

		internal int m_Index;

		internal JoinType m_jointype;

		internal EndType m_endtype;

		internal List<PolyNode> m_Childs = new List<PolyNode>();

		public int ChildCount
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(276))
				{
					return WrappersManagerImpl.GetPatch(276).__Gen_Wrap_12(this);
				}
				return m_Childs.Count;
			}
		}

		public List<IntPoint> Contour
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(277))
				{
					return WrappersManagerImpl.GetPatch(277).__Gen_Wrap_90(this);
				}
				return m_polygon;
			}
		}

		public List<PolyNode> Childs
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(281))
				{
					return WrappersManagerImpl.GetPatch(281).__Gen_Wrap_91(this);
				}
				return m_Childs;
			}
		}

		public PolyNode Parent
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(282))
				{
					return WrappersManagerImpl.GetPatch(282).__Gen_Wrap_89(this);
				}
				return m_Parent;
			}
		}

		public bool IsHole
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(283))
				{
					return WrappersManagerImpl.GetPatch(283).__Gen_Wrap_0(this);
				}
				return IsHoleNode();
			}
		}

		public bool IsOpen { get; set; }

		private bool IsHoleNode()
		{
			if (WrappersManagerImpl.IsPatched(275))
			{
				return WrappersManagerImpl.GetPatch(275).__Gen_Wrap_0(this);
			}
			bool flag = true;
			for (PolyNode parent = m_Parent; parent != null; parent = parent.m_Parent)
			{
				flag = !flag;
			}
			return flag;
		}

		internal void AddChild(PolyNode Child)
		{
			if (WrappersManagerImpl.IsPatched(278))
			{
				WrappersManagerImpl.GetPatch(278).__Gen_Wrap_38(this, Child);
				return;
			}
			int count = m_Childs.Count;
			m_Childs.Add(Child);
			Child.m_Parent = this;
			Child.m_Index = count;
		}

		public PolyNode GetNext()
		{
			if (WrappersManagerImpl.IsPatched(279))
			{
				return WrappersManagerImpl.GetPatch(279).__Gen_Wrap_89(this);
			}
			if (m_Childs.Count > 0)
			{
				return m_Childs[0];
			}
			return GetNextSiblingUp();
		}

		internal PolyNode GetNextSiblingUp()
		{
			if (WrappersManagerImpl.IsPatched(280))
			{
				return WrappersManagerImpl.GetPatch(280).__Gen_Wrap_89(this);
			}
			if (m_Parent == null)
			{
				return null;
			}
			if (m_Index == m_Parent.m_Childs.Count - 1)
			{
				return m_Parent.GetNextSiblingUp();
			}
			return m_Parent.m_Childs[m_Index + 1];
		}
	}
}
