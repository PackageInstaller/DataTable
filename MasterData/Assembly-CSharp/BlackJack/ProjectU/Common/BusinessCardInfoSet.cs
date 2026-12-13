using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class BusinessCardInfoSet
{
	[CompilerGenerated]
	private string _0024ybA;

	public Dictionary<BusinessCardDisPlayCharacterSite, int> DisplayCharacterIdDic = new Dictionary<BusinessCardDisPlayCharacterSite, int>();

	public string Desc
	{
		[CompilerGenerated]
		get
		{
			return _0024ybA;
		}
		[CompilerGenerated]
		set
		{
			_0024ybA = value;
		}
	}
}
