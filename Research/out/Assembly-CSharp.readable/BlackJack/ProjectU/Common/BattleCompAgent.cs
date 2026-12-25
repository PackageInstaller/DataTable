using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public class BattleCompAgent(IBattleCompOwner p1) : BattleCompBase(p1), IBattleCompAgent, IBattleCompBase
{
	private class BattleGMCmd
	{
		public string m_cmdName;

		public List<string> m_cmdParams = new List<string>();

		public void _0024dWA()
		{
			m_cmdName = null;
			m_cmdParams.Clear();
		}
	}

	private IBattleCompMap _0024Lv;

	private readonly BattleGMCmd _0024mv = new BattleGMCmd();

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		_0024Lv = m_owner._0024SDd();
		return true;
	}

	public bool _0024qdd(string[] p1)
	{
		_0024zwA(p1);
		if (_0024mv.m_cmdName.Equals("setgridoverwriteinfo"))
		{
			_0024ZwA();
		}
		else if (_0024mv.m_cmdName.Equals("resetgridoverwriteinfo"))
		{
			_0024aWA();
		}
		else if (_0024mv.m_cmdName.Equals("setactorhp"))
		{
			_0024AWA();
		}
		else if (_0024mv.m_cmdName.Equals("setactorhppercent"))
		{
			_0024BWA();
		}
		else if (_0024mv.m_cmdName.Equals("setactorshieldhp"))
		{
			_0024bWA();
		}
		else if (_0024mv.m_cmdName.Equals("setpvewarfog"))
		{
			_0024cWA();
		}
		else if (_0024mv.m_cmdName.Equals("ctriditionalstyleselectbuf"))
		{
			_0024CWA();
		}
		return true;
	}

	private void _0024zwA(string[] p1)
	{
		_0024mv._0024dWA();
		if (p1.Length < 1)
		{
			throw new BattleGmProcessException(string.Format("rawCmd fail {0}", p1));
		}
		_0024mv.m_cmdName = p1[0].ToLower();
		for (int i = 1; i < p1.Length; i++)
		{
			_0024mv.m_cmdParams.Add(p1[i]);
		}
	}

	private void _0024ZwA()
	{
		int num = int.Parse(_0024mv.m_cmdParams.get_Item(0));
		int num2 = int.Parse(_0024mv.m_cmdParams.get_Item(1));
		GridType p = (GridType)int.Parse(_0024mv.m_cmdParams.get_Item(2));
		(_0024Lv._0024VEC(num, num2) ?? throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetGridOverwriteInfo error grid {num},{num2} not exist"))._0024eH(p);
	}

	private void _0024aWA()
	{
		int num = int.Parse(_0024mv.m_cmdParams.get_Item(0));
		int num2 = int.Parse(_0024mv.m_cmdParams.get_Item(1));
		(_0024Lv._0024VEC(num, num2) ?? throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetGridOverwriteInfo error grid {num},{num2} not exist"))._0024EH();
	}

	private void _0024AWA()
	{
		int num = int.Parse(_0024mv.m_cmdParams.get_Item(0));
		int num2 = int.Parse(_0024mv.m_cmdParams.get_Item(1));
		int num3 = int.Parse(_0024mv.m_cmdParams.get_Item(2));
		BattleActorChar battleActorChar = (_0024Lv._0024VEC(num, num2) ?? throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetGridOverwriteInfo error grid {num},{num2} not exist"))._0024JH();
		if (battleActorChar == null)
		{
			throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetGridOverwriteInfo error grid {num},{num2} actor not exist");
		}
		if (num3 <= 0)
		{
			num3 = 1;
		}
		else if (num3 > battleActorChar._0024UGC())
		{
			num3 = battleActorChar._0024UGC();
		}
		((IBattleActorUnsfae)battleActorChar)._0024jtC(num3);
	}

	private void _0024bWA()
	{
		int num = int.Parse(_0024mv.m_cmdParams.get_Item(0));
		int num2 = int.Parse(_0024mv.m_cmdParams.get_Item(1));
		int num3 = int.Parse(_0024mv.m_cmdParams.get_Item(2));
		BattleActorChar battleActorChar = (_0024Lv._0024VEC(num, num2) ?? throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetGridOverwriteInfo error grid {num},{num2} not exist"))._0024JH();
		if (battleActorChar == null)
		{
			throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetGridOverwriteInfo error grid {num},{num2} actor not exist");
		}
		if (num3 <= 0)
		{
			num3 = 1;
		}
		else if (num3 > battleActorChar._0024xkC())
		{
			num3 = battleActorChar._0024xkC();
		}
		battleActorChar._0024WkC(num3);
	}

	private void _0024BWA()
	{
		int num = int.Parse(_0024mv.m_cmdParams.get_Item(0));
		int num2 = int.Parse(_0024mv.m_cmdParams.get_Item(1));
		int num3 = int.Parse(_0024mv.m_cmdParams.get_Item(2));
		IBattleActorUnsfae battleActorUnsfae;
		IBattleActorUnsfae battleActorChar = (battleActorUnsfae = (_0024Lv._0024VEC(num, num2) ?? throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetGridOverwriteInfo error grid {num},{num2} not exist"))._0024JH() ?? throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetGridOverwriteInfo error grid {num},{num2} actor not exist"));
		if (num3 <= 0)
		{
			num3 = 1;
		}
		else if (num3 > 100)
		{
			num3 = 100;
		}
		int p = (int)(long)Fix64.Floor(new Fix64(((BattleActorBase)battleActorChar)._0024UGC()) * new Fix64(num3) / Formula.Fix64_100);
		battleActorUnsfae._0024jtC(p);
	}

	private void _0024cWA()
	{
		int result = 0;
		if (!int.TryParse(_0024mv.m_cmdParams.get_Item(0), out result))
		{
			throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetPveWarFog p0 error");
		}
		int result2 = 0;
		if (!int.TryParse(_0024mv.m_cmdParams.get_Item(1), out result2))
		{
			throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdSetPveWarFog p1 error");
		}
		_0024Lv._0024efC(result != 0);
		m_owner._0024VDd()._0024bAd(result);
		_0024Lv._0024ffC(result2);
	}

	private void _0024CWA()
	{
		int result = 0;
		if (!int.TryParse(_0024mv.m_cmdParams.get_Item(0), out result))
		{
			throw new BattleGmProcessException($"BattleCompAgent::ProcessCmdCTriditionalStyleSelectBuf p0 error");
		}
		m_owner._0024Hed()?._0024QHd(result);
	}
}
