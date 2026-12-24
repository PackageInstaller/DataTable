namespace UnityEngine.Rendering.Universal
{
	internal class ClipperBase
	{
		internal const double horizontal = -3.4E+38;

		internal const int Skip = -2;

		internal const int Unassigned = -1;

		internal const double tolerance = 1E-20;

		public const long loRange = 1073741823L;

		public const long hiRange = 4611686018427387903L;

		internal LocalMinima m_MinimaList;

		internal LocalMinima m_CurrentLM;

		internal List<List<TEdge>> m_edges = new List<List<TEdge>>();

		internal Scanbeam m_Scanbeam;

		internal List<OutRec> m_PolyOuts;

		internal TEdge m_ActiveEdges;

		internal bool m_UseFullRange;

		internal bool m_HasOpenPaths;

		public bool PreserveCollinear { get; set; }

		internal static bool near_zero(double val)
		{
			if (WrappersManagerImpl.IsPatched(301))
			{
				return WrappersManagerImpl.GetPatch(301).__Gen_Wrap_104(val);
			}
			if (val > -1E-20)
			{
				return val < 1E-20;
			}
			return false;
		}

		public void Swap(ref long val1, ref long val2)
		{
			if (WrappersManagerImpl.IsPatched(302))
			{
				WrappersManagerImpl.GetPatch(302).__Gen_Wrap_105(this, ref val1, ref val2);
				return;
			}
			long num = val1;
			val1 = val2;
			val2 = num;
		}

		internal static bool IsHorizontal(TEdge e)
		{
			if (WrappersManagerImpl.IsPatched(303))
			{
				return WrappersManagerImpl.GetPatch(303).__Gen_Wrap_0(e);
			}
			return e.Delta.Y == 0;
		}

		internal bool PointIsVertex(IntPoint pt, OutPt pp)
		{
			if (WrappersManagerImpl.IsPatched(304))
			{
				return WrappersManagerImpl.GetPatch(304).__Gen_Wrap_106(this, pt, pp);
			}
			OutPt outPt = pp;
			do
			{
				if (outPt.Pt == pt)
				{
					return true;
				}
				outPt = outPt.Next;
			}
			while (outPt != pp);
			return false;
		}

		internal bool PointOnLineSegment(IntPoint pt, IntPoint linePt1, IntPoint linePt2, bool UseFullRange)
		{
			if (WrappersManagerImpl.IsPatched(305))
			{
				return WrappersManagerImpl.GetPatch(305).__Gen_Wrap_107(this, pt, linePt1, linePt2, UseFullRange);
			}
			if (UseFullRange)
			{
				if ((pt.X != linePt1.X || pt.Y != linePt1.Y) && (pt.X != linePt2.X || pt.Y != linePt2.Y))
				{
					if (pt.X > linePt1.X == pt.X < linePt2.X && pt.Y > linePt1.Y == pt.Y < linePt2.Y)
					{
						return Int128.Int128Mul(pt.X - linePt1.X, linePt2.Y - linePt1.Y) == Int128.Int128Mul(linePt2.X - linePt1.X, pt.Y - linePt1.Y);
					}
					return false;
				}
				return true;
			}
			if ((pt.X != linePt1.X || pt.Y != linePt1.Y) && (pt.X != linePt2.X || pt.Y != linePt2.Y))
			{
				if (pt.X > linePt1.X == pt.X < linePt2.X && pt.Y > linePt1.Y == pt.Y < linePt2.Y)
				{
					return (pt.X - linePt1.X) * (linePt2.Y - linePt1.Y) == (linePt2.X - linePt1.X) * (pt.Y - linePt1.Y);
				}
				return false;
			}
			return true;
		}

		internal bool PointOnPolygon(IntPoint pt, OutPt pp, bool UseFullRange)
		{
			if (WrappersManagerImpl.IsPatched(306))
			{
				return WrappersManagerImpl.GetPatch(306).__Gen_Wrap_108(this, pt, pp, UseFullRange);
			}
			OutPt outPt = pp;
			do
			{
				if (PointOnLineSegment(pt, outPt.Pt, outPt.Next.Pt, UseFullRange))
				{
					return true;
				}
				outPt = outPt.Next;
			}
			while (outPt != pp);
			return false;
		}

		[IDTag(0)]
		internal static bool SlopesEqual(TEdge e1, TEdge e2, bool UseFullRange)
		{
			if (WrappersManagerImpl.IsPatched(307))
			{
				return WrappersManagerImpl.GetPatch(307).__Gen_Wrap_109(e1, e2, UseFullRange);
			}
			if (UseFullRange)
			{
				return Int128.Int128Mul(e1.Delta.Y, e2.Delta.X) == Int128.Int128Mul(e1.Delta.X, e2.Delta.Y);
			}
			return e1.Delta.Y * e2.Delta.X == e1.Delta.X * e2.Delta.Y;
		}

		[IDTag(1)]
		internal static bool SlopesEqual(IntPoint pt1, IntPoint pt2, IntPoint pt3, bool UseFullRange)
		{
			if (WrappersManagerImpl.IsPatched(308))
			{
				return WrappersManagerImpl.GetPatch(308).__Gen_Wrap_110(pt1, pt2, pt3, UseFullRange);
			}
			if (UseFullRange)
			{
				return Int128.Int128Mul(pt1.Y - pt2.Y, pt2.X - pt3.X) == Int128.Int128Mul(pt1.X - pt2.X, pt2.Y - pt3.Y);
			}
			return (pt1.Y - pt2.Y) * (pt2.X - pt3.X) - (pt1.X - pt2.X) * (pt2.Y - pt3.Y) == 0;
		}

		[IDTag(2)]
		internal static bool SlopesEqual(IntPoint pt1, IntPoint pt2, IntPoint pt3, IntPoint pt4, bool UseFullRange)
		{
			if (WrappersManagerImpl.IsPatched(309))
			{
				return WrappersManagerImpl.GetPatch(309).__Gen_Wrap_111(pt1, pt2, pt3, pt4, UseFullRange);
			}
			if (UseFullRange)
			{
				return Int128.Int128Mul(pt1.Y - pt2.Y, pt3.X - pt4.X) == Int128.Int128Mul(pt1.X - pt2.X, pt3.Y - pt4.Y);
			}
			return (pt1.Y - pt2.Y) * (pt3.X - pt4.X) - (pt1.X - pt2.X) * (pt3.Y - pt4.Y) == 0;
		}

		internal ClipperBase()
		{
			m_MinimaList = null;
			m_CurrentLM = null;
			m_UseFullRange = false;
			m_HasOpenPaths = false;
		}

		public virtual void Clear()
		{
			if (WrappersManagerImpl.IsPatched(310))
			{
				WrappersManagerImpl.GetPatch(310).__Gen_Wrap_1(this);
				return;
			}
			DisposeLocalMinimaList();
			for (int i = 0; i < m_edges.Count; i++)
			{
				for (int j = 0; j < m_edges[i].Count; j++)
				{
					m_edges[i][j] = null;
				}
				m_edges[i].Clear();
			}
			m_edges.Clear();
			m_UseFullRange = false;
			m_HasOpenPaths = false;
		}

		private void DisposeLocalMinimaList()
		{
			if (WrappersManagerImpl.IsPatched(311))
			{
				WrappersManagerImpl.GetPatch(311).__Gen_Wrap_1(this);
				return;
			}
			while (m_MinimaList != null)
			{
				LocalMinima next = m_MinimaList.Next;
				m_MinimaList = null;
				m_MinimaList = next;
			}
			m_CurrentLM = null;
		}

		private void RangeTest(IntPoint Pt, ref bool useFullRange)
		{
			if (WrappersManagerImpl.IsPatched(312))
			{
				WrappersManagerImpl.GetPatch(312).__Gen_Wrap_112(this, Pt, ref useFullRange);
			}
			else if (useFullRange)
			{
				if (Pt.X > 4611686018427387903L || Pt.Y > 4611686018427387903L || -Pt.X > 4611686018427387903L || -Pt.Y > 4611686018427387903L)
				{
					throw new ClipperException("Coordinate outside allowed range");
				}
			}
			else if (Pt.X > 1073741823 || Pt.Y > 1073741823 || -Pt.X > 1073741823 || -Pt.Y > 1073741823)
			{
				useFullRange = true;
				RangeTest(Pt, ref useFullRange);
			}
		}

		private void InitEdge(TEdge e, TEdge eNext, TEdge ePrev, IntPoint pt)
		{
			if (WrappersManagerImpl.IsPatched(313))
			{
				WrappersManagerImpl.GetPatch(313).__Gen_Wrap_113(this, e, eNext, ePrev, pt);
				return;
			}
			e.Next = eNext;
			e.Prev = ePrev;
			e.Curr = pt;
			e.OutIdx = -1;
		}

		private void InitEdge2(TEdge e, PolyType polyType)
		{
			if (WrappersManagerImpl.IsPatched(314))
			{
				WrappersManagerImpl.GetPatch(314).__Gen_Wrap_114(this, e, polyType);
				return;
			}
			if (e.Curr.Y >= e.Next.Curr.Y)
			{
				e.Bot = e.Curr;
				e.Top = e.Next.Curr;
			}
			else
			{
				e.Top = e.Curr;
				e.Bot = e.Next.Curr;
			}
			SetDx(e);
			e.PolyTyp = polyType;
		}

		private TEdge FindNextLocMin(TEdge E)
		{
			if (WrappersManagerImpl.IsPatched(316))
			{
				return WrappersManagerImpl.GetPatch(316).__Gen_Wrap_115(this, E);
			}
			while (true)
			{
				if (E.Bot != E.Prev.Bot || E.Curr == E.Top)
				{
					E = E.Next;
					continue;
				}
				if (E.Dx != -3.4E+38 && E.Prev.Dx != -3.4E+38)
				{
					break;
				}
				while (E.Prev.Dx == -3.4E+38)
				{
					E = E.Prev;
				}
				TEdge tEdge = E;
				while (E.Dx == -3.4E+38)
				{
					E = E.Next;
				}
				if (E.Top.Y != E.Prev.Bot.Y)
				{
					if (tEdge.Prev.Bot.X < E.Bot.X)
					{
						E = tEdge;
					}
					break;
				}
			}
			return E;
		}

		private TEdge ProcessBound(TEdge E, bool LeftBoundIsForward)
		{
			if (WrappersManagerImpl.IsPatched(317))
			{
				return WrappersManagerImpl.GetPatch(317).__Gen_Wrap_116(this, E, LeftBoundIsForward);
			}
			TEdge tEdge = E;
			if (tEdge.OutIdx == -2)
			{
				E = tEdge;
				if (LeftBoundIsForward)
				{
					while (E.Top.Y == E.Next.Bot.Y)
					{
						E = E.Next;
					}
					while (E != tEdge && E.Dx == -3.4E+38)
					{
						E = E.Prev;
					}
				}
				else
				{
					while (E.Top.Y == E.Prev.Bot.Y)
					{
						E = E.Prev;
					}
					while (E != tEdge && E.Dx == -3.4E+38)
					{
						E = E.Next;
					}
				}
				if (E == tEdge)
				{
					tEdge = ((!LeftBoundIsForward) ? E.Prev : E.Next);
				}
				else
				{
					E = ((!LeftBoundIsForward) ? tEdge.Prev : tEdge.Next);
					LocalMinima localMinima = new LocalMinima();
					localMinima.Next = null;
					localMinima.Y = E.Bot.Y;
					localMinima.LeftBound = null;
					localMinima.RightBound = E;
					E.WindDelta = 0;
					tEdge = ProcessBound(E, LeftBoundIsForward);
					InsertLocalMinima(localMinima);
				}
				return tEdge;
			}
			TEdge tEdge2;
			if (E.Dx == -3.4E+38)
			{
				tEdge2 = ((!LeftBoundIsForward) ? E.Next : E.Prev);
				if (tEdge2.Dx == -3.4E+38)
				{
					if (tEdge2.Bot.X != E.Bot.X && tEdge2.Top.X != E.Bot.X)
					{
						ReverseHorizontal(E);
					}
				}
				else if (tEdge2.Bot.X != E.Bot.X)
				{
					ReverseHorizontal(E);
				}
			}
			tEdge2 = E;
			if (LeftBoundIsForward)
			{
				while (tEdge.Top.Y == tEdge.Next.Bot.Y && tEdge.Next.OutIdx != -2)
				{
					tEdge = tEdge.Next;
				}
				if (tEdge.Dx == -3.4E+38 && tEdge.Next.OutIdx != -2)
				{
					TEdge tEdge3 = tEdge;
					while (tEdge3.Prev.Dx == -3.4E+38)
					{
						tEdge3 = tEdge3.Prev;
					}
					if (tEdge3.Prev.Top.X > tEdge.Next.Top.X)
					{
						tEdge = tEdge3.Prev;
					}
				}
				while (E != tEdge)
				{
					E.NextInLML = E.Next;
					if (E.Dx == -3.4E+38 && E != tEdge2 && E.Bot.X != E.Prev.Top.X)
					{
						ReverseHorizontal(E);
					}
					E = E.Next;
				}
				if (E.Dx == -3.4E+38 && E != tEdge2 && E.Bot.X != E.Prev.Top.X)
				{
					ReverseHorizontal(E);
				}
				return tEdge.Next;
			}
			while (tEdge.Top.Y == tEdge.Prev.Bot.Y && tEdge.Prev.OutIdx != -2)
			{
				tEdge = tEdge.Prev;
			}
			if (tEdge.Dx == -3.4E+38 && tEdge.Prev.OutIdx != -2)
			{
				TEdge tEdge3 = tEdge;
				while (tEdge3.Next.Dx == -3.4E+38)
				{
					tEdge3 = tEdge3.Next;
				}
				if (tEdge3.Next.Top.X == tEdge.Prev.Top.X || tEdge3.Next.Top.X > tEdge.Prev.Top.X)
				{
					tEdge = tEdge3.Next;
				}
			}
			while (E != tEdge)
			{
				E.NextInLML = E.Prev;
				if (E.Dx == -3.4E+38 && E != tEdge2 && E.Bot.X != E.Next.Top.X)
				{
					ReverseHorizontal(E);
				}
				E = E.Prev;
			}
			if (E.Dx == -3.4E+38 && E != tEdge2 && E.Bot.X != E.Next.Top.X)
			{
				ReverseHorizontal(E);
			}
			return tEdge.Prev;
		}

		public bool AddPath(List<IntPoint> pg, PolyType polyType, bool Closed)
		{
			if (WrappersManagerImpl.IsPatched(320))
			{
				return WrappersManagerImpl.GetPatch(320).__Gen_Wrap_118(this, pg, polyType, Closed);
			}
			if (!Closed && polyType == PolyType.ptClip)
			{
				throw new ClipperException("AddPath: Open paths must be subject.");
			}
			int num = pg.Count - 1;
			if (Closed)
			{
				while (num > 0 && pg[num] == pg[0])
				{
					num--;
				}
			}
			while (num > 0 && pg[num] == pg[num - 1])
			{
				num--;
			}
			if ((Closed && num < 2) || (!Closed && num < 1))
			{
				return false;
			}
			List<TEdge> list = new List<TEdge>(num + 1);
			for (int i = 0; i <= num; i++)
			{
				list.Add(new TEdge());
			}
			bool flag = true;
			list[1].Curr = pg[1];
			RangeTest(pg[0], ref m_UseFullRange);
			RangeTest(pg[num], ref m_UseFullRange);
			InitEdge(list[0], list[1], list[num], pg[0]);
			InitEdge(list[num], list[0], list[num - 1], pg[num]);
			for (int num2 = num - 1; num2 >= 1; num2--)
			{
				RangeTest(pg[num2], ref m_UseFullRange);
				InitEdge(list[num2], list[num2 + 1], list[num2 - 1], pg[num2]);
			}
			TEdge tEdge = list[0];
			TEdge tEdge2 = tEdge;
			TEdge tEdge3 = tEdge;
			while (true)
			{
				if (tEdge2.Curr == tEdge2.Next.Curr && (Closed || tEdge2.Next != tEdge))
				{
					if (tEdge2 == tEdge2.Next)
					{
						break;
					}
					if (tEdge2 == tEdge)
					{
						tEdge = tEdge2.Next;
					}
					tEdge2 = RemoveEdge(tEdge2);
					tEdge3 = tEdge2;
					continue;
				}
				if (tEdge2.Prev == tEdge2.Next)
				{
					break;
				}
				if (Closed && SlopesEqual(tEdge2.Prev.Curr, tEdge2.Curr, tEdge2.Next.Curr, m_UseFullRange) && (!PreserveCollinear || !Pt2IsBetweenPt1AndPt3(tEdge2.Prev.Curr, tEdge2.Curr, tEdge2.Next.Curr)))
				{
					if (tEdge2 == tEdge)
					{
						tEdge = tEdge2.Next;
					}
					tEdge2 = RemoveEdge(tEdge2);
					tEdge2 = tEdge2.Prev;
					tEdge3 = tEdge2;
				}
				else
				{
					tEdge2 = tEdge2.Next;
					if (tEdge2 == tEdge3 || (!Closed && tEdge2.Next == tEdge))
					{
						break;
					}
				}
			}
			if ((!Closed && tEdge2 == tEdge2.Next) || (Closed && tEdge2.Prev == tEdge2.Next))
			{
				return false;
			}
			if (!Closed)
			{
				m_HasOpenPaths = true;
				tEdge.Prev.OutIdx = -2;
			}
			tEdge2 = tEdge;
			do
			{
				InitEdge2(tEdge2, polyType);
				tEdge2 = tEdge2.Next;
				if (flag && tEdge2.Curr.Y != tEdge.Curr.Y)
				{
					flag = false;
				}
			}
			while (tEdge2 != tEdge);
			if (flag)
			{
				if (Closed)
				{
					return false;
				}
				tEdge2.Prev.OutIdx = -2;
				LocalMinima localMinima = new LocalMinima();
				localMinima.Next = null;
				localMinima.Y = tEdge2.Bot.Y;
				localMinima.LeftBound = null;
				localMinima.RightBound = tEdge2;
				localMinima.RightBound.Side = EdgeSide.esRight;
				localMinima.RightBound.WindDelta = 0;
				while (true)
				{
					if (tEdge2.Bot.X != tEdge2.Prev.Top.X)
					{
						ReverseHorizontal(tEdge2);
					}
					if (tEdge2.Next.OutIdx == -2)
					{
						break;
					}
					tEdge2.NextInLML = tEdge2.Next;
					tEdge2 = tEdge2.Next;
				}
				InsertLocalMinima(localMinima);
				m_edges.Add(list);
				return true;
			}
			m_edges.Add(list);
			TEdge tEdge4 = null;
			if (tEdge2.Prev.Bot == tEdge2.Prev.Top)
			{
				tEdge2 = tEdge2.Next;
			}
			while (true)
			{
				tEdge2 = FindNextLocMin(tEdge2);
				if (tEdge2 == tEdge4)
				{
					break;
				}
				if (tEdge4 == null)
				{
					tEdge4 = tEdge2;
				}
				LocalMinima localMinima2 = new LocalMinima();
				localMinima2.Next = null;
				localMinima2.Y = tEdge2.Bot.Y;
				bool flag2;
				if (tEdge2.Dx < tEdge2.Prev.Dx)
				{
					localMinima2.LeftBound = tEdge2.Prev;
					localMinima2.RightBound = tEdge2;
					flag2 = false;
				}
				else
				{
					localMinima2.LeftBound = tEdge2;
					localMinima2.RightBound = tEdge2.Prev;
					flag2 = true;
				}
				localMinima2.LeftBound.Side = EdgeSide.esLeft;
				localMinima2.RightBound.Side = EdgeSide.esRight;
				if (!Closed)
				{
					localMinima2.LeftBound.WindDelta = 0;
				}
				else if (localMinima2.LeftBound.Next == localMinima2.RightBound)
				{
					localMinima2.LeftBound.WindDelta = -1;
				}
				else
				{
					localMinima2.LeftBound.WindDelta = 1;
				}
				localMinima2.RightBound.WindDelta = -localMinima2.LeftBound.WindDelta;
				tEdge2 = ProcessBound(localMinima2.LeftBound, flag2);
				if (tEdge2.OutIdx == -2)
				{
					tEdge2 = ProcessBound(tEdge2, flag2);
				}
				TEdge tEdge5 = ProcessBound(localMinima2.RightBound, !flag2);
				if (tEdge5.OutIdx == -2)
				{
					tEdge5 = ProcessBound(tEdge5, !flag2);
				}
				if (localMinima2.LeftBound.OutIdx == -2)
				{
					localMinima2.LeftBound = null;
				}
				else if (localMinima2.RightBound.OutIdx == -2)
				{
					localMinima2.RightBound = null;
				}
				InsertLocalMinima(localMinima2);
				if (!flag2)
				{
					tEdge2 = tEdge5;
				}
			}
			return true;
		}

		public bool AddPaths(List<List<IntPoint>> ppg, PolyType polyType, bool closed)
		{
			if (WrappersManagerImpl.IsPatched(324))
			{
				return WrappersManagerImpl.GetPatch(324).__Gen_Wrap_118(this, ppg, polyType, closed);
			}
			bool result = false;
			for (int i = 0; i < ppg.Count; i++)
			{
				if (AddPath(ppg[i], polyType, closed))
				{
					result = true;
				}
			}
			return result;
		}

		internal bool Pt2IsBetweenPt1AndPt3(IntPoint pt1, IntPoint pt2, IntPoint pt3)
		{
			if (WrappersManagerImpl.IsPatched(323))
			{
				return WrappersManagerImpl.GetPatch(323).__Gen_Wrap_117(this, pt1, pt2, pt3);
			}
			if (pt1 == pt3 || pt1 == pt2 || pt3 == pt2)
			{
				return false;
			}
			if (pt1.X != pt3.X)
			{
				return pt2.X > pt1.X == pt2.X < pt3.X;
			}
			return pt2.Y > pt1.Y == pt2.Y < pt3.Y;
		}

		private TEdge RemoveEdge(TEdge e)
		{
			if (WrappersManagerImpl.IsPatched(321))
			{
				return WrappersManagerImpl.GetPatch(321).__Gen_Wrap_115(this, e);
			}
			e.Prev.Next = e.Next;
			e.Next.Prev = e.Prev;
			TEdge next = e.Next;
			e.Prev = null;
			return next;
		}

		private void SetDx(TEdge e)
		{
			if (WrappersManagerImpl.IsPatched(315))
			{
				WrappersManagerImpl.GetPatch(315).__Gen_Wrap_38(this, e);
				return;
			}
			e.Delta.X = e.Top.X - e.Bot.X;
			e.Delta.Y = e.Top.Y - e.Bot.Y;
			if (e.Delta.Y == 0L)
			{
				e.Dx = -3.4E+38;
			}
			else
			{
				e.Dx = (double)e.Delta.X / (double)e.Delta.Y;
			}
		}

		private void InsertLocalMinima(LocalMinima newLm)
		{
			if (WrappersManagerImpl.IsPatched(318))
			{
				WrappersManagerImpl.GetPatch(318).__Gen_Wrap_38(this, newLm);
				return;
			}
			if (m_MinimaList == null)
			{
				m_MinimaList = newLm;
				return;
			}
			if (newLm.Y >= m_MinimaList.Y)
			{
				newLm.Next = m_MinimaList;
				m_MinimaList = newLm;
				return;
			}
			LocalMinima localMinima = m_MinimaList;
			while (localMinima.Next != null && newLm.Y < localMinima.Next.Y)
			{
				localMinima = localMinima.Next;
			}
			newLm.Next = localMinima.Next;
			localMinima.Next = newLm;
		}

		internal bool PopLocalMinima(long Y, out LocalMinima current)
		{
			if (WrappersManagerImpl.IsPatched(325))
			{
				return WrappersManagerImpl.GetPatch(325).__Gen_Wrap_119(this, Y, out current);
			}
			current = m_CurrentLM;
			if (m_CurrentLM != null && m_CurrentLM.Y == Y)
			{
				m_CurrentLM = m_CurrentLM.Next;
				return true;
			}
			return false;
		}

		private void ReverseHorizontal(TEdge e)
		{
			if (WrappersManagerImpl.IsPatched(319))
			{
				WrappersManagerImpl.GetPatch(319).__Gen_Wrap_38(this, e);
			}
			else
			{
				Swap(ref e.Top.X, ref e.Bot.X);
			}
		}

		internal virtual void Reset()
		{
			if (WrappersManagerImpl.IsPatched(326))
			{
				WrappersManagerImpl.GetPatch(326).__Gen_Wrap_1(this);
				return;
			}
			m_CurrentLM = m_MinimaList;
			if (m_CurrentLM == null)
			{
				return;
			}
			m_Scanbeam = null;
			for (LocalMinima localMinima = m_MinimaList; localMinima != null; localMinima = localMinima.Next)
			{
				InsertScanbeam(localMinima.Y);
				TEdge leftBound = localMinima.LeftBound;
				if (leftBound != null)
				{
					leftBound.Curr = leftBound.Bot;
					leftBound.OutIdx = -1;
				}
				leftBound = localMinima.RightBound;
				if (leftBound != null)
				{
					leftBound.Curr = leftBound.Bot;
					leftBound.OutIdx = -1;
				}
			}
			m_ActiveEdges = null;
		}

		public static IntRect GetBounds(List<List<IntPoint>> paths)
		{
			if (WrappersManagerImpl.IsPatched(328))
			{
				return WrappersManagerImpl.GetPatch(328).__Gen_Wrap_121(paths);
			}
			int i = 0;
			int count;
			for (count = paths.Count; i < count && paths[i].Count == 0; i++)
			{
			}
			if (i == count)
			{
				return new IntRect(0L, 0L, 0L, 0L);
			}
			IntRect result = default;
			result.left = paths[i][0].X;
			result.right = result.left;
			result.top = paths[i][0].Y;
			result.bottom = result.top;
			for (; i < count; i++)
			{
				for (int j = 0; j < paths[i].Count; j++)
				{
					if (paths[i][j].X < result.left)
					{
						result.left = paths[i][j].X;
					}
					else if (paths[i][j].X > result.right)
					{
						result.right = paths[i][j].X;
					}
					if (paths[i][j].Y < result.top)
					{
						result.top = paths[i][j].Y;
					}
					else if (paths[i][j].Y > result.bottom)
					{
						result.bottom = paths[i][j].Y;
					}
				}
			}
			return result;
		}

		internal void InsertScanbeam(long Y)
		{
			if (WrappersManagerImpl.IsPatched(327))
			{
				WrappersManagerImpl.GetPatch(327).__Gen_Wrap_120(this, Y);
				return;
			}
			if (m_Scanbeam == null)
			{
				m_Scanbeam = new Scanbeam();
				m_Scanbeam.Next = null;
				m_Scanbeam.Y = Y;
				return;
			}
			if (Y > m_Scanbeam.Y)
			{
				Scanbeam scanbeam = new Scanbeam();
				scanbeam.Y = Y;
				scanbeam.Next = m_Scanbeam;
				m_Scanbeam = scanbeam;
				return;
			}
			Scanbeam scanbeam2 = m_Scanbeam;
			while (scanbeam2.Next != null && Y <= scanbeam2.Next.Y)
			{
				scanbeam2 = scanbeam2.Next;
			}
			if (Y != scanbeam2.Y)
			{
				Scanbeam scanbeam3 = new Scanbeam();
				scanbeam3.Y = Y;
				scanbeam3.Next = scanbeam2.Next;
				scanbeam2.Next = scanbeam3;
			}
		}

		internal bool PopScanbeam(out long Y)
		{
			if (WrappersManagerImpl.IsPatched(329))
			{
				return WrappersManagerImpl.GetPatch(329).__Gen_Wrap_122(this, out Y);
			}
			if (m_Scanbeam == null)
			{
				Y = 0L;
				return false;
			}
			Y = m_Scanbeam.Y;
			m_Scanbeam = m_Scanbeam.Next;
			return true;
		}

		internal bool LocalMinimaPending()
		{
			if (WrappersManagerImpl.IsPatched(330))
			{
				return WrappersManagerImpl.GetPatch(330).__Gen_Wrap_0(this);
			}
			return m_CurrentLM != null;
		}

		internal OutRec CreateOutRec()
		{
			if (WrappersManagerImpl.IsPatched(331))
			{
				return WrappersManagerImpl.GetPatch(331).__Gen_Wrap_123(this);
			}
			OutRec outRec = new OutRec();
			outRec.Idx = -1;
			outRec.IsHole = false;
			outRec.IsOpen = false;
			outRec.FirstLeft = null;
			outRec.Pts = null;
			outRec.BottomPt = null;
			outRec.PolyNode = null;
			m_PolyOuts.Add(outRec);
			outRec.Idx = m_PolyOuts.Count - 1;
			return outRec;
		}

		internal void DisposeOutRec(int index)
		{
			if (WrappersManagerImpl.IsPatched(332))
			{
				WrappersManagerImpl.GetPatch(332).__Gen_Wrap_14(this, index);
				return;
			}
			m_PolyOuts[index].Pts = null;
			m_PolyOuts[index] = null;
		}

		internal void UpdateEdgeIntoAEL(ref TEdge e)
		{
			if (WrappersManagerImpl.IsPatched(333))
			{
				WrappersManagerImpl.GetPatch(333).__Gen_Wrap_124(this, ref e);
				return;
			}
			if (e.NextInLML == null)
			{
				throw new ClipperException("UpdateEdgeIntoAEL: invalid call");
			}
			TEdge prevInAEL = e.PrevInAEL;
			TEdge nextInAEL = e.NextInAEL;
			e.NextInLML.OutIdx = e.OutIdx;
			if (prevInAEL != null)
			{
				prevInAEL.NextInAEL = e.NextInLML;
			}
			else
			{
				m_ActiveEdges = e.NextInLML;
			}
			if (nextInAEL != null)
			{
				nextInAEL.PrevInAEL = e.NextInLML;
			}
			e.NextInLML.Side = e.Side;
			e.NextInLML.WindDelta = e.WindDelta;
			e.NextInLML.WindCnt = e.WindCnt;
			e.NextInLML.WindCnt2 = e.WindCnt2;
			e = e.NextInLML;
			e.Curr = e.Bot;
			e.PrevInAEL = prevInAEL;
			e.NextInAEL = nextInAEL;
			if (!IsHorizontal(e))
			{
				InsertScanbeam(e.Top.Y);
			}
		}

		internal void SwapPositionsInAEL(TEdge edge1, TEdge edge2)
		{
			if (WrappersManagerImpl.IsPatched(334))
			{
				WrappersManagerImpl.GetPatch(334).__Gen_Wrap_125(this, edge1, edge2);
			}
			else
			{
				if (edge1.NextInAEL == edge1.PrevInAEL || edge2.NextInAEL == edge2.PrevInAEL)
				{
					return;
				}
				if (edge1.NextInAEL == edge2)
				{
					TEdge nextInAEL = edge2.NextInAEL;
					if (nextInAEL != null)
					{
						nextInAEL.PrevInAEL = edge1;
					}
					TEdge prevInAEL = edge1.PrevInAEL;
					if (prevInAEL != null)
					{
						prevInAEL.NextInAEL = edge2;
					}
					edge2.PrevInAEL = prevInAEL;
					edge2.NextInAEL = edge1;
					edge1.PrevInAEL = edge2;
					edge1.NextInAEL = nextInAEL;
				}
				else if (edge2.NextInAEL == edge1)
				{
					TEdge nextInAEL2 = edge1.NextInAEL;
					if (nextInAEL2 != null)
					{
						nextInAEL2.PrevInAEL = edge2;
					}
					TEdge prevInAEL2 = edge2.PrevInAEL;
					if (prevInAEL2 != null)
					{
						prevInAEL2.NextInAEL = edge1;
					}
					edge1.PrevInAEL = prevInAEL2;
					edge1.NextInAEL = edge2;
					edge2.PrevInAEL = edge1;
					edge2.NextInAEL = nextInAEL2;
				}
				else
				{
					TEdge nextInAEL3 = edge1.NextInAEL;
					TEdge prevInAEL3 = edge1.PrevInAEL;
					edge1.NextInAEL = edge2.NextInAEL;
					if (edge1.NextInAEL != null)
					{
						edge1.NextInAEL.PrevInAEL = edge1;
					}
					edge1.PrevInAEL = edge2.PrevInAEL;
					if (edge1.PrevInAEL != null)
					{
						edge1.PrevInAEL.NextInAEL = edge1;
					}
					edge2.NextInAEL = nextInAEL3;
					if (edge2.NextInAEL != null)
					{
						edge2.NextInAEL.PrevInAEL = edge2;
					}
					edge2.PrevInAEL = prevInAEL3;
					if (edge2.PrevInAEL != null)
					{
						edge2.PrevInAEL.NextInAEL = edge2;
					}
				}
				if (edge1.PrevInAEL == null)
				{
					m_ActiveEdges = edge1;
				}
				else if (edge2.PrevInAEL == null)
				{
					m_ActiveEdges = edge2;
				}
			}
		}

		internal void DeleteFromAEL(TEdge e)
		{
			if (WrappersManagerImpl.IsPatched(335))
			{
				WrappersManagerImpl.GetPatch(335).__Gen_Wrap_38(this, e);
				return;
			}
			TEdge prevInAEL = e.PrevInAEL;
			TEdge nextInAEL = e.NextInAEL;
			if (prevInAEL != null || nextInAEL != null || e == m_ActiveEdges)
			{
				if (prevInAEL != null)
				{
					prevInAEL.NextInAEL = nextInAEL;
				}
				else
				{
					m_ActiveEdges = nextInAEL;
				}
				if (nextInAEL != null)
				{
					nextInAEL.PrevInAEL = prevInAEL;
				}
				e.NextInAEL = null;
				e.PrevInAEL = null;
			}
		}
	}
}
