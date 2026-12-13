using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorBufExtraHpBar(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufPropertiesModifyCombatSingle(_1, _1, _1, _1)
{
	protected class ExtraHpBarTriggerItem
	{
		public ConfigDataExtraHpBarTriggerItem m_config;

		public bool m_isTrigger;
	}

	protected class ExtraHpBarInfo
	{
		public ConfigDataExtraHpBarInfo m_config;

		public readonly List<ExtraHpBarTriggerItem> m_hpTriggerItems = new List<ExtraHpBarTriggerItem>();

		public static ExtraHpBarInfo _0024vO(ConfigDataExtraHpBarInfo _1)
		{
			ExtraHpBarInfo extraHpBarInfo = new ExtraHpBarInfo
			{
				m_config = _1
			};
			foreach (int hpTriggerItem in _1.HpTriggerItems)
			{
				ConfigDataExtraHpBarTriggerItem configDataExtraHpBarTriggerItem = ConfigDataLoader.Instance.GetConfigDataExtraHpBarTriggerItem(hpTriggerItem);
				if (configDataExtraHpBarTriggerItem != null)
				{
					ExtraHpBarTriggerItem item = new ExtraHpBarTriggerItem
					{
						m_config = configDataExtraHpBarTriggerItem
					};
					extraHpBarInfo.m_hpTriggerItems.Add(item);
				}
			}
			return extraHpBarInfo;
		}
	}

	protected bool m_isProvideProperties;

	protected readonly Queue<ExtraHpBarInfo> m_extraHpBarList = new Queue<ExtraHpBarInfo>();

	protected ExtraHpBarInfo m_curExtraHpBarInfo;

	protected Fix64 m_hpAdditionalD = Fix64.Zero;

	protected int m_hpMaxBase;

	protected readonly List<ConfigDataExtraHpBarEfxShowInfo> m_extraHpBarEfxShowConfigs = new List<ConfigDataExtraHpBarEfxShowInfo>();

	protected bool m_isExtraBarEfxShow;

	protected bool m_isExtraBarSkillShow;

	protected int m_extraHpBarTotalCount;

	public override bool _0024sgC()
	{
		return m_isProvideProperties;
	}

	protected override PropertiesId _0024hhC()
	{
		return PropertiesId.PropertiesId_HpAdditional_D;
	}

	protected override Fix64 _0024HhC()
	{
		return m_hpAdditionalD;
	}

	protected override void _0024lFC()
	{
		base._0024lFC();
		int num = m_owner._0024QeC();
		ConfigDataExtraHpBarCharacterInfo configDataExtraHpBarCharacterInfo = ConfigDataLoader.Instance.GetConfigDataExtraHpBarCharacterInfo(num);
		if (configDataExtraHpBarCharacterInfo == null || !configDataExtraHpBarCharacterInfo.ExtraHpBufId.Contains(_0024wK()))
		{
			return;
		}
		m_isProvideProperties = true;
		foreach (int extraHpBar in configDataExtraHpBarCharacterInfo.ExtraHpBarList)
		{
			ConfigDataExtraHpBarInfo configDataExtraHpBarInfo = ConfigDataLoader.Instance.GetConfigDataExtraHpBarInfo(extraHpBar);
			if (configDataExtraHpBarInfo != null)
			{
				m_extraHpBarList.Enqueue(ExtraHpBarInfo._0024vO(configDataExtraHpBarInfo));
			}
		}
		m_extraHpBarTotalCount = m_extraHpBarList.Count;
		m_hpMaxBase = m_owner._0024dBC();
		_0024QO();
		foreach (KeyValuePair<int, ConfigDataExtraHpBarEfxShowInfo> item in ConfigDataLoader.Instance.GetAllConfigDataExtraHpBarEfxShowInfo())
		{
			ConfigDataExtraHpBarEfxShowInfo value = item.Value;
			if (value.CharId == num)
			{
				m_extraHpBarEfxShowConfigs.Add(value);
			}
		}
		_0024tO();
		_0024TO();
		int num2 = m_hpMaxBase + (int)(long)m_hpAdditionalD;
		m_owner._0024pab(m_owner, num2, num2);
	}

	private bool _0024QO()
	{
		if (m_extraHpBarList.Count == 0)
		{
			m_hpAdditionalD = Fix64.Zero;
			m_isProvideProperties = false;
			m_curExtraHpBarInfo = null;
			return false;
		}
		if (m_curExtraHpBarInfo != null)
		{
			((IBattleActorCompOwner)m_owner)._0024tNC()._0024sAd(m_curExtraHpBarInfo.m_config.SceneActionGroupIdWhenHpLost);
			m_hpMaxBase = _0024rO();
		}
		m_curExtraHpBarInfo = m_extraHpBarList.Dequeue();
		m_hpAdditionalD = new Fix64(m_curExtraHpBarInfo.m_config.ExtraHpValue);
		return true;
	}

	private int _0024rO()
	{
		int num = m_owner._0024dBC() - (int)(long)m_hpAdditionalD;
		if (num <= 0)
		{
			return 1;
		}
		return num;
	}

	public bool _0024RO(ref int _1)
	{
		int num = m_owner.GetCurrHp();
		bool flag = false;
		bool result;
		while (true)
		{
			if (num > _1)
			{
				num -= _1;
				_0024sO(num);
				_1 = 0;
				result = true;
				break;
			}
			_1 -= num;
			num = 0;
			_0024sO(num);
			bool flag2 = m_curExtraHpBarInfo != null;
			bool flag3 = _0024QO();
			if (flag2)
			{
				_0024El()._0024pAd(new BattleEventOnBossLoseHpPoint(m_owner));
			}
			if (!flag3)
			{
				num = 0;
				result = false;
				break;
			}
			m_owner._0024vAC();
			num = m_owner._0024dBC();
			flag = true;
		}
		m_owner._0024eBC(num);
		if (flag)
		{
			int num2 = m_owner._0024dBC();
			m_owner._0024pab(m_owner, num2, num);
		}
		_0024tO();
		_0024TO();
		return result;
	}

	protected void _0024sO(int _1)
	{
		if (m_curExtraHpBarInfo == null)
		{
			return;
		}
		int num = m_owner._0024dBC();
		int num2 = (int)(long)((Fix64)_1 / (Fix64)num * Formula.Fix64_10000);
		IBattleActorEnv battleActorEnv = ((IBattleActorCompOwner)m_owner)._0024tNC();
		foreach (ExtraHpBarTriggerItem hpTriggerItem in m_curExtraHpBarInfo.m_hpTriggerItems)
		{
			if (!hpTriggerItem.m_isTrigger && num2 <= hpTriggerItem.m_config.HpPercent)
			{
				hpTriggerItem.m_isTrigger = true;
				battleActorEnv._0024sAd(hpTriggerItem.m_config.TriggerSceneActionGroupId);
			}
		}
	}

	protected bool _0024SO(ConfigDataExtraHpBarShowCondInfo _1)
	{
		switch (_1.ActiveCondType)
		{
		case ExtraHpBarShowCondType.ExtraHpBarShowCondType_None:
			return true;
		case ExtraHpBarShowCondType.ExtraHpBarShowCondType_ExtraHpBarCount:
		{
			int num = _0024uO();
			return PropertyCompare._0024mf((PropertyCompare.CompareOperator)_1.CondParam1, num, _1.CondParam2);
		}
		case ExtraHpBarShowCondType.ExtraHpBarShowCondType_MainHpBarPercent:
		{
			int hpPercent = m_owner.GetHpPercent();
			return PropertyCompare._0024mf((PropertyCompare.CompareOperator)_1.CondParam1, hpPercent, _1.CondParam2);
		}
		default:
			return false;
		}
	}

	protected void _0024tO()
	{
		bool flag = false;
		foreach (ConfigDataExtraHpBarEfxShowInfo extraHpBarEfxShowConfig in m_extraHpBarEfxShowConfigs)
		{
			if (_0024SO(extraHpBarEfxShowConfig.ShowConditionConfig))
			{
				flag = extraHpBarEfxShowConfig.IsShow > 0;
			}
		}
		if (m_isExtraBarEfxShow != flag)
		{
			m_isExtraBarEfxShow = flag;
			((IBattleActorCompOwner)m_owner)._0024tNC()._0024DAb(flag);
		}
	}

	protected void _0024TO()
	{
		if (m_curExtraHpBarInfo == null)
		{
			return;
		}
		bool flag = false;
		if (m_isExtraBarSkillShow)
		{
			if (_0024SO(m_curExtraHpBarInfo.m_config.ExtraSkillShowConditionConfig))
			{
				flag = true;
				m_isExtraBarSkillShow = false;
			}
		}
		else if (_0024SO(m_curExtraHpBarInfo.m_config.ExtraSkillShowConditionConfig))
		{
			flag = true;
			m_isExtraBarSkillShow = true;
		}
		if (flag)
		{
			((IBattleActorCompOwner)m_owner)._0024tNC()._0024EAb(m_curExtraHpBarInfo.m_config.ExtraSkillId, m_isExtraBarSkillShow);
		}
	}

	public int _0024uO()
	{
		int num = m_extraHpBarList.Count;
		if (m_curExtraHpBarInfo != null)
		{
			num++;
		}
		return num;
	}

	public int _0024UO()
	{
		return m_extraHpBarTotalCount;
	}
}
