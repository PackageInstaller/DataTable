using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

internal sealed class OIMADJONCLP
{
	[CompilerGenerated]
	private sealed class JKIHFLKBHHG : IEnumerable<BIKNDHFJJJP>, IEnumerable, IEnumerator<BIKNDHFJJJP>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private BIKNDHFJJJP _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public OIMADJONCLP _003C_003E4__this;

		private Dictionary<int, BIKNDHFJJJP>.ValueCollection.Enumerator _003C_003E7__wrap1;

		private Dictionary<long, BIKNDHFJJJP>.ValueCollection.Enumerator _003C_003E7__wrap2;

		BIKNDHFJJJP IEnumerator<BIKNDHFJJJP>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 0 (out-of-bounds)*/;
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 0 (out-of-bounds)*/;
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			switch (_003C_003E1__state)
			{
			case -3:
			case 1:
				try
				{
					break;
				}
				finally
				{
					CFLOAMBEKHM();
				}
			case -4:
			case 2:
				try
				{
					break;
				}
				finally
				{
					LPPHLEGPGFA();
				}
			case -2:
			case -1:
			case 0:
				break;
			}
		}

		private void CFLOAMBEKHM()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				OIMADJONCLP oIMADJONCLP = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = oIMADJONCLP.JBAJGAAGBNA.Values.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_0077;
				case 1:
					_003C_003E1__state = -3;
					goto IL_0077;
				case 2:
					{
						_003C_003E1__state = -4;
						break;
					}
					IL_0077:
					if (_003C_003E7__wrap1.MoveNext())
					{
						BIKNDHFJJJP current = _003C_003E7__wrap1.Current;
						_003C_003E2__current = current;
						_003C_003E1__state = 1;
						return true;
					}
					CFLOAMBEKHM();
					_003C_003E7__wrap1 = default;
					_003C_003E7__wrap2 = oIMADJONCLP.OIEIGFNMGHG.Values.GetEnumerator();
					_003C_003E1__state = -4;
					break;
				}
				if (_003C_003E7__wrap2.MoveNext())
				{
					BIKNDHFJJJP current2 = _003C_003E7__wrap2.Current;
					_003C_003E2__current = current2;
					_003C_003E1__state = 2;
					return true;
				}
				LPPHLEGPGFA();
				_003C_003E7__wrap2 = default;
				return false;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		public JKIHFLKBHHG(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		IEnumerator<BIKNDHFJJJP> IEnumerable<BIKNDHFJJJP>.GetEnumerator()
		{
			JKIHFLKBHHG result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new JKIHFLKBHHG(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			return result;
		}

		private void LPPHLEGPGFA()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap2/*cast due to constrained. prefix*/).Dispose();
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<BIKNDHFJJJP>)this).GetEnumerator();
		}
	}

	private readonly Dictionary<int, BIKNDHFJJJP> JBAJGAAGBNA = new Dictionary<int, BIKNDHFJJJP>();

	private readonly Dictionary<long, BIKNDHFJJJP> OIEIGFNMGHG = new Dictionary<long, BIKNDHFJJJP>();

	private long KJEECAJHDEA = 1L;

	public IEnumerable<BIKNDHFJJJP> DJNJEKPMEHP => OIEIGFNMGHG.Values;

	public int NMNCNFPDCDO => OIEIGFNMGHG.Count;

	public IEnumerable<BIKNDHFJJJP> JKLDBCGPGKM
	{
		[IteratorStateMachine(typeof(JKIHFLKBHHG))]
		get
		{
			//yield-return decompiler failed: Could not find currentField
			return new JKIHFLKBHHG(-2)
			{
				_003C_003E4__this = this
			};
		}
	}

	public int PLOJGEPEHHL => JBAJGAAGBNA.Count + OIEIGFNMGHG.Count;

	public int FHPPIOJGJHN
	{
		get
		{
			int num = 0;
			foreach (BIKNDHFJJJP item in JKLDBCGPGKM)
			{
				num += item.OFFJPDGKNDL.BHAMKEMOGPE.Length;
			}
			return num;
		}
	}

	public int CDIPGKGEIPH
	{
		get
		{
			int num = 0;
			foreach (BIKNDHFJJJP item in JKLDBCGPGKM)
			{
				num += item.OFFJPDGKNDL.ILMGCCFPDEN.Length;
			}
			return num;
		}
	}

	public bool PPMOAAOHGNG(long IHCHOJFOAAJ)
	{
		return OIEIGFNMGHG.Remove(IHCHOJFOAAJ);
	}

	public bool EJFKOLNJNDA(int IHCHOJFOAAJ, out BIKNDHFJJJP ANFEFIIFDKN)
	{
		return JBAJGAAGBNA.TryGetValue(IHCHOJFOAAJ, out ANFEFIIFDKN);
	}

	public OIMADJONCLP JBJALKJPLDI()
	{
		return new OIMADJONCLP
		{
			KJEECAJHDEA = KJEECAJHDEA
		};
	}

	private static GroundAlignedGridInteractionRule NGFLDCFLLPJ(IList<GroundAlignedGridInteractionRule> GJNOEOFKJBL, int OEGKGAFFDKL, int AELCNKBMPLD, GOOAOGCPNHL.ANHBHIAOMMH GLCCCIMHHDB)
	{
		if (GJNOEOFKJBL == null)
		{
			return null;
		}
		foreach (GroundAlignedGridInteractionRule item in GJNOEOFKJBL)
		{
			GLCCCIMHHDB.PCNIAOLNFKG();
			if (item != null && ((item.existingMaterialId == OEGKGAFFDKL && item.incomingMaterialId == AELCNKBMPLD) || (item.matchBothOrders && item.existingMaterialId == AELCNKBMPLD && item.incomingMaterialId == OEGKGAFFDKL)))
			{
				return item;
			}
		}
		return null;
	}

	public OIMADJONCLP MIAONEDPMMA()
	{
		OIMADJONCLP oIMADJONCLP = new OIMADJONCLP();
		foreach (KeyValuePair<int, BIKNDHFJJJP> item in JBAJGAAGBNA)
		{
			oIMADJONCLP.JBAJGAAGBNA.Add(item.Key, item.Value);
		}
		foreach (KeyValuePair<long, BIKNDHFJJJP> item2 in OIEIGFNMGHG)
		{
			oIMADJONCLP.OIEIGFNMGHG.Add(item2.Key, item2.Value);
		}
		oIMADJONCLP.KJEECAJHDEA = KJEECAJHDEA;
		return oIMADJONCLP;
	}

	public bool ECEOPHMNMBO(OIMADJONCLP FAGMGGJEEDO)
	{
		if (this == FAGMGGJEEDO)
		{
			return true;
		}
		if (JBAJGAAGBNA.Count != FAGMGGJEEDO.JBAJGAAGBNA.Count || OIEIGFNMGHG.Count != FAGMGGJEEDO.OIEIGFNMGHG.Count || KJEECAJHDEA != FAGMGGJEEDO.KJEECAJHDEA)
		{
			return false;
		}
		foreach (KeyValuePair<int, BIKNDHFJJJP> item in JBAJGAAGBNA)
		{
			if (!FAGMGGJEEDO.JBAJGAAGBNA.TryGetValue(item.Key, out var value) || item.Value != value)
			{
				return false;
			}
		}
		foreach (KeyValuePair<long, BIKNDHFJJJP> item2 in OIEIGFNMGHG)
		{
			if (!FAGMGGJEEDO.OIEIGFNMGHG.TryGetValue(item2.Key, out var value2) || item2.Value != value2)
			{
				return false;
			}
		}
		return true;
	}

	public void BPHECINOEEH(int IHCHOJFOAAJ)
	{
		JBAJGAAGBNA.Remove(IHCHOJFOAAJ);
	}

	public void DKHKKHCLHCD(GroundAlignedGridCircleData LJCDACMECBD)
	{
		if (JBAJGAAGBNA.TryGetValue(LJCDACMECBD.circleId, out var value))
		{
			JBAJGAAGBNA.set_Item(LJCDACMECBD.circleId, new BIKNDHFJJJP(LJCDACMECBD, value.OFFJPDGKNDL, value.NBOLBBCBGIB, value.FLDNMCBJCLG, value.DLOLKLOKGHI));
		}
	}

	public bool KBKAIPBMPCC(OIMADJONCLP FAGMGGJEEDO)
	{
		if (JBAJGAAGBNA.Count != FAGMGGJEEDO.JBAJGAAGBNA.Count || OIEIGFNMGHG.Count != FAGMGGJEEDO.OIEIGFNMGHG.Count || KJEECAJHDEA != FAGMGGJEEDO.KJEECAJHDEA)
		{
			return false;
		}
		foreach (KeyValuePair<int, BIKNDHFJJJP> item in JBAJGAAGBNA)
		{
			if (!FAGMGGJEEDO.JBAJGAAGBNA.TryGetValue(item.Key, out var value) || item.Value.OFFJPDGKNDL != value.OFFJPDGKNDL)
			{
				return false;
			}
		}
		foreach (KeyValuePair<long, BIKNDHFJJJP> item2 in OIEIGFNMGHG)
		{
			if (!FAGMGGJEEDO.OIEIGFNMGHG.TryGetValue(item2.Key, out var value2) || item2.Value != value2)
			{
				return false;
			}
		}
		return true;
	}

	internal void FONGKFPGCNB(GroundAlignedGridCircleData LJCDACMECBD, GOOAOGCPNHL OFFJPDGKNDL)
	{
		JBAJGAAGBNA.Add(LJCDACMECBD.circleId, new BIKNDHFJJJP(LJCDACMECBD, OFFJPDGKNDL, 0L, 0, 0L));
	}

	public void GEJKLCDDLFK()
	{
		OIEIGFNMGHG.Clear();
	}

	public void CPHAJOBJLKL(GroundAlignedGridCircleData LJCDACMECBD, GOOAOGCPNHL.ANHBHIAOMMH GLCCCIMHHDB, IList<GroundAlignedGridInteractionRule> GJNOEOFKJBL, Func<BIKNDHFJJJP, GOOAOGCPNHL, GOOAOGCPNHL> LNGKBOKHIDG)
	{
		GOOAOGCPNHL gOOAOGCPNHL = GOOAOGCPNHL.KJGKNNEDDOD(LJCDACMECBD);
		GOOAOGCPNHL gOOAOGCPNHL2 = gOOAOGCPNHL;
		List<BIKNDHFJJJP> list = new List<BIKNDHFJJJP>();
		foreach (BIKNDHFJJJP item in JKLDBCGPGKM)
		{
			GLCCCIMHHDB.PCNIAOLNFKG();
			if (item.LJCDACMECBD.materialId != LJCDACMECBD.materialId && item.OFFJPDGKNDL.DFADCJIPDON.FDKPODBCEFD(gOOAOGCPNHL.DFADCJIPDON))
			{
				list.Add(item);
			}
		}
		list.Sort(BIKNDHFJJJP.KFFFOLPGEBE);
		GOOAOGCPNHL mDANKFBCFDK = gOOAOGCPNHL;
		List<BIKNDHFJJJP> list2 = new List<BIKNDHFJJJP>();
		foreach (BIKNDHFJJJP item2 in list)
		{
			GOOAOGCPNHL gOOAOGCPNHL3 = LNGKBOKHIDG(item2, gOOAOGCPNHL);
			if (gOOAOGCPNHL3.ACICCCDGLIF)
			{
				continue;
			}
			GroundAlignedGridInteractionRule groundAlignedGridInteractionRule = NGFLDCFLLPJ(GJNOEOFKJBL, item2.LJCDACMECBD.materialId, LJCDACMECBD.materialId, GLCCCIMHHDB);
			AMEMNPCAILJ num = groundAlignedGridInteractionRule?.operation ?? AMEMNPCAILJ.Cancel;
			if (num != AMEMNPCAILJ.IncomingWins)
			{
				gOOAOGCPNHL2 = GOOAOGCPNHL.CJLLBBJILPI(gOOAOGCPNHL2, gOOAOGCPNHL3, GLCCCIMHHDB);
			}
			if (num == AMEMNPCAILJ.Fuse)
			{
				GOOAOGCPNHL gOOAOGCPNHL4 = GOOAOGCPNHL.OLKBNJGGEAD(mDANKFBCFDK, gOOAOGCPNHL3, GLCCCIMHHDB);
				if (!gOOAOGCPNHL4.ACICCCDGLIF)
				{
					if (KJEECAJHDEA == long.MaxValue)
					{
						throw new InvalidOperationException("Reaction ID capacity exceeded.");
					}
					GroundAlignedGridCircleData lJCDACMECBD = LJCDACMECBD;
					lJCDACMECBD.materialId = groundAlignedGridInteractionRule.resultMaterialId;
					list2.Add(new BIKNDHFJJJP(lJCDACMECBD, gOOAOGCPNHL4, KJEECAJHDEA++, item2.LJCDACMECBD.circleId, item2.NBOLBBCBGIB));
				}
			}
			if (GJNOEOFKJBL != null && GJNOEOFKJBL.Count > 0)
			{
				mDANKFBCFDK = GOOAOGCPNHL.CJLLBBJILPI(mDANKFBCFDK, gOOAOGCPNHL3, GLCCCIMHHDB);
			}
			if (num == AMEMNPCAILJ.ExistingWins)
			{
				continue;
			}
			GOOAOGCPNHL gOOAOGCPNHL5 = GOOAOGCPNHL.CJLLBBJILPI(item2.OFFJPDGKNDL, gOOAOGCPNHL3, GLCCCIMHHDB);
			if (item2.NBOLBBCBGIB != 0L)
			{
				if (gOOAOGCPNHL5.ACICCCDGLIF)
				{
					OIEIGFNMGHG.Remove(item2.NBOLBBCBGIB);
				}
				else
				{
					OIEIGFNMGHG.set_Item(item2.NBOLBBCBGIB, item2.EFLAHLHJCBB(gOOAOGCPNHL5));
				}
			}
			else if (gOOAOGCPNHL5.ACICCCDGLIF)
			{
				JBAJGAAGBNA.Remove(item2.LJCDACMECBD.circleId);
			}
			else if (gOOAOGCPNHL5 != item2.OFFJPDGKNDL)
			{
				JBAJGAAGBNA.set_Item(item2.LJCDACMECBD.circleId, item2.EFLAHLHJCBB(gOOAOGCPNHL5));
			}
		}
		if (!gOOAOGCPNHL2.ACICCCDGLIF)
		{
			JBAJGAAGBNA.Add(LJCDACMECBD.circleId, new BIKNDHFJJJP(LJCDACMECBD, gOOAOGCPNHL2, 0L, 0, 0L));
		}
		foreach (BIKNDHFJJJP item3 in list2)
		{
			OIEIGFNMGHG.Add(item3.NBOLBBCBGIB, item3);
		}
		if (FHPPIOJGJHN > 4096)
		{
			throw new InvalidOperationException("Effective state exceeds the 4096 boundary primitive budget.");
		}
	}
}
