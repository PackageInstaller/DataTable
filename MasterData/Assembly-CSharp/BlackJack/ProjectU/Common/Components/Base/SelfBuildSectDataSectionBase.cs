using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class SelfBuildSectDataSectionBase : DataSection
{
	[CompilerGenerated]
	private int _0024PTb;

	[CompilerGenerated]
	private SBSectSeasonStage _0024qTb;

	[CompilerGenerated]
	private int _0024QTb;

	[CompilerGenerated]
	private bool _0024rTb;

	[CompilerGenerated]
	private bool _0024RTb;

	protected Dictionary<int, SBSectCharacterInfo> m_sectCharList = new Dictionary<int, SBSectCharacterInfo>();

	[CompilerGenerated]
	private int _0024sTb;

	[CompilerGenerated]
	private int _0024STb;

	private List<int> _0024tTb = new List<int>();

	private List<int> _0024TTb = new List<int>();

	[CompilerGenerated]
	private bool _0024uTb;

	[CompilerGenerated]
	private SBSectCustomizedActorInfo _0024UTb;

	private Dictionary<int, int> _0024vTb = new Dictionary<int, int>();

	private Dictionary<int, int> _0024VTb = new Dictionary<int, int>();

	[CompilerGenerated]
	private SBSectSeasonInfo _0024wTb;

	public List<SBSectOrganSurgeryInfo> m_organSurgeryInfos = new List<SBSectOrganSurgeryInfo>();

	public List<SBSectOrganInfo> m_organInfos = new List<SBSectOrganInfo>();

	[CompilerGenerated]
	private int _0024WTb;

	public SBSectHuanShouCommonInfo HuanShouCommonInfo = new SBSectHuanShouCommonInfo();

	public int ServerSeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024PTb;
		}
		[CompilerGenerated]
		set
		{
			_0024PTb = value;
		}
	}

	public SBSectSeasonStage ServerSeasonStage
	{
		[CompilerGenerated]
		get
		{
			return _0024qTb;
		}
		[CompilerGenerated]
		set
		{
			_0024qTb = value;
		}
	}

	public int Force
	{
		[CompilerGenerated]
		get
		{
			return _0024QTb;
		}
		[CompilerGenerated]
		set
		{
			_0024QTb = value;
		}
	}

	public bool IsServerInited
	{
		[CompilerGenerated]
		get
		{
			return _0024rTb;
		}
		[CompilerGenerated]
		set
		{
			_0024rTb = value;
		}
	}

	public bool SBSectInited
	{
		[CompilerGenerated]
		get
		{
			return _0024RTb;
		}
		[CompilerGenerated]
		set
		{
			_0024RTb = value;
		}
	}

	public int HomeStyleId
	{
		[CompilerGenerated]
		get
		{
			return _0024sTb;
		}
		[CompilerGenerated]
		set
		{
			_0024sTb = value;
		}
	}

	public int PlaqueStyleId
	{
		[CompilerGenerated]
		get
		{
			return _0024STb;
		}
		[CompilerGenerated]
		set
		{
			_0024STb = value;
		}
	}

	public List<int> HomeStyleIds => _0024tTb;

	public List<int> PlaqueStyleIds => _0024TTb;

	public bool ShiTuRelationIsReady
	{
		[CompilerGenerated]
		get
		{
			return _0024uTb;
		}
		[CompilerGenerated]
		set
		{
			_0024uTb = value;
		}
	}

	public SBSectCustomizedActorInfo CustomizedActorInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024UTb;
		}
		[CompilerGenerated]
		set
		{
			_0024UTb = value;
		}
	}

	public Dictionary<int, int> ShiFuInfos => _0024vTb;

	public Dictionary<int, int> TuDiInfos => _0024VTb;

	public SBSectSeasonInfo SeasonInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024wTb;
		}
		[CompilerGenerated]
		set
		{
			_0024wTb = value;
		}
	}

	public int ReputationClaimedLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024WTb;
		}
		[CompilerGenerated]
		set
		{
			_0024WTb = value;
		}
	}

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_SelfBuildSect;
	}

	public override void ClearInitedData()
	{
		SBSectInited = false;
		m_sectCharList.Clear();
		HomeStyleIds.Clear();
		HomeStyleId = 0;
		PlaqueStyleIds.Clear();
		PlaqueStyleId = 0;
		ShiFuInfos.Clear();
		TuDiInfos.Clear();
		ShiTuRelationIsReady = false;
		CustomizedActorInfo = null;
		SeasonInfo = null;
		HuanShouCommonInfo.GainedFragRewardList.Clear();
		HuanShouCommonInfo.SnapshotList.Clear();
		IsServerInited = false;
		m_organSurgeryInfos.Clear();
		m_organInfos.Clear();
	}

	public void _0024OWc()
	{
		m_sectCharList.Clear();
		_0024wHd();
	}

	public int _0024pWc()
	{
		return m_sectCharList.Count;
	}

	public IEnumerable<SBSectCharacterInfo> _0024PWc()
	{
		foreach (KeyValuePair<int, SBSectCharacterInfo> sectChar in m_sectCharList)
		{
			yield return sectChar.Value;
		}
	}

	public bool _0024qWc(int p1)
	{
		return m_sectCharList.ContainsKey(p1);
	}

	public SBSectCharacterInfo _0024QWc(int p1)
	{
		if (!m_sectCharList.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024rWc(SBSectCharacterInfo p1)
	{
		if (p1 != null)
		{
			m_sectCharList.set_Item(p1.CharId, p1);
		}
	}

	public void _0024RWc(SBSectCharacterInfo p1)
	{
		m_sectCharList.set_Item(p1.CharId, p1);
		_0024wHd();
	}

	public void _0024sWc(SBSectCharacterInfo p1)
	{
		if (p1 != null && _0024qWc(p1.CharId))
		{
			m_sectCharList.set_Item(p1.CharId, p1);
			_0024wHd();
		}
	}
}
