using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class AppointDataSectionBase : DataSection
{
	public AppointInfo CurAppointInfo = new AppointInfo();

	[CompilerGenerated]
	private int _0024Ftb;

	[CompilerGenerated]
	private int _0024gtb;

	public List<GameFunctionType> UseDailyRewardTimesFunctionTypeList = new List<GameFunctionType>();

	[CompilerGenerated]
	private GameFunctionType _0024Gtb;

	public Dictionary<ulong, int> UniqueLevelId2PassRound = new Dictionary<ulong, int>();

	public int AutoUseEnergyFishCount
	{
		[CompilerGenerated]
		get
		{
			return _0024Ftb;
		}
		[CompilerGenerated]
		set
		{
			_0024Ftb = value;
		}
	}

	public int AutoUseBoxEnergyCount
	{
		[CompilerGenerated]
		get
		{
			return _0024gtb;
		}
		[CompilerGenerated]
		set
		{
			_0024gtb = value;
		}
	}

	public GameFunctionType PreferUseDailyRewardTimesFunctionType
	{
		[CompilerGenerated]
		get
		{
			return _0024Gtb;
		}
		[CompilerGenerated]
		set
		{
			_0024Gtb = value;
		}
	}

	public override DataSectionId _0024WpD()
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
