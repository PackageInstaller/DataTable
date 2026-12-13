using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PlayerEnvironmentInfo
{
	public class BuffInfo
	{
		[CompilerGenerated]
		private int _0024Gz;

		[CompilerGenerated]
		private BufSrcType _0024hz;

		public int BuffId
		{
			[CompilerGenerated]
			get
			{
				return _0024Gz;
			}
			[CompilerGenerated]
			set
			{
				_0024Gz = value;
			}
		}

		public BufSrcType SrcType
		{
			[CompilerGenerated]
			get
			{
				return _0024hz;
			}
			[CompilerGenerated]
			set
			{
				_0024hz = value;
			}
		}

		public override bool Equals(object _1)
		{
			if (!(_1 is BuffInfo buffInfo))
			{
				return false;
			}
			if (BuffId == buffInfo.BuffId && SrcType == buffInfo.SrcType)
			{
				return true;
			}
			return false;
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}
	}

	[CompilerGenerated]
	private string _0024gz;

	public List<BuffInfo> EnvBuffs = new List<BuffInfo>();

	public List<int> HXSkins = new List<int>();

	public Dictionary<PlayerEnvExtType, int> ExtParams = new Dictionary<PlayerEnvExtType, int>();

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024gz;
		}
		[CompilerGenerated]
		set
		{
			_0024gz = value;
		}
	}

	public PlayerEnvironmentInfo _0024Leb()
	{
		PlayerEnvironmentInfo playerEnvironmentInfo = new PlayerEnvironmentInfo
		{
			UserId = UserId
		};
		foreach (BuffInfo envBuff in EnvBuffs)
		{
			playerEnvironmentInfo.EnvBuffs.Add(new BuffInfo
			{
				BuffId = envBuff.BuffId,
				SrcType = envBuff.SrcType
			});
		}
		playerEnvironmentInfo.HXSkins.AddRange(HXSkins);
		foreach (KeyValuePair<PlayerEnvExtType, int> extParam in ExtParams)
		{
			playerEnvironmentInfo.ExtParams.set_Item(extParam.Key, extParam.Value);
		}
		return playerEnvironmentInfo;
	}
}
