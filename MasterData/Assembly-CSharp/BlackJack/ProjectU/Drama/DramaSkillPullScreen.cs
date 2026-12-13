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

	public override bool TryGet(string _1, ref bool _1)
	{
		if (_1 != null && _1 == "useBig")
		{
			_1 = m_useBig;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override bool TryGet(string _1, ref int _1)
	{
		switch (_1)
		{
		case "skillId":
			_1 = m_skillId;
			return true;
		case "buffId":
			_1 = m_buffId;
			return true;
		case "characterId":
			_1 = m_characterId;
			return true;
		case "actorId":
			_1 = m_actorId;
			return true;
		case "processType":
			_1 = (int)m_processType;
			return true;
		default:
			return base.TryGet(_1, ref _1);
		}
	}

	public bool TryGet(string _1, ref ProcessType _1)
	{
		if (_1 != null && _1 == "processType")
		{
			_1 = m_processType;
			return true;
		}
		return base.TryGet(_1, ref _1);
	}

	public override void Set(string _1, bool _1)
	{
		if (_1 != null && _1 == "useBig")
		{
			m_useBig = _1;
		}
		base.Set(_1, _1);
	}

	public override void Set(string _1, int _1)
	{
		switch (_1)
		{
		case "skillId":
			m_skillId = _1;
			break;
		case "buffId":
			m_buffId = _1;
			break;
		case "characterId":
			m_characterId = _1;
			break;
		case "actorId":
			m_actorId = _1;
			break;
		case "processType":
			m_processType = (ProcessType)_1;
			break;
		}
		base.Set(_1, _1);
	}

	public void Set(string _1, ProcessType _1)
	{
		if (_1 != null && _1 == "processType")
		{
			m_processType = _1;
		}
		base.Set(_1, _1);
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
				CheckBuffNameIcon("Skill", m_skillId, ConfigDataUtils._0024MGb(configDataSkillInfo.NameStrKey), configDataSkillInfo.Icon);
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
				CheckBuffNameIcon("Buff", m_buffId, ConfigDataUtils._0024MGb(configDataActorBufInfo.NameDescStrKey), configDataActorBufInfo.Icon);
				BattlePerformUITask.Instance.ShowAnnounce(m_actorId, EAnnounceType.Buff, m_buffId, 0);
			}
		}
		base.OnStart();
	}

	private void CheckBuffNameIcon(string _1, int _1, string _1, string _1)
	{
		if (string.IsNullOrEmpty(_1) || AssetUtility.GetAsset<Sprite>(_1) == null)
		{
			Debug.LogError("{0}：{1} Icon或者名字是空的", _1, _1);
		}
	}

	protected override void OnTick(float _1)
	{
		mbCheckEnd = true;
	}
}
