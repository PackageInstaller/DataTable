using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ChasmShowInfo
{
	public class ChasmNodeInfo
	{
		[CompilerGenerated]
		private int _0024hDA;

		[CompilerGenerated]
		private bool _0024HDA;

		[CompilerGenerated]
		private DateTime? _0024iDA;

		[CompilerGenerated]
		private string _0024IDA;

		public int NodeId
		{
			[CompilerGenerated]
			get
			{
				return _0024hDA;
			}
			[CompilerGenerated]
			set
			{
				_0024hDA = value;
			}
		}

		public bool IsCompleted
		{
			[CompilerGenerated]
			get
			{
				return _0024HDA;
			}
			[CompilerGenerated]
			set
			{
				_0024HDA = value;
			}
		}

		public DateTime? CompletedTime
		{
			[CompilerGenerated]
			get
			{
				return _0024iDA;
			}
			[CompilerGenerated]
			set
			{
				_0024iDA = value;
			}
		}

		public string KillerUserId
		{
			[CompilerGenerated]
			get
			{
				return _0024IDA;
			}
			[CompilerGenerated]
			set
			{
				_0024IDA = value;
			}
		}
	}

	[CompilerGenerated]
	private int _0024eDA;

	[CompilerGenerated]
	private DateTime _0024EDA;

	[CompilerGenerated]
	private DateTime _0024fDA;

	[CompilerGenerated]
	private long _0024FDA;

	[CompilerGenerated]
	private long _0024gDA;

	[CompilerGenerated]
	private List<ChasmNodeInfo> _0024GDA;

	public int ChasmId
	{
		[CompilerGenerated]
		get
		{
			return _0024eDA;
		}
		[CompilerGenerated]
		set
		{
			_0024eDA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024EDA;
		}
		[CompilerGenerated]
		set
		{
			_0024EDA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024fDA;
		}
		[CompilerGenerated]
		set
		{
			_0024fDA = value;
		}
	}

	public long PlayerPoint
	{
		[CompilerGenerated]
		get
		{
			return _0024FDA;
		}
		[CompilerGenerated]
		set
		{
			_0024FDA = value;
		}
	}

	public long CurrentPoint
	{
		[CompilerGenerated]
		get
		{
			return _0024gDA;
		}
		[CompilerGenerated]
		set
		{
			_0024gDA = value;
		}
	}

	public List<ChasmNodeInfo> Nodes
	{
		[CompilerGenerated]
		get
		{
			return _0024GDA;
		}
		[CompilerGenerated]
		set
		{
			_0024GDA = value;
		}
	}
}
