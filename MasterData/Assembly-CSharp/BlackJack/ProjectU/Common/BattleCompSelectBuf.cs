using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class BattleCompSelectBuf : BattleCompBase, IBattleCompSelectBuf, IBattleSelectBuf, IBattleCompBase
{
	private readonly List<int> _0024Dx = new List<int>();

	private readonly int _0024ex;

	private readonly int _0024Ex;

	private IBattleCompActorContainer _0024fx;

	private IBattleCompAssist _0024Fx;

	protected IBattleCompEventTrigger m_compEventTrigger;

	protected IBattleCompReferee m_compReferee;

	protected BattleCompFightBase m_compFight;

	protected IBattleCompParticularBufProvider m_compParticularBufProvider;

	private BattleCompSceneActionHandler4CTriditionalStyle _0024gx;

	private readonly List<ConfigDataCTriditionalStyleBufInfo> _0024Gx = new List<ConfigDataCTriditionalStyleBufInfo>();

	private readonly Dictionary<CTriditionalStyleBufType, List<int>> _0024hx = new Dictionary<CTriditionalStyleBufType, List<int>>();

	private readonly List<int> _0024Hx = new List<int>();

	private int _0024ix;

	private bool _0024Ix;

	public BattleCompSelectBuf(IBattleCompOwner _1, List<int> _1, int _1, int _1)
		: base(_1)
	{
		_0024Dx.AddRange(_1);
		_0024ex = _1;
		_0024Ex = _1;
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		_0024fx = m_owner._0024pyC();
		_0024Fx = m_owner._0024yyC();
		m_compEventTrigger = m_owner._0024QyC();
		m_compReferee = m_owner._0024SyC();
		_0024gx = m_owner._0024TyC() as BattleCompSceneActionHandler4CTriditionalStyle;
		if (_0024gx == null)
		{
			return false;
		}
		m_compFight = m_owner._0024RyC() as BattleCompFightBase;
		m_compParticularBufProvider = m_owner._0024cYC();
		_0024Bcb();
		return true;
	}

	public override void _0024GqC()
	{
		base._0024GqC();
		_0024ccb();
	}

	protected void _0024Bcb()
	{
		m_compFight.EventOnBattleStarting += delegate
		{
			if (_0024Ex > 0)
			{
				_0024Mcd(_0024Ex);
			}
		};
	}

	protected void _0024ccb()
	{
		m_compFight.EventOnBattleStarting -= delegate
		{
			if (_0024Ex > 0)
			{
				_0024Mcd(_0024Ex);
			}
		};
	}

	protected void _0024Ccb(bool _1)
	{
		if (_0024Ex > 0)
		{
			_0024Mcd(_0024Ex);
		}
	}

	public void _0024Mcd(int _1)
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
			int num = _0024Gx.FindIndex((ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo2) => configDataCTriditionalStyleBufInfo2.BufGroupId == bufConf.BufGroupId);
			if (num >= 0)
			{
				ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo = _0024Gx.get_Item(num);
				if (bufConf.Level <= configDataCTriditionalStyleBufInfo.Level)
				{
					DebugUtility._0024Pdb("SelectBuf bufId:{0} new level:{1} old level:{2}", _1, bufConf.Level, configDataCTriditionalStyleBufInfo.Level);
					return;
				}
				_0024Gx.RemoveAt(num);
				_0024dcb(configDataCTriditionalStyleBufInfo);
			}
		}
		_0024Gx.Add(bufConf);
		_0024Dcb(bufConf);
		if (_0024hx.TryGetValue(bufConf.Type, out var value))
		{
			value.Add(_1);
		}
		else
		{
			value = new List<int> { _1 };
			_0024hx.Add(bufConf.Type, value);
		}
		DebugUtility._0024Odb("SelectBuf bufId:{0} level:{1} group:{2}", _1, bufConf.Level, bufConf.BufGroupId);
	}

	private void _0024dcb(ConfigDataCTriditionalStyleBufInfo _1)
	{
		if (_1.AssistId > 0)
		{
			BattleTeamBase battleTeamBase = _0024fx._0024jqC(BattleTeamType.TeamA);
			if (battleTeamBase != null)
			{
				_0024Fx._0024tXC(battleTeamBase, _1.AssistId);
			}
		}
		if (_1.SpecialCharBufList.Count <= 0)
		{
			return;
		}
		foreach (SpecialCharBufInfo specialCharBuf in _1.SpecialCharBufList)
		{
			m_compParticularBufProvider._0024pbd(BattleTeamType.TeamA, specialCharBuf.CharId, specialCharBuf.BufId, BufSrcType.CTriditionalStyle);
		}
	}

	private void _0024Dcb(ConfigDataCTriditionalStyleBufInfo _1)
	{
		if (_1.AssistId > 0)
		{
			BattleTeamBase battleTeamBase = _0024fx._0024jqC(BattleTeamType.TeamA);
			if (battleTeamBase != null)
			{
				_0024Fx._0024SXC(battleTeamBase, _1.AssistId);
			}
		}
		if (_1.TriggerId > 0)
		{
			m_compEventTrigger._0024MTC(_1.TriggerId);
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
			m_compParticularBufProvider._0024Obd(BattleTeamType.TeamA, particularBufInfo);
		}
	}

	public int _0024Ead(CTriditionalStyleBufType _1)
	{
		if (_0024hx.TryGetValue(_1, out var value))
		{
			return value.Count;
		}
		return 0;
	}

	public int _0024fad()
	{
		int num = 0;
		foreach (KeyValuePair<CTriditionalStyleBufType, List<int>> item in _0024hx)
		{
			num += item.Value.Count;
		}
		return num;
	}

	public List<ConfigDataCTriditionalStyleBufInfo> _0024Fad()
	{
		return _0024Gx;
	}

	public void _0024ncd(int _1, bool _1, List<int> _1 = null)
	{
		if (!m_compReferee._0024jVC())
		{
			if (_1 == null)
			{
				_1 = _0024Dx;
			}
			if (_0024Ix)
			{
				DebugUtility._0024Odb("TriggerBufSelect, bufGroupList:{0}", ListExtensions.ToVisualString(_1));
			}
			_0024gx._0024STA(_1, _1, _1);
		}
	}

	public bool _0024Ncd(ExploreLevelUpEvent _1)
	{
		List<int> list = _0024ecb(_1);
		if (list.Count > 0)
		{
			_1.m_bufList.AddRange(list);
			return true;
		}
		return false;
	}

	public void _0024ocd(List<int> _1, int _1)
	{
		_0024Hx.Clear();
		_0024Hx.AddRange(_1);
		_0024ix = _1;
	}

	private List<int> _0024ecb(ExploreLevelUpEvent _1)
	{
		Dictionary<int, int> _2 = new Dictionary<int, int>();
		_0024Ecb(_1.m_bufGroupList, ref _2);
		_0024fcb(_1, ref _2);
		if (_2.Count == 0)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return RandomExtentions.GetRandomNumbersByAccumulateWeight(_2, _0024ex, (int num2) =>
		{
			if (m_compBasicCtx._0024GF)
			{
				return 0;
			}
			int num = (int)(long)m_compBasicCtx.m_random.Next((Fix64)num2);
			m_compBasicCtx._0024Fh(num);
			return num;
		});
	}

	private void _0024Ecb(List<int> _1, ref Dictionary<int, int> _1)
	{
		List<int> list = _0024Fcb();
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
					if (_0024Gx.FirstOrDefault((ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo3) => configDataCTriditionalStyleBufInfo3.ID == specialBufId) == null)
					{
						_1.Add(specialBufId, 1);
					}
				}
				continue;
			}
			int num = 0;
			ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo = _0024Gx.FirstOrDefault((ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo3) => configDataCTriditionalStyleBufInfo3.BufGroupId == bufGroupId);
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
				configDataCTriditionalStyleBufInfo = _0024Gx.FirstOrDefault((ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo3) => configDataCTriditionalStyleBufInfo3.BufGroupId == preBufConf.BufGroupId);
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
				configDataCTriditionalStyleBufInfo = _0024Gx.FirstOrDefault((ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo3) => configDataCTriditionalStyleBufInfo3.BufGroupId == bufGroupConf.RelatedBufGroupId);
				if (configDataCTriditionalStyleBufInfo != null)
				{
					num2 += configDataCTriditionalStyleBufDropInfo.RelatedWeight;
				}
				_1.Add(num, num2);
				if (_0024Ix)
				{
					DebugUtility._0024Odb("GenerateBufSelectList, bufId:{0}, weight:{1}", num, num2);
				}
			}
		}
	}

	private void _0024fcb(ExploreLevelUpEvent _1, ref Dictionary<int, int> _1)
	{
		if (!_1.m_isLevelUp || _0024Hx.Count == 0)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (int groupId in _0024Hx)
		{
			if (_0024Gx.FirstOrDefault((ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo) => configDataCTriditionalStyleBufInfo.BufGroupId == groupId) != null)
			{
				list.Add(groupId);
			}
		}
		if (list.Count < _0024ix)
		{
			_0024Ecb(_0024Hx, ref _1);
		}
		else
		{
			_0024Ecb(list, ref _1);
		}
	}

	private List<int> _0024Fcb()
	{
		List<int> list = null;
		foreach (ConfigDataCTriditionalStyleBufInfo item in _0024Gx)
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
