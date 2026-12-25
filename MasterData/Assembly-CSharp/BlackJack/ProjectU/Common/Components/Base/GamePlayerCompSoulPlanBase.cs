using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompSoulPlanBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompSoulPlanBase, IGamePlayerSoulPlanBase, IGamePlayerComp, IGameEventPipeListener
{
	protected HashSet<long> m_soulInstanceIdContainsInSoulPlan = new HashSet<long>();

	protected ISoulPlanDataContainerBase m_dcBase;

	protected IGamePlayerCompCharacterBase m_compCharacter;

	protected IGamePlayerCompBagBase m_compBag;

	private IGamePlayerCompEventPipeBase _0024pPb;

	protected IGamePlayerCompBasicCtxBase m_compBasic;

	public override string GetName()
	{
		return "SoulPlan";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024NrB()._0024Urd();
		m_compCharacter = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compBag = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compBasic = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024pPb = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024pPb._0024RtD(this);
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		List<SoulPlanInfo> list = new List<SoulPlanInfo>();
		foreach (SoulPlanInfo item in m_dcBase._0024aJE())
		{
			if (!_0024qJc(item))
			{
				list.Add(item);
			}
		}
		foreach (SoulPlanInfo item2 in list)
		{
			_0024OrB($"GamePlayerCompSoulPlanBase::PostInit remove soul plan. planInsId={item2.m_instanceId} planName={item2.m_name}");
			m_dcBase._0024cJE(item2);
		}
		_0024uJc();
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine> { GameEventIdDefine.ItemRemove };
	}

	public void OnEvent(GameEvent p1)
	{
		if (p1.m_eventId == GameEventIdDefine.ItemRemove && p1 is ObjectGameEvent objectGameEvent)
		{
			_0024PJc(objectGameEvent._0024HHb<long>(2));
		}
	}

	public List<SoulPlanInfo> _0024tbe()
	{
		return m_dcBase._0024aJE();
	}

	public SoulPlanInfo _0024Tbe(int p1)
	{
		CharacterInfo characterInfo = m_compCharacter._0024qnD(p1);
		if (characterInfo == null)
		{
			return null;
		}
		long[] soulStoneInstanceIds = characterInfo.Weapon.SoulStoneInstanceIds;
		foreach (SoulPlanInfo item in m_dcBase._0024aJE())
		{
			if (item.m_soulInstanceIds.Equal(soulStoneInstanceIds, p3: true))
			{
				return item;
			}
		}
		return null;
	}

	public SoulPlanInfo _0024ube(int p1)
	{
		return m_dcBase._0024AJE(p1);
	}

	public List<SoulPlanInfo> _0024Ube(long p1)
	{
		List<SoulPlanInfo> list = new List<SoulPlanInfo>();
		foreach (SoulPlanInfo item in m_dcBase._0024aJE())
		{
			if (item.m_soulInstanceIds.Contains(p1))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public SoulPlanInfo _0024vbe(long[] p1, List<int> p2 = null)
	{
		if (m_dcBase._0024bJE() == 0)
		{
			return null;
		}
		if (p1 == null)
		{
			return null;
		}
		foreach (SoulPlanInfo item in m_dcBase._0024aJE())
		{
			if ((p2 == null || !p2.Contains(item.m_instanceId)) && p1.Equal(item.m_soulInstanceIds, p3: false))
			{
				return item;
			}
		}
		return null;
	}

	public int _0024Vbe()
	{
		return m_dcBase._0024bJE();
	}

	public bool _0024wbe(SoulPlanInfo p1, out int p2)
	{
		SoulPlanInfo soulPlanInfo = m_dcBase._0024AJE(p1.m_instanceId);
		if (soulPlanInfo != null)
		{
			if (soulPlanInfo.m_name == p1.m_name && soulPlanInfo.m_soulInstanceIds.Equal(p1.m_soulInstanceIds, p3: true))
			{
				p2 = 9004;
				return false;
			}
		}
		else
		{
			int value = ConfigDataLoader.Instance.GetConfigDataConfigableConst(317).Value;
			if (m_dcBase._0024bJE() >= value)
			{
				p2 = 9002;
				return false;
			}
		}
		if (string.IsNullOrEmpty(p1.m_name))
		{
			p2 = 9007;
			return false;
		}
		string text = p1.m_name.Trim();
		int value2 = ConfigDataLoader.Instance.GetConfigDataConfigableConst(321).Value;
		if (text.Length > value2)
		{
			p2 = 9009;
			return false;
		}
		if (Singleton<SensitiveWordManager>.Default._0024QDb(m_compBasic._0024pUd(), text))
		{
			p2 = 9008;
			return false;
		}
		if (!_0024qJc(p1))
		{
			p2 = 9010;
			return false;
		}
		List<SoulStoneType> list = new List<SoulStoneType>();
		long[] soulInstanceIds = p1.m_soulInstanceIds;
		foreach (long num in soulInstanceIds)
		{
			SoulItemInfo soulItemInfo = m_compBag._0024LiD<SoulItemInfo>(num);
			if (num != 0L && soulItemInfo == null)
			{
				p2 = 3708;
				return false;
			}
			if (num != 0L)
			{
				list.Add(soulItemInfo.Config.SoulType);
			}
		}
		if (list.Count != list.Distinct().Count())
		{
			p2 = 9005;
			return false;
		}
		if (_0024vbe(p1.m_soulInstanceIds, new List<int> { p1.m_instanceId }) != null)
		{
			p2 = 9006;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024Wbe(int p1, out int p2)
	{
		if (m_dcBase._0024AJE(p1) == null)
		{
			p2 = 9001;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024xbe(int p1, int p2, out int p3)
	{
		SoulPlanInfo soulPlanInfo = m_dcBase._0024AJE(p1);
		if (soulPlanInfo == null)
		{
			p3 = 9001;
			return false;
		}
		for (int i = 0; i < soulPlanInfo.m_soulInstanceIds.Length; i++)
		{
			if (soulPlanInfo.m_soulInstanceIds[i] != 0L && !m_compCharacter._0024LOD(p2, soulPlanInfo.m_soulInstanceIds[i], i, out p3, out var _, out var _))
			{
				return false;
			}
		}
		p3 = 0;
		return true;
	}

	public bool _0024Xbe(int p1, bool p2, out int p3)
	{
		SoulPlanInfo soulPlanInfo = m_dcBase._0024AJE(p1);
		if (soulPlanInfo == null)
		{
			p3 = 9001;
			return false;
		}
		if (p2 == soulPlanInfo.m_isTop)
		{
			p3 = 9003;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024ybe(SoulFilterPlanInfo p1, out int p2)
	{
		ConfigableConstId p3 = ConfigableConstId.ConfigableConstId_SoulFilterPlanMaxCount;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p3);
		if (m_dcBase._0024DJE() >= configDataConfigableConstInt)
		{
			p2 = 9016;
			return false;
		}
		if (!_0024rJc(p1, out p2))
		{
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024Ybe(int p1, SoulFilterPlanInfo p2, out int p3)
	{
		if (m_dcBase._0024eJE(p1) == null)
		{
			p3 = 9014;
			return false;
		}
		if (!_0024rJc(p2, out p3))
		{
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024zbe(int p1, string p2, out int p3)
	{
		if (!_0024QJc(p2, out p3))
		{
			return false;
		}
		SoulFilterPlanInfo soulFilterPlanInfo = m_dcBase._0024eJE(p1);
		if (soulFilterPlanInfo == null)
		{
			p3 = 9014;
			return false;
		}
		if (soulFilterPlanInfo.Name == p2)
		{
			p3 = 9015;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024Zbe(int p1, out int p2)
	{
		if (m_dcBase._0024eJE(p1) == null)
		{
			p2 = 9014;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024aBe(List<SoulFilterPlanInfo> p1, out int p2)
	{
		if (p1 == null || p1.Count == 0)
		{
			p2 = 9025;
			return false;
		}
		ConfigableConstId p3 = ConfigableConstId.ConfigableConstId_SoulFilterPlanMaxCount;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p3);
		if (m_dcBase._0024DJE() + p1.Count > configDataConfigableConstInt)
		{
			p2 = 9026;
			return false;
		}
		foreach (SoulFilterPlanInfo item in p1)
		{
			if (!_0024rJc(item, out p2))
			{
				return false;
			}
		}
		p2 = 0;
		return true;
	}

	protected void _0024pJc(SoulPlanInfo p1)
	{
		m_dcBase._0024BJE(p1.m_instanceId);
		if (p1.m_isTop)
		{
			m_dcBase._0024CJE(p1, 0);
		}
		else
		{
			int num = 0;
			using (List<SoulPlanInfo>.Enumerator enumerator = m_dcBase._0024aJE().GetEnumerator())
			{
				while (enumerator.MoveNext() && enumerator.Current.m_isTop)
				{
					num++;
				}
			}
			m_dcBase._0024CJE(p1, num);
		}
		_0024uJc();
	}

	protected void _0024PJc(long p1)
	{
		foreach (SoulPlanInfo item in _0024Ube(p1))
		{
			SoulPlanInfo soulPlanInfo = item._0024OMb();
			for (int i = 0; i < item.m_soulInstanceIds.Length; i++)
			{
				if (item.m_soulInstanceIds[i] == p1)
				{
					soulPlanInfo.m_soulInstanceIds[i] = 0L;
					break;
				}
			}
			if (_0024qJc(soulPlanInfo))
			{
				m_dcBase._0024dJE(soulPlanInfo);
				continue;
			}
			_0024OrB($"GamePlayerCompSoulPlanBase::OnRemoveItem remove soul plan. itemInsId={p1} planInsId={soulPlanInfo.m_instanceId} planName={soulPlanInfo.m_name}");
			m_dcBase._0024BJE(soulPlanInfo.m_instanceId);
		}
		m_soulInstanceIdContainsInSoulPlan.Remove(p1);
	}

	protected bool _0024qJc(SoulPlanInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		long[] soulInstanceIds = p1.m_soulInstanceIds;
		for (int i = 0; i < soulInstanceIds.Length; i++)
		{
			if (soulInstanceIds[i] != 0L)
			{
				return true;
			}
		}
		return false;
	}

	private bool _0024QJc(string p1, out int p2)
	{
		if (string.IsNullOrEmpty(p1))
		{
			p2 = 9011;
			return false;
		}
		ConfigableConstId p3 = ConfigableConstId.ConfigableConstId_SoulFilterPlanNameLength;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p3);
		if (p1.Length > configDataConfigableConstInt)
		{
			p2 = 9012;
			return false;
		}
		if (Singleton<SensitiveWordManager>.Instance._0024QDb(m_compBasic._0024pUd(), p1))
		{
			p2 = 9013;
			return false;
		}
		p2 = 0;
		return true;
	}

	private bool _0024rJc(SoulFilterPlanInfo p1, out int p2)
	{
		if (p1 == null)
		{
			p2 = -33;
			return false;
		}
		if (!_0024QJc(p1.Name, out p2))
		{
			return false;
		}
		int maxNameId = ConfigDataSoulStoneInfo.MaxSoulNameId;
		if (!p1.NameIds.TrueForAll((int num) => 0 < num && num <= maxNameId))
		{
			p2 = 9017;
			return false;
		}
		if (p1.FilterInfos.Count > 32)
		{
			p2 = 9018;
			return false;
		}
		if (p1.NameIds.Count == 0 && p1.FilterInfos.Count == 0)
		{
			p2 = 9019;
			return false;
		}
		return true;
	}

	protected void _0024RJc(SoulFilterPlanInfo p1)
	{
		m_dcBase._0024EJE(p1);
	}

	protected void _0024sJc(int p1, SoulFilterPlanInfo p2)
	{
		m_dcBase._0024FJE(p1, p2);
	}

	protected void _0024SJc(int p1, string p2)
	{
		m_dcBase._0024gJE(p1, p2);
	}

	protected void _0024tJc(int p1)
	{
		m_dcBase._0024GJE(p1);
	}

	protected void _0024TJc(List<SoulFilterPlanInfo> p1)
	{
		m_dcBase._0024fJE(p1);
	}

	protected void _0024uJc()
	{
		m_soulInstanceIdContainsInSoulPlan.Clear();
		foreach (SoulPlanInfo item2 in m_dcBase._0024aJE())
		{
			long[] soulInstanceIds = item2.m_soulInstanceIds;
			foreach (long item in soulInstanceIds)
			{
				m_soulInstanceIdContainsInSoulPlan.Add(item);
			}
		}
	}

	public bool _0024ape(long p1)
	{
		return m_soulInstanceIdContainsInSoulPlan.Contains(p1);
	}
}
