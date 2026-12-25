using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class NumericalCalcAgent
{
	private NumericalId _0024kR;

	private Fix64 _0024KR;

	private LinkedList<INumericalCalcUnit> _0024lR;

	public NumericalCalcAgent(NumericalId p1)
	{
		_0024kR = p1;
	}

	public void _0024VmA(Fix64 p1)
	{
		_0024KR = p1;
		if (_0024lR != null)
		{
			_0024lR.Clear();
		}
	}

	public Fix64 _0024wmA()
	{
		if (_0024lR == null || _0024lR.Count == 0)
		{
			return _0024KR;
		}
		Fix64 p = _0024KR;
		for (LinkedListNode<INumericalCalcUnit> linkedListNode = _0024lR.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			INumericalCalcUnit value = linkedListNode.Value;
			if (value._0024ywC() && value._0024ZwC() != NumericalCalcUnitLifetime.Success)
			{
				NumericalCalcTool._0024ymA(p, value._0024YwC(), value._0024zwC(), out p);
			}
			if (value._0024ZwC() == NumericalCalcUnitLifetime.Once && linkedListNode.Previous == null)
			{
				_0024KR = p;
				value._0024aWC(NumericalCalcUnitLifetime.Success);
			}
			if (value._0024ZwC() == NumericalCalcUnitLifetime.Success)
			{
				_0024lR.Remove(linkedListNode);
			}
		}
		return p;
	}

	public void _0024WmA(NumericalALG p1, Fix64 p2)
	{
		if (_0024lR != null && _0024lR.Count > 0)
		{
			NumericalCalcUnit p3 = new NumericalCalcUnit(_0024kR, p1, p2);
			_0024xmA(p3);
		}
		else
		{
			NumericalCalcTool._0024ymA(_0024KR, p1, p2, out _0024KR);
		}
	}

	private void _0024xmA(INumericalCalcUnit p1)
	{
		if (_0024lR == null)
		{
			_0024lR = new LinkedList<INumericalCalcUnit>();
		}
		_0024lR.AddLast(p1);
	}
}
