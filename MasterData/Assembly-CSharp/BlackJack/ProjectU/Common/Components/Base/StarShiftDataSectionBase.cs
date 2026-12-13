using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class StarShiftDataSectionBase : DataSection
{
	public bool m_initialized;

	public bool m_canGetReturnMaterials;

	private Dictionary<int, ActorSignCultivateInfo> _0024hQb = new Dictionary<int, ActorSignCultivateInfo>();

	public override void ClearInitedData()
	{
		foreach (ActorSignCultivateInfo value in _0024hQb.Values)
		{
			value.EventOnUpdate -= () =>
			{
				_0024scd();
			};
		}
		_0024hQb.Clear();
	}

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_StarShift;
	}

	public bool _0024DRc(ActorSignCultivateInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_0024hQb.ContainsKey(_1.ActorSign))
		{
			DebugUtility._0024Pdb("Duplicate CultivateInfo ActorSign = {0}", _1.ActorSign);
			return false;
		}
		_0024hQb.Add(_1.ActorSign, _1);
		_1.EventOnUpdate += () =>
		{
			_0024scd();
		};
		return true;
	}

	public IEnumerable<ActorSignCultivateInfo> _0024eRc()
	{
		return _0024hQb.Values;
	}

	public ActorSignCultivateInfo _0024ERc(int _1)
	{
		_0024hQb.TryGetValue(_1, out var value);
		return value;
	}

	private void _0024fRc()
	{
		_0024scd();
	}
}
