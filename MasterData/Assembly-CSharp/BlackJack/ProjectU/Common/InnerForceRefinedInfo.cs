using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class InnerForceRefinedInfo
{
	[CompilerGenerated]
	private long _0024ljA;

	[CompilerGenerated]
	private int _0024LjA;

	[CompilerGenerated]
	private int _0024mjA;

	[CompilerGenerated]
	private int _0024MjA;

	public List<InnerForceRefinedUnitInfo> UnitInfos = new List<InnerForceRefinedUnitInfo>();

	public Dictionary<PropertiesId, int> TotalPropertiesSnap = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);

	public int PointSnap;

	public long InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024ljA;
		}
		[CompilerGenerated]
		set
		{
			_0024ljA = value;
		}
	}

	public int TempStageConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024LjA;
		}
		[CompilerGenerated]
		set
		{
			_0024LjA = value;
		}
	}

	public int TotalCount
	{
		[CompilerGenerated]
		get
		{
			return _0024mjA;
		}
		[CompilerGenerated]
		set
		{
			_0024mjA = value;
		}
	}

	public int CurrCount
	{
		[CompilerGenerated]
		get
		{
			return _0024MjA;
		}
		[CompilerGenerated]
		set
		{
			_0024MjA = value;
		}
	}

	public InnerForceRefinedInfo _0024bjb()
	{
		InnerForceRefinedInfo innerForceRefinedInfo = new InnerForceRefinedInfo();
		innerForceRefinedInfo.InstanceId = InstanceId;
		innerForceRefinedInfo.TempStageConfId = TempStageConfId;
		innerForceRefinedInfo.TotalCount = TotalCount;
		innerForceRefinedInfo.CurrCount = CurrCount;
		foreach (InnerForceRefinedUnitInfo unitInfo in UnitInfos)
		{
			innerForceRefinedInfo.UnitInfos.Add(unitInfo._0024djb());
		}
		foreach (KeyValuePair<PropertiesId, int> item in TotalPropertiesSnap)
		{
			innerForceRefinedInfo.TotalPropertiesSnap.Add(item.Key, item.Value);
		}
		innerForceRefinedInfo.PointSnap = PointSnap;
		return innerForceRefinedInfo;
	}

	public bool _0024Bjb()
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

	public bool _0024cjb()
	{
		if (TotalPropertiesSnap.Count == 0)
		{
			return PointSnap == 0;
		}
		return false;
	}
}
