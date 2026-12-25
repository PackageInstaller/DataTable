using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleController
{
	[CompilerGenerated]
	private ControllerId _0024lF;

	[CompilerGenerated]
	private bool _0024LF;

	[CompilerGenerated]
	private bool _0024mF;

	[CompilerGenerated]
	private uint _0024MF;

	[CompilerGenerated]
	private uint _0024nF;

	[CompilerGenerated]
	private uint _0024NF;

	[CompilerGenerated]
	private bool _0024oF;

	public ControllerId ControllerId
	{
		[CompilerGenerated]
		get
		{
			return _0024lF;
		}
		[CompilerGenerated]
		private set
		{
			_0024lF = value;
		}
	}

	public bool IsRealPlayer
	{
		[CompilerGenerated]
		get
		{
			return _0024LF;
		}
		[CompilerGenerated]
		private set
		{
			_0024LF = value;
		}
	}

	public bool IsConnected
	{
		[CompilerGenerated]
		get
		{
			return _0024mF;
		}
		[CompilerGenerated]
		set
		{
			_0024mF = value;
		}
	}

	public uint TotalOfflineTime
	{
		[CompilerGenerated]
		get
		{
			return _0024MF;
		}
		[CompilerGenerated]
		set
		{
			_0024MF = value;
		}
	}

	public uint PublicInputTimeout
	{
		[CompilerGenerated]
		get
		{
			return _0024nF;
		}
		[CompilerGenerated]
		set
		{
			_0024nF = value;
		}
	}

	public uint PublicBanPickTimeout
	{
		[CompilerGenerated]
		get
		{
			return _0024NF;
		}
		[CompilerGenerated]
		set
		{
			_0024NF = value;
		}
	}

	public bool ShouldSyncPublicInputTimeout
	{
		[CompilerGenerated]
		get
		{
			return _0024oF;
		}
		[CompilerGenerated]
		set
		{
			_0024oF = value;
		}
	}

	public BattleController(ControllerId p1, bool p2)
	{
		ControllerId = p1;
		IsRealPlayer = p2;
		IsConnected = true;
	}
}
