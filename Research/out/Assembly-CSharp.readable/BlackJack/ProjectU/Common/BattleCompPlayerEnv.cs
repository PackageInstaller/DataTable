using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ProjectU.Common;

public class BattleCompPlayerEnv : BattleCompBase, IBattleCompPlayerEnv, IBattleCompBase, IBattlePlayerEnv
{
	protected List<PlayerEnvironmentInfo> m_playerEnvironmentInfos;

	protected BattleCompFormationSetupBase m_compFormationSetup;

	public BattleCompPlayerEnv(IBattleCompOwner p1, List<PlayerEnvironmentInfo> p2)
		: base(p1)
	{
		m_playerEnvironmentInfos = p2;
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		m_compFormationSetup = m_owner._0024TDd() as BattleCompFormationSetupBase;
		return true;
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		BattleRecord battleRecord = m_owner._0024xDd()._0024YBd();
		battleRecord.m_playerEnvironmentInfos.Clear();
		foreach (PlayerEnvironmentInfo playerEnvironmentInfo in m_playerEnvironmentInfos)
		{
			battleRecord.m_playerEnvironmentInfos.Add(playerEnvironmentInfo._0024SEb());
		}
		return true;
	}

	public virtual IEnumerable<IBufProvider> _0024TGd(BattleActorChar p1)
	{
		if (p1._0024gJC())
		{
			return EnumerableEmptyRefs.EmptyBufProvidersList;
		}
		string text = m_compFormationSetup._0024cYC(p1._0024sKC());
		if (!string.IsNullOrEmpty(text))
		{
			List<PlayerEnvironmentInfo.BuffInfo> list = _0024ZZA(text);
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

	public IEnumerable<int> _0024uGd(string p1)
	{
		PlayerEnvironmentInfo playerEnvironmentInfo = m_playerEnvironmentInfos.Find((PlayerEnvironmentInfo playerEnvironmentInfo2) => playerEnvironmentInfo2.UserId == p1);
		if (playerEnvironmentInfo == null)
		{
			return Enumerable.Empty<int>();
		}
		return playerEnvironmentInfo.HXSkins;
	}

	public Dictionary<PlayerEnvExtType, int> _0024UGd(string p1)
	{
		PlayerEnvironmentInfo playerEnvironmentInfo = m_playerEnvironmentInfos.Find((PlayerEnvironmentInfo playerEnvironmentInfo2) => playerEnvironmentInfo2.UserId == p1);
		if (playerEnvironmentInfo == null)
		{
			return new Dictionary<PlayerEnvExtType, int>();
		}
		return playerEnvironmentInfo.ExtParams;
	}

	private List<PlayerEnvironmentInfo.BuffInfo> _0024ZZA(string p1)
	{
		return m_playerEnvironmentInfos.Find((PlayerEnvironmentInfo playerEnvironmentInfo) => playerEnvironmentInfo.UserId == p1)?.EnvBuffs;
	}

	public IEnumerable<int> _0024aFd(string p1, BufSrcType p2)
	{
		List<PlayerEnvironmentInfo.BuffInfo> list = _0024ZZA(p1);
		if (list == null)
		{
			yield break;
		}
		foreach (PlayerEnvironmentInfo.BuffInfo item in list)
		{
			if (item.SrcType == p2)
			{
				yield return item.BuffId;
			}
		}
	}

	public virtual bool _0024vGd(ControllerId p1, BattleActorBase p2)
	{
		return false;
	}

	public int _0024VGd(string p1, PlayerEnvExtType p2)
	{
		int value = 0;
		if (string.IsNullOrEmpty(p1))
		{
			foreach (PlayerEnvironmentInfo playerEnvironmentInfo in m_playerEnvironmentInfos)
			{
				if (playerEnvironmentInfo.ExtParams.TryGetValue(p2, out value))
				{
					return value;
				}
			}
		}
		else
		{
			m_playerEnvironmentInfos.Find((PlayerEnvironmentInfo playerEnvironmentInfo) => playerEnvironmentInfo.UserId == p1)?.ExtParams.TryGetValue(p2, out value);
		}
		return value;
	}

	public virtual IEnumerable<int> _0024wGd(ControllerId p1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}
}
