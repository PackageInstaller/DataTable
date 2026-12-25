using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectHuanShouPrefabInfo
{
	[CompilerGenerated]
	private int _0024PrA;

	[CompilerGenerated]
	private string _0024qrA;

	[CompilerGenerated]
	private int _0024QrA;

	[CompilerGenerated]
	private int _0024rrA;

	[CompilerGenerated]
	private bool _0024RrA;

	public int PrefabIdx
	{
		[CompilerGenerated]
		get
		{
			return _0024PrA;
		}
		[CompilerGenerated]
		set
		{
			_0024PrA = value;
		}
	}

	public string PrefabName
	{
		[CompilerGenerated]
		get
		{
			return _0024qrA;
		}
		[CompilerGenerated]
		set
		{
			_0024qrA = value;
		}
	}

	public int HuanShouId
	{
		[CompilerGenerated]
		get
		{
			return _0024QrA;
		}
		[CompilerGenerated]
		set
		{
			_0024QrA = value;
		}
	}

	public int CrystalPlanIdx
	{
		[CompilerGenerated]
		get
		{
			return _0024rrA;
		}
		[CompilerGenerated]
		set
		{
			_0024rrA = value;
		}
	}

	public bool IsSavedAsPrefab
	{
		[CompilerGenerated]
		get
		{
			return _0024RrA;
		}
		[CompilerGenerated]
		set
		{
			_0024RrA = value;
		}
	}

	public SBSectHuanShouPrefabInfo(int p1)
	{
		PrefabIdx = p1;
		PrefabName = string.Empty;
		HuanShouId = 0;
		CrystalPlanIdx = 0;
		IsSavedAsPrefab = false;
	}
}
