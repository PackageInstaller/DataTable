using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildCompGMCmdBase(IGuildCompOwner _1) : GuildCompBase(_1), IGuildCompGMCmdBase, IGuildCompBase, IGuildGMCmdBase
{
	protected string m_userId;

	protected string m_command;

	protected List<string> m_paramList = new List<string>();

	protected Dictionary<string, string> m_paramDict = new Dictionary<string, string>();

	protected IGuildCompMembersBase m_compMembersBase;

	protected IGuildCompBasicBase m_compBasicBase;

	protected IGuildCompMissionBase m_compMissionBase;

	protected IGuildCompActivityBase m_compActivityBase;

	protected IGuildCompExpeditionTeamBase m_compExpeditionTeamBase;

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compBasicBase = m_owner._0024hcC();
		m_compMembersBase = m_owner._0024HcC();
		m_compMissionBase = m_owner._0024jcC();
		m_compActivityBase = m_owner._0024KcC();
		m_compExpeditionTeamBase = m_owner._0024McC();
		return true;
	}

	public override bool PostInit()
	{
		if (!base.PostInit())
		{
			return false;
		}
		return true;
	}

	public bool _0024SbC(string _1, string _1, List<string> _1, Dictionary<string, string> _1, out int _1)
	{
		_1 = 0;
		m_userId = _1;
		m_command = _1;
		m_paramList.Clear();
		m_paramDict.Clear();
		m_paramList.AddRange(_1);
		foreach (KeyValuePair<string, string> item in _1)
		{
			m_paramDict.Add(item.Key, item.Value);
		}
		return m_command switch
		{
			"guildaddmission" => _0024Wg(out _1), 
			"guildremovemission" => _0024xg(out _1), 
			"guildchangemissionprocess" => _0024wg(out _1), 
			"clearguilddemisecd" => _0024Xg(out _1), 
			"clearguildimpeachcd" => _0024yg(out _1), 
			"guildexpeditionsetfight" => _0024Yg(out _1), 
			"guildexpeditionuserresetfight" => _0024zg(out _1), 
			"guildexpeditionuserresetreward" => _0024Zg(out _1), 
			"guildexpeditionresetboss" => _0024aG(out _1), 
			"openguildchangename" => _0024AG(out _1), 
			"closeguildchangename" => _0024bG(out _1), 
			"resetguildexpeditionteamcd" => _0024BG(out _1), 
			"guildfakepower" => _0024tbC(out _1), 
			"guildsetsuggestparams" => _0024TbC(out _1), 
			_ => true, 
		};
	}

	private bool _0024wg(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		int missionId = 0;
		if (!int.TryParse(m_paramList.get_Item(0), out missionId))
		{
			_1 = 4002;
			return false;
		}
		int result = 0;
		if (!int.TryParse(m_paramList.get_Item(1), out result))
		{
			_1 = 4002;
			return false;
		}
		ILBGuildProcessingMissionBase iLBGuildProcessingMissionBase = m_compMissionBase._0024PBC().Find((ILBGuildProcessingMissionBase iLBGuildProcessingMissionBase2) => iLBGuildProcessingMissionBase2._0024uBC() == missionId);
		if (iLBGuildProcessingMissionBase == null)
		{
			_1 = 6158;
			return false;
		}
		iLBGuildProcessingMissionBase._0024YBC(result);
		return true;
	}

	private bool _0024Wg(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 2)
		{
			_1 = 4002;
			return false;
		}
		int result = 0;
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		int result2 = 0;
		if (!int.TryParse(m_paramList.get_Item(1), out result2))
		{
			_1 = 4002;
			return false;
		}
		DateTime dateTime = m_compBasicBase._0024cbC();
		ILBGuildProcessingMissionBase _2;
		return m_compMissionBase._0024rBC(result, dateTime, result2, 0, out _1, out _2);
	}

	private bool _0024xg(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count == 0)
		{
			List<int> list = new List<int>();
			foreach (ILBGuildProcessingMissionBase item in m_compMissionBase._0024PBC())
			{
				list.Add(item._0024uBC());
			}
			foreach (int item2 in list)
			{
				m_compMissionBase._0024RBC(item2, out var _);
			}
		}
		else if (m_paramList.Count == 1)
		{
			int result = 0;
			if (!int.TryParse(m_paramList.get_Item(0), out result))
			{
				_1 = 4002;
				return false;
			}
			return m_compMissionBase._0024RBC(result, out _1);
		}
		return true;
	}

	private bool _0024Xg(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 0)
		{
			_1 = 4002;
			return false;
		}
		m_compBasicBase._0024gbC();
		return true;
	}

	private bool _0024yg(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 0)
		{
			_1 = 4002;
			return false;
		}
		m_compBasicBase._0024GbC();
		return true;
	}

	private bool _0024Yg(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count < 1)
		{
			_1 = 4002;
			return false;
		}
		int result = 0;
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			_1 = 4002;
			return false;
		}
		if (result <= 0)
		{
			_1 = 4002;
			return false;
		}
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = m_compActivityBase._0024rAC();
		if (iLBGuildExpeditionActivityBase == null)
		{
			_1 = 6150;
			return false;
		}
		if (iLBGuildExpeditionActivityBase._0024aAC().Count == 0)
		{
			_1 = 6151;
			return false;
		}
		ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024aAC().get_Item(iLBGuildExpeditionActivityBase._0024aAC().Count - 1);
		if (m_compBasicBase._0024cbC() <= iLBExpeditionBossBase._0024vaC())
		{
			_1 = 6151;
			return false;
		}
		int num = iLBExpeditionBossBase._0024taC();
		int num2 = result - num;
		iLBExpeditionBossBase._0024zaC(num2);
		return true;
	}

	private bool _0024zg(out int _1)
	{
		_1 = 0;
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = m_compActivityBase._0024rAC();
		if (iLBGuildExpeditionActivityBase == null)
		{
			_1 = 6150;
			return false;
		}
		if (iLBGuildExpeditionActivityBase._0024aAC().Count == 0)
		{
			_1 = 6151;
			return false;
		}
		ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024aAC().get_Item(iLBGuildExpeditionActivityBase._0024aAC().Count - 1);
		if (!iLBExpeditionBossBase._0024XaC(m_userId))
		{
			_1 = -33;
			return false;
		}
		iLBGuildExpeditionActivityBase._0024gAC(iLBExpeditionBossBase._0024SaC(), m_userId);
		return true;
	}

	private bool _0024Zg(out int _1)
	{
		_1 = 0;
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = m_compActivityBase._0024rAC();
		if (iLBGuildExpeditionActivityBase == null)
		{
			_1 = 6150;
			return false;
		}
		if (iLBGuildExpeditionActivityBase._0024aAC().Count == 0)
		{
			_1 = 6151;
			return false;
		}
		ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024aAC().get_Item(iLBGuildExpeditionActivityBase._0024aAC().Count - 1);
		if (!iLBExpeditionBossBase._0024xaC(m_userId))
		{
			_1 = -33;
			return false;
		}
		iLBGuildExpeditionActivityBase._0024GAC(iLBExpeditionBossBase._0024SaC(), m_userId);
		return true;
	}

	private bool _0024aG(out int _1)
	{
		_1 = 0;
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = m_compActivityBase._0024rAC();
		if (iLBGuildExpeditionActivityBase == null)
		{
			_1 = 6150;
			return false;
		}
		if (iLBGuildExpeditionActivityBase._0024aAC().Count == 0)
		{
			_1 = 6151;
			return false;
		}
		iLBGuildExpeditionActivityBase._0024hAC();
		m_compBasicBase._0024dbC();
		return true;
	}

	private bool _0024AG(out int _1)
	{
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		if (!DateTime.TryParse(m_paramList.get_Item(0), out var result))
		{
			_1 = 4002;
			return false;
		}
		m_compBasicBase._0024JbC(result);
		_1 = 0;
		return true;
	}

	private bool _0024bG(out int _1)
	{
		m_compBasicBase._0024JbC(DateTime.MinValue);
		_1 = 0;
		return true;
	}

	private bool _0024BG(out int _1)
	{
		m_compExpeditionTeamBase.GmResetExpeditionTeamCD(m_userId);
		_1 = 0;
		return true;
	}

	protected virtual bool _0024tbC(out int _1)
	{
		_1 = 0;
		if (m_paramList.Count != 1)
		{
			_1 = 4002;
			return false;
		}
		int result = 0;
		int.TryParse(m_paramList.get_Item(0), out result);
		m_compMembersBase._0024pBC(result);
		return true;
	}

	protected virtual bool _0024TbC(out int _1)
	{
		_1 = 0;
		return true;
	}
}
