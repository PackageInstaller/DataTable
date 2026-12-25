using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common;

public class InnerForceRefinedUnitInfo
{
	[CompilerGenerated]
	private int _0024iJA;

	[CompilerGenerated]
	private bool _0024IJA;

	[CompilerGenerated]
	private int _0024jJA;

	[CompilerGenerated]
	private bool _0024JJA;

	[CompilerGenerated]
	private int _0024kJA;

	[JsonIgnore]
	public ConfigDataInnerForcePropertiesPointInfo Config => ConfigDataLoader.Instance.GetConfigDataInnerForcePropertiesPointInfo(Id);

	public int SlotId
	{
		[CompilerGenerated]
		get
		{
			return _0024iJA;
		}
		[CompilerGenerated]
		set
		{
			_0024iJA = value;
		}
	}

	public bool IsEmpty
	{
		[CompilerGenerated]
		get
		{
			return _0024IJA;
		}
		[CompilerGenerated]
		set
		{
			_0024IJA = value;
		}
	}

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024jJA;
		}
		[CompilerGenerated]
		set
		{
			_0024jJA = value;
		}
	}

	public bool IsLight
	{
		[CompilerGenerated]
		get
		{
			return _0024JJA;
		}
		[CompilerGenerated]
		set
		{
			_0024JJA = value;
		}
	}

	public int SuccessPercentage
	{
		[CompilerGenerated]
		get
		{
			return _0024kJA;
		}
		[CompilerGenerated]
		set
		{
			_0024kJA = value;
		}
	}

	public InnerForceRefinedUnitInfo()
	{
	}

	public InnerForceRefinedUnitInfo(int p1, int p2)
	{
		SlotId = p1;
		IsEmpty = false;
		Id = p2;
		IsLight = false;
		ConfigDataInnerForcePropertiesPointInfo configDataInnerForcePropertiesPointInfo = ConfigDataLoader.Instance.GetConfigDataInnerForcePropertiesPointInfo(p2);
		if (configDataInnerForcePropertiesPointInfo == null)
		{
			DebugUtility._0024WDb("InnerForceRefinedUnitInfo create error: pointConf not find. slotId={0} pointId={1}", p1, p2);
			IsEmpty = true;
		}
		else
		{
			SuccessPercentage = configDataInnerForcePropertiesPointInfo.SuccessPercentage;
		}
	}

	public static InnerForceRefinedUnitInfo _0024lJb(int p1)
	{
		return new InnerForceRefinedUnitInfo
		{
			SlotId = p1,
			IsEmpty = true
		};
	}

	public InnerForceRefinedUnitInfo _0024LJb()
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
