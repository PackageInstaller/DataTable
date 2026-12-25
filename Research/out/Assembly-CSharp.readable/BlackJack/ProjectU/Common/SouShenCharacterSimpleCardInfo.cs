using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common;

public class SouShenCharacterSimpleCardInfo : SouShenSimpleCardInfo
{
	[CompilerGenerated]
	private List<int> _0024ySA;

	[CompilerGenerated]
	private List<int> _0024YSA;

	private int _0024zSA;

	[CompilerGenerated]
	private int _0024ZSA;

	private readonly ConfigDataSouShenCharacterCardInfo _0024atA;

	public List<int> ActiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024ySA;
		}
		[CompilerGenerated]
		set
		{
			_0024ySA = value;
		}
	}

	public List<int> PassiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024YSA;
		}
		[CompilerGenerated]
		set
		{
			_0024YSA = value;
		}
	}

	public int SkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZSA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZSA = value;
		}
	}

	public SouShenCharacterSimpleCardInfo(ConfigDataSouShenCardInfo p1)
		: base(p1)
	{
		_0024atA = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(p1.ID);
		SkinId = 0;
	}

	public override int _0024ajd()
	{
		return (int)Math.Floor((double)_0024nMb() / 100.0 + (double)_0024zSA / (double)ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost);
	}

	public override int _0024Ajd()
	{
		return _0024atA.CharacterId;
	}

	public void _0024NMb(IEnumerable<int> p1, IEnumerable<int> p2)
	{
		ActiveSkillIds = new List<int>(p1);
		PassiveSkillIds = new List<int>(p2);
		_0024zSA = CharacterHelper.CalcSkillPointCostCount(ActiveSkillIds, PassiveSkillIds);
	}
}
