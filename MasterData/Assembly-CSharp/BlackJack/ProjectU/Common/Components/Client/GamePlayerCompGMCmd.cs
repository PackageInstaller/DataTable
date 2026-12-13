using System.Text;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompGMCmd : GamePlayerCompGMCmdBase, IGamePlayerCompGMCmd, IGamePlayerGMCmd, IGamePlayerGMCmdBase, IGamePlayerCompGMCmdBase, IGamePlayerComp
{
	private IGamePlayerCompBasicCtx _0024iBb;

	private IGamePlayerCompBattle _0024IBb;

	private IGamePlayerCompGuild _0024jBb;

	private IGamePlayerCompTearlessGate _0024JBb;

	private IGamePlayerCompFaBao _0024kBb;

	private IGamePlayerCompSelfBuildSect _0024KBb;

	private IGamePlayerCompCharacter _0024lBb;

	private IGamePlayerCompSouShen _0024LBb;

	protected IGamePlayerCompXiyou m_compXiyou;

	private IGamePlayerCompEquipSeparator _0024mBb;

	private IGamePlayerCompTaiWuXiShuai _0024MBb;

	public GamePlayerCompGMCmd(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		_0024IBb = m_compBattleBase as IGamePlayerCompBattle;
		_0024jBb = _0024kPB()._0024ikD<IGamePlayerCompGuild>("Guild");
		_0024iBb = _0024kPB()._0024ikD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024JBb = _0024kPB()._0024ikD<IGamePlayerCompTearlessGate>("TearlessGate");
		_0024kBb = _0024kPB()._0024ikD<IGamePlayerCompFaBao>("FaBao");
		_0024lBb = _0024kPB()._0024ikD<IGamePlayerCompCharacter>("Character");
		_0024KBb = _0024kPB()._0024ikD<IGamePlayerCompSelfBuildSect>("SelfBuildSect");
		_0024LBb = _0024kPB()._0024ikD<IGamePlayerCompSouShen>("SouShen");
		m_compXiyou = _0024kPB()._0024ikD<IGamePlayerCompXiyou>("Xiyou");
		_0024mBb = _0024kPB()._0024ikD<IGamePlayerCompEquipSeparator>("EquipSeparator");
		_0024MBb = _0024kPB()._0024ikD<IGamePlayerCompTaiWuXiShuai>("TaiWuXiShuai");
		return true;
	}

	protected override bool _0024zsd(out int _1)
	{
		_1 = 0;
		return _0024jBb._0024HSd()?._0024WWc(_0024iBb._0024PeD(), m_command, m_paramList, m_paramStrDirt, out _1) ?? false;
	}

	protected override bool _0024Zsd(out int _1)
	{
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		string[] array = m_paramList.get_Item(0).Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result) && !_0024IBb._0024ufd(result))
			{
				_0024IBb._0024Ufd(result);
				_0024lPB("Complete Achievement:", result);
			}
		}
		_1 = 0;
		return true;
	}

	protected override bool _0024aSd(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		bool result = false;
		if (!bool.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		BattleBase battleFromContextByGM = _0024kPB()._0024jkD().GetBattleFromContextByGM();
		if (battleFromContextByGM == null)
		{
			_1 = 1045;
			return false;
		}
		if (!(battleFromContextByGM is Battle4SinglePlayer battle4SinglePlayer))
		{
			_1 = 1045;
			return false;
		}
		battleFromContextByGM._0024Ozc(result);
		foreach (BattleTeamBase item in battle4SinglePlayer._0024HqC(BattleTeamType.TeamBNpc))
		{
			item._0024qHA(result);
		}
		BattleRecord battleRecord = battle4SinglePlayer._0024tyC()._0024VwC();
		if (battleRecord != null)
		{
			battleRecord.m_playerControlNPCByGM = result;
		}
		_1 = 0;
		return true;
	}

	protected override bool _0024ASd(out int _1)
	{
		if (!base._0024ASd(out _1))
		{
			return false;
		}
		_0024kBb._0024aRd(0)._0024EHB(PropertiesId.PropertiesId_HpMax_F, out var _2);
		_0024lPB("[fabao] formation hpMax:{0}", _2);
		return true;
	}

	protected override bool _0024bSd(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		_0024lBb._0024NPd(num);
		return true;
	}

	protected override bool _0024BSd(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		SBSectDefenceInfo sBSectDefenceInfo = _0024KBb._0024JVd();
		if (sBSectDefenceInfo == null || sBSectDefenceInfo.CityDefenceInfos == null)
		{
			_1 = 13603;
			return false;
		}
		if (!sBSectDefenceInfo.CityDefenceInfos.TryGetValue(num, out var value))
		{
			_1 = 13603;
			return false;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"[SBSect] city={num} ");
		stringBuilder.Append(" CharInfos=> ");
		int num2 = 0;
		foreach (SBSectDefenceCharInfo charInfo in value.CharInfos)
		{
			if (num2 != 0)
			{
				stringBuilder.Append("/");
			}
			stringBuilder.Append($"{charInfo.InstanceInfo.m_charId}:{charInfo.Position.X}:{charInfo.Position.Y}:{charInfo.ActionValue}");
			num2++;
		}
		stringBuilder.Append(" OrganInfos=> ");
		num2 = 0;
		foreach (SBSectDefenceOrganInfo organInfo in value.OrganInfos)
		{
			if (num2 != 0)
			{
				stringBuilder.Append("/");
			}
			stringBuilder.Append($"{organInfo.Id}:{organInfo.Position.X}:{organInfo.Position.Y}:{organInfo.Level}");
			num2++;
		}
		_0024lPB(stringBuilder.ToString());
		return true;
	}

	protected override bool _0024cSd(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		_0024lBb._0024oPd(num);
		return true;
	}

	protected override bool _0024CSd(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 3)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		int num3 = _0024hwB(2);
		return _0024LBb._0024Wwd(num, num2, num3, out _1);
	}

	protected override bool _0024dSd(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hwB(0);
		int num2 = _0024hwB(1);
		_1 = 0;
		m_compXiyou._0024mzd(num, num2);
		return true;
	}

	protected override bool _0024DSd(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 4)
		{
			_1 = 4002;
			return false;
		}
		EquipSeparatorType equipSeparatorType = (EquipSeparatorType)_0024hwB(0);
		int num = _0024hwB(1);
		int num2 = _0024hwB(2);
		int num3 = _0024hwB(3);
		_0024mBb._0024Nrd(equipSeparatorType, num, num2, num3);
		return true;
	}

	protected override bool _0024eSd(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		if (_0024MBb == null)
		{
			_1 = 4001;
			return false;
		}
		return _0024MBb._0024gZD(result, out _1);
	}
}
