using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompSoulPlanBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompSoulPlanBase, IGamePlayerSoulPlanBase, IGamePlayerComp, IGameEventPipeListener
{
	protected HashSet<long> m_soulInstanceIdContainsInSoulPlan = new HashSet<long>();

	protected ISoulPlanDataContainerBase m_dcBase;

	protected IGamePlayerCompCharacterBase m_compCharacter;

	protected IGamePlayerCompBagBase m_compBag;

	private IGamePlayerCompEventPipeBase _0024Rpb;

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
		m_dcBase = _0024fQB()._0024Sqd();
		m_compCharacter = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compBag = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compBasic = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024Rpb = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024Rpb._0024PsD(this);
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		List<SoulPlanInfo> list = new List<SoulPlanInfo>();
		foreach (SoulPlanInfo item in m_dcBase._0024JiE())
		{
			if (!_0024cjc(item))
			{
				list.Add(item);
			}
		}
		foreach (SoulPlanInfo item2 in list)
		{
			_0024gQB($"GamePlayerCompSoulPlanBase::PostInit remove soul plan. planInsId={item2.m_instanceId} planName={item2.m_name}");
			m_dcBase._0024LiE(item2);
		}
		_0024gjc();
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine> { GameEventIdDefine.ItemRemove };
	}

	public void OnEvent(GameEvent _1)
	{
		if (_1.m_eventId == GameEventIdDefine.ItemRemove && _1 is ObjectGameEvent objectGameEvent)
		{
			_0024Bjc(objectGameEvent._0024Bhb<long>(2));
		}
	}

	public List<SoulPlanInfo> _0024rae()
	{
		return m_dcBase._0024JiE();
	}

	public SoulPlanInfo _0024Rae(int _1)
	{
		CharacterInfo characterInfo = m_compCharacter._0024omD(_1);
		if (characterInfo == null)
		{
			return null;
		}
		long[] soulStoneInstanceIds = characterInfo.Weapon.SoulStoneInstanceIds;
		foreach (SoulPlanInfo item in m_dcBase._0024JiE())
		{
			if (item.m_soulInstanceIds.Equal(soulStoneInstanceIds, _1: true))
			{
				return item;
			}
		}
		return null;
	}

	public SoulPlanInfo _0024sae(int _1)
	{
		return m_dcBase._0024kiE(_1);
	}

	public List<SoulPlanInfo> _0024Sae(long _1)
	{
		List<SoulPlanInfo> list = new List<SoulPlanInfo>();
		foreach (SoulPlanInfo item in m_dcBase._0024JiE())
		{
			if (item.m_soulInstanceIds.Contains(_1))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public SoulPlanInfo _0024tae(long[] _1, List<int> _1 = null)
	{
		if (m_dcBase._0024KiE() == 0)
		{
			return null;
		}
		if (_1 == null)
		{
			return null;
		}
		foreach (SoulPlanInfo item in m_dcBase._0024JiE())
		{
			if ((_1 == null || !_1.Contains(item.m_instanceId)) && _1.Equal(item.m_soulInstanceIds, _1: false))
			{
				return item;
			}
		}
		return null;
	}

	public int _0024Tae()
	{
		return m_dcBase._0024KiE();
	}

	public bool _0024uae(SoulPlanInfo _1, out int _1)
	{
		SoulPlanInfo soulPlanInfo = m_dcBase._0024kiE(_1.m_instanceId);
		if (soulPlanInfo != null)
		{
			if (soulPlanInfo.m_name == _1.m_name && soulPlanInfo.m_soulInstanceIds.Equal(_1.m_soulInstanceIds, _1: true))
			{
				_1 = 9004;
				return false;
			}
		}
		else
		{
			int value = ConfigDataLoader.Instance.GetConfigDataConfigableConst(317).Value;
			if (m_dcBase._0024KiE() >= value)
			{
				_1 = 9002;
				return false;
			}
		}
		if (string.IsNullOrEmpty(_1.m_name))
		{
			_1 = 9007;
			return false;
		}
		string text = _1.m_name.Trim();
		int value2 = ConfigDataLoader.Instance.GetConfigDataConfigableConst(321).Value;
		if (text.Length > value2)
		{
			_1 = 9009;
			return false;
		}
		if (Singleton<SensitiveWordManager>.Default._0024ldb(m_compBasic._0024nTd(), text))
		{
			_1 = 9008;
			return false;
		}
		if (!_0024cjc(_1))
		{
			_1 = 9010;
			return false;
		}
		List<SoulStoneType> list = new List<SoulStoneType>();
		long[] soulInstanceIds = _1.m_soulInstanceIds;
		foreach (long num in soulInstanceIds)
		{
			SoulItemInfo soulItemInfo = m_compBag._0024JhD<SoulItemInfo>(num);
			if (num != 0L && soulItemInfo == null)
			{
				_1 = 3708;
				return false;
			}
			if (num != 0L)
			{
				list.Add(soulItemInfo.Config.SoulType);
			}
		}
		if (list.Count != list.Distinct().Count())
		{
			_1 = 9005;
			return false;
		}
		if (_0024tae(_1.m_soulInstanceIds, new List<int> { _1.m_instanceId }) != null)
		{
			_1 = 9006;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024Uae(int _1, out int _1)
	{
		if (m_dcBase._0024kiE(_1) == null)
		{
			_1 = 9001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024vae(int _1, int _1, out int _1)
	{
		SoulPlanInfo soulPlanInfo = m_dcBase._0024kiE(_1);
		if (soulPlanInfo == null)
		{
			_1 = 9001;
			return false;
		}
		for (int i = 0; i < soulPlanInfo.m_soulInstanceIds.Length; i++)
		{
			if (soulPlanInfo.m_soulInstanceIds[i] != 0L && !m_compCharacter._0024JND(_1, soulPlanInfo.m_soulInstanceIds[i], i, out _1, out var _, out var _))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024Vae(int _1, bool _1, out int _1)
	{
		SoulPlanInfo soulPlanInfo = m_dcBase._0024kiE(_1);
		if (soulPlanInfo == null)
		{
			_1 = 9001;
			return false;
		}
		if (_1 == soulPlanInfo.m_isTop)
		{
			_1 = 9003;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024wae(SoulFilterPlanInfo _1, out int _1)
	{
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_SoulFilterPlanMaxCount;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		if (m_dcBase._0024niE() >= configDataConfigableConstInt)
		{
			_1 = 9016;
			return false;
		}
		if (!_0024djc(_1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024Wae(int _1, SoulFilterPlanInfo _1, out int _1)
	{
		if (m_dcBase._0024NiE(_1) == null)
		{
			_1 = 9014;
			return false;
		}
		if (!_0024djc(_1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024xae(int _1, string _1, out int _1)
	{
		if (!_0024Cjc(_1, out _1))
		{
			return false;
		}
		SoulFilterPlanInfo soulFilterPlanInfo = m_dcBase._0024NiE(_1);
		if (soulFilterPlanInfo == null)
		{
			_1 = 9014;
			return false;
		}
		if (soulFilterPlanInfo.Name == _1)
		{
			_1 = 9015;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024Xae(int _1, out int _1)
	{
		if (m_dcBase._0024NiE(_1) == null)
		{
			_1 = 9014;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024yae(List<SoulFilterPlanInfo> _1, out int _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			_1 = 9025;
			return false;
		}
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_SoulFilterPlanMaxCount;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		if (m_dcBase._0024niE() + _1.Count > configDataConfigableConstInt)
		{
			_1 = 9026;
			return false;
		}
		foreach (SoulFilterPlanInfo item in _1)
		{
			if (!_0024djc(item, out _1))
			{
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	protected void _0024bjc(SoulPlanInfo _1)
	{
		m_dcBase._0024liE(_1.m_instanceId);
		if (_1.m_isTop)
		{
			m_dcBase._0024miE(_1, 0);
		}
		else
		{
			int num = 0;
			using (List<SoulPlanInfo>.Enumerator enumerator = m_dcBase._0024JiE().GetEnumerator())
			{
				while (enumerator.MoveNext() && enumerator.Current.m_isTop)
				{
					num++;
				}
			}
			m_dcBase._0024miE(_1, num);
		}
		_0024gjc();
	}

	protected void _0024Bjc(long _1)
	{
		foreach (SoulPlanInfo item in _0024Sae(_1))
		{
			SoulPlanInfo soulPlanInfo = item._0024Imb();
			for (int i = 0; i < item.m_soulInstanceIds.Length; i++)
			{
				if (item.m_soulInstanceIds[i] == _1)
				{
					soulPlanInfo.m_soulInstanceIds[i] = 0L;
					break;
				}
			}
			if (_0024cjc(soulPlanInfo))
			{
				m_dcBase._0024MiE(soulPlanInfo);
				continue;
			}
			_0024gQB($"GamePlayerCompSoulPlanBase::OnRemoveItem remove soul plan. itemInsId={_1} planInsId={soulPlanInfo.m_instanceId} planName={soulPlanInfo.m_name}");
			m_dcBase._0024liE(soulPlanInfo.m_instanceId);
		}
		m_soulInstanceIdContainsInSoulPlan.Remove(_1);
	}

	protected bool _0024cjc(SoulPlanInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		long[] soulInstanceIds = _1.m_soulInstanceIds;
		for (int i = 0; i < soulInstanceIds.Length; i++)
		{
			if (soulInstanceIds[i] != 0L)
			{
				return true;
			}
		}
		return false;
	}

	private bool _0024Cjc(string _1, out int _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			_1 = 9011;
			return false;
		}
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_SoulFilterPlanNameLength;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		if (_1.Length > configDataConfigableConstInt)
		{
			_1 = 9012;
			return false;
		}
		if (Singleton<SensitiveWordManager>.Instance._0024ldb(m_compBasic._0024nTd(), _1))
		{
			_1 = 9013;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024djc(SoulFilterPlanInfo _1, out int _1)
	{
		if (_1 == null)
		{
			_1 = -33;
			return false;
		}
		if (!_0024Cjc(_1.Name, out _1))
		{
			return false;
		}
		int maxNameId = ConfigDataSoulStoneInfo.MaxSoulNameId;
		if (!_1.NameIds.TrueForAll((int num) => 0 < num && num <= maxNameId))
		{
			_1 = 9017;
			return false;
		}
		if (_1.FilterInfos.Count > 32)
		{
			_1 = 9018;
			return false;
		}
		if (_1.NameIds.Count == 0 && _1.FilterInfos.Count == 0)
		{
			_1 = 9019;
			return false;
		}
		return true;
	}

	protected void _0024Djc(SoulFilterPlanInfo _1)
	{
		m_dcBase._0024oiE(_1);
	}

	protected void _0024ejc(int _1, SoulFilterPlanInfo _1)
	{
		m_dcBase._0024piE(_1, _1);
	}

	protected void _0024Ejc(int _1, string _1)
	{
		m_dcBase._0024PiE(_1, _1);
	}

	protected void _0024fjc(int _1)
	{
		m_dcBase._0024qiE(_1);
	}

	protected void _0024Fjc(List<SoulFilterPlanInfo> _1)
	{
		m_dcBase._0024OiE(_1);
	}

	protected void _0024gjc()
	{
		m_soulInstanceIdContainsInSoulPlan.Clear();
		foreach (SoulPlanInfo item2 in m_dcBase._0024JiE())
		{
			long[] soulInstanceIds = item2.m_soulInstanceIds;
			foreach (long item in soulInstanceIds)
			{
				m_soulInstanceIdContainsInSoulPlan.Add(item);
			}
		}
	}

	public bool _0024lNe(long _1)
	{
		return m_soulInstanceIdContainsInSoulPlan.Contains(_1);
	}
}
