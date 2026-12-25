using System.Text;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompGMCmd : GamePlayerCompGMCmdBase, IGamePlayerCompGMCmd, IGamePlayerGMCmd, IGamePlayerGMCmdBase, IGamePlayerCompGMCmdBase, IGamePlayerComp
{
	private IGamePlayerCompBasicCtx _0024beb;

	private IGamePlayerCompBattle _0024Beb;

	private IGamePlayerCompGuild _0024ceb;

	private IGamePlayerCompTearlessGate _0024Ceb;

	private IGamePlayerCompFaBao _0024deb;

	private IGamePlayerCompSelfBuildSect _0024Deb;

	private IGamePlayerCompCharacter _0024eeb;

	private IGamePlayerCompSouShen _0024Eeb;

	protected IGamePlayerCompXiyou m_compXiyou;

	private IGamePlayerCompEquipSeparator _0024feb;

	private IGamePlayerCompTaiWuXiShuai _0024Feb;

	public GamePlayerCompGMCmd(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		_0024Beb = m_compBattleBase as IGamePlayerCompBattle;
		_0024ceb = _0024NrB()._0024aQD<IGamePlayerCompGuild>("Guild");
		_0024beb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtx>("BasicCtx");
		_0024Ceb = _0024NrB()._0024aQD<IGamePlayerCompTearlessGate>("TearlessGate");
		_0024deb = _0024NrB()._0024aQD<IGamePlayerCompFaBao>("FaBao");
		_0024eeb = _0024NrB()._0024aQD<IGamePlayerCompCharacter>("Character");
		_0024Deb = _0024NrB()._0024aQD<IGamePlayerCompSelfBuildSect>("SelfBuildSect");
		_0024Eeb = _0024NrB()._0024aQD<IGamePlayerCompSouShen>("SouShen");
		m_compXiyou = _0024NrB()._0024aQD<IGamePlayerCompXiyou>("Xiyou");
		_0024feb = _0024NrB()._0024aQD<IGamePlayerCompEquipSeparator>("EquipSeparator");
		_0024Feb = _0024NrB()._0024aQD<IGamePlayerCompTaiWuXiShuai>("TaiWuXiShuai");
		return true;
	}

	protected override bool _0024fyd(out int p1)
	{
		p1 = 0;
		return _0024ceb._0024oyd()?._0024NcC(_0024beb._0024qkD(), m_command, m_paramList, m_paramStrDirt, out p1) ?? false;
	}

	protected override bool _0024gyd(out int p1)
	{
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		string[] array = m_paramList.get_Item(0).Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			if (int.TryParse(array[i], out var result) && !_0024Beb._0024yKd(result))
			{
				_0024Beb._0024YKd(result);
				_0024OrB("Complete Achievement:", result);
			}
		}
		p1 = 0;
		return true;
	}

	protected override bool _0024Gyd(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		bool result = false;
		if (!bool.TryParse(m_paramList.get_Item(0), out result))
		{
			p1 = 4002;
			return false;
		}
		BattleBase battleFromContextByGM = _0024NrB()._0024bQD().GetBattleFromContextByGM();
		if (battleFromContextByGM == null)
		{
			p1 = 1045;
			return false;
		}
		if (!(battleFromContextByGM is Battle4SinglePlayer battle4SinglePlayer))
		{
			p1 = 1045;
			return false;
		}
		battleFromContextByGM._0024FEC(result);
		foreach (BattleTeamBase item in battle4SinglePlayer._0024KVC(BattleTeamType.TeamBNpc))
		{
			item._0024BiA(result);
		}
		BattleRecord battleRecord = battle4SinglePlayer._0024xDd()._0024YBd();
		if (battleRecord != null)
		{
			battleRecord.m_playerControlNPCByGM = result;
		}
		p1 = 0;
		return true;
	}

	protected override bool _0024hyd(out int p1)
	{
		if (!base._0024hyd(out p1))
		{
			return false;
		}
		_0024deb._0024gxd(0)._0024YIB(PropertiesId.PropertiesId_HpMax_F, out var p2);
		_0024OrB("[fabao] formation hpMax:{0}", p2);
		return true;
	}

	protected override bool _0024Hyd(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		_0024eeb._0024Tvd(p2);
		return true;
	}

	protected override bool _0024iyd(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int num = _0024SXB(0);
		SBSectDefenceInfo sBSectDefenceInfo = _0024Deb._0024VbD();
		if (sBSectDefenceInfo == null || sBSectDefenceInfo.CityDefenceInfos == null)
		{
			p1 = 13603;
			return false;
		}
		if (!sBSectDefenceInfo.CityDefenceInfos.TryGetValue(num, out var value))
		{
			p1 = 13603;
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
		_0024OrB(stringBuilder.ToString());
		return true;
	}

	protected override bool _0024Iyd(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		_0024eeb._0024uvd(p2);
		return true;
	}

	protected override bool _0024jyd(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 3)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		int p4 = _0024SXB(2);
		return _0024Eeb._0024IcD(p2, p3, p4, out p1);
	}

	protected override bool _0024Jyd(out int p1)
	{
		if (m_paramList.Count != 2)
		{
			p1 = 4002;
			return false;
		}
		int p2 = _0024SXB(0);
		int p3 = _0024SXB(1);
		p1 = 0;
		m_compXiyou._0024LfD(p2, p3);
		return true;
	}

	protected override bool _0024kyd(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 4)
		{
			p1 = 4002;
			return false;
		}
		EquipSeparatorType p2 = (EquipSeparatorType)_0024SXB(0);
		int p3 = _0024SXB(1);
		int p4 = _0024SXB(2);
		int p5 = _0024SXB(3);
		_0024feb._0024TWd(p2, p3, p4, p5);
		return true;
	}

	protected override bool _0024Kyd(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!int.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		if (_0024Feb == null)
		{
			p1 = 4001;
			return false;
		}
		return _0024Feb._0024Mge(result, out p1);
	}
}
