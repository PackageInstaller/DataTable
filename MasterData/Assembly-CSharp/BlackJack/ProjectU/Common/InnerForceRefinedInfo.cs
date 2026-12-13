using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class InnerForceRefinedInfo
{
	[CompilerGenerated]
	private long _0024ojA;

	[CompilerGenerated]
	private int _0024OjA;

	[CompilerGenerated]
	private int _0024pjA;

	[CompilerGenerated]
	private int _0024PjA;

	public List<InnerForceRefinedUnitInfo> UnitInfos = new List<InnerForceRefinedUnitInfo>();

	public Dictionary<PropertiesId, int> TotalPropertiesSnap = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);

	public int PointSnap;

	public long InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024ojA;
		}
		[CompilerGenerated]
		set
		{
			_0024ojA = value;
		}
	}

	public int TempStageConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024OjA;
		}
		[CompilerGenerated]
		set
		{
			_0024OjA = value;
		}
	}

	public int TotalCount
	{
		[CompilerGenerated]
		get
		{
			return _0024pjA;
		}
		[CompilerGenerated]
		set
		{
			_0024pjA = value;
		}
	}

	public int CurrCount
	{
		[CompilerGenerated]
		get
		{
			return _0024PjA;
		}
		[CompilerGenerated]
		set
		{
			_0024PjA = value;
		}
	}

	public InnerForceRefinedInfo _0024Djb()
	{
		InnerForceRefinedInfo innerForceRefinedInfo = new InnerForceRefinedInfo();
		innerForceRefinedInfo.InstanceId = InstanceId;
		innerForceRefinedInfo.TempStageConfId = TempStageConfId;
		innerForceRefinedInfo.TotalCount = TotalCount;
		innerForceRefinedInfo.CurrCount = CurrCount;
		foreach (InnerForceRefinedUnitInfo unitInfo in UnitInfos)
		{
			innerForceRefinedInfo.UnitInfos.Add(unitInfo._0024Fjb());
		}
		foreach (KeyValuePair<PropertiesId, int> item in TotalPropertiesSnap)
		{
			innerForceRefinedInfo.TotalPropertiesSnap.Add(item.Key, item.Value);
		}
		innerForceRefinedInfo.PointSnap = PointSnap;
		return innerForceRefinedInfo;
	}

	public bool _0024ejb()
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

	public bool _0024Ejb()
	{
		if (TotalPropertiesSnap.Count == 0)
		{
			return PointSnap == 0;
		}
		return false;
	}
}
