using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public class PropertiesCalculaterPoolManager
{
	public static readonly PropertiesCalculaterPoolManager Instance = new PropertiesCalculaterPoolManager();

	private Queue<IPropertiesCalculaterPool>[] _0024Bl = new Queue<IPropertiesCalculaterPool>[3];

	private PropertiesCalculaterPoolManager()
	{
		for (int i = 0; i < 3; i++)
		{
		}
	}

	public IPropertiesCalculaterPool _0024tw(PropertiesCalculaterType p1, bool p2)
	{
		int num = (int)p1;
		if (!p2)
		{
			if (_0024Bl.Length != 0)
			{
				return _0024Bl[num].Dequeue();
			}
			return p1 switch
			{
				PropertiesCalculaterType.PropertiesCalculaterType_Noramal => (IPropertiesCalculaterPool)new PropertiesCalculater.PropertiesCalculaterPoolNormal(), 
				PropertiesCalculaterType.PropertiesCalculaterType_Tiny => new PropertiesCalculater.PropertiesCalculaterPoolTiny(), 
				PropertiesCalculaterType.PropertiesCalculaterType_NoCache => new PropertiesCalculater.PropertiesCalculaterPoolNoCache(), 
				_ => throw new ArgumentOutOfRangeException(p1.ToString(), p1, null), 
			};
		}
		return p1 switch
		{
			PropertiesCalculaterType.PropertiesCalculaterType_Noramal => (IPropertiesCalculaterPool)new PropertiesCalculater.PropertiesCalculaterPoolFakeNormal(), 
			PropertiesCalculaterType.PropertiesCalculaterType_Tiny => new PropertiesCalculater.PropertiesCalculaterPoolFakeTiny(), 
			PropertiesCalculaterType.PropertiesCalculaterType_NoCache => new PropertiesCalculater.PropertiesCalculaterPoolFakeNoCache(), 
			_ => throw new ArgumentOutOfRangeException(p1.ToString(), p1, null), 
		};
	}

	public void _0024Tw(IPropertiesCalculaterPool p1)
	{
		if (!p1._0024nqC())
		{
			_0024Bl[(int)p1._0024MqC()].Enqueue(p1);
		}
	}
}
