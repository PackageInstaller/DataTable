using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class AppointDataSectionBase : DataSection
{
	public AppointInfo CurAppointInfo = new AppointInfo();

	[CompilerGenerated]
	private int _0024jqb;

	[CompilerGenerated]
	private int _0024Jqb;

	public List<GameFunctionType> UseDailyRewardTimesFunctionTypeList = new List<GameFunctionType>();

	[CompilerGenerated]
	private GameFunctionType _0024kqb;

	public Dictionary<ulong, int> UniqueLevelId2PassRound = new Dictionary<ulong, int>();

	public int AutoUseEnergyFishCount
	{
		[CompilerGenerated]
		get
		{
			return _0024jqb;
		}
		[CompilerGenerated]
		set
		{
			_0024jqb = value;
		}
	}

	public int AutoUseBoxEnergyCount
	{
		[CompilerGenerated]
		get
		{
			return _0024Jqb;
		}
		[CompilerGenerated]
		set
		{
			_0024Jqb = value;
		}
	}

	public GameFunctionType PreferUseDailyRewardTimesFunctionType
	{
		[CompilerGenerated]
		get
		{
			return _0024kqb;
		}
		[CompilerGenerated]
		set
		{
			_0024kqb = value;
		}
	}

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_Appoint;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		UseDailyRewardTimesFunctionTypeList.Clear();
		UniqueLevelId2PassRound.Clear();
	}
}
