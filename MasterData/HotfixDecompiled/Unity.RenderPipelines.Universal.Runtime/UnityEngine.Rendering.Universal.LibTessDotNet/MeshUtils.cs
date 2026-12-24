namespace UnityEngine.Rendering.Universal.LibTessDotNet
{
	internal static class MeshUtils
	{
		public abstract class Pooled<T> where T : Pooled<T>, new()
		{
			private static Stack<T> _stack;

			public abstract void Reset();

			public virtual void OnFree()
			{
			}

			public static T Create()
			{
				if (_stack != null && _stack.Count > 0)
				{
					return _stack.Pop();
				}
				return new T();
			}

			public void Free()
			{
				OnFree();
				Reset();
				if (_stack == null)
				{
					_stack = new Stack<T>();
				}
				_stack.Push((T)this);
			}
		}

		public class Vertex : Pooled<Vertex>
		{
			internal Vertex _prev;

			internal Vertex _next;

			internal Edge _anEdge;

			internal Vec3 _coords;

			internal float _s;

			internal float _t;

			internal PQHandle _pqHandle;

			internal int _n;

			internal object _data;

			public override void Reset()
			{
				if (WrappersManagerImpl.IsPatched(2895))
				{
					WrappersManagerImpl.GetPatch(2895).__Gen_Wrap_1(this);
					return;
				}
				_prev = (_next = null);
				_anEdge = null;
				_coords = Vec3.Zero;
				_s = 0f;
				_t = 0f;
				_pqHandle = default;
				_n = 0;
				_data = null;
			}
		}

		public class Face : Pooled<Face>
		{
			internal Face _prev;

			internal Face _next;

			internal Edge _anEdge;

			internal Face _trail;

			internal int _n;

			internal bool _marked;

			internal bool _inside;

			internal int VertsCount
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(960))
					{
						return WrappersManagerImpl.GetPatch(960).__Gen_Wrap_12(this);
					}
					int num = 0;
					Edge edge = _anEdge;
					do
					{
						num++;
						edge = edge._Lnext;
					}
					while (edge != _anEdge);
					return num;
				}
			}

			public override void Reset()
			{
				if (WrappersManagerImpl.IsPatched(2896))
				{
					WrappersManagerImpl.GetPatch(2896).__Gen_Wrap_1(this);
					return;
				}
				_prev = (_next = null);
				_anEdge = null;
				_trail = null;
				_n = 0;
				_marked = false;
				_inside = false;
			}
		}

		public struct EdgePair
		{
			internal Edge _e;

			internal Edge _eSym;

			public static EdgePair Create()
			{
				if (WrappersManagerImpl.IsPatched(875))
				{
					return WrappersManagerImpl.GetPatch(875).__Gen_Wrap_338();
				}
				EdgePair edgePair = default;
				edgePair._e = Pooled<Edge>.Create();
				edgePair._e._pair = edgePair;
				edgePair._eSym = Pooled<Edge>.Create();
				edgePair._eSym._pair = edgePair;
				return edgePair;
			}

			public void Reset()
			{
				if (WrappersManagerImpl.IsPatched(2897))
				{
					WrappersManagerImpl.GetPatch(2897).__Gen_Wrap_915(ref this);
				}
				else
				{
					_e = (_eSym = null);
				}
			}
		}

		public class Edge : Pooled<Edge>
		{
			internal EdgePair _pair;

			internal Edge _next;

			internal Edge _Sym;

			internal Edge _Onext;

			internal Edge _Lnext;

			internal Vertex _Org;

			internal Face _Lface;

			internal Tess.ActiveRegion _activeRegion;

			internal int _winding;

			internal Face _Rface
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(888))
					{
						return WrappersManagerImpl.GetPatch(888).__Gen_Wrap_343(this);
					}
					return _Sym._Lface;
				}
				set
				{
					if (WrappersManagerImpl.IsPatched(889))
					{
						WrappersManagerImpl.GetPatch(889).__Gen_Wrap_38(this, value);
					}
					else
					{
						_Sym._Lface = value;
					}
				}
			}

			internal Vertex _Dst
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(885))
					{
						return WrappersManagerImpl.GetPatch(885).__Gen_Wrap_341(this);
					}
					return _Sym._Org;
				}
				set
				{
					if (WrappersManagerImpl.IsPatched(887))
					{
						WrappersManagerImpl.GetPatch(887).__Gen_Wrap_38(this, value);
					}
					else
					{
						_Sym._Org = value;
					}
				}
			}

			internal Edge _Oprev
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(886))
					{
						return WrappersManagerImpl.GetPatch(886).__Gen_Wrap_340(this);
					}
					return _Sym._Lnext;
				}
				set
				{
					if (WrappersManagerImpl.IsPatched(2898))
					{
						WrappersManagerImpl.GetPatch(2898).__Gen_Wrap_38(this, value);
					}
					else
					{
						_Sym._Lnext = value;
					}
				}
			}

			internal Edge _Lprev
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(944))
					{
						return WrappersManagerImpl.GetPatch(944).__Gen_Wrap_340(this);
					}
					return _Onext._Sym;
				}
				set
				{
					if (WrappersManagerImpl.IsPatched(2899))
					{
						WrappersManagerImpl.GetPatch(2899).__Gen_Wrap_38(this, value);
					}
					else
					{
						_Onext._Sym = value;
					}
				}
			}

			internal Edge _Dprev
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(2900))
					{
						return WrappersManagerImpl.GetPatch(2900).__Gen_Wrap_340(this);
					}
					return _Lnext._Sym;
				}
				set
				{
					if (WrappersManagerImpl.IsPatched(2901))
					{
						WrappersManagerImpl.GetPatch(2901).__Gen_Wrap_38(this, value);
					}
					else
					{
						_Lnext._Sym = value;
					}
				}
			}

			internal Edge _Rprev
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(923))
					{
						return WrappersManagerImpl.GetPatch(923).__Gen_Wrap_340(this);
					}
					return _Sym._Onext;
				}
				set
				{
					if (WrappersManagerImpl.IsPatched(2902))
					{
						WrappersManagerImpl.GetPatch(2902).__Gen_Wrap_38(this, value);
					}
					else
					{
						_Sym._Onext = value;
					}
				}
			}

			internal Edge _Dnext
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(922))
					{
						return WrappersManagerImpl.GetPatch(922).__Gen_Wrap_340(this);
					}
					return _Rprev._Sym;
				}
				set
				{
					if (WrappersManagerImpl.IsPatched(2903))
					{
						WrappersManagerImpl.GetPatch(2903).__Gen_Wrap_38(this, value);
					}
					else
					{
						_Rprev._Sym = value;
					}
				}
			}

			internal Edge _Rnext
			{
				get
				{
					if (WrappersManagerImpl.IsPatched(2904))
					{
						return WrappersManagerImpl.GetPatch(2904).__Gen_Wrap_340(this);
					}
					return _Oprev._Sym;
				}
				set
				{
					if (WrappersManagerImpl.IsPatched(2905))
					{
						WrappersManagerImpl.GetPatch(2905).__Gen_Wrap_38(this, value);
					}
					else
					{
						_Oprev._Sym = value;
					}
				}
			}

			internal static void EnsureFirst(ref Edge e)
			{
				if (WrappersManagerImpl.IsPatched(876))
				{
					WrappersManagerImpl.GetPatch(876).__Gen_Wrap_339(ref e);
				}
				else if (e == e._pair._eSym)
				{
					e = e._Sym;
				}
			}

			public override void Reset()
			{
				if (WrappersManagerImpl.IsPatched(2906))
				{
					WrappersManagerImpl.GetPatch(2906).__Gen_Wrap_1(this);
					return;
				}
				_pair.Reset();
				_next = (_Sym = (_Onext = (_Lnext = null)));
				_Org = null;
				_Lface = null;
				_activeRegion = null;
				_winding = 0;
			}
		}

		public const int Undef = -1;

		public static Edge MakeEdge(Edge eNext)
		{
			if (WrappersManagerImpl.IsPatched(874))
			{
				return WrappersManagerImpl.GetPatch(874).__Gen_Wrap_340(eNext);
			}
			EdgePair edgePair = EdgePair.Create();
			Edge e = edgePair._e;
			Edge eSym = edgePair._eSym;
			Edge.EnsureFirst(ref eNext);
			(eSym._next = eNext._Sym._next)._Sym._next = e;
			e._next = eNext;
			eNext._Sym._next = eSym;
			e._Sym = eSym;
			e._Onext = e;
			e._Lnext = eSym;
			e._Org = null;
			e._Lface = null;
			e._winding = 0;
			e._activeRegion = null;
			eSym._Sym = e;
			eSym._Onext = eSym;
			eSym._Lnext = e;
			eSym._Org = null;
			eSym._Lface = null;
			eSym._winding = 0;
			eSym._activeRegion = null;
			return e;
		}

		public static void Splice(Edge a, Edge b)
		{
			if (WrappersManagerImpl.IsPatched(882))
			{
				WrappersManagerImpl.GetPatch(882).__Gen_Wrap_38(a, b);
				return;
			}
			Edge onext = a._Onext;
			Edge onext2 = b._Onext;
			onext._Sym._Lnext = b;
			onext2._Sym._Lnext = a;
			a._Onext = onext2;
			b._Onext = onext;
		}

		public static void MakeVertex(Edge eOrig, Vertex vNext)
		{
			if (WrappersManagerImpl.IsPatched(877))
			{
				WrappersManagerImpl.GetPatch(877).__Gen_Wrap_38(eOrig, vNext);
				return;
			}
			Vertex vertex = Pooled<Vertex>.Create();
			(vertex._prev = vNext._prev)._next = vertex;
			vertex._next = vNext;
			vNext._prev = vertex;
			vertex._anEdge = eOrig;
			Edge edge = eOrig;
			do
			{
				edge._Org = vertex;
				edge = edge._Onext;
			}
			while (edge != eOrig);
		}

		public static void MakeFace(Edge eOrig, Face fNext)
		{
			if (WrappersManagerImpl.IsPatched(878))
			{
				WrappersManagerImpl.GetPatch(878).__Gen_Wrap_38(eOrig, fNext);
				return;
			}
			Face face = Pooled<Face>.Create();
			(face._prev = fNext._prev)._next = face;
			face._next = fNext;
			fNext._prev = face;
			face._anEdge = eOrig;
			face._trail = null;
			face._marked = false;
			face._inside = fNext._inside;
			Edge edge = eOrig;
			do
			{
				edge._Lface = face;
				edge = edge._Lnext;
			}
			while (edge != eOrig);
		}

		public static void KillEdge(Edge eDel)
		{
			if (WrappersManagerImpl.IsPatched(907))
			{
				WrappersManagerImpl.GetPatch(907).__Gen_Wrap_1(eDel);
				return;
			}
			Edge.EnsureFirst(ref eDel);
			Edge next = eDel._next;
			Edge next2 = eDel._Sym._next;
			next._Sym._next = next2;
			next2._Sym._next = next;
			eDel.Free();
		}

		public static void KillVertex(Vertex vDel, Vertex newOrg)
		{
			if (WrappersManagerImpl.IsPatched(880))
			{
				WrappersManagerImpl.GetPatch(880).__Gen_Wrap_38(vDel, newOrg);
				return;
			}
			Edge anEdge = vDel._anEdge;
			Edge edge = anEdge;
			do
			{
				edge._Org = newOrg;
				edge = edge._Onext;
			}
			while (edge != anEdge);
			Vertex prev = vDel._prev;
			Vertex next = vDel._next;
			next._prev = prev;
			prev._next = next;
			vDel.Free();
		}

		public static void KillFace(Face fDel, Face newLFace)
		{
			if (WrappersManagerImpl.IsPatched(881))
			{
				WrappersManagerImpl.GetPatch(881).__Gen_Wrap_38(fDel, newLFace);
				return;
			}
			Edge anEdge = fDel._anEdge;
			Edge edge = anEdge;
			do
			{
				edge._Lface = newLFace;
				edge = edge._Lnext;
			}
			while (edge != anEdge);
			Face prev = fDel._prev;
			Face next = fDel._next;
			next._prev = prev;
			prev._next = next;
			fDel.Free();
		}

		public static float FaceArea(Face f)
		{
			if (WrappersManagerImpl.IsPatched(900))
			{
				return WrappersManagerImpl.GetPatch(900).__Gen_Wrap_7(f);
			}
			float num = 0f;
			Edge edge = f._anEdge;
			do
			{
				num += (edge._Org._s - edge._Dst._s) * (edge._Org._t + edge._Dst._t);
				edge = edge._Lnext;
			}
			while (edge != f._anEdge);
			return num;
		}
	}
}
