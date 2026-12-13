using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common;

public class SouShenCharacterSimpleCardInfo : SouShenSimpleCardInfo
{
	[CompilerGenerated]
	private List<int> _0024fSA;

	[CompilerGenerated]
	private List<int> _0024FSA;

	private int _0024gSA;

	[CompilerGenerated]
	private int _0024GSA;

	private readonly ConfigDataSouShenCharacterCardInfo _0024hSA;

	public List<int> ActiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024fSA;
		}
		[CompilerGenerated]
		set
		{
			_0024fSA = value;
		}
	}

	public List<int> PassiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024FSA;
		}
		[CompilerGenerated]
		set
		{
			_0024FSA = value;
		}
	}

	public int SkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024GSA;
		}
		[CompilerGenerated]
		set
		{
			_0024GSA = value;
		}
	}

	public SouShenCharacterSimpleCardInfo(ConfigDataSouShenCardInfo _1)
		: base(_1)
	{
		_0024hSA = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(_1.ID);
		SkinId = 0;
	}

	public override int _0024yHd()
	{
		return (int)Math.Floor((double)_0024hmb() / 100.0 + (double)_0024gSA / (double)ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost);
	}

	public override int _0024YHd()
	{
		return _0024hSA.CharacterId;
	}

	public void _0024Hmb(IEnumerable<int> _1, IEnumerable<int> _1)
	{
		ActiveSkillIds = new List<int>(_1);
		PassiveSkillIds = new List<int>(_1);
		_0024gSA = CharacterHelper.CalcSkillPointCostCount(ActiveSkillIds, PassiveSkillIds);
	}
}
