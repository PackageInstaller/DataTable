using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class SelfBuildSectDataSectionBase : DataSection
{
	[CompilerGenerated]
	private int _0024ttb;

	[CompilerGenerated]
	private SBSectSeasonStage _0024Ttb;

	[CompilerGenerated]
	private int _0024utb;

	[CompilerGenerated]
	private bool _0024Utb;

	[CompilerGenerated]
	private bool _0024vtb;

	protected Dictionary<int, SBSectCharacterInfo> m_sectCharList = new Dictionary<int, SBSectCharacterInfo>();

	[CompilerGenerated]
	private int _0024Vtb;

	[CompilerGenerated]
	private int _0024wtb;

	private List<int> _0024Wtb = new List<int>();

	private List<int> _0024xtb = new List<int>();

	[CompilerGenerated]
	private bool _0024Xtb;

	[CompilerGenerated]
	private SBSectCustomizedActorInfo _0024ytb;

	private Dictionary<int, int> _0024Ytb = new Dictionary<int, int>();

	private Dictionary<int, int> _0024ztb = new Dictionary<int, int>();

	[CompilerGenerated]
	private SBSectSeasonInfo _0024Ztb;

	public List<SBSectOrganSurgeryInfo> m_organSurgeryInfos = new List<SBSectOrganSurgeryInfo>();

	public List<SBSectOrganInfo> m_organInfos = new List<SBSectOrganInfo>();

	[CompilerGenerated]
	private int _0024aTb;

	public SBSectHuanShouCommonInfo HuanShouCommonInfo = new SBSectHuanShouCommonInfo();

	public int ServerSeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024ttb;
		}
		[CompilerGenerated]
		set
		{
			_0024ttb = value;
		}
	}

	public SBSectSeasonStage ServerSeasonStage
	{
		[CompilerGenerated]
		get
		{
			return _0024Ttb;
		}
		[CompilerGenerated]
		set
		{
			_0024Ttb = value;
		}
	}

	public int Force
	{
		[CompilerGenerated]
		get
		{
			return _0024utb;
		}
		[CompilerGenerated]
		set
		{
			_0024utb = value;
		}
	}

	public bool IsServerInited
	{
		[CompilerGenerated]
		get
		{
			return _0024Utb;
		}
		[CompilerGenerated]
		set
		{
			_0024Utb = value;
		}
	}

	public bool SBSectInited
	{
		[CompilerGenerated]
		get
		{
			return _0024vtb;
		}
		[CompilerGenerated]
		set
		{
			_0024vtb = value;
		}
	}

	public int HomeStyleId
	{
		[CompilerGenerated]
		get
		{
			return _0024Vtb;
		}
		[CompilerGenerated]
		set
		{
			_0024Vtb = value;
		}
	}

	public int PlaqueStyleId
	{
		[CompilerGenerated]
		get
		{
			return _0024wtb;
		}
		[CompilerGenerated]
		set
		{
			_0024wtb = value;
		}
	}

	public List<int> HomeStyleIds => _0024Wtb;

	public List<int> PlaqueStyleIds => _0024xtb;

	public bool ShiTuRelationIsReady
	{
		[CompilerGenerated]
		get
		{
			return _0024Xtb;
		}
		[CompilerGenerated]
		set
		{
			_0024Xtb = value;
		}
	}

	public SBSectCustomizedActorInfo CustomizedActorInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024ytb;
		}
		[CompilerGenerated]
		set
		{
			_0024ytb = value;
		}
	}

	public Dictionary<int, int> ShiFuInfos => _0024Ytb;

	public Dictionary<int, int> TuDiInfos => _0024ztb;

	public SBSectSeasonInfo SeasonInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024Ztb;
		}
		[CompilerGenerated]
		set
		{
			_0024Ztb = value;
		}
	}

	public int ReputationClaimedLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024aTb;
		}
		[CompilerGenerated]
		set
		{
			_0024aTb = value;
		}
	}

	public override DataSectionId _0024WpD()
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

	public void _0024TVc()
	{
		m_sectCharList.Clear();
		_0024uGd();
	}

	public int _0024uVc()
	{
		return m_sectCharList.Count;
	}

	public IEnumerable<SBSectCharacterInfo> _0024UVc()
	{
		foreach (KeyValuePair<int, SBSectCharacterInfo> sectChar in m_sectCharList)
		{
			yield return sectChar.Value;
		}
	}

	public bool _0024vVc(int _1)
	{
		return m_sectCharList.ContainsKey(_1);
	}

	public SBSectCharacterInfo _0024VVc(int _1)
	{
		if (!m_sectCharList.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024wVc(SBSectCharacterInfo _1)
	{
		if (_1 != null)
		{
			m_sectCharList.set_Item(_1.CharId, _1);
		}
	}

	public void _0024WVc(SBSectCharacterInfo _1)
	{
		m_sectCharList.set_Item(_1.CharId, _1);
		_0024uGd();
	}

	public void _0024xVc(SBSectCharacterInfo _1)
	{
		if (_1 != null && _0024vVc(_1.CharId))
		{
			m_sectCharList.set_Item(_1.CharId, _1);
			_0024uGd();
		}
	}
}
