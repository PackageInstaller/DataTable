using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class BattleCompSelectBuf : BattleCompBase, IBattleCompSelectBuf, IBattleSelectBuf, IBattleCompBase
{
	private readonly List<int> _0024Gx = new List<int>();

	private readonly int _0024hx;

	private readonly int _0024Hx;

	private IBattleCompActorContainer _0024ix;

	private IBattleCompAssist _0024Ix;

	protected IBattleCompEventTrigger m_compEventTrigger;

	protected IBattleCompReferee m_compReferee;

	protected BattleCompFightBase m_compFight;

	protected IBattleCompParticularBufProvider m_compParticularBufProvider;

	private BattleCompSceneActionHandler4CTriditionalStyle _0024jx;

	private readonly List<ConfigDataCTriditionalStyleBufInfo> _0024Jx = new List<ConfigDataCTriditionalStyleBufInfo>();

	private readonly Dictionary<CTriditionalStyleBufType, List<int>> _0024kx = new Dictionary<CTriditionalStyleBufType, List<int>>();

	private readonly List<int> _0024Kx = new List<int>();

	private int _0024lx;

	private bool _0024Lx;

	public BattleCompSelectBuf(IBattleCompOwner _1, List<int> _1, int _1, int _1)
		: base(_1)
	{
		_0024Gx.AddRange(_1);
		_0024hx = _1;
		_0024Hx = _1;
	}

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		_0024ix = m_owner._0024rCd();
		_0024Ix = m_owner._0024add();
		m_compEventTrigger = m_owner._0024SCd();
		m_compReferee = m_owner._0024UCd();
		_0024jx = m_owner._0024VCd() as BattleCompSceneActionHandler4CTriditionalStyle;
		if (_0024jx == null)
		{
			return false;
		}
		m_compFight = m_owner._0024TCd() as BattleCompFightBase;
		m_compParticularBufProvider = m_owner._0024edd();
		_0024dcb();
		return true;
	}

	public override void _0024jUC()
	{
		base._0024jUC();
		_0024Dcb();
	}

	protected void _0024dcb()
	{
		m_compFight.EventOnBattleStarting += delegate
		{
			if (_0024Hx > 0)
			{
				_0024OGd(_0024Hx);
			}
		};
	}

	protected void _0024Dcb()
	{
		m_compFight.EventOnBattleStarting -= delegate
		{
			if (_0024Hx > 0)
			{
				_0024OGd(_0024Hx);
			}
		};
	}

	protected void _0024ecb(bool _1)
	{
		if (_0024Hx > 0)
		{
			_0024OGd(_0024Hx);
		}
	}

	public void _0024OGd(int _1)
	{
		ConfigDataCTriditionalStyleBufInfo bufConf = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufInfo(_1);
		if (bufConf == null)
		{
			return;
		}
		ConfigDataCTriditionalStyleBufGroupInfo configDataCTriditionalStyleBufGroupInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufGroupInfo(bufConf.BufGroupId);
		if (configDataCTriditionalStyleBufGroupInfo == null)
		{
			return;
		}
		if (configDataCTriditionalStyleBufGroupInfo.IsSpecialGroup == 0)
		{
			int num = _0024Jx.FindIndex((ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo2) => configDataCTriditionalStyleBufInfo2.BufGroupId == bufConf.BufGroupId);
			if (num >= 0)
			{
				ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo = _0024Jx.get_Item(num);
				if (bufConf.Level <= configDataCTriditionalStyleBufInfo.Level)
				{
					DebugUtility._0024rdb("SelectBuf bufId:{0} new level:{1} old level:{2}", _1, bufConf.Level, configDataCTriditionalStyleBufInfo.Level);
					return;
				}
				_0024Jx.RemoveAt(num);
				_0024Ecb(configDataCTriditionalStyleBufInfo);
			}
		}
		_0024Jx.Add(bufConf);
		_0024fcb(bufConf);
		if (_0024kx.TryGetValue(bufConf.Type, out var value))
		{
			value.Add(_1);
		}
		else
		{
			value = new List<int> { _1 };
			_0024kx.Add(bufConf.Type, value);
		}
		DebugUtility._0024qdb("SelectBuf bufId:{0} level:{1} group:{2}", _1, bufConf.Level, bufConf.BufGroupId);
	}

	private void _0024Ecb(ConfigDataCTriditionalStyleBufInfo _1)
	{
		if (_1.AssistId > 0)
		{
			BattleTeamBase battleTeamBase = _0024ix._0024LUC(BattleTeamType.TeamA);
			if (battleTeamBase != null)
			{
				_0024Ix._0024vcd(battleTeamBase, _1.AssistId);
			}
		}
		if (_1.SpecialCharBufList.Count <= 0)
		{
			return;
		}
		foreach (SpecialCharBufInfo specialCharBuf in _1.SpecialCharBufList)
		{
			m_compParticularBufProvider._0024rFd(BattleTeamType.TeamA, specialCharBuf.CharId, specialCharBuf.BufId, BufSrcType.CTriditionalStyle);
		}
	}

	private void _0024fcb(ConfigDataCTriditionalStyleBufInfo _1)
	{
		if (_1.AssistId > 0)
		{
			BattleTeamBase battleTeamBase = _0024ix._0024LUC(BattleTeamType.TeamA);
			if (battleTeamBase != null)
			{
				_0024Ix._0024Ucd(battleTeamBase, _1.AssistId);
			}
		}
		if (_1.TriggerId > 0)
		{
			m_compEventTrigger._0024pyC(_1.TriggerId);
		}
		if (_1.SpecialCharBufList.Count <= 0)
		{
			return;
		}
		foreach (SpecialCharBufInfo specialCharBuf in _1.SpecialCharBufList)
		{
			ParticularBufInfo particularBufInfo = new ParticularBufInfo
			{
				CharId = specialCharBuf.CharId,
				BufSrcType = BufSrcType.CTriditionalStyle,
				BufId = specialCharBuf.BufId,
				Pos = Grid2D.Null
			};
			m_compParticularBufProvider._0024QFd(BattleTeamType.TeamA, particularBufInfo);
		}
	}

	public int _0024GEd(CTriditionalStyleBufType _1)
	{
		if (_0024kx.TryGetValue(_1, out var value))
		{
			return value.Count;
		}
		return 0;
	}

	public int _0024hEd()
	{
		int num = 0;
		foreach (KeyValuePair<CTriditionalStyleBufType, List<int>> item in _0024kx)
		{
			num += item.Value.Count;
		}
		return num;
	}

	public List<ConfigDataCTriditionalStyleBufInfo> _0024HEd()
	{
		return _0024Jx;
	}

	public void _0024pGd(int _1, bool _1, List<int> _1 = null)
	{
		if (!m_compReferee._0024lad())
		{
			if (_1 == null)
			{
				_1 = _0024Gx;
			}
			if (_0024Lx)
			{
				DebugUtility._0024qdb("TriggerBufSelect, bufGroupList:{0}", ListExtensions.ToVisualString(_1));
			}
			_0024jx._0024uTA(_1, _1, _1);
		}
	}

	public bool _0024PGd(ExploreLevelUpEvent _1)
	{
		List<int> list = _0024Fcb(_1);
		if (list.Count > 0)
		{
			_1.m_bufList.AddRange(list);
			return true;
		}
		return false;
	}

	public void _0024qGd(List<int> _1, int _1)
	{
		_0024Kx.Clear();
		_0024Kx.AddRange(_1);
		_0024lx = _1;
	}

	private List<int> _0024Fcb(ExploreLevelUpEvent _1)
	{
		Dictionary<int, int> _2 = new Dictionary<int, int>();
		_0024gcb(_1.m_bufGroupList, ref _2);
		_0024Gcb(_1, ref _2);
		if (_2.Count == 0)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return RandomExtentions.GetRandomNumbersByAccumulateWeight(_2, _0024hx, (int num2) =>
		{
			if (m_compBasicCtx._0024GF)
			{
				return 0;
			}
			int num = (int)(long)m_compBasicCtx.m_random.Next((Fix64)num2);
			m_compBasicCtx._0024gh(num);
			return num;
		});
	}

	private void _0024gcb(List<int> _1, ref Dictionary<int, int> _1)
	{
		List<int> list = _0024hcb();
		foreach (int bufGroupId in _1)
		{
			if (list.Contains(bufGroupId))
			{
				continue;
			}
			ConfigDataCTriditionalStyleBufGroupInfo bufGroupConf = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufGroupInfo(bufGroupId);
			if (bufGroupConf == null || bufGroupConf.BufList.Count == 0)
			{
				continue;
			}
			if (bufGroupConf.IsSpecialGroup > 0)
			{
				foreach (int specialBufId in bufGroupConf.BufList)
				{
					if (_0024Jx.FirstOrDefault((ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo3) => configDataCTriditionalStyleBufInfo3.ID == specialBufId) == null)
					{
						_1.Add(specialBufId, 1);
					}
				}
				continue;
			}
			int num = 0;
			ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo = _0024Jx.FirstOrDefault((ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo3) => configDataCTriditionalStyleBufInfo3.BufGroupId == bufGroupId);
			if (configDataCTriditionalStyleBufInfo == null)
			{
				num = bufGroupConf.BufList.get_Item(0);
			}
			else
			{
				int level = configDataCTriditionalStyleBufInfo.Level;
				if (bufGroupConf.BufList.Count <= level)
				{
					continue;
				}
				num = bufGroupConf.BufList.get_Item(level);
			}
			ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo2 = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufInfo(num);
			if (configDataCTriditionalStyleBufInfo2 == null)
			{
				continue;
			}
			bool flag = true;
			foreach (int preBuf in configDataCTriditionalStyleBufInfo2.PreBufList)
			{
				ConfigDataCTriditionalStyleBufInfo preBufConf = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufInfo(preBuf);
				if (preBufConf == null)
				{
					flag = false;
					break;
				}
				configDataCTriditionalStyleBufInfo = _0024Jx.FirstOrDefault((ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo3) => configDataCTriditionalStyleBufInfo3.BufGroupId == preBufConf.BufGroupId);
				if (configDataCTriditionalStyleBufInfo == null || configDataCTriditionalStyleBufInfo.Level < preBufConf.Level)
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				continue;
			}
			ConfigDataCTriditionalStyleBufDropInfo configDataCTriditionalStyleBufDropInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufDropInfo(bufGroupId);
			if (configDataCTriditionalStyleBufDropInfo != null)
			{
				int num2 = configDataCTriditionalStyleBufDropInfo.BasicWeight;
				if (configDataCTriditionalStyleBufInfo2.Level > 1)
				{
					num2 += configDataCTriditionalStyleBufDropInfo.ExtraWeight;
				}
				if (configDataCTriditionalStyleBufInfo2.Level == 1 && configDataCTriditionalStyleBufInfo2.Type == CTriditionalStyleBufType.CTriditionalStyleBufType_HighLevel)
				{
					num2 += configDataCTriditionalStyleBufDropInfo.HighLevelWeight;
				}
				configDataCTriditionalStyleBufInfo = _0024Jx.FirstOrDefault((ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo3) => configDataCTriditionalStyleBufInfo3.BufGroupId == bufGroupConf.RelatedBufGroupId);
				if (configDataCTriditionalStyleBufInfo != null)
				{
					num2 += configDataCTriditionalStyleBufDropInfo.RelatedWeight;
				}
				_1.Add(num, num2);
				if (_0024Lx)
				{
					DebugUtility._0024qdb("GenerateBufSelectList, bufId:{0}, weight:{1}", num, num2);
				}
			}
		}
	}

	private void _0024Gcb(ExploreLevelUpEvent _1, ref Dictionary<int, int> _1)
	{
		if (!_1.m_isLevelUp || _0024Kx.Count == 0)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (int groupId in _0024Kx)
		{
			if (_0024Jx.FirstOrDefault((ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo) => configDataCTriditionalStyleBufInfo.BufGroupId == groupId) != null)
			{
				list.Add(groupId);
			}
		}
		if (list.Count < _0024lx)
		{
			_0024gcb(_0024Kx, ref _1);
		}
		else
		{
			_0024gcb(list, ref _1);
		}
	}

	private List<int> _0024hcb()
	{
		List<int> list = null;
		foreach (ConfigDataCTriditionalStyleBufInfo item in _0024Jx)
		{
			ConfigDataCTriditionalStyleBufGroupInfo configDataCTriditionalStyleBufGroupInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufGroupInfo(item.BufGroupId);
			if (configDataCTriditionalStyleBufGroupInfo != null && configDataCTriditionalStyleBufGroupInfo.ExclusiveBufGroupList.Count != 0)
			{
				if (list == null)
				{
					list = new List<int>();
				}
				list.AddRange(configDataCTriditionalStyleBufGroupInfo.ExclusiveBufGroupList);
			}
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return list;
	}
}
