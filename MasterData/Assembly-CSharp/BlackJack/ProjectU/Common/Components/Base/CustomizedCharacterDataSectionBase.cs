using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class CustomizedCharacterDataSectionBase : DataSection
{
	[CompilerGenerated]
	private bool _0024FTb;

	private Dictionary<int, CustomizedCharacterInfo> _0024gTb = new Dictionary<int, CustomizedCharacterInfo>();

	public bool PVPInited
	{
		[CompilerGenerated]
		get
		{
			return _0024FTb;
		}
		[CompilerGenerated]
		set
		{
			_0024FTb = value;
		}
	}

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_CustomizedCharacter;
	}

	public override void ClearInitedData()
	{
		_0024gTb.Clear();
	}

	public void _0024kVc()
	{
		_0024gTb.Clear();
		_0024wHd();
	}

	public int _0024KVc()
	{
		return _0024gTb.Count;
	}

	public IEnumerable<CustomizedCharacterInfo> _0024lVc()
	{
		foreach (KeyValuePair<int, CustomizedCharacterInfo> item in _0024gTb)
		{
			yield return item.Value;
		}
	}

	public bool _0024LVc(int p1)
	{
		return _0024gTb.ContainsKey(p1);
	}

	public CustomizedCharacterInfo _0024mVc(int p1)
	{
		if (!_0024gTb.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024MVc(CustomizedCharacterInfo p1)
	{
		if (p1 != null)
		{
			_0024gTb.set_Item(p1.CharId, p1);
		}
	}

	public void _0024nVc(CustomizedCharacterInfo p1)
	{
		_0024gTb.set_Item(p1.CharId, p1);
		_0024wHd();
	}

	public void _0024NVc(CustomizedCharacterInfo p1)
	{
		if (p1 != null && _0024LVc(p1.CharId))
		{
			_0024gTb.set_Item(p1.CharId, p1);
			_0024wHd();
		}
	}
}
