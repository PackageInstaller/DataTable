using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class PropertiesCalculaterPoolManager
{
	public static readonly PropertiesCalculaterPoolManager Instance = new PropertiesCalculaterPoolManager();

	private Queue<IPropertiesCalculaterPool>[] _0024bl = new Queue<IPropertiesCalculaterPool>[3];

	private PropertiesCalculaterPoolManager()
	{
		for (int i = 0; i < 3; i++)
		{
		}
	}

	public IPropertiesCalculaterPool _0024Rw(PropertiesCalculaterType _1, bool _1)
	{
		int num = (int)_1;
		if (!_1)
		{
			if (_0024bl.Length != 0)
			{
				return _0024bl[num].Dequeue();
			}
			return _1 switch
			{
				PropertiesCalculaterType.PropertiesCalculaterType_Noramal => (IPropertiesCalculaterPool)new PropertiesCalculater.PropertiesCalculaterPoolNormal(), 
				PropertiesCalculaterType.PropertiesCalculaterType_Tiny => new PropertiesCalculater.PropertiesCalculaterPoolTiny(), 
				PropertiesCalculaterType.PropertiesCalculaterType_NoCache => new PropertiesCalculater.PropertiesCalculaterPoolNoCache(), 
				_ => throw new ArgumentOutOfRangeException(_1.ToString(), _1, null), 
			};
		}
		return _1 switch
		{
			PropertiesCalculaterType.PropertiesCalculaterType_Noramal => (IPropertiesCalculaterPool)new PropertiesCalculater.PropertiesCalculaterPoolFakeNormal(), 
			PropertiesCalculaterType.PropertiesCalculaterType_Tiny => new PropertiesCalculater.PropertiesCalculaterPoolFakeTiny(), 
			PropertiesCalculaterType.PropertiesCalculaterType_NoCache => new PropertiesCalculater.PropertiesCalculaterPoolFakeNoCache(), 
			_ => throw new ArgumentOutOfRangeException(_1.ToString(), _1, null), 
		};
	}

	public void _0024sw(IPropertiesCalculaterPool _1)
	{
		if (!_1._0024OpC())
		{
			_0024bl[(int)_1._0024opC()].Enqueue(_1);
		}
	}
}
