using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ProjectU.Common;

public class BattleCompPlayerEnv : BattleCompBase, IBattleCompPlayerEnv, IBattleCompBase, IBattlePlayerEnv
{
	protected List<PlayerEnvironmentInfo> m_playerEnvironmentInfos;

	protected BattleCompFormationSetupBase m_compFormationSetup;

	public BattleCompPlayerEnv(IBattleCompOwner _1, List<PlayerEnvironmentInfo> _1)
		: base(_1)
	{
		m_playerEnvironmentInfos = _1;
	}

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		m_compFormationSetup = m_owner._0024PyC() as BattleCompFormationSetupBase;
		return true;
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		BattleRecord battleRecord = m_owner._0024tyC()._0024VwC();
		battleRecord.m_playerEnvironmentInfos.Clear();
		foreach (PlayerEnvironmentInfo playerEnvironmentInfo in m_playerEnvironmentInfos)
		{
			battleRecord.m_playerEnvironmentInfos.Add(playerEnvironmentInfo._0024Leb());
		}
		return true;
	}

	public virtual IEnumerable<IBufProvider> _0024Pbd(BattleActorChar _1)
	{
		if (_1._0024OeC())
		{
			return EnumerableEmptyRefs.EmptyBufProvidersList;
		}
		string text = m_compFormationSetup._0024zSC(_1._0024yfC());
		if (!string.IsNullOrEmpty(text))
		{
			List<PlayerEnvironmentInfo.BuffInfo> list = _0024TzA(text);
			if (list == null || list.Count == 0)
			{
				return EnumerableEmptyRefs.EmptyBufProvidersList;
			}
			List<IBufProvider> list2 = null;
			foreach (PlayerEnvironmentInfo.BuffInfo item in list)
			{
				if (item.SrcType != BufSrcType.SouShenCardCustomBuf)
				{
					if (list2 == null)
					{
						list2 = new List<IBufProvider>();
					}
					list2.Add(new PlayerEnvBufProvider(item.SrcType, item.BuffId));
				}
			}
			if (list2 != null)
			{
				return list2;
			}
		}
		return EnumerableEmptyRefs.EmptyBufProvidersList;
	}

	public IEnumerable<int> _0024qbd(string _1)
	{
		PlayerEnvironmentInfo playerEnvironmentInfo = m_playerEnvironmentInfos.Find((PlayerEnvironmentInfo playerEnvironmentInfo2) => playerEnvironmentInfo2.UserId == _1);
		if (playerEnvironmentInfo == null)
		{
			return Enumerable.Empty<int>();
		}
		return playerEnvironmentInfo.HXSkins;
	}

	public Dictionary<PlayerEnvExtType, int> _0024Qbd(string _1)
	{
		PlayerEnvironmentInfo playerEnvironmentInfo = m_playerEnvironmentInfos.Find((PlayerEnvironmentInfo playerEnvironmentInfo2) => playerEnvironmentInfo2.UserId == _1);
		if (playerEnvironmentInfo == null)
		{
			return new Dictionary<PlayerEnvExtType, int>();
		}
		return playerEnvironmentInfo.ExtParams;
	}

	private List<PlayerEnvironmentInfo.BuffInfo> _0024TzA(string _1)
	{
		return m_playerEnvironmentInfos.Find((PlayerEnvironmentInfo playerEnvironmentInfo) => playerEnvironmentInfo.UserId == _1)?.EnvBuffs;
	}

	public IEnumerable<int> _0024wZC(string _1, BufSrcType _1)
	{
		List<PlayerEnvironmentInfo.BuffInfo> list = _0024TzA(_1);
		if (list == null)
		{
			yield break;
		}
		foreach (PlayerEnvironmentInfo.BuffInfo item in list)
		{
			if (item.SrcType == _1)
			{
				yield return item.BuffId;
			}
		}
	}

	public virtual bool _0024rbd(ControllerId _1, BattleActorBase _1)
	{
		return false;
	}

	public int _0024Rbd(string _1, PlayerEnvExtType _1)
	{
		int value = 0;
		if (string.IsNullOrEmpty(_1))
		{
			foreach (PlayerEnvironmentInfo playerEnvironmentInfo in m_playerEnvironmentInfos)
			{
				if (playerEnvironmentInfo.ExtParams.TryGetValue(_1, out value))
				{
					return value;
				}
			}
		}
		else
		{
			m_playerEnvironmentInfos.Find((PlayerEnvironmentInfo playerEnvironmentInfo) => playerEnvironmentInfo.UserId == _1)?.ExtParams.TryGetValue(_1, out value);
		}
		return value;
	}

	public virtual IEnumerable<int> _0024sbd(ControllerId _1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}
}
