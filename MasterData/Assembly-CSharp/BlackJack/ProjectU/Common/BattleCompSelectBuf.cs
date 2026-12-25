using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class BattleCompSelectBuf : BattleCompBase, IBattleCompSelectBuf, IBattleSelectBuf, IBattleCompBase
{
	private readonly List<int> _0024xx = new List<int>();

	private readonly int _0024Xx;

	private readonly int _0024yx;

	private IBattleCompActorContainer _0024Yx;

	private IBattleCompAssist _0024zx;

	protected IBattleCompEventTrigger m_compEventTrigger;

	protected IBattleCompReferee m_compReferee;

	protected BattleCompFightBase m_compFight;

	protected IBattleCompParticularBufProvider m_compParticularBufProvider;

	private BattleCompSceneActionHandler4CTriditionalStyle _0024Zx;

	private readonly List<ConfigDataCTriditionalStyleBufInfo> _0024aX = new List<ConfigDataCTriditionalStyleBufInfo>();

	private readonly Dictionary<CTriditionalStyleBufType, List<int>> _0024AX = new Dictionary<CTriditionalStyleBufType, List<int>>();

	private readonly List<int> _0024bX = new List<int>();

	private int _0024BX;

	private bool _0024cX;

	public BattleCompSelectBuf(IBattleCompOwner p1, List<int> p2, int p3, int p4)
		: base(p1)
	{
		_0024xx.AddRange(p2);
		_0024Xx = p3;
		_0024yx = p4;
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		_0024Yx = m_owner._0024tDd();
		_0024zx = m_owner._0024ced();
		m_compEventTrigger = m_owner._0024UDd();
		m_compReferee = m_owner._0024WDd();
		_0024Zx = m_owner._0024XDd() as BattleCompSceneActionHandler4CTriditionalStyle;
		if (_0024Zx == null)
		{
			return false;
		}
		m_compFight = m_owner._0024VDd() as BattleCompFightBase;
		m_compParticularBufProvider = m_owner._0024ged();
		_0024iCb();
		return true;
	}

	public override void _0024JVC()
	{
		base._0024JVC();
		_0024ICb();
	}

	protected void _0024iCb()
	{
		m_compFight.EventOnBattleStarting += (bool p1) =>
		{
			if (_0024yx > 0)
			{
				_0024QHd(_0024yx);
			}
		};
	}

	protected void _0024ICb()
	{
		m_compFight.EventOnBattleStarting -= (bool p1) =>
		{
			if (_0024yx > 0)
			{
				_0024QHd(_0024yx);
			}
		};
	}

	protected void _0024jCb(bool p1)
	{
		if (_0024yx > 0)
		{
			_0024QHd(_0024yx);
		}
	}

	public void _0024QHd(int p1)
	{
		ConfigDataCTriditionalStyleBufInfo bufConf = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufInfo(p1);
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
			int num = _0024aX.FindIndex((ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo2) => configDataCTriditionalStyleBufInfo2.BufGroupId == bufConf.BufGroupId);
			if (num >= 0)
			{
				ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo = _0024aX.get_Item(num);
				if (bufConf.Level <= configDataCTriditionalStyleBufInfo.Level)
				{
					DebugUtility._0024WDb("SelectBuf bufId:{0} new level:{1} old level:{2}", p1, bufConf.Level, configDataCTriditionalStyleBufInfo.Level);
					return;
				}
				_0024aX.RemoveAt(num);
				_0024JCb(configDataCTriditionalStyleBufInfo);
			}
		}
		_0024aX.Add(bufConf);
		_0024kCb(bufConf);
		if (_0024AX.TryGetValue(bufConf.Type, out var value))
		{
			value.Add(p1);
		}
		else
		{
			value = new List<int> { p1 };
			_0024AX.Add(bufConf.Type, value);
		}
		DebugUtility._0024VDb("SelectBuf bufId:{0} level:{1} group:{2}", p1, bufConf.Level, bufConf.BufGroupId);
	}

	private void _0024JCb(ConfigDataCTriditionalStyleBufInfo p1)
	{
		if (p1.AssistId > 0)
		{
			BattleTeamBase battleTeamBase = _0024Yx._0024mVC(BattleTeamType.TeamA);
			if (battleTeamBase != null)
			{
				_0024zx._0024xdd(battleTeamBase, p1.AssistId);
			}
		}
		if (p1.SpecialCharBufList.Count <= 0)
		{
			return;
		}
		foreach (SpecialCharBufInfo specialCharBuf in p1.SpecialCharBufList)
		{
			m_compParticularBufProvider._0024tGd(BattleTeamType.TeamA, specialCharBuf.CharId, specialCharBuf.BufId, BufSrcType.CTriditionalStyle);
		}
	}

	private void _0024kCb(ConfigDataCTriditionalStyleBufInfo p1)
	{
		if (p1.AssistId > 0)
		{
			BattleTeamBase battleTeamBase = _0024Yx._0024mVC(BattleTeamType.TeamA);
			if (battleTeamBase != null)
			{
				_0024zx._0024Wdd(battleTeamBase, p1.AssistId);
			}
		}
		if (p1.TriggerId > 0)
		{
			m_compEventTrigger._0024PzC(p1.TriggerId);
		}
		if (p1.SpecialCharBufList.Count <= 0)
		{
			return;
		}
		foreach (SpecialCharBufInfo specialCharBuf in p1.SpecialCharBufList)
		{
			ParticularBufInfo p2 = new ParticularBufInfo
			{
				CharId = specialCharBuf.CharId,
				BufSrcType = BufSrcType.CTriditionalStyle,
				BufId = specialCharBuf.BufId,
				Pos = Grid2D.Null
			};
			m_compParticularBufProvider._0024SGd(BattleTeamType.TeamA, p2);
		}
	}

	public int _0024IFd(CTriditionalStyleBufType p1)
	{
		if (_0024AX.TryGetValue(p1, out var value))
		{
			return value.Count;
		}
		return 0;
	}

	public int _0024jFd()
	{
		int num = 0;
		foreach (KeyValuePair<CTriditionalStyleBufType, List<int>> item in _0024AX)
		{
			num += item.Value.Count;
		}
		return num;
	}

	public List<ConfigDataCTriditionalStyleBufInfo> _0024JFd()
	{
		return _0024aX;
	}

	public void _0024rHd(int p1, bool p2, List<int> p3 = null)
	{
		if (!m_compReferee._0024mbd())
		{
			if (p3 == null)
			{
				p3 = _0024xx;
			}
			if (_0024cX)
			{
				DebugUtility._0024VDb("TriggerBufSelect, bufGroupList:{0}", ListExtensions.ToVisualString(p3));
			}
			_0024Zx._0024ouA(p1, p2, p3);
		}
	}

	public bool _0024RHd(ExploreLevelUpEvent p1)
	{
		List<int> list = _0024KCb(p1);
		if (list.Count > 0)
		{
			p1.m_bufList.AddRange(list);
			return true;
		}
		return false;
	}

	public void _0024sHd(List<int> p1, int p2)
	{
		_0024bX.Clear();
		_0024bX.AddRange(p1);
		_0024BX = p2;
	}

	private List<int> _0024KCb(ExploreLevelUpEvent p1)
	{
		Dictionary<int, int> p2 = new Dictionary<int, int>();
		_0024lCb(p1.m_bufGroupList, ref p2);
		_0024LCb(p1, ref p2);
		if (p2.Count == 0)
		{
			return EnumerableEmptyRefs.EmptyListInts;
		}
		return RandomExtentions.GetRandomNumbersByAccumulateWeight(p2, _0024Xx, (int num2) =>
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

	private void _0024lCb(List<int> p1, ref Dictionary<int, int> p2)
	{
		List<int> list = _0024mCb();
		foreach (int bufGroupId in p1)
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
					if (_0024aX.FirstOrDefault((ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo3) => configDataCTriditionalStyleBufInfo3.ID == specialBufId) == null)
					{
						p2.Add(specialBufId, 1);
					}
				}
				continue;
			}
			int num = 0;
			ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo = _0024aX.FirstOrDefault((ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo3) => configDataCTriditionalStyleBufInfo3.BufGroupId == bufGroupId);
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
				configDataCTriditionalStyleBufInfo = _0024aX.FirstOrDefault((ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo3) => configDataCTriditionalStyleBufInfo3.BufGroupId == preBufConf.BufGroupId);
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
				configDataCTriditionalStyleBufInfo = _0024aX.FirstOrDefault((ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo3) => configDataCTriditionalStyleBufInfo3.BufGroupId == bufGroupConf.RelatedBufGroupId);
				if (configDataCTriditionalStyleBufInfo != null)
				{
					num2 += configDataCTriditionalStyleBufDropInfo.RelatedWeight;
				}
				p2.Add(num, num2);
				if (_0024cX)
				{
					DebugUtility._0024VDb("GenerateBufSelectList, bufId:{0}, weight:{1}", num, num2);
				}
			}
		}
	}

	private void _0024LCb(ExploreLevelUpEvent p1, ref Dictionary<int, int> p2)
	{
		if (!p1.m_isLevelUp || _0024bX.Count == 0)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (int groupId in _0024bX)
		{
			if (_0024aX.FirstOrDefault((ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo) => configDataCTriditionalStyleBufInfo.BufGroupId == groupId) != null)
			{
				list.Add(groupId);
			}
		}
		if (list.Count < _0024BX)
		{
			_0024lCb(_0024bX, ref p2);
		}
		else
		{
			_0024lCb(list, ref p2);
		}
	}

	private List<int> _0024mCb()
	{
		List<int> list = null;
		foreach (ConfigDataCTriditionalStyleBufInfo item in _0024aX)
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
