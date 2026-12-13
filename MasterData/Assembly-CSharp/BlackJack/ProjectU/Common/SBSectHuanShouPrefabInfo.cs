using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectHuanShouPrefabInfo
{
	[CompilerGenerated]
	private int _0024WQA;

	[CompilerGenerated]
	private string _0024xQA;

	[CompilerGenerated]
	private int _0024XQA;

	[CompilerGenerated]
	private int _0024yQA;

	[CompilerGenerated]
	private bool _0024YQA;

	public int PrefabIdx
	{
		[CompilerGenerated]
		get
		{
			return _0024WQA;
		}
		[CompilerGenerated]
		set
		{
			_0024WQA = value;
		}
	}

	public string PrefabName
	{
		[CompilerGenerated]
		get
		{
			return _0024xQA;
		}
		[CompilerGenerated]
		set
		{
			_0024xQA = value;
		}
	}

	public int HuanShouId
	{
		[CompilerGenerated]
		get
		{
			return _0024XQA;
		}
		[CompilerGenerated]
		set
		{
			_0024XQA = value;
		}
	}

	public int CrystalPlanIdx
	{
		[CompilerGenerated]
		get
		{
			return _0024yQA;
		}
		[CompilerGenerated]
		set
		{
			_0024yQA = value;
		}
	}

	public bool IsSavedAsPrefab
	{
		[CompilerGenerated]
		get
		{
			return _0024YQA;
		}
		[CompilerGenerated]
		set
		{
			_0024YQA = value;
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
