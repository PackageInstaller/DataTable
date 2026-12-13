using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ChasmShowInfo
{
	public class ChasmNodeInfo
	{
		[CompilerGenerated]
		private int _0024mdA;

		[CompilerGenerated]
		private bool _0024MdA;

		[CompilerGenerated]
		private DateTime? _0024ndA;

		[CompilerGenerated]
		private string _0024NdA;

		public int NodeId
		{
			[CompilerGenerated]
			get
			{
				return _0024mdA;
			}
			[CompilerGenerated]
			set
			{
				_0024mdA = value;
			}
		}

		public bool IsCompleted
		{
			[CompilerGenerated]
			get
			{
				return _0024MdA;
			}
			[CompilerGenerated]
			set
			{
				_0024MdA = value;
			}
		}

		public DateTime? CompletedTime
		{
			[CompilerGenerated]
			get
			{
				return _0024ndA;
			}
			[CompilerGenerated]
			set
			{
				_0024ndA = value;
			}
		}

		public string KillerUserId
		{
			[CompilerGenerated]
			get
			{
				return _0024NdA;
			}
			[CompilerGenerated]
			set
			{
				_0024NdA = value;
			}
		}
	}

	[CompilerGenerated]
	private int _0024jdA;

	[CompilerGenerated]
	private DateTime _0024JdA;

	[CompilerGenerated]
	private DateTime _0024kdA;

	[CompilerGenerated]
	private long _0024KdA;

	[CompilerGenerated]
	private long _0024ldA;

	[CompilerGenerated]
	private List<ChasmNodeInfo> _0024LdA;

	public int ChasmId
	{
		[CompilerGenerated]
		get
		{
			return _0024jdA;
		}
		[CompilerGenerated]
		set
		{
			_0024jdA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024JdA;
		}
		[CompilerGenerated]
		set
		{
			_0024JdA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024kdA;
		}
		[CompilerGenerated]
		set
		{
			_0024kdA = value;
		}
	}

	public long PlayerPoint
	{
		[CompilerGenerated]
		get
		{
			return _0024KdA;
		}
		[CompilerGenerated]
		set
		{
			_0024KdA = value;
		}
	}

	public long CurrentPoint
	{
		[CompilerGenerated]
		get
		{
			return _0024ldA;
		}
		[CompilerGenerated]
		set
		{
			_0024ldA = value;
		}
	}

	public List<ChasmNodeInfo> Nodes
	{
		[CompilerGenerated]
		get
		{
			return _0024LdA;
		}
		[CompilerGenerated]
		set
		{
			_0024LdA = value;
		}
	}
}
