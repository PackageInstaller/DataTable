using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class SelfBuildSectDataSectionBase : DataSection
{
	[CompilerGenerated]
	private int _0024wqb;

	[CompilerGenerated]
	private SBSectSeasonStage _0024Wqb;

	[CompilerGenerated]
	private int _0024xqb;

	[CompilerGenerated]
	private bool _0024Xqb;

	[CompilerGenerated]
	private bool _0024yqb;

	protected Dictionary<int, SBSectCharacterInfo> m_sectCharList = new Dictionary<int, SBSectCharacterInfo>();

	[CompilerGenerated]
	private int _0024Yqb;

	[CompilerGenerated]
	private int _0024zqb;

	private List<int> _0024Zqb = new List<int>();

	private List<int> _0024aQb = new List<int>();

	[CompilerGenerated]
	private bool _0024AQb;

	[CompilerGenerated]
	private SBSectCustomizedActorInfo _0024bQb;

	private Dictionary<int, int> _0024BQb = new Dictionary<int, int>();

	private Dictionary<int, int> _0024cQb = new Dictionary<int, int>();

	[CompilerGenerated]
	private SBSectSeasonInfo _0024CQb;

	public List<SBSectOrganSurgeryInfo> m_organSurgeryInfos = new List<SBSectOrganSurgeryInfo>();

	public List<SBSectOrganInfo> m_organInfos = new List<SBSectOrganInfo>();

	[CompilerGenerated]
	private int _0024dQb;

	public SBSectHuanShouCommonInfo HuanShouCommonInfo = new SBSectHuanShouCommonInfo();

	public int ServerSeasonId
	{
		[CompilerGenerated]
		get
		{
			return _0024wqb;
		}
		[CompilerGenerated]
		set
		{
			_0024wqb = value;
		}
	}

	public SBSectSeasonStage ServerSeasonStage
	{
		[CompilerGenerated]
		get
		{
			return _0024Wqb;
		}
		[CompilerGenerated]
		set
		{
			_0024Wqb = value;
		}
	}

	public int Force
	{
		[CompilerGenerated]
		get
		{
			return _0024xqb;
		}
		[CompilerGenerated]
		set
		{
			_0024xqb = value;
		}
	}

	public bool IsServerInited
	{
		[CompilerGenerated]
		get
		{
			return _0024Xqb;
		}
		[CompilerGenerated]
		set
		{
			_0024Xqb = value;
		}
	}

	public bool SBSectInited
	{
		[CompilerGenerated]
		get
		{
			return _0024yqb;
		}
		[CompilerGenerated]
		set
		{
			_0024yqb = value;
		}
	}

	public int HomeStyleId
	{
		[CompilerGenerated]
		get
		{
			return _0024Yqb;
		}
		[CompilerGenerated]
		set
		{
			_0024Yqb = value;
		}
	}

	public int PlaqueStyleId
	{
		[CompilerGenerated]
		get
		{
			return _0024zqb;
		}
		[CompilerGenerated]
		set
		{
			_0024zqb = value;
		}
	}

	public List<int> HomeStyleIds => _0024Zqb;

	public List<int> PlaqueStyleIds => _0024aQb;

	public bool ShiTuRelationIsReady
	{
		[CompilerGenerated]
		get
		{
			return _0024AQb;
		}
		[CompilerGenerated]
		set
		{
			_0024AQb = value;
		}
	}

	public SBSectCustomizedActorInfo CustomizedActorInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024bQb;
		}
		[CompilerGenerated]
		set
		{
			_0024bQb = value;
		}
	}

	public Dictionary<int, int> ShiFuInfos => _0024BQb;

	public Dictionary<int, int> TuDiInfos => _0024cQb;

	public SBSectSeasonInfo SeasonInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024CQb;
		}
		[CompilerGenerated]
		set
		{
			_0024CQb = value;
		}
	}

	public int ReputationClaimedLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024dQb;
		}
		[CompilerGenerated]
		set
		{
			_0024dQb = value;
		}
	}

	public override DataSectionId _0024GkD()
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

	public void _0024Yrc()
	{
		m_sectCharList.Clear();
		_0024scd();
	}

	public int _0024zrc()
	{
		return m_sectCharList.Count;
	}

	public IEnumerable<SBSectCharacterInfo> _0024Zrc()
	{
		foreach (KeyValuePair<int, SBSectCharacterInfo> sectChar in m_sectCharList)
		{
			yield return sectChar.Value;
		}
	}

	public bool _0024aRc(int _1)
	{
		return m_sectCharList.ContainsKey(_1);
	}

	public SBSectCharacterInfo _0024ARc(int _1)
	{
		if (!m_sectCharList.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public void _0024bRc(SBSectCharacterInfo _1)
	{
		if (_1 != null)
		{
			m_sectCharList.set_Item(_1.CharId, _1);
		}
	}

	public void _0024BRc(SBSectCharacterInfo _1)
	{
		m_sectCharList.set_Item(_1.CharId, _1);
		_0024scd();
	}

	public void _0024cRc(SBSectCharacterInfo _1)
	{
		if (_1 != null && _0024aRc(_1.CharId))
		{
			m_sectCharList.set_Item(_1.CharId, _1);
			_0024scd();
		}
	}
}
