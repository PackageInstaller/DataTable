using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class InnerForceRefinedInfo
{
	[CompilerGenerated]
	private long _0024gJA;

	[CompilerGenerated]
	private int _0024GJA;

	[CompilerGenerated]
	private int _0024hJA;

	[CompilerGenerated]
	private int _0024HJA;

	public List<InnerForceRefinedUnitInfo> UnitInfos = new List<InnerForceRefinedUnitInfo>();

	public Dictionary<PropertiesId, int> TotalPropertiesSnap = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);

	public int PointSnap;

	public long InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024gJA;
		}
		[CompilerGenerated]
		set
		{
			_0024gJA = value;
		}
	}

	public int TempStageConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024GJA;
		}
		[CompilerGenerated]
		set
		{
			_0024GJA = value;
		}
	}

	public int TotalCount
	{
		[CompilerGenerated]
		get
		{
			return _0024hJA;
		}
		[CompilerGenerated]
		set
		{
			_0024hJA = value;
		}
	}

	public int CurrCount
	{
		[CompilerGenerated]
		get
		{
			return _0024HJA;
		}
		[CompilerGenerated]
		set
		{
			_0024HJA = value;
		}
	}

	public InnerForceRefinedInfo _0024JJb()
	{
		InnerForceRefinedInfo innerForceRefinedInfo = new InnerForceRefinedInfo();
		innerForceRefinedInfo.InstanceId = InstanceId;
		innerForceRefinedInfo.TempStageConfId = TempStageConfId;
		innerForceRefinedInfo.TotalCount = TotalCount;
		innerForceRefinedInfo.CurrCount = CurrCount;
		foreach (InnerForceRefinedUnitInfo unitInfo in UnitInfos)
		{
			innerForceRefinedInfo.UnitInfos.Add(unitInfo._0024LJb());
		}
		foreach (KeyValuePair<PropertiesId, int> item in TotalPropertiesSnap)
		{
			innerForceRefinedInfo.TotalPropertiesSnap.Add(item.Key, item.Value);
		}
		innerForceRefinedInfo.PointSnap = PointSnap;
		return innerForceRefinedInfo;
	}

	public bool _0024kJb()
	{
		if (CurrCount <= 0)
		{
			return true;
		}
		int innerForceTopLayerSlotId = ConfigDataLoader.Instance.GetInnerForceTopLayerSlotId();
		if (UnitInfos.get_Item(innerForceTopLayerSlotId).IsLight)
		{
			return true;
		}
		return false;
	}

	public bool _0024KJb()
	{
		if (TotalPropertiesSnap.Count == 0)
		{
			return PointSnap == 0;
		}
		return false;
	}
}
