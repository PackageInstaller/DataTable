using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleEntityGroupInfo : GuildBattleEntityInfoBase
{
	public class EntitySummary : IGuildBattleBalanceUnit
	{
		public GuildSimpleInfo GuildInfo = new GuildSimpleInfo();

		[CompilerGenerated]
		private bool _0024niA;

		[CompilerGenerated]
		private int _0024NiA;

		[CompilerGenerated]
		private int _0024oiA;

		[CompilerGenerated]
		private int _0024OiA;

		[CompilerGenerated]
		private DateTime _0024piA;

		[CompilerGenerated]
		private DateTime _0024PiA;

		[CompilerGenerated]
		private int _0024qiA;

		[CompilerGenerated]
		private int _0024QiA;

		public GuildBattleAttackIndexInfo AttackIndexInfo;

		public List<GuildBattleDefFormationSimpleInfo> FormationList;

		public bool IsRobot
		{
			[CompilerGenerated]
			get
			{
				return _0024niA;
			}
			[CompilerGenerated]
			set
			{
				_0024niA = value;
			}
		}

		public ulong GuildId
		{
			get
			{
				if (GuildInfo != null)
				{
					return GuildInfo.GuildId;
				}
				return ulong.MaxValue;
			}
		}

		public int GradeScore
		{
			[CompilerGenerated]
			get
			{
				return _0024NiA;
			}
			[CompilerGenerated]
			set
			{
				_0024NiA = value;
			}
		}

		public int Score
		{
			[CompilerGenerated]
			get
			{
				return _0024oiA;
			}
			[CompilerGenerated]
			set
			{
				_0024oiA = value;
			}
		}

		public int Distance
		{
			[CompilerGenerated]
			get
			{
				return _0024OiA;
			}
			[CompilerGenerated]
			set
			{
				_0024OiA = value;
			}
		}

		public DateTime LastScoreUpdateTime
		{
			[CompilerGenerated]
			get
			{
				return _0024piA;
			}
			[CompilerGenerated]
			set
			{
				_0024piA = value;
			}
		}

		public DateTime ReachDestinationTime
		{
			[CompilerGenerated]
			get
			{
				return _0024PiA;
			}
			[CompilerGenerated]
			set
			{
				_0024PiA = value;
			}
		}

		public int SeasonTotalScore
		{
			[CompilerGenerated]
			get
			{
				return _0024qiA;
			}
			[CompilerGenerated]
			set
			{
				_0024qiA = value;
			}
		}

		public int DefFormationIndexBreakCount
		{
			[CompilerGenerated]
			get
			{
				return _0024QiA;
			}
			[CompilerGenerated]
			set
			{
				_0024QiA = value;
			}
		}
	}

	[CompilerGenerated]
	private int _0024MiA;

	public List<EntitySummary> ClientEntityList = new List<EntitySummary>();

	public int GroupId
	{
		[CompilerGenerated]
		get
		{
			return _0024MiA;
		}
		[CompilerGenerated]
		set
		{
			_0024MiA = value;
		}
	}

	public GuildBattleEntityGroupInfo()
	{
		GroupId = -1;
	}
}
