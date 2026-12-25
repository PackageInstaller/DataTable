using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class TianDiZhanJiDataSectionBase : DataSection
{
	private Dictionary<int, TianDiZhanJiEntryInfo> _0024cub = new Dictionary<int, TianDiZhanJiEntryInfo>();

	private Dictionary<int, TianDiZhanJiChallengeLevelInfo> _0024Cub = new Dictionary<int, TianDiZhanJiChallengeLevelInfo>();

	private List<int> _0024dub = new List<int>();

	private HashSet<int> _0024Dub = new HashSet<int>();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_TianDiZhanJi;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		_0024cub.Clear();
		_0024Cub.Clear();
		_0024dub.Clear();
		_0024Dub.Clear();
	}

	public IEnumerable<TianDiZhanJiEntryInfo> _0024wWc()
	{
		foreach (KeyValuePair<int, TianDiZhanJiEntryInfo> item in _0024cub)
		{
			yield return item.Value;
		}
	}

	public TianDiZhanJiEntryInfo _0024WWc(int p1)
	{
		if (_0024cub.TryGetValue(p1, out var value))
		{
			return value;
		}
		return null;
	}

	public void _0024xWc(TianDiZhanJiEntryInfo p1)
	{
		if (!_0024cub.ContainsKey(p1.Id))
		{
			_0024cub.Add(p1.Id, p1);
		}
	}

	public IEnumerable<TianDiZhanJiChallengeLevelInfo> _0024XWc()
	{
		foreach (KeyValuePair<int, TianDiZhanJiChallengeLevelInfo> item in _0024Cub)
		{
			yield return item.Value;
		}
	}

	public TianDiZhanJiChallengeLevelInfo _0024yWc(int p1)
	{
		if (_0024Cub.TryGetValue(p1, out var value))
		{
			return value;
		}
		return null;
	}

	public void _0024YWc(TianDiZhanJiChallengeLevelInfo p1)
	{
		if (!_0024Cub.ContainsKey(p1.Id))
		{
			_0024Cub.Add(p1.Id, p1);
		}
	}

	public void _0024zWc(IEnumerable<int> p1)
	{
		_0024dub.Clear();
		_0024dub.AddRange(p1);
	}

	public IEnumerable<int> _0024ZWc()
	{
		return _0024dub;
	}

	public HashSet<int> _0024axc()
	{
		return _0024Dub;
	}

	public bool _0024Axc(int p1)
	{
		return _0024Dub.Add(p1);
	}
}
