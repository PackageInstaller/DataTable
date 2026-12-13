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

		public void _0024jwA()
		{
			m_cmdName = null;
			m_cmdParams.Clear();
		}
	}

	private IBattleCompMap _0024av;

	private readonly BattleGMCmd _0024Av = new BattleGMCmd();

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		_0024av = m_owner._0024QCd();
		return true;
	}

	public bool _0024pcd(string[] _1)
	{
		_0024fwA(_1);
		if (_0024Av.m_cmdName.Equals("setgridoverwriteinfo"))
		{
			_0024FwA();
		}
		else if (_0024Av.m_cmdName.Equals("resetgridoverwriteinfo"))
		{
			_0024gwA();
		}
		else if (_0024Av.m_cmdName.Equals("setactorhp"))
		{
			_0024GwA();
		}
		else if (_0024Av.m_cmdName.Equals("setactorhppercent"))
		{
			_0024HwA();
		}
		else if (_0024Av.m_cmdName.Equals("setactorshieldhp"))
		{
			_0024hwA();
		}
		else if (_0024Av.m_cmdName.Equals("setpvewarfog"))
		{
			_0024iwA();
		}
		else if (_0024Av.m_cmdName.Equals("ctriditionalstyleselectbuf"))
		{
			_0024IwA();
		}
		return true;
	}

	private void _0024fwA(string[] _1)
	{
		_0024Av._0024jwA();
		if (_1.Length < 1)
		{
			throw new BattleGmProcessException(string.Format("rawCmd fail {0}", _1));
		}
		_0024Av.m_cmdName = _1[0].ToLower();
		for (int i = 1; i < _1.Length; i++)
		{
			_0024Av.m_cmdParams.Add(_1[i]);
		}
	}

	private void _0024FwA()
	{
		int num = int.Parse(_0024Av.m_cmdParams.get_Item(0));
		int num2 = int.Parse(_0024Av.m_cmdParams.get_Item(1));
		GridType gridType = (GridType)int.Parse(_0024Av.m_cmdParams.get_Item(2));
		(_0024av._0024aeC(num, num2) ?? throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetGridOverwriteInfo error grid {num},{num2} not exist"))._0024eH(gridType);
	}

	private void _0024gwA()
	{
		int num = int.Parse(_0024Av.m_cmdParams.get_Item(0));
		int num2 = int.Parse(_0024Av.m_cmdParams.get_Item(1));
		(_0024av._0024aeC(num, num2) ?? throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetGridOverwriteInfo error grid {num},{num2} not exist"))._0024EH();
	}

	private void _0024GwA()
	{
		int num = int.Parse(_0024Av.m_cmdParams.get_Item(0));
		int num2 = int.Parse(_0024Av.m_cmdParams.get_Item(1));
		int num3 = int.Parse(_0024Av.m_cmdParams.get_Item(2));
		BattleActorChar battleActorChar = (_0024av._0024aeC(num, num2) ?? throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetGridOverwriteInfo error grid {num},{num2} not exist"))._0024JH();
		if (battleActorChar == null)
		{
			throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetGridOverwriteInfo error grid {num},{num2} actor not exist");
		}
		if (num3 <= 0)
		{
			num3 = 1;
		}
		else if (num3 > battleActorChar._0024zFC())
		{
			num3 = battleActorChar._0024zFC();
		}
		((IBattleActorUnsfae)battleActorChar)._0024KsC(num3);
	}

	private void _0024hwA()
	{
		int num = int.Parse(_0024Av.m_cmdParams.get_Item(0));
		int num2 = int.Parse(_0024Av.m_cmdParams.get_Item(1));
		int num3 = int.Parse(_0024Av.m_cmdParams.get_Item(2));
		BattleActorChar battleActorChar = (_0024av._0024aeC(num, num2) ?? throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetGridOverwriteInfo error grid {num},{num2} not exist"))._0024JH();
		if (battleActorChar == null)
		{
			throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetGridOverwriteInfo error grid {num},{num2} actor not exist");
		}
		if (num3 <= 0)
		{
			num3 = 1;
		}
		else if (num3 > battleActorChar._0024zjC())
		{
			num3 = battleActorChar._0024zjC();
		}
		battleActorChar._0024YjC(num3);
	}

	private void _0024HwA()
	{
		int num = int.Parse(_0024Av.m_cmdParams.get_Item(0));
		int num2 = int.Parse(_0024Av.m_cmdParams.get_Item(1));
		int num3 = int.Parse(_0024Av.m_cmdParams.get_Item(2));
		IBattleActorUnsfae battleActorUnsfae;
		IBattleActorUnsfae battleActorChar = (battleActorUnsfae = (_0024av._0024aeC(num, num2) ?? throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetGridOverwriteInfo error grid {num},{num2} not exist"))._0024JH() ?? throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetGridOverwriteInfo error grid {num},{num2} actor not exist"));
		if (num3 <= 0)
		{
			num3 = 1;
		}
		else if (num3 > 100)
		{
			num3 = 100;
		}
		int num4 = (int)(long)Fix64.Floor(new Fix64(((BattleActorBase)battleActorChar)._0024zFC()) * new Fix64(num3) / Formula.Fix64_100);
		battleActorUnsfae._0024KsC(num4);
	}

	private void _0024iwA()
	{
		int result = 0;
		if (!int.TryParse(_0024Av.m_cmdParams.get_Item(0), out result))
		{
			throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetPveWarFog p0 error");
		}
		int result2 = 0;
		if (!int.TryParse(_0024Av.m_cmdParams.get_Item(1), out result2))
		{
			throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetPveWarFog p1 error");
		}
		_0024av._0024IeC(result != 0);
		m_owner._0024TCd()._0024aZC(result);
		_0024av._0024JeC(result2);
	}

	private void _0024IwA()
	{
		int result = 0;
		if (!int.TryParse(_0024Av.m_cmdParams.get_Item(0), out result))
		{
			throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdCTriditionalStyleSelectBuf p0 error");
		}
		m_owner._0024Fdd()?._0024OGd(result);
	}
}
