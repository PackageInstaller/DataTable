using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class InnerForceRefinedUnitInfo
{
	[CompilerGenerated]
	private int _0024qjA;

	[CompilerGenerated]
	private bool _0024QjA;

	[CompilerGenerated]
	private int _0024rjA;

	[CompilerGenerated]
	private bool _0024RjA;

	[CompilerGenerated]
	private int _0024sjA;

	[JsonIgnore]
	public ConfigDataInnerForcePropertiesPointInfo Config => ConfigDataLoader.Instance.GetConfigDataInnerForcePropertiesPointInfo(Id);

	public int SlotId
	{
		[CompilerGenerated]
		get
		{
			return _0024qjA;
		}
		[CompilerGenerated]
		set
		{
			_0024qjA = value;
		}
	}

	public bool IsEmpty
	{
		[CompilerGenerated]
		get
		{
			return _0024QjA;
		}
		[CompilerGenerated]
		set
		{
			_0024QjA = value;
		}
	}

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024rjA;
		}
		[CompilerGenerated]
		set
		{
			_0024rjA = value;
		}
	}

	public bool IsLight
	{
		[CompilerGenerated]
		get
		{
			return _0024RjA;
		}
		[CompilerGenerated]
		set
		{
			_0024RjA = value;
		}
	}

	public int SuccessPercentage
	{
		[CompilerGenerated]
		get
		{
			return _0024sjA;
		}
		[CompilerGenerated]
		set
		{
			_0024sjA = value;
		}
	}

	public InnerForceRefinedUnitInfo()
	{
	}

	public InnerForceRefinedUnitInfo(int _1, int _1)
	{
		SlotId = _1;
		IsEmpty = false;
		Id = _1;
		IsLight = false;
		ConfigDataInnerForcePropertiesPointInfo configDataInnerForcePropertiesPointInfo = ConfigDataLoader.Instance.GetConfigDataInnerForcePropertiesPointInfo(_1);
		if (configDataInnerForcePropertiesPointInfo == null)
		{
			DebugUtility._0024rdb("InnerForceRefinedUnitInfo create error: pointConf not find. slotId={0} pointId={1}", _1, _1);
			IsEmpty = true;
		}
		else
		{
			SuccessPercentage = configDataInnerForcePropertiesPointInfo.SuccessPercentage;
		}
	}

	public static InnerForceRefinedUnitInfo _0024fjb(int _1)
	{
		return new InnerForceRefinedUnitInfo
		{
			SlotId = _1,
			IsEmpty = true
		};
	}

	public InnerForceRefinedUnitInfo _0024Fjb()
	{
		return new InnerForceRefinedUnitInfo
		{
			SlotId = SlotId,
			IsEmpty = IsEmpty,
			Id = Id,
			IsLight = IsLight,
			SuccessPercentage = SuccessPercentage
		};
	}
}
