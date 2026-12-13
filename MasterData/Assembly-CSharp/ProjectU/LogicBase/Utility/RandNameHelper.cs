using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace ProjectU.LogicBase.Utility;

public class RandNameHelper
{
	private Random _0024Hf;

	public RandNameHelper(Random _1 = null)
	{
		if (_1 == null)
		{
			_0024Hf = new Random();
		}
		else
		{
			_0024Hf = _1;
		}
	}

	public string _0024Rf()
	{
		Dictionary<int, ConfigDataRandomFirstNameInfo> allConfigDataRandomFirstNameInfo = ConfigDataLoader.Instance.GetAllConfigDataRandomFirstNameInfo();
		Dictionary<int, ConfigDataRandomSecondNameInfo> allConfigDataRandomSecondNameInfo = ConfigDataLoader.Instance.GetAllConfigDataRandomSecondNameInfo();
		Dictionary<int, ConfigDataRandomThirdNameInfo> allConfigDataRandomThirdNameInfo = ConfigDataLoader.Instance.GetAllConfigDataRandomThirdNameInfo();
		string firstName = allConfigDataRandomFirstNameInfo.get_Item(_0024Hf.Next(1, allConfigDataRandomFirstNameInfo.Count)).FirstName;
		string firstName2 = allConfigDataRandomSecondNameInfo.get_Item(_0024Hf.Next(1, allConfigDataRandomSecondNameInfo.Count)).FirstName;
		string firstName3 = allConfigDataRandomThirdNameInfo.get_Item(_0024Hf.Next(1, allConfigDataRandomThirdNameInfo.Count)).FirstName;
		return _0024Hf.Next(0, 4) switch
		{
			0 => firstName + firstName2, 
			1 => firstName + firstName3, 
			2 => firstName + firstName2 + firstName3, 
			3 => firstName + firstName3 + firstName2, 
			_ => "", 
		};
	}
}
