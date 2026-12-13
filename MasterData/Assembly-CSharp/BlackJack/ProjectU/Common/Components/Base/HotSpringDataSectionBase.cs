using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class HotSpringDataSectionBase : DataSection
{
	public Dictionary<int, int> m_levelScores = new Dictionary<int, int>();

	public Dictionary<int, HotSpringRoleInfo> m_roleInfos = new Dictionary<int, HotSpringRoleInfo>();

	[CompilerGenerated]
	private int _0024Sqb;

	[CompilerGenerated]
	private int _0024tqb;

	public HashSet<int> m_randomRoles = new HashSet<int>();

	public int StartLevelId
	{
		[CompilerGenerated]
		get
		{
			return _0024Sqb;
		}
		[CompilerGenerated]
		set
		{
			_0024Sqb = value;
		}
	}

	public int StartRandomSeed
	{
		[CompilerGenerated]
		get
		{
			return _0024tqb;
		}
		[CompilerGenerated]
		set
		{
			_0024tqb = value;
		}
	}

	public override void ClearInitedData()
	{
		m_levelScores.Clear();
		m_roleInfos.Clear();
		m_randomRoles.Clear();
	}

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_HotSpring;
	}

	public void _0024erc()
	{
		m_levelScores.Clear();
		m_roleInfos.Clear();
		StartLevelId = 0;
		StartRandomSeed = 0;
		m_randomRoles.Clear();
		_0024scd();
	}
}
