using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class StarShiftDataSectionBase : DataSection
{
	public bool m_initialized;

	public bool m_canGetReturnMaterials;

	private Dictionary<int, ActorSignCultivateInfo> _0024Aub = new Dictionary<int, ActorSignCultivateInfo>();

	public override void ClearInitedData()
	{
		foreach (ActorSignCultivateInfo value in _0024Aub.Values)
		{
			value.EventOnUpdate -= () =>
			{
				_0024wHd();
			};
		}
		_0024Aub.Clear();
	}

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_StarShift;
	}

	public bool _0024TWc(ActorSignCultivateInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (_0024Aub.ContainsKey(p1.ActorSign))
		{
			DebugUtility._0024WDb("Duplicate CultivateInfo ActorSign = {0}", p1.ActorSign);
			return false;
		}
		_0024Aub.Add(p1.ActorSign, p1);
		p1.EventOnUpdate += () =>
		{
			_0024wHd();
		};
		return true;
	}

	public IEnumerable<ActorSignCultivateInfo> _0024uWc()
	{
		return _0024Aub.Values;
	}

	public ActorSignCultivateInfo _0024UWc(int p1)
	{
		_0024Aub.TryGetValue(p1, out var value);
		return value;
	}

	private void _0024vWc()
	{
		_0024wHd();
	}
}
