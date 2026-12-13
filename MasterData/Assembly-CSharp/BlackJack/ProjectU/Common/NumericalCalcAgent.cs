using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class NumericalCalcAgent
{
	private NumericalId _0024wr;

	private Fix64 _0024Wr;

	private LinkedList<INumericalCalcUnit> _0024xr;

	public NumericalCalcAgent(NumericalId _1)
	{
		_0024wr = _1;
	}

	public void _0024bmA(Fix64 _1)
	{
		_0024Wr = _1;
		if (_0024xr != null)
		{
			_0024xr.Clear();
		}
	}

	public Fix64 _0024BmA()
	{
		if (_0024xr == null || _0024xr.Count == 0)
		{
			return _0024Wr;
		}
		Fix64  = _0024Wr;
		for (LinkedListNode<INumericalCalcUnit> linkedListNode = _0024xr.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			INumericalCalcUnit value = linkedListNode.Value;
			if (value._0024vQC() && value._0024WQC() != NumericalCalcUnitLifetime.Success)
			{
				NumericalCalcTool._0024DmA(, value._0024VQC(), value._0024wQC(), out );
			}
			if (value._0024WQC() == NumericalCalcUnitLifetime.Once && linkedListNode.Previous == null)
			{
				_0024Wr = ;
				value._0024xQC(NumericalCalcUnitLifetime.Success);
			}
			if (value._0024WQC() == NumericalCalcUnitLifetime.Success)
			{
				_0024xr.Remove(linkedListNode);
			}
		}
		return ;
	}

	public void _0024cmA(NumericalALG _1, Fix64 _1)
	{
		if (_0024xr != null && _0024xr.Count > 0)
		{
			NumericalCalcUnit numericalCalcUnit = new NumericalCalcUnit(_0024wr, _1, _1);
			_0024CmA(numericalCalcUnit);
		}
		else
		{
			NumericalCalcTool._0024DmA(_0024Wr, _1, _1, out _0024Wr);
		}
	}

	private void _0024CmA(INumericalCalcUnit _1)
	{
		if (_0024xr == null)
		{
			_0024xr = new LinkedList<INumericalCalcUnit>();
		}
		_0024xr.AddLast(_1);
	}
}
