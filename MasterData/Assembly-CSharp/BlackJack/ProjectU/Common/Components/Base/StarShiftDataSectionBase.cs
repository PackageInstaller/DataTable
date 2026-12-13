using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class StarShiftDataSectionBase : DataSection
{
	public bool m_initialized;

	public bool m_canGetReturnMaterials;

	private Dictionary<int, ActorSignCultivateInfo> _0024eTb = new Dictionary<int, ActorSignCultivateInfo>();

	public override void ClearInitedData()
	{
		foreach (ActorSignCultivateInfo value in _0024eTb.Values)
		{
			value.EventOnUpdate -= () =>
			{
				_0024uGd();
			};
		}
		_0024eTb.Clear();
	}

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_StarShift;
	}

	public bool _0024YVc(ActorSignCultivateInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_0024eTb.ContainsKey(_1.ActorSign))
		{
			DebugUtility._0024rdb("Duplicate CultivateInfo ActorSign = {0}", _1.ActorSign);
			return false;
		}
		_0024eTb.Add(_1.ActorSign, _1);
		_1.EventOnUpdate += () =>
		{
			_0024uGd();
		};
		return true;
	}

	public IEnumerable<ActorSignCultivateInfo> _0024zVc()
	{
		return _0024eTb.Values;
	}

	public ActorSignCultivateInfo _0024ZVc(int _1)
	{
		_0024eTb.TryGetValue(_1, out var value);
		return value;
	}

	private void _0024awc()
	{
		_0024uGd();
	}
}
