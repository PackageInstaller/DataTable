using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class BattleCompAgent(IBattleCompOwner _1) : BattleCompBase(_1), IBattleCompAgent, IBattleCompBase
{
	private class BattleGMCmd
	{
		public string m_cmdName;

		public List<string> m_cmdParams = new List<string>();

		public void _0024HwA()
		{
			m_cmdName = null;
			m_cmdParams.Clear();
		}
	}

	private IBattleCompMap _0024WU;

	private readonly BattleGMCmd _0024xU = new BattleGMCmd();

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		_0024WU = m_owner._0024OyC();
		return true;
	}

	public bool _0024nXC(string[] _1)
	{
		_0024DwA(_1);
		if (_0024xU.m_cmdName.Equals("setgridoverwriteinfo"))
		{
			_0024ewA();
		}
		else if (_0024xU.m_cmdName.Equals("resetgridoverwriteinfo"))
		{
			_0024EwA();
		}
		else if (_0024xU.m_cmdName.Equals("setactorhp"))
		{
			_0024fwA();
		}
		else if (_0024xU.m_cmdName.Equals("setactorhppercent"))
		{
			_0024gwA();
		}
		else if (_0024xU.m_cmdName.Equals("setactorshieldhp"))
		{
			_0024FwA();
		}
		else if (_0024xU.m_cmdName.Equals("setpvewarfog"))
		{
			_0024GwA();
		}
		else if (_0024xU.m_cmdName.Equals("ctriditionalstyleselectbuf"))
		{
			_0024hwA();
		}
		return true;
	}

	private void _0024DwA(string[] _1)
	{
		_0024xU._0024HwA();
		if (_1.Length < 1)
		{
			throw new BattleGmProcessException(string.Format("rawCmd fail {0}", _1));
		}
		_0024xU.m_cmdName = _1[0].ToLower();
		for (int i = 1; i < _1.Length; i++)
		{
			_0024xU.m_cmdParams.Add(_1[i]);
		}
	}

	private void _0024ewA()
	{
		int num = int.Parse(_0024xU.m_cmdParams.get_Item(0));
		int num2 = int.Parse(_0024xU.m_cmdParams.get_Item(1));
		GridType gridType = (GridType)int.Parse(_0024xU.m_cmdParams.get_Item(2));
		(_0024WU._0024EZc(num, num2) ?? throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetGridOverwriteInfo error grid {num},{num2} not exist"))._0024DH(gridType);
	}

	private void _0024EwA()
	{
		int num = int.Parse(_0024xU.m_cmdParams.get_Item(0));
		int num2 = int.Parse(_0024xU.m_cmdParams.get_Item(1));
		(_0024WU._0024EZc(num, num2) ?? throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetGridOverwriteInfo error grid {num},{num2} not exist"))._0024eH();
	}

	private void _0024fwA()
	{
		int num = int.Parse(_0024xU.m_cmdParams.get_Item(0));
		int num2 = int.Parse(_0024xU.m_cmdParams.get_Item(1));
		int num3 = int.Parse(_0024xU.m_cmdParams.get_Item(2));
		BattleActorChar battleActorChar = (_0024WU._0024EZc(num, num2) ?? throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetGridOverwriteInfo error grid {num},{num2} not exist"))._0024jH();
		if (battleActorChar == null)
		{
			throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetGridOverwriteInfo error grid {num},{num2} actor not exist");
		}
		if (num3 <= 0)
		{
			num3 = 1;
		}
		else if (num3 > battleActorChar._0024dBC())
		{
			num3 = battleActorChar._0024dBC();
		}
		((IBattleActorUnsfae)battleActorChar)._0024NNC(num3);
	}

	private void _0024FwA()
	{
		int num = int.Parse(_0024xU.m_cmdParams.get_Item(0));
		int num2 = int.Parse(_0024xU.m_cmdParams.get_Item(1));
		int num3 = int.Parse(_0024xU.m_cmdParams.get_Item(2));
		BattleActorChar battleActorChar = (_0024WU._0024EZc(num, num2) ?? throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetGridOverwriteInfo error grid {num},{num2} not exist"))._0024jH();
		if (battleActorChar == null)
		{
			throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetGridOverwriteInfo error grid {num},{num2} actor not exist");
		}
		if (num3 <= 0)
		{
			num3 = 1;
		}
		else if (num3 > battleActorChar._0024dfC())
		{
			num3 = battleActorChar._0024dfC();
		}
		battleActorChar._0024CfC(num3);
	}

	private void _0024gwA()
	{
		int num = int.Parse(_0024xU.m_cmdParams.get_Item(0));
		int num2 = int.Parse(_0024xU.m_cmdParams.get_Item(1));
		int num3 = int.Parse(_0024xU.m_cmdParams.get_Item(2));
		IBattleActorUnsfae battleActorUnsfae;
		IBattleActorUnsfae battleActorChar = (battleActorUnsfae = (_0024WU._0024EZc(num, num2) ?? throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetGridOverwriteInfo error grid {num},{num2} not exist"))._0024jH() ?? throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetGridOverwriteInfo error grid {num},{num2} actor not exist"));
		if (num3 <= 0)
		{
			num3 = 1;
		}
		else if (num3 > 100)
		{
			num3 = 100;
		}
		int num4 = (int)(long)Fix64.Floor(new Fix64(((BattleActorBase)battleActorChar)._0024dBC()) * new Fix64(num3) / Formula.Fix64_100);
		battleActorUnsfae._0024NNC(num4);
	}

	private void _0024GwA()
	{
		int result = 0;
		if (!int.TryParse(_0024xU.m_cmdParams.get_Item(0), out result))
		{
			throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetPveWarFog p0 error");
		}
		int result2 = 0;
		if (!int.TryParse(_0024xU.m_cmdParams.get_Item(1), out result2))
		{
			throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetPveWarFog p1 error");
		}
		_0024WU._0024nZc(result != 0);
		m_owner._0024RyC()._0024yUC(result);
		_0024WU._0024oZc(result2);
	}

	private void _0024hwA()
	{
		int result = 0;
		if (!int.TryParse(_0024xU.m_cmdParams.get_Item(0), out result))
		{
			throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdCTriditionalStyleSelectBuf p0 error");
		}
		m_owner._0024DYC()?._0024Mcd(result);
	}
}
