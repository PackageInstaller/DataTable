using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class CustomizedCharacterDataSectionBase : DataSection
{
	[CompilerGenerated]
	private bool _0024jtb;

	private Dictionary<int, CustomizedCharacterInfo> _0024Jtb = new Dictionary<int, CustomizedCharacterInfo>();

	public bool PVPInited
	{
		[CompilerGenerated]
		get
		{
			return _0024jtb;
		}
		[CompilerGenerated]
		set
		{
			_0024jtb = value;
		}
	}

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_CustomizedCharacter;
	}

	public override void ClearInitedData()
	{
		_0024Jtb.Clear();
	}

	public void _0024pUc()
	{
		_0024Jtb.Clear();
		_0024uGd();
	}

	public int _0024PUc()
	{
		return _0024Jtb.Count;
	}

	public IEnumerable<CustomizedCharacterInfo> _0024qUc()
	{
		foreach (KeyValuePair<int, CustomizedCharacterInfo> item in _0024Jtb)
		{
			yield return item.Value;
		}
	}

	public bool _0024QUc(int _1)
	{
		return _0024Jtb.ContainsKey(_1);
	}

	public CustomizedCharacterInfo _0024rUc(int _1)
	{
		if (!_0024Jtb.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024RUc(CustomizedCharacterInfo _1)
	{
		if (_1 != null)
		{
			_0024Jtb.set_Item(_1.CharId, _1);
		}
	}

	public void _0024sUc(CustomizedCharacterInfo _1)
	{
		_0024Jtb.set_Item(_1.CharId, _1);
		_0024uGd();
	}

	public void _0024SUc(CustomizedCharacterInfo _1)
	{
		if (_1 != null && _0024QUc(_1.CharId))
		{
			_0024Jtb.set_Item(_1.CharId, _1);
			_0024uGd();
		}
	}
}
