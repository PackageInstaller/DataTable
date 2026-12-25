using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class AppointDataSectionBase : DataSection
{
	public AppointInfo CurAppointInfo = new AppointInfo();

	[CompilerGenerated]
	private int _0024cTb;

	[CompilerGenerated]
	private int _0024CTb;

	public List<GameFunctionType> UseDailyRewardTimesFunctionTypeList = new List<GameFunctionType>();

	[CompilerGenerated]
	private GameFunctionType _0024dTb;

	public Dictionary<ulong, int> UniqueLevelId2PassRound = new Dictionary<ulong, int>();

	public int AutoUseEnergyFishCount
	{
		[CompilerGenerated]
		get
		{
			return _0024cTb;
		}
		[CompilerGenerated]
		set
		{
			_0024cTb = value;
		}
	}

	public int AutoUseBoxEnergyCount
	{
		[CompilerGenerated]
		get
		{
			return _0024CTb;
		}
		[CompilerGenerated]
		set
		{
			_0024CTb = value;
		}
	}

	public GameFunctionType PreferUseDailyRewardTimesFunctionType
	{
		[CompilerGenerated]
		get
		{
			return _0024dTb;
		}
		[CompilerGenerated]
		set
		{
			_0024dTb = value;
		}
	}

	public override DataSectionId _0024YqD()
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
