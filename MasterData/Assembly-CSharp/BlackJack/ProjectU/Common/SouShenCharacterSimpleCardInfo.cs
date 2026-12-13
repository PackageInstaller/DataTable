using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common;

public class SouShenCharacterSimpleCardInfo : SouShenSimpleCardInfo
{
	[CompilerGenerated]
	private List<int> _0024URA;

	[CompilerGenerated]
	private List<int> _0024vRA;

	private int _0024VRA;

	[CompilerGenerated]
	private int _0024wRA;

	private readonly ConfigDataSouShenCharacterCardInfo _0024WRA;

	public List<int> ActiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024URA;
		}
		[CompilerGenerated]
		set
		{
			_0024URA = value;
		}
	}

	public List<int> PassiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024vRA;
		}
		[CompilerGenerated]
		set
		{
			_0024vRA = value;
		}
	}

	public int SkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024wRA;
		}
		[CompilerGenerated]
		set
		{
			_0024wRA = value;
		}
	}

	public SouShenCharacterSimpleCardInfo(ConfigDataSouShenCardInfo _1)
		: base(_1)
	{
		_0024WRA = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(_1.ID);
		SkinId = 0;
	}

	public override int _0024wdd()
	{
		return (int)Math.Floor((double)_0024Dmb() / 100.0 + (double)_0024VRA / (double)ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost);
	}

	public override int _0024Wdd()
	{
		return _0024WRA.CharacterId;
	}

	public void _0024emb(IEnumerable<int> _1, IEnumerable<int> _1)
	{
		ActiveSkillIds = new List<int>(_1);
		PassiveSkillIds = new List<int>(_1);
		_0024VRA = CharacterHelper.CalcSkillPointCostCount(ActiveSkillIds, PassiveSkillIds);
	}
}
