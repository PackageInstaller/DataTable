using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.Drama;

public class DramaSkillPullScreen : DramaBase
{
	private int m_skillId;

	private int m_buffId;

	private int m_characterId;

	private bool m_useBig;

	private ProcessType m_processType;

	private int m_actorId;

	public int skillId => m_skillId;

	public int buffId => m_buffId;

	public override bool TryGet(string p1, ref bool p2)
	{
		if (p1 != null && p1 == "useBig")
		{
			p2 = m_useBig;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override bool TryGet(string p1, ref int p2)
	{
		switch (p1)
		{
		case "skillId":
			p2 = m_skillId;
			return true;
		case "buffId":
			p2 = m_buffId;
			return true;
		case "characterId":
			p2 = m_characterId;
			return true;
		case "actorId":
			p2 = m_actorId;
			return true;
		case "processType":
			p2 = (int)m_processType;
			return true;
		default:
			return base.TryGet(p1, ref p2);
		}
	}

	public bool TryGet(string p1, ref ProcessType p2)
	{
		if (p1 != null && p1 == "processType")
		{
			p2 = m_processType;
			return true;
		}
		return base.TryGet(p1, ref p2);
	}

	public override void Set(string p1, bool p2)
	{
		if (p1 != null && p1 == "useBig")
		{
			m_useBig = p2;
		}
		base.Set(p1, p2);
	}

	public override void Set(string p1, int p2)
	{
		switch (p1)
		{
		case "skillId":
			m_skillId = p2;
			break;
		case "buffId":
			m_buffId = p2;
			break;
		case "characterId":
			m_characterId = p2;
			break;
		case "actorId":
			m_actorId = p2;
			break;
		case "processType":
			m_processType = (ProcessType)p2;
			break;
		}
		base.Set(p1, p2);
	}

	public void Set(string p1, ProcessType p2)
	{
		if (p1 != null && p1 == "processType")
		{
			m_processType = p2;
		}
		base.Set(p1, p2);
	}

	public override bool ParseData()
	{
		TryGet("processType", ref m_processType);
		return base.ParseData();
	}

	protected override void OnStart()
	{
		if (m_processType == ProcessType.ProcessType_PlayCard)
		{
			if (ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(m_skillId) != null)
			{
				BattlePerformUITask.Instance.PullSkillScreen(m_actorId, EAnnounceType.SouShenCard, m_skillId, m_processType);
			}
		}
		else if (m_skillId > 0)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(m_skillId);
			if (configDataSkillInfo != null)
			{
				CheckBuffNameIcon("Skill", m_skillId, ConfigDataUtils._0024Shb(configDataSkillInfo.NameStrKey), configDataSkillInfo.Icon);
				if (m_useBig)
				{
					BattlePerformUITask.Instance.PullSkillScreen(m_actorId, EAnnounceType.Skill, m_skillId, m_processType);
				}
				else
				{
					BattlePerformUITask.Instance.ShowAnnounce(m_actorId, EAnnounceType.Skill, m_skillId, 0);
				}
			}
		}
		else if (m_buffId > 0)
		{
			ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(m_buffId);
			if (configDataActorBufInfo != null)
			{
				CheckBuffNameIcon("Buff", m_buffId, ConfigDataUtils._0024Shb(configDataActorBufInfo.NameDescStrKey), configDataActorBufInfo.Icon);
				BattlePerformUITask.Instance.ShowAnnounce(m_actorId, EAnnounceType.Buff, m_buffId, 0);
			}
		}
		base.OnStart();
	}

	private void CheckBuffNameIcon(string p1, int p2, string p3, string p4)
	{
		if (string.IsNullOrEmpty(p4) || AssetUtility.GetAsset<Sprite>(p4) == null)
		{
			Debug.LogError("{0}：{1} Icon或者名字是空的", p1, p2);
		}
	}

	protected override void OnTick(float p1)
	{
		mbCheckEnd = true;
	}
}
