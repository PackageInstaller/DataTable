using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

public class BattleVerifyService : BaseService
{
	private uint m_battleIndex = 1u;

	private List<string> m_logInfos;

	public static bool log;

	private List<string> m_logSendInfos;

	public override void InitService()
	{
		base.InitService();
	}

	public override void Dispose()
	{
		base.Dispose();
		m_battleIndex = 1u;
	}

	private ulong CreateBattleIndex()
	{
		if (m_battleIndex == int.MaxValue)
		{
			m_battleIndex = 1u;
		}
		return ((ulong)AzurWorld.playerMgr.myPlayerId << 32) | m_battleIndex++;
	}

	public void LogSkillVerifyInfo(int skillId, CustomBattleVerifyInfo info)
	{
		if (log)
		{
			string item = $"战斗验证-技能skillid:{skillId}, verifyInfo:{info.ToString()}";
			if (m_logInfos == null)
			{
				m_logInfos = new List<string>(128);
			}
			m_logInfos.Add(item);
		}
	}

	public void LogAddElementVerifyInfo(uint elementId, CustomBattleVerifyInfo info)
	{
		if (log)
		{
			string item = $"战斗验证-元素elementId:{elementId}, verifyInfo:{info.ToString()}";
			if (m_logInfos == null)
			{
				m_logInfos = new List<string>(128);
			}
			m_logInfos.Add(item);
			LogSendElementInfo(elementId, info);
		}
	}

	public void LogSummonInfo(int skillId, CustomBattleVerifyInfo info)
	{
		if (log)
		{
			string item = $"战斗验证-召唤skillId:{skillId}, verifyInfo:{info.ToString()}";
			if (m_logInfos == null)
			{
				m_logInfos = new List<string>(128);
			}
			m_logInfos.Add(item);
		}
	}

	public void LogBulletInfo(int bulletId, CustomBattleVerifyInfo info)
	{
		if (log)
		{
			string item = $"战斗验证-子弹bulletId:{bulletId}, verifyInfo:{info.ToString()}";
			if (m_logInfos == null)
			{
				m_logInfos = new List<string>(128);
			}
			m_logInfos.Add(item);
		}
	}

	public List<string> OutPutVerifyInfo()
	{
		return m_logInfos;
	}

	public List<string> OutPutSendVerifyInfo()
	{
		return m_logSendInfos;
	}

	public void LogSendSkillStartVerifyInfo(int skillId, CustomBattleVerifyInfo info)
	{
		if (log)
		{
			if (m_logSendInfos == null)
			{
				m_logSendInfos = new List<string>(128);
			}
			string item = $"战斗验证-释放技能skillid:{skillId}, verifyInfo:{info.ToString()}";
			m_logSendInfos.Add(item);
		}
	}

	public void LogSendSkillStopVerifyInfo(int skillId, BattleVerifyInfo info)
	{
		if (log)
		{
			if (m_logSendInfos == null)
			{
				m_logSendInfos = new List<string>(128);
			}
			string item = $"战斗验证-停止技能skillid:{skillId}, verifyInfo:{info.ConvertToString()}";
			m_logSendInfos.Add(item);
		}
	}

	public void LogSendCreateSummonInfo(int skillId, CustomBattleVerifyInfo info)
	{
		if (log)
		{
			string item = $"战斗验证-召唤skillId:{skillId}, verifyInfo:{info.ToString()}";
			if (m_logSendInfos == null)
			{
				m_logSendInfos = new List<string>(128);
			}
			m_logSendInfos.Add(item);
		}
	}

	public void LogSendRemoveSummonInfo(BattleVerifyInfo info)
	{
		if (log)
		{
			string item = "战斗验证-移除召唤, verifyInfo:" + info.ConvertToString();
			if (m_logSendInfos == null)
			{
				m_logSendInfos = new List<string>(128);
			}
			m_logSendInfos.Add(item);
		}
	}

	public void LogSendCreateBulletSummonInfo(uint bulletId, BattleVerifyInfo verifyInfo)
	{
		if (log)
		{
			string item = $"战斗验证-子弹bulletId:{bulletId}, verifyInfo:{verifyInfo.ConvertToString()}";
			if (m_logSendInfos == null)
			{
				m_logSendInfos = new List<string>(128);
			}
			m_logSendInfos.Add(item);
		}
	}

	public void LogSendBulletChange(BattleVerifyInfo verifyInfo)
	{
		if (log)
		{
			string item = "战斗验证-子弹改变:, verifyInfo:" + verifyInfo.ConvertToString();
			if (m_logSendInfos == null)
			{
				m_logSendInfos = new List<string>(128);
			}
			m_logSendInfos.Add(item);
		}
	}

	public void LogSendElementInfo(uint elementId, CustomBattleVerifyInfo verifyInfo)
	{
		if (log)
		{
			string item = $"战斗验证-元素elementId:{elementId}, verifyInfo:{verifyInfo.ToString()}";
			if (m_logSendInfos == null)
			{
				m_logSendInfos = new List<string>(128);
			}
			m_logSendInfos.Add(item);
		}
	}

	public static ulong GetBattleIndex()
	{
		return ServiceProxy.Instance.Get<BattleVerifyService>().CreateBattleIndex();
	}
}
