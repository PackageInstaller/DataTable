using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PlayerEnvironmentInfo
{
	public class BuffInfo
	{
		[CompilerGenerated]
		private int _0024Jz;

		[CompilerGenerated]
		private BufSrcType _0024kz;

		public int BuffId
		{
			[CompilerGenerated]
			get
			{
				return _0024Jz;
			}
			[CompilerGenerated]
			set
			{
				_0024Jz = value;
			}
		}

		public BufSrcType SrcType
		{
			[CompilerGenerated]
			get
			{
				return _0024kz;
			}
			[CompilerGenerated]
			set
			{
				_0024kz = value;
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
	private string _0024jz;

	public List<BuffInfo> EnvBuffs = new List<BuffInfo>();

	public List<int> HXSkins = new List<int>();

	public Dictionary<PlayerEnvExtType, int> ExtParams = new Dictionary<PlayerEnvExtType, int>();

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024jz;
		}
		[CompilerGenerated]
		set
		{
			_0024jz = value;
		}
	}

	public PlayerEnvironmentInfo _0024neb()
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
