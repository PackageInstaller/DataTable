using System.Text;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompGMCmd : GamePlayerCompGMCmdBase, IGamePlayerCompGMCmd, IGamePlayerGMCmd, IGamePlayerGMCmdBase, IGamePlayerCompGMCmdBase, IGamePlayerComp
{
	private IGamePlayerCompBasicCtx _0024DDb;

	private IGamePlayerCompBattle _0024eDb;

	private IGamePlayerCompGuild _0024EDb;

	private IGamePlayerCompTearlessGate _0024fDb;

	private IGamePlayerCompFaBao _0024FDb;

	private IGamePlayerCompSelfBuildSect _0024gDb;

	private IGamePlayerCompCharacter _0024GDb;

	private IGamePlayerCompSouShen _0024hDb;

	protected IGamePlayerCompXiyou m_compXiyou;

	private IGamePlayerCompEquipSeparator _0024HDb;

	private IGamePlayerCompTaiWuXiShuai _0024iDb;

	public GamePlayerCompGMCmd(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		_0024eDb = m_compBattleBase as IGamePlayerCompBattle;
		_0024EDb = _0024fQB()._0024ypD<IGamePlayerCompGuild>("Guild");
		_0024DDb = _0024fQB()._0024ypD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024fDb = _0024fQB()._0024ypD<IGamePlayerCompTearlessGate>("TearlessGate");
		_0024FDb = _0024fQB()._0024ypD<IGamePlayerCompFaBao>("FaBao");
		_0024GDb = _0024fQB()._0024ypD<IGamePlayerCompCharacter>("Character");
		_0024gDb = _0024fQB()._0024ypD<IGamePlayerCompSelfBuildSect>("SelfBuildSect");
		_0024hDb = _0024fQB()._0024ypD<IGamePlayerCompSouShen>("SouShen");
		m_compXiyou = _0024fQB()._0024ypD<IGamePlayerCompXiyou>("Xiyou");
		_0024HDb = _0024fQB()._0024ypD<IGamePlayerCompEquipSeparator>("EquipSeparator");
		_0024iDb = _0024fQB()._0024ypD<IGamePlayerCompTaiWuXiShuai>("TaiWuXiShuai");
		return true;
	}

	protected override bool _0024dxd(out int _1)
	{
		_1 = 0;
		return _0024EDb._0024mxd()?._0024SbC(_0024DDb._0024ojD(), m_command, m_paramList, m_paramStrDirt, out _1) ?? false;
	}

	protected override bool _0024exd(out int _1)
	{
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		string[] array = m_paramList.get_Item(0).Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result) && !_0024eDb._0024wJd(result))
			{
				_0024eDb._0024WJd(result);
				_0024gQB("Complete Achievement:", result);
			}
		}
		_1 = 0;
		return true;
	}

	protected override bool _0024Exd(out int _1)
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
		BattleBase battleFromContextByGM = _0024fQB()._0024zpD().GetBattleFromContextByGM();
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
		battleFromContextByGM._0024KDC(result);
		foreach (BattleTeamBase item in battle4SinglePlayer._0024kUC(BattleTeamType.TeamBNpc))
		{
			item._0024nHA(result);
		}
		BattleRecord battleRecord = battle4SinglePlayer._0024vCd()._0024XAd();
		if (battleRecord != null)
		{
			battleRecord.m_playerControlNPCByGM = result;
		}
		_1 = 0;
		return true;
	}

	protected override bool _0024fxd(out int _1)
	{
		if (!base._0024fxd(out _1))
		{
			return false;
		}
		_0024FDb._0024ewd(0)._0024qiB(PropertiesId.PropertiesId_HpMax_F, out var _2);
		_0024gQB("[fabao] formation hpMax:{0}", _2);
		return true;
	}

	protected override bool _0024Fxd(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		_0024GDb._0024Rud(num);
		return true;
	}

	protected override bool _0024gxd(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		SBSectDefenceInfo sBSectDefenceInfo = _0024gDb._0024TaD();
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
		_0024gQB(stringBuilder.ToString());
		return true;
	}

	protected override bool _0024Gxd(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		_0024GDb._0024sud(num);
		return true;
	}

	protected override bool _0024hxd(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 3)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		int num3 = _0024hxB(2);
		return _0024hDb._0024GbD(num, num2, num3, out _1);
	}

	protected override bool _0024Hxd(out int _1)
	{
		if (m_paramList.Count != 2)
		{
			_1 = 4002;
			return false;
		}
		int num = _0024hxB(0);
		int num2 = _0024hxB(1);
		_1 = 0;
		m_compXiyou._0024JeD(num, num2);
		return true;
	}

	protected override bool _0024ixd(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 4)
		{
			_1 = 4002;
			return false;
		}
		EquipSeparatorType equipSeparatorType = (EquipSeparatorType)_0024hxB(0);
		int num = _0024hxB(1);
		int num2 = _0024hxB(2);
		int num3 = _0024hxB(3);
		_0024HDb._0024RVd(equipSeparatorType, num, num2, num3);
		return true;
	}

	protected override bool _0024Ixd(out int _1)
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
		if (_0024iDb == null)
		{
			_1 = 4001;
			return false;
		}
		return _0024iDb._0024efe(result, out _1);
	}
}
