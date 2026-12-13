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
		private bool _0024kiA;

		[CompilerGenerated]
		private int _0024KiA;

		[CompilerGenerated]
		private int _0024liA;

		[CompilerGenerated]
		private int _0024LiA;

		[CompilerGenerated]
		private DateTime _0024miA;

		[CompilerGenerated]
		private DateTime _0024MiA;

		[CompilerGenerated]
		private int _0024niA;

		[CompilerGenerated]
		private int _0024NiA;

		public GuildBattleAttackIndexInfo AttackIndexInfo;

		public List<GuildBattleDefFormationSimpleInfo> FormationList;

		public bool IsRobot
		{
			[CompilerGenerated]
			get
			{
				return _0024kiA;
			}
			[CompilerGenerated]
			set
			{
				_0024kiA = value;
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
				return _0024KiA;
			}
			[CompilerGenerated]
			set
			{
				_0024KiA = value;
			}
		}

		public int Score
		{
			[CompilerGenerated]
			get
			{
				return _0024liA;
			}
			[CompilerGenerated]
			set
			{
				_0024liA = value;
			}
		}

		public int Distance
		{
			[CompilerGenerated]
			get
			{
				return _0024LiA;
			}
			[CompilerGenerated]
			set
			{
				_0024LiA = value;
			}
		}

		public DateTime LastScoreUpdateTime
		{
			[CompilerGenerated]
			get
			{
				return _0024miA;
			}
			[CompilerGenerated]
			set
			{
				_0024miA = value;
			}
		}

		public DateTime ReachDestinationTime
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

		public int SeasonTotalScore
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

		public int DefFormationIndexBreakCount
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
	}

	[CompilerGenerated]
	private int _0024JiA;

	public List<EntitySummary> ClientEntityList = new List<EntitySummary>();

	public int GroupId
	{
		[CompilerGenerated]
		get
		{
			return _0024JiA;
		}
		[CompilerGenerated]
		set
		{
			_0024JiA = value;
		}
	}

	public GuildBattleEntityGroupInfo()
	{
		GroupId = -1;
	}
}
