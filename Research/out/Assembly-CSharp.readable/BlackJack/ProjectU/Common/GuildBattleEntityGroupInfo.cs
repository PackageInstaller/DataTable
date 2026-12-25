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
		private bool _0024fIA;

		[CompilerGenerated]
		private int _0024FIA;

		[CompilerGenerated]
		private int _0024gIA;

		[CompilerGenerated]
		private int _0024GIA;

		[CompilerGenerated]
		private DateTime _0024hIA;

		[CompilerGenerated]
		private DateTime _0024HIA;

		[CompilerGenerated]
		private int _0024iIA;

		[CompilerGenerated]
		private int _0024IIA;

		public GuildBattleAttackIndexInfo AttackIndexInfo;

		public List<GuildBattleDefFormationSimpleInfo> FormationList;

		public bool IsRobot
		{
			[CompilerGenerated]
			get
			{
				return _0024fIA;
			}
			[CompilerGenerated]
			set
			{
				_0024fIA = value;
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
				return _0024FIA;
			}
			[CompilerGenerated]
			set
			{
				_0024FIA = value;
			}
		}

		public int Score
		{
			[CompilerGenerated]
			get
			{
				return _0024gIA;
			}
			[CompilerGenerated]
			set
			{
				_0024gIA = value;
			}
		}

		public int Distance
		{
			[CompilerGenerated]
			get
			{
				return _0024GIA;
			}
			[CompilerGenerated]
			set
			{
				_0024GIA = value;
			}
		}

		public DateTime LastScoreUpdateTime
		{
			[CompilerGenerated]
			get
			{
				return _0024hIA;
			}
			[CompilerGenerated]
			set
			{
				_0024hIA = value;
			}
		}

		public DateTime ReachDestinationTime
		{
			[CompilerGenerated]
			get
			{
				return _0024HIA;
			}
			[CompilerGenerated]
			set
			{
				_0024HIA = value;
			}
		}

		public int SeasonTotalScore
		{
			[CompilerGenerated]
			get
			{
				return _0024iIA;
			}
			[CompilerGenerated]
			set
			{
				_0024iIA = value;
			}
		}

		public int DefFormationIndexBreakCount
		{
			[CompilerGenerated]
			get
			{
				return _0024IIA;
			}
			[CompilerGenerated]
			set
			{
				_0024IIA = value;
			}
		}
	}

	[CompilerGenerated]
	private int _0024EIA;

	public List<EntitySummary> ClientEntityList = new List<EntitySummary>();

	public int GroupId
	{
		[CompilerGenerated]
		get
		{
			return _0024EIA;
		}
		[CompilerGenerated]
		set
		{
			_0024EIA = value;
		}
	}

	public GuildBattleEntityGroupInfo()
	{
		GroupId = -1;
	}
}
