using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;

namespace StringToLambda;

[Serializable]
[AKKEFECJKHH]
[DebuggerDisplay("{ToString()}")]
[DebuggerStepThrough]
public class SymbolParseResult : ReadOnlyCollection<NMACNIOGHKJ>
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int _maxIndex;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int _lastIndex;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private int _index = -1;

	public int Index
	{
		get
		{
			return _index;
		}
		private set
		{
			_lastIndex = _index;
			_index = value;
		}
	}

	public NMACNIOGHKJ Current
	{
		get
		{
			if (Index < 0 || Index > _maxIndex)
			{
				return NMACNIOGHKJ.KCACOICILOO;
			}
			return base.get_Item(Index);
		}
	}

	private string StringExpression => string.Join(" ", this);

	public void IMCEAAIMCFL(int CCFNJIAIHMB = 1)
	{
		CCFNJIAIHMB = Index + CCFNJIAIHMB;
		HHFNPKKIECH(CCFNJIAIHMB);
		Index = CCFNJIAIHMB;
	}

	[CompilerGenerated]
	private bool JHFNFJAJPAB(NMACNIOGHKJ PDHMIFOADMN)
	{
		return PDHMIFOADMN.JGHOMMNALCB < Current.JGHOMMNALCB;
	}

	public NMACNIOGHKJ MCHDLFOLIFB()
	{
		if (PBLGAODIMCH(out var FLJLLILPOHI, Index + 1))
		{
			return FLJLLILPOHI;
		}
		return NMACNIOGHKJ.KCACOICILOO;
	}

	private void HHFNPKKIECH(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE > _maxIndex)
		{
			throw new IndexOutOfRangeException();
		}
	}

	public void JILPEABJIEJ(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < -1 || JFDBEBMJNEE > _maxIndex)
		{
			throw new IndexOutOfRangeException();
		}
		Index = JFDBEBMJNEE;
	}

	public NMACNIOGHKJ HNBLIDDFDFM(int CCFNJIAIHMB = 1)
	{
		if (KEHPMKIBNHN(out var FLJLLILPOHI, Index + CCFNJIAIHMB))
		{
			return FLJLLILPOHI;
		}
		return NMACNIOGHKJ.KCACOICILOO;
	}

	private bool KEHPMKIBNHN(out NMACNIOGHKJ FLJLLILPOHI, int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE > _maxIndex)
		{
			FLJLLILPOHI = NMACNIOGHKJ.KCACOICILOO;
			return false;
		}
		FLJLLILPOHI = base.get_Item(JFDBEBMJNEE);
		return true;
	}

	internal SymbolParseResult()
		: base((IList<NMACNIOGHKJ>)new List<NMACNIOGHKJ>())
	{
	}

	public bool NOIJJHDPKHL(HJAGEPFGBJC ILGGMIAAAPG, int CCFNJIAIHMB = 1, bool LMCIONGHGMK = false)
	{
		bool flag = HNBLIDDFDFM(CCFNJIAIHMB).GPNEDNDNELJ == ILGGMIAAAPG;
		if (!flag & LMCIONGHGMK)
		{
			throw new ApplicationException($"next is not {ILGGMIAAAPG}");
		}
		return flag;
	}

	public override string ToString()
	{
		return string.Join(" ", this.TakeWhile((NMACNIOGHKJ PDHMIFOADMN) => PDHMIFOADMN.JGHOMMNALCB < Current.JGHOMMNALCB));
	}

	private bool PBLGAODIMCH(out NMACNIOGHKJ FLJLLILPOHI, int JFDBEBMJNEE)
	{
		bool flag = KEHPMKIBNHN(out FLJLLILPOHI, JFDBEBMJNEE);
		if (flag)
		{
			Index = JFDBEBMJNEE;
		}
		return flag;
	}

	internal SymbolParseResult(IList<NMACNIOGHKJ> JPFCMHEDDEJ)
		: base(JPFCMHEDDEJ)
	{
		_maxIndex = JPFCMHEDDEJ.Count - 1;
	}

	public IList<NMACNIOGHKJ> JOIMNLCEKMI(Func<NMACNIOGHKJ, bool> LDGMPMNJILM)
	{
		List<NMACNIOGHKJ> list = new List<NMACNIOGHKJ>();
		while (!LDGMPMNJILM(Current) || Current.GPNEDNDNELJ == HJAGEPFGBJC.End)
		{
			list.Add(MCHDLFOLIFB());
		}
		return list;
	}

	public bool GLKILKINNEK(HJAGEPFGBJC ILGGMIAAAPG, bool LMCIONGHGMK = false)
	{
		bool flag = MCHDLFOLIFB().GPNEDNDNELJ == ILGGMIAAAPG;
		if (!flag & LMCIONGHGMK)
		{
			throw new ApplicationException($"next is not {ILGGMIAAAPG}");
		}
		return flag;
	}
}
