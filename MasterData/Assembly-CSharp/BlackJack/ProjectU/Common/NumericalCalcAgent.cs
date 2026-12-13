using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class NumericalCalcAgent
{
	private NumericalId _0024aR;

	private Fix64 _0024AR;

	private LinkedList<INumericalCalcUnit> _0024bR;

	public NumericalCalcAgent(NumericalId _1)
	{
		_0024aR = _1;
	}

	public void _0024FmA(Fix64 _1)
	{
		_0024AR = _1;
		if (_0024bR != null)
		{
			_0024bR.Clear();
		}
	}

	public Fix64 _0024gmA()
	{
		if (_0024bR == null || _0024bR.Count == 0)
		{
			return _0024AR;
		}
		Fix64  = _0024AR;
		for (LinkedListNode<INumericalCalcUnit> linkedListNode = _0024bR.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			INumericalCalcUnit value = linkedListNode.Value;
			if (value._0024XvC() && value._0024zvC() != NumericalCalcUnitLifetime.Success)
			{
				NumericalCalcTool._0024imA(, value._0024yvC(), value._0024YvC(), out );
			}
			if (value._0024zvC() == NumericalCalcUnitLifetime.Once && linkedListNode.Previous == null)
			{
				_0024AR = ;
				value._0024ZvC(NumericalCalcUnitLifetime.Success);
			}
			if (value._0024zvC() == NumericalCalcUnitLifetime.Success)
			{
				_0024bR.Remove(linkedListNode);
			}
		}
		return ;
	}

	public void _0024GmA(NumericalALG _1, Fix64 _1)
	{
		if (_0024bR != null && _0024bR.Count > 0)
		{
			NumericalCalcUnit numericalCalcUnit = new NumericalCalcUnit(_0024aR, _1, _1);
			_0024hmA(numericalCalcUnit);
		}
		else
		{
			NumericalCalcTool._0024imA(_0024AR, _1, _1, out _0024AR);
		}
	}

	private void _0024hmA(INumericalCalcUnit _1)
	{
		if (_0024bR == null)
		{
			_0024bR = new LinkedList<INumericalCalcUnit>();
		}
		_0024bR.AddLast(_1);
	}
}
