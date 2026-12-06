using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;

[DefaultMember("Item")]
internal class HBPBNBAHENN : MHENBDMLMAE
{
	private HBPBNBAHENN NMMILDIJDLE;

	private readonly Dictionary<ParameterExpression, object> MHJJIJFELHB = new Dictionary<ParameterExpression, object>();

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public object JOKJKBCBJAG(ParameterExpression JJHIEGJDPCP)
	{
		if (MHJJIJFELHB.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return value;
		}
		if (NMMILDIJDLE != null)
		{
			return NMMILDIJDLE.JOKJKBCBJAG(JJHIEGJDPCP);
		}
		throw new InvalidOperationException("Parameter not defined.");
	}

	public void HPBNKJPDKIC(ParameterExpression JJHIEGJDPCP, object IMBDBDFDNLH)
	{
		if (MHJJIJFELHB.ContainsKey(JJHIEGJDPCP))
		{
			MHJJIJFELHB.set_Item(JJHIEGJDPCP, value);
			return;
		}
		if (NMMILDIJDLE != null)
		{
			NMMILDIJDLE.HPBNKJPDKIC(JJHIEGJDPCP, value);
			return;
		}
		throw new KeyNotFoundException();
	}

	public void HBADCEFODGB(ParameterExpression ECIOFFPAHHJ, object IMBDBDFDNLH)
	{
		MHJJIJFELHB.set_Item(ECIOFFPAHHJ, IMBDBDFDNLH);
	}

	public void Clear()
	{
		NMMILDIJDLE = null;
		MHJJIJFELHB.Clear();
	}

	public void BJCNBBJMMDG(HBPBNBAHENN NMMILDIJDLE)
	{
		this.NMMILDIJDLE = NMMILDIJDLE;
	}

	public bool HJIKLJHBBCE(ParameterExpression JJHIEGJDPCP)
	{
		if (!MHJJIJFELHB.ContainsKey(JJHIEGJDPCP))
		{
			if (NMMILDIJDLE != null)
			{
				return NMMILDIJDLE.HJIKLJHBBCE(JJHIEGJDPCP);
			}
			return false;
		}
		return true;
	}
}
