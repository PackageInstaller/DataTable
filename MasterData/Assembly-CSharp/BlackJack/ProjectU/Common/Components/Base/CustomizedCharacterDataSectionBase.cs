using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class CustomizedCharacterDataSectionBase : DataSection
{
	[CompilerGenerated]
	private bool _0024Mqb;

	private Dictionary<int, CustomizedCharacterInfo> _0024nqb = new Dictionary<int, CustomizedCharacterInfo>();

	public bool PVPInited
	{
		[CompilerGenerated]
		get
		{
			return _0024Mqb;
		}
		[CompilerGenerated]
		set
		{
			_0024Mqb = value;
		}
	}

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_CustomizedCharacter;
	}

	public override void ClearInitedData()
	{
		_0024nqb.Clear();
	}

	public void _0024uqc()
	{
		_0024nqb.Clear();
		_0024scd();
	}

	public int _0024Uqc()
	{
		return _0024nqb.Count;
	}

	public IEnumerable<CustomizedCharacterInfo> _0024vqc()
	{
		foreach (KeyValuePair<int, CustomizedCharacterInfo> item in _0024nqb)
		{
			yield return item.Value;
		}
	}

	public bool _0024Vqc(int _1)
	{
		return _0024nqb.ContainsKey(_1);
	}

	public CustomizedCharacterInfo _0024wqc(int _1)
	{
		if (!_0024nqb.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024Wqc(CustomizedCharacterInfo _1)
	{
		if (_1 != null)
		{
			_0024nqb.set_Item(_1.CharId, _1);
		}
	}

	public void _0024xqc(CustomizedCharacterInfo _1)
	{
		_0024nqb.set_Item(_1.CharId, _1);
		_0024scd();
	}

	public void _0024Xqc(CustomizedCharacterInfo _1)
	{
		if (_1 != null && _0024Vqc(_1.CharId))
		{
			_0024nqb.set_Item(_1.CharId, _1);
			_0024scd();
		}
	}
}
