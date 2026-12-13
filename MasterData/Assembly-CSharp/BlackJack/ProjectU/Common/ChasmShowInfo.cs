using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ChasmShowInfo
{
	public class ChasmNodeInfo
	{
		[CompilerGenerated]
		private int _0024pdA;

		[CompilerGenerated]
		private bool _0024PdA;

		[CompilerGenerated]
		private DateTime? _0024qdA;

		[CompilerGenerated]
		private string _0024QdA;

		public int NodeId
		{
			[CompilerGenerated]
			get
			{
				return _0024pdA;
			}
			[CompilerGenerated]
			set
			{
				_0024pdA = value;
			}
		}

		public bool IsCompleted
		{
			[CompilerGenerated]
			get
			{
				return _0024PdA;
			}
			[CompilerGenerated]
			set
			{
				_0024PdA = value;
			}
		}

		public DateTime? CompletedTime
		{
			[CompilerGenerated]
			get
			{
				return _0024qdA;
			}
			[CompilerGenerated]
			set
			{
				_0024qdA = value;
			}
		}

		public string KillerUserId
		{
			[CompilerGenerated]
			get
			{
				return _0024QdA;
			}
			[CompilerGenerated]
			set
			{
				_0024QdA = value;
			}
		}
	}

	[CompilerGenerated]
	private int _0024mdA;

	[CompilerGenerated]
	private DateTime _0024MdA;

	[CompilerGenerated]
	private DateTime _0024ndA;

	[CompilerGenerated]
	private long _0024NdA;

	[CompilerGenerated]
	private long _0024odA;

	[CompilerGenerated]
	private List<ChasmNodeInfo> _0024OdA;

	public int ChasmId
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

	public DateTime StartTime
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

	public DateTime EndTime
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

	public long PlayerPoint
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

	public long CurrentPoint
	{
		[CompilerGenerated]
		get
		{
			return _0024odA;
		}
		[CompilerGenerated]
		set
		{
			_0024odA = value;
		}
	}

	public List<ChasmNodeInfo> Nodes
	{
		[CompilerGenerated]
		get
		{
			return _0024OdA;
		}
		[CompilerGenerated]
		set
		{
			_0024OdA = value;
		}
	}
}
