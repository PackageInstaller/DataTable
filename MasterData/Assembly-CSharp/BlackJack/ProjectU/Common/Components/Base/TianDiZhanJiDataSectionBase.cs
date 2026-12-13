using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class TianDiZhanJiDataSectionBase : DataSection
{
	private Dictionary<int, TianDiZhanJiEntryInfo> _0024IQb = new Dictionary<int, TianDiZhanJiEntryInfo>();

	private Dictionary<int, TianDiZhanJiChallengeLevelInfo> _0024jQb = new Dictionary<int, TianDiZhanJiChallengeLevelInfo>();

	private List<int> _0024JQb = new List<int>();

	private HashSet<int> _0024kQb = new HashSet<int>();

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_TianDiZhanJi;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		_0024IQb.Clear();
		_0024jQb.Clear();
		_0024JQb.Clear();
		_0024kQb.Clear();
	}

	public IEnumerable<TianDiZhanJiEntryInfo> _0024gRc()
	{
		foreach (KeyValuePair<int, TianDiZhanJiEntryInfo> item in _0024IQb)
		{
			yield return item.Value;
		}
	}

	public TianDiZhanJiEntryInfo _0024GRc(int _1)
	{
		if (_0024IQb.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	public void _0024hRc(TianDiZhanJiEntryInfo _1)
	{
		if (!_0024IQb.ContainsKey(_1.Id))
		{
			_0024IQb.Add(_1.Id, _1);
		}
	}

	public IEnumerable<TianDiZhanJiChallengeLevelInfo> _0024HRc()
	{
		foreach (KeyValuePair<int, TianDiZhanJiChallengeLevelInfo> item in _0024jQb)
		{
			yield return item.Value;
		}
	}

	public TianDiZhanJiChallengeLevelInfo _0024iRc(int _1)
	{
		if (_0024jQb.TryGetValue(_1, out var value))
		{
			return value;
		}
		return null;
	}

	public void _0024IRc(TianDiZhanJiChallengeLevelInfo _1)
	{
		if (!_0024jQb.ContainsKey(_1.Id))
		{
			_0024jQb.Add(_1.Id, _1);
		}
	}

	public void _0024jRc(IEnumerable<int> _1)
	{
		_0024JQb.Clear();
		_0024JQb.AddRange(_1);
	}

	public IEnumerable<int> _0024JRc()
	{
		return _0024JQb;
	}

	public HashSet<int> _0024kRc()
	{
		return _0024kQb;
	}

	public bool _0024KRc(int _1)
	{
		return _0024kQb.Add(_1);
	}
}
