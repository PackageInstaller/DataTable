using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public sealed class MajorBattleFieldGridInfo
{
	[CompilerGenerated]
	private int _0024XkA;

	[CompilerGenerated]
	private MajorBattleFieldInitialOwner _0024ykA;

	[CompilerGenerated]
	private int _0024YkA;

	[CompilerGenerated]
	private List<int> _0024zkA = new List<int>();

	[CompilerGenerated]
	private List<MajorBattleFieldGridEffectStateInfo> _0024ZkA = new List<MajorBattleFieldGridEffectStateInfo>();

	public int GridId
	{
		[CompilerGenerated]
		get
		{
			return _0024XkA;
		}
		[CompilerGenerated]
		set
		{
			_0024XkA = value;
		}
	}

	public MajorBattleFieldInitialOwner Owner
	{
		[CompilerGenerated]
		get
		{
			return _0024ykA;
		}
		[CompilerGenerated]
		set
		{
			_0024ykA = value;
		}
	}

	public int BattleSceneOverrideConfId
	{
		[CompilerGenerated]
		get
		{
			return _0024YkA;
		}
		[CompilerGenerated]
		set
		{
			_0024YkA = value;
		}
	}

	public List<int> StaticEffectIds
	{
		[CompilerGenerated]
		get
		{
			return _0024zkA;
		}
		[CompilerGenerated]
		set
		{
			_0024zkA = value;
		}
	}

	public List<MajorBattleFieldGridEffectStateInfo> DynamicEffects
	{
		[CompilerGenerated]
		get
		{
			return _0024ZkA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZkA = value;
		}
	}
}
