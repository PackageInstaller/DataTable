using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectHuanShouPrefabInfo
{
	[CompilerGenerated]
	private int _0024mqA;

	[CompilerGenerated]
	private string _0024MqA;

	[CompilerGenerated]
	private int _0024nqA;

	[CompilerGenerated]
	private int _0024NqA;

	[CompilerGenerated]
	private bool _0024oqA;

	public int PrefabIdx
	{
		[CompilerGenerated]
		get
		{
			return _0024mqA;
		}
		[CompilerGenerated]
		set
		{
			_0024mqA = value;
		}
	}

	public string PrefabName
	{
		[CompilerGenerated]
		get
		{
			return _0024MqA;
		}
		[CompilerGenerated]
		set
		{
			_0024MqA = value;
		}
	}

	public int HuanShouId
	{
		[CompilerGenerated]
		get
		{
			return _0024nqA;
		}
		[CompilerGenerated]
		set
		{
			_0024nqA = value;
		}
	}

	public int CrystalPlanIdx
	{
		[CompilerGenerated]
		get
		{
			return _0024NqA;
		}
		[CompilerGenerated]
		set
		{
			_0024NqA = value;
		}
	}

	public bool IsSavedAsPrefab
	{
		[CompilerGenerated]
		get
		{
			return _0024oqA;
		}
		[CompilerGenerated]
		set
		{
			_0024oqA = value;
		}
	}

	public SBSectHuanShouPrefabInfo(int _1)
	{
		PrefabIdx = _1;
		PrefabName = string.Empty;
		HuanShouId = 0;
		CrystalPlanIdx = 0;
		IsSavedAsPrefab = false;
	}
}
