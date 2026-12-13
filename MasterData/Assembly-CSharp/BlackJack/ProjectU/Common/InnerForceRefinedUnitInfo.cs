using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class InnerForceRefinedUnitInfo
{
	[CompilerGenerated]
	private int _0024njA;

	[CompilerGenerated]
	private bool _0024NjA;

	[CompilerGenerated]
	private int _0024ojA;

	[CompilerGenerated]
	private bool _0024OjA;

	[CompilerGenerated]
	private int _0024pjA;

	[JsonIgnore]
	public ConfigDataInnerForcePropertiesPointInfo Config => ConfigDataLoader.Instance.GetConfigDataInnerForcePropertiesPointInfo(Id);

	public int SlotId
	{
		[CompilerGenerated]
		get
		{
			return _0024njA;
		}
		[CompilerGenerated]
		set
		{
			_0024njA = value;
		}
	}

	public bool IsEmpty
	{
		[CompilerGenerated]
		get
		{
			return _0024NjA;
		}
		[CompilerGenerated]
		set
		{
			_0024NjA = value;
		}
	}

	public int Id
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

	public bool IsLight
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

	public int SuccessPercentage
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
			DebugUtility._0024Pdb("InnerForceRefinedUnitInfo create error: pointConf not find. slotId={0} pointId={1}", _1, _1);
			IsEmpty = true;
		}
		else
		{
			SuccessPercentage = configDataInnerForcePropertiesPointInfo.SuccessPercentage;
		}
	}

	public static InnerForceRefinedUnitInfo _0024Cjb(int _1)
	{
		return new InnerForceRefinedUnitInfo
		{
			SlotId = _1,
			IsEmpty = true
		};
	}

	public InnerForceRefinedUnitInfo _0024djb()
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
