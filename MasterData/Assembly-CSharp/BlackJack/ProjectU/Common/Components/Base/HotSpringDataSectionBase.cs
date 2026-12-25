using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class HotSpringDataSectionBase : DataSection
{
	public Dictionary<int, int> m_levelScores = new Dictionary<int, int>();

	public Dictionary<int, HotSpringRoleInfo> m_roleInfos = new Dictionary<int, HotSpringRoleInfo>();

	[CompilerGenerated]
	private int _0024LTb;

	[CompilerGenerated]
	private int _0024mTb;

	public HashSet<int> m_randomRoles = new HashSet<int>();

	public int StartLevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024LTb;
		}
		[CompilerGenerated]
		set
		{
			_0024LTb = value;
		}
	}

	public int StartRandomSeed
	{
		[CompilerGenerated]
		get
		{
			return _0024mTb;
		}
		[CompilerGenerated]
		set
		{
			_0024mTb = value;
		}
	}

	public override void ClearInitedData()
	{
		m_levelScores.Clear();
		m_roleInfos.Clear();
		m_randomRoles.Clear();
	}

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_HotSpring;
	}

	public void _0024uwc()
	{
		m_levelScores.Clear();
		m_roleInfos.Clear();
		StartLevelId = 0;
		StartRandomSeed = 0;
		m_randomRoles.Clear();
		_0024wHd();
	}
}
