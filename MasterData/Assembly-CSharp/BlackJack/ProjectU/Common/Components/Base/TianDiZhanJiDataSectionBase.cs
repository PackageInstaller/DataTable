using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class TianDiZhanJiDataSectionBase : DataSection
{
	private Dictionary<int, TianDiZhanJiEntryInfo> _0024FTb = new Dictionary<int, TianDiZhanJiEntryInfo>();

	private Dictionary<int, TianDiZhanJiChallengeLevelInfo> _0024gTb = new Dictionary<int, TianDiZhanJiChallengeLevelInfo>();

	private List<int> _0024GTb = new List<int>();

	private HashSet<int> _0024hTb = new HashSet<int>();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_TianDiZhanJi;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		_0024FTb.Clear();
		_0024gTb.Clear();
		_0024GTb.Clear();
		_0024hTb.Clear();
	}

	public IEnumerable<TianDiZhanJiEntryInfo> _0024bwc()
	{
		foreach (KeyValuePair<int, TianDiZhanJiEntryInfo> item in _0024FTb)
		{
			yield return item.Value;
		}
	}

	public TianDiZhanJiEntryInfo _0024Bwc(int _1)
	{
		if (_0024FTb.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	public void _0024cwc(TianDiZhanJiEntryInfo _1)
	{
		if (!_0024FTb.ContainsKey(_1.Id))
		{
			_0024FTb.Add(_1.Id, _1);
		}
	}

	public IEnumerable<TianDiZhanJiChallengeLevelInfo> _0024Cwc()
	{
		foreach (KeyValuePair<int, TianDiZhanJiChallengeLevelInfo> item in _0024gTb)
		{
			yield return item.Value;
		}
	}

	public TianDiZhanJiChallengeLevelInfo _0024dwc(int _1)
	{
		if (_0024gTb.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	public void _0024Dwc(TianDiZhanJiChallengeLevelInfo _1)
	{
		if (!_0024gTb.ContainsKey(_1.Id))
		{
			_0024gTb.Add(_1.Id, _1);
		}
	}

	public void _0024ewc(IEnumerable<int> _1)
	{
		_0024GTb.Clear();
		_0024GTb.AddRange(_1);
	}

	public IEnumerable<int> _0024Ewc()
	{
		return _0024GTb;
	}

	public HashSet<int> _0024fwc()
	{
		return _0024hTb;
	}

	public bool _0024Fwc(int _1)
	{
		return _0024hTb.Add(_1);
	}
}
