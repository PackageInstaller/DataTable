using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Guild.Base;

public class GuildCompGMCmdBase(IGuildCompOwner p1) : GuildCompBase(p1), IGuildCompGMCmdBase, IGuildCompBase, IGuildGMCmdBase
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
		m_compBasicBase = m_owner._0024cdC();
		m_compMembersBase = m_owner._0024CdC();
		m_compMissionBase = m_owner._0024edC();
		m_compActivityBase = m_owner._0024FdC();
		m_compExpeditionTeamBase = m_owner._0024HdC();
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

	public bool _0024NcC(string p1, string p2, List<string> p3, Dictionary<string, string> p4, out int p5)
	{
		p5 = 0;
		m_userId = p1;
		m_command = p2;
		m_paramList.Clear();
		m_paramDict.Clear();
		m_paramList.AddRange(p3);
		foreach (KeyValuePair<string, string> item in p4)
		{
			m_paramDict.Add(item.Key, item.Value);
		}
		return m_command switch
		{
			"guildaddmission" => _0024Wg(out p5), 
			"guildremovemission" => _0024xg(out p5), 
			"guildchangemissionprocess" => _0024wg(out p5), 
			"clearguilddemisecd" => _0024Xg(out p5), 
			"clearguildimpeachcd" => _0024yg(out p5), 
			"guildexpeditionsetfight" => _0024Yg(out p5), 
			"guildexpeditionuserresetfight" => _0024zg(out p5), 
			"guildexpeditionuserresetreward" => _0024Zg(out p5), 
			"guildexpeditionresetboss" => _0024aG(out p5), 
			"openguildchangename" => _0024AG(out p5), 
			"closeguildchangename" => _0024bG(out p5), 
			"resetguildexpeditionteamcd" => _0024BG(out p5), 
			"guildfakepower" => _0024ocC(out p5), 
			"guildsetsuggestparams" => _0024OcC(out p5), 
			_ => true, 
		};
	}

	private bool _0024wg(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 2)
		{
			p1 = 4002;
			return false;
		}
		int missionId = 0;
		if (!int.TryParse(m_paramList.get_Item(0), out missionId))
		{
			p1 = 4002;
			return false;
		}
		int result = 0;
		if (!int.TryParse(m_paramList.get_Item(1), out result))
		{
			p1 = 4002;
			return false;
		}
		ILBGuildProcessingMissionBase iLBGuildProcessingMissionBase = m_compMissionBase._0024KCC().Find((ILBGuildProcessingMissionBase iLBGuildProcessingMissionBase2) => iLBGuildProcessingMissionBase2._0024pCC() == missionId);
		if (iLBGuildProcessingMissionBase == null)
		{
			p1 = 6158;
			return false;
		}
		iLBGuildProcessingMissionBase._0024TCC(result);
		return true;
	}

	private bool _0024Wg(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 2)
		{
			p1 = 4002;
			return false;
		}
		int result = 0;
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			p1 = 4002;
			return false;
		}
		int result2 = 0;
		if (!int.TryParse(m_paramList.get_Item(1), out result2))
		{
			p1 = 4002;
			return false;
		}
		DateTime p2 = m_compBasicBase._0024xBC();
		ILBGuildProcessingMissionBase p3;
		return m_compMissionBase._0024mCC(result, p2, result2, 0, out p1, out p3);
	}

	private bool _0024xg(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count == 0)
		{
			List<int> list = new List<int>();
			foreach (ILBGuildProcessingMissionBase item in m_compMissionBase._0024KCC())
			{
				list.Add(item._0024pCC());
			}
			foreach (int item2 in list)
			{
				m_compMissionBase._0024MCC(item2, out var _);
			}
		}
		else if (m_paramList.Count == 1)
		{
			int result = 0;
			if (!int.TryParse(m_paramList.get_Item(0), out result))
			{
				p1 = 4002;
				return false;
			}
			return m_compMissionBase._0024MCC(result, out p1);
		}
		return true;
	}

	private bool _0024Xg(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 0)
		{
			p1 = 4002;
			return false;
		}
		m_compBasicBase._0024bcC();
		return true;
	}

	private bool _0024yg(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 0)
		{
			p1 = 4002;
			return false;
		}
		m_compBasicBase._0024BcC();
		return true;
	}

	private bool _0024Yg(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count < 1)
		{
			p1 = 4002;
			return false;
		}
		int result = 0;
		if (!int.TryParse(m_paramList.get_Item(0), out result))
		{
			p1 = 4002;
			return false;
		}
		if (result <= 0)
		{
			p1 = 4002;
			return false;
		}
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = m_compActivityBase._0024mBC();
		if (iLBGuildExpeditionActivityBase == null)
		{
			p1 = 6150;
			return false;
		}
		if (iLBGuildExpeditionActivityBase._0024vbC().Count == 0)
		{
			p1 = 6151;
			return false;
		}
		ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024vbC().get_Item(iLBGuildExpeditionActivityBase._0024vbC().Count - 1);
		if (m_compBasicBase._0024xBC() <= iLBExpeditionBossBase._0024qbC())
		{
			p1 = 6151;
			return false;
		}
		int num = iLBExpeditionBossBase._0024obC();
		int p2 = result - num;
		iLBExpeditionBossBase._0024ubC(p2);
		return true;
	}

	private bool _0024zg(out int p1)
	{
		p1 = 0;
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = m_compActivityBase._0024mBC();
		if (iLBGuildExpeditionActivityBase == null)
		{
			p1 = 6150;
			return false;
		}
		if (iLBGuildExpeditionActivityBase._0024vbC().Count == 0)
		{
			p1 = 6151;
			return false;
		}
		ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024vbC().get_Item(iLBGuildExpeditionActivityBase._0024vbC().Count - 1);
		if (!iLBExpeditionBossBase._0024SbC(m_userId))
		{
			p1 = -33;
			return false;
		}
		iLBGuildExpeditionActivityBase._0024bBC(iLBExpeditionBossBase._0024NbC(), m_userId);
		return true;
	}

	private bool _0024Zg(out int p1)
	{
		p1 = 0;
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = m_compActivityBase._0024mBC();
		if (iLBGuildExpeditionActivityBase == null)
		{
			p1 = 6150;
			return false;
		}
		if (iLBGuildExpeditionActivityBase._0024vbC().Count == 0)
		{
			p1 = 6151;
			return false;
		}
		ILBExpeditionBossBase iLBExpeditionBossBase = iLBGuildExpeditionActivityBase._0024vbC().get_Item(iLBGuildExpeditionActivityBase._0024vbC().Count - 1);
		if (!iLBExpeditionBossBase._0024sbC(m_userId))
		{
			p1 = -33;
			return false;
		}
		iLBGuildExpeditionActivityBase._0024BBC(iLBExpeditionBossBase._0024NbC(), m_userId);
		return true;
	}

	private bool _0024aG(out int p1)
	{
		p1 = 0;
		ILBGuildExpeditionActivityBase iLBGuildExpeditionActivityBase = m_compActivityBase._0024mBC();
		if (iLBGuildExpeditionActivityBase == null)
		{
			p1 = 6150;
			return false;
		}
		if (iLBGuildExpeditionActivityBase._0024vbC().Count == 0)
		{
			p1 = 6151;
			return false;
		}
		iLBGuildExpeditionActivityBase._0024cBC();
		m_compBasicBase._0024yBC();
		return true;
	}

	private bool _0024AG(out int p1)
	{
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		if (!DateTime.TryParse(m_paramList.get_Item(0), out var result))
		{
			p1 = 4002;
			return false;
		}
		m_compBasicBase._0024EcC(result);
		p1 = 0;
		return true;
	}

	private bool _0024bG(out int p1)
	{
		m_compBasicBase._0024EcC(DateTime.MinValue);
		p1 = 0;
		return true;
	}

	private bool _0024BG(out int p1)
	{
		m_compExpeditionTeamBase.GmResetExpeditionTeamCD(m_userId);
		p1 = 0;
		return true;
	}

	protected virtual bool _0024ocC(out int p1)
	{
		p1 = 0;
		if (m_paramList.Count != 1)
		{
			p1 = 4002;
			return false;
		}
		int result = 0;
		int.TryParse(m_paramList.get_Item(0), out result);
		m_compMembersBase._0024kCC(result);
		return true;
	}

	protected virtual bool _0024OcC(out int p1)
	{
		p1 = 0;
		return true;
	}
}
