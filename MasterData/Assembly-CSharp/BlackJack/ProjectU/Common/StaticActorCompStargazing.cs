using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class StaticActorCompStargazing : StaticActorCompBase, IStaticActorCompStargazing, ICommonActorComp, IStaticActorStargazing
{
	protected IStaticActorStargazingDataContainer m_dc;

	protected IStaticActorCompAchievement m_compAchievement;

	protected ICommonActorCompBasic m_actorCompBasic;

	[CompilerGenerated]
	private Action<int, int, int> _0024czA;

	[CompilerGenerated]
	private Action<int, int> _0024CzA;

	public event Action<int, int, int> EventOnStargazingStepLevelUp
	{
		[CompilerGenerated]
		add
		{
			Action<int, int, int> action = _0024czA;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024czA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int, int> action = _0024czA;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024czA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, int> EventOnStargazingStepUnlock
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024CzA;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024CzA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024CzA;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024CzA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public StaticActorCompStargazing(IStaticActorCompOwner _1, IStaticActorStargazingDataContainer _1)
		: base(_1)
	{
		m_dc = _1;
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		m_compAchievement = m_owner._0024pNd();
		m_actorCompBasic = m_owner._0024SGd();
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		IStaticActorCompEventDispatcher staticActorCompEventDispatcher = m_owner._0024QNd();
		staticActorCompEventDispatcher._0024NLd(delegate
		{
		});
		staticActorCompEventDispatcher._0024OLd(delegate
		{
		});
		m_owner._0024QNd()._0024KLd(() =>
		{
			_0024oQb();
			_0024OQb();
		});
		_0024oQb();
		_0024OQb();
		return true;
	}

	public bool _0024RKd(int _1, out int _1)
	{
		_1 = 0;
		CharacterStargazingStepInfo characterStargazingStepInfo = m_owner._0024DfC()._0024eNC(_1);
		if (characterStargazingStepInfo == null || characterStargazingStepInfo.Level < 0)
		{
			_1 = 4401;
			return false;
		}
		int num = m_owner._0024SGd()._0024MIC();
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num) == null)
		{
			_1 = 3200;
			return false;
		}
		if (_0024SKd(_1))
		{
			_1 = 4402;
			return false;
		}
		return true;
	}

	public bool _0024sKd(int _1, bool _1 = false)
	{
		CharacterStargazingStepInfo characterStargazingStepInfo = m_owner._0024DfC()._0024eNC(_1);
		int level = characterStargazingStepInfo.Level;
		int num = characterStargazingStepInfo.Level + 1;
		ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo = _0024TKd(_1, num);
		if (!_0024MQb(_1))
		{
			return false;
		}
		if (!_1 && configDataCharacterStargazingLevelInfo.Footprint > 0)
		{
			m_compAchievement._0024mKd(-configDataCharacterStargazingLevelInfo.Footprint, GameFunctionType.GameFunctionType_CharacterStargazingLevelUp, level.ToString());
		}
		return true;
	}

	private bool _0024MQb(int _1)
	{
		CharacterStargazingStepInfo characterStargazingStepInfo = m_owner._0024DfC()._0024eNC(_1);
		int level = characterStargazingStepInfo.Level;
		int num = characterStargazingStepInfo.Level + 1;
		int num2 = m_owner._0024SGd()._0024MIC();
		_0024nQb(_1, num);
		_0024rQb(num2, _1, num);
		m_env._0024FNd(new GameEventDefault(GameEventIdDefine.CharacterStargazingLevelUp, num2, _1, level, num));
		return true;
	}

	public bool _0024SKd(int _1)
	{
		CharacterStargazingStepInfo characterStargazingStepInfo = _0024qQb(_1, _1: false);
		return _0024QQb(characterStargazingStepInfo);
	}

	private void _0024nQb(int _1, int _1)
	{
		m_dc._0024ond(_1, _1);
		m_owner._0024DfC()._0024hNC(_1);
	}

	private void _0024NQb(int _1, int _1)
	{
		m_dc._0024Qnd(_1, _1);
		m_owner._0024DfC()._0024HNC(_1, _1);
	}

	public bool _0024tKd(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (m_owner._0024DfC()._0024eNC(_1) == null)
		{
			_1 = 4401;
			return false;
		}
		if (_1 < -1)
		{
			_1 = 4400;
			return false;
		}
		int num = m_owner._0024SGd()._0024MIC();
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num) == null)
		{
			_1 = 3200;
			return false;
		}
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(_1);
		if (_1 > configDataCharacterStargazingStepInfo.LevelNum)
		{
			_1 = 4402;
			return false;
		}
		_0024nQb(_1, _1);
		return true;
	}

	public ConfigDataCharacterStargazingLevelInfo _0024TKd(int _1, int _1)
	{
		return ConfigDataLoader.Instance.GetCharacterStargazingLevelInfo(_1, _1);
	}

	public int _0024uKd(int _1)
	{
		return _0024qQb(_1, _1: false)?.Level ?? (-1);
	}

	public bool _0024UKd(out int _1)
	{
		_1 = 0;
		int num = m_actorCompBasic._0024MIC();
		if (ComponentConstDefine.Character.LeadingRole.Contains(num))
		{
			_1 = 4406;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterCollectRewardInfo(num) == null)
		{
			_1 = 4408;
			return false;
		}
		if (m_dc._0024Ond())
		{
			_1 = 4407;
			return false;
		}
		return true;
	}

	public void _0024vKd()
	{
		m_dc._0024pnd(_1: true);
	}

	public int _0024VKd()
	{
		int num = 0;
		foreach (CharacterStargazingStepInfo item in m_dc._0024wRC())
		{
			if (item.Level >= 0)
			{
				num += item.Level;
			}
		}
		return num;
	}

	public int _0024wKd()
	{
		int num = 0;
		foreach (CharacterStargazingStepInfo item in m_dc._0024wRC())
		{
			if (item.Level <= 0)
			{
				continue;
			}
			for (int i = 1; i <= item.Level; i++)
			{
				ConfigDataCharacterStargazingLevelInfo characterStargazingLevelInfo = ConfigDataLoader.Instance.GetCharacterStargazingLevelInfo(item.StepId, i);
				if (characterStargazingLevelInfo != null)
				{
					num += characterStargazingLevelInfo.Footprint;
				}
			}
		}
		return num;
	}

	public bool _0024WKd(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataCharacterStargazingLevelRewardInfo configDataCharacterStargazingLevelRewardInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingLevelRewardInfo(m_actorCompBasic._0024MIC());
		if (configDataCharacterStargazingLevelRewardInfo == null)
		{
			_1 = -33;
			return false;
		}
		if (configDataCharacterStargazingLevelRewardInfo.GetLevelRewardDropId(_1) <= 0)
		{
			_1 = -33;
			return false;
		}
		if (m_dc._0024Pnd(_1))
		{
			_1 = 4410;
			return false;
		}
		if (_0024wKd() < _1)
		{
			_1 = 4412;
			return false;
		}
		return true;
	}

	public bool _0024xKd(int _1)
	{
		return m_dc._0024Pnd(_1);
	}

	public void _0024XKd(int _1)
	{
		m_dc._0024qnd(_1);
	}

	public bool _0024yKd(out int _1)
	{
		if (m_owner._0024pNd()._0024LKd() <= 0)
		{
			_1 = 4414;
			return false;
		}
		int num = m_actorCompBasic._0024MIC();
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(num);
		if (configDataCharacterStargazingInfo == null)
		{
			_1 = 3101;
			return false;
		}
		foreach (int item in configDataCharacterStargazingInfo.StepKey)
		{
			ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(item);
			if (configDataCharacterStargazingStepInfo == null)
			{
				_1 = 3101;
				return false;
			}
			if (configDataCharacterStargazingStepInfo.NeedCheckForRecycle && !_0024SKd(item))
			{
				_1 = 4415;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024YKd(int _1, out int _1)
	{
		_1 = 0;
		CharacterStargazingStepInfo characterStargazingStepInfo = m_owner._0024DfC()._0024fNC(_1);
		if (characterStargazingStepInfo == null || characterStargazingStepInfo.Level < 0)
		{
			_1 = -33;
			return false;
		}
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(_1);
		if (characterStargazingStepInfo.Level >= configDataCharacterStargazingStepInfo.LevelNum)
		{
			_1 = 4413;
			return false;
		}
		return true;
	}

	public bool _0024zKd(int _1, bool _1 = false)
	{
		int num = m_owner._0024DfC()._0024fNC(_1).Level + 1;
		_0024NQb(_1, num);
		m_env._0024FNd(new GameEventDefault(GameEventIdDefine.CharacterBigStarStargazingLevelUp));
		return true;
	}

	public void _0024ZKd(int _1)
	{
		m_dc._0024rnd(_1);
		m_owner._0024DfC()._0024iNC(_1);
	}

	public bool _0024ald(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (m_owner._0024DfC()._0024fNC(_1) == null)
		{
			_1 = -33;
			return false;
		}
		if (_1 < -1)
		{
			_1 = -33;
			return false;
		}
		int num = m_owner._0024SGd()._0024MIC();
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num) == null)
		{
			_1 = 3200;
			return false;
		}
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(_1);
		if (_1 > configDataCharacterStargazingStepInfo.LevelNum)
		{
			_1 = 4402;
			return false;
		}
		_0024NQb(_1, _1);
		return true;
	}

	public int _0024Ald(int _1)
	{
		return _0024qQb(_1, _1: true)?.Level ?? (-1);
	}

	public bool _0024bld(int _1)
	{
		CharacterStargazingStepInfo characterStargazingStepInfo = _0024qQb(_1, _1: true);
		return _0024QQb(characterStargazingStepInfo);
	}

	public void _0024Bld(ConfigDataShenlinjindanInfo _1)
	{
		ICommonActorCompStargazing commonActorCompStargazing = m_owner._0024DfC();
		List<CharacterStargazingStepInfo> list = commonActorCompStargazing._0024DNC().ToList();
		for (int i = 0; i < _1.StargazingStarLevel.Count && i < list.Count; i++)
		{
			int stepId = list.get_Item(i).StepId;
			while (list.get_Item(i).Level < _1.StargazingStarLevel.get_Item(i) && !_0024QQb(list.get_Item(i)))
			{
				if (_0024MQb(stepId))
				{
					_0024Wrb("UseShenlinjindan, StargazingStepLevelUp success, stepId={0} level={1}", stepId, _0024uKd(stepId));
					continue;
				}
				_0024Xrb("UseShenlinjindan, StargazingStepLevelUp failed, stepId={0} level={1}", stepId, _0024uKd(stepId));
				break;
			}
		}
		List<CharacterStargazingStepInfo> list2 = commonActorCompStargazing._0024ENC().ToList();
		for (int j = 0; j < _1.StargazingBigStarLevel.Count && j < list2.Count; j++)
		{
			int stepId2 = list2.get_Item(j).StepId;
			while (list2.get_Item(j).Level < _1.StargazingBigStarLevel.get_Item(j) && !_0024QQb(list2.get_Item(j)))
			{
				if (_0024zKd(stepId2))
				{
					_0024Wrb("UseShenlinjindan, BigStarStepLevelUp success, stepId={0} level={1}", stepId2, commonActorCompStargazing._0024fNC(stepId2).Level);
					continue;
				}
				_0024Xrb("UseShenlinjindan, BigStarStepLevelUp failed, stepId={0} level={1}", stepId2, commonActorCompStargazing._0024fNC(stepId2).Level);
				break;
			}
		}
	}

	private void _0024oQb()
	{
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(m_actorCompBasic._0024MIC());
		if (configDataCharacterStargazingInfo == null)
		{
			_0024xrb("TryUnlockStargazingStep null,id={0}", m_actorCompBasic._0024MIC());
			return;
		}
		ICommonActorCompStargazing commonActorCompStargazing = m_owner._0024DfC();
		foreach (int item in configDataCharacterStargazingInfo.StepKey)
		{
			CharacterStargazingStepInfo characterStargazingStepInfo = commonActorCompStargazing._0024eNC(item);
			if (characterStargazingStepInfo == null)
			{
				_0024nQb(item, -1);
				characterStargazingStepInfo = commonActorCompStargazing._0024eNC(item);
			}
			if (characterStargazingStepInfo != null && characterStargazingStepInfo.Level < 0)
			{
				ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(item);
				if (m_actorCompBasic._0024bFC() >= configDataCharacterStargazingStepInfo.CharacterLevel)
				{
					_0024PQb(characterStargazingStepInfo.StepId);
				}
			}
		}
	}

	private void _0024OQb()
	{
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(m_actorCompBasic._0024MIC());
		if (configDataCharacterStargazingInfo == null)
		{
			_0024xrb("TryUnlockBigStarStep null,id={0}", m_actorCompBasic._0024MIC());
			return;
		}
		ICommonActorCompStargazing commonActorCompStargazing = m_owner._0024DfC();
		foreach (int item in configDataCharacterStargazingInfo.StarStepKey)
		{
			CharacterStargazingStepInfo characterStargazingStepInfo = m_owner._0024DfC()._0024fNC(item);
			if (characterStargazingStepInfo == null)
			{
				_0024NQb(item, -1);
				characterStargazingStepInfo = commonActorCompStargazing._0024fNC(item);
			}
			if (characterStargazingStepInfo != null && characterStargazingStepInfo.Level < 0)
			{
				ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(item);
				if (m_actorCompBasic._0024bFC() >= configDataCharacterStargazingStepInfo.CharacterLevel)
				{
					_0024NQb(item, 0);
				}
			}
		}
		if (commonActorCompStargazing._0024gNC() != 0)
		{
			return;
		}
		foreach (int item2 in configDataCharacterStargazingInfo.StarStepKey)
		{
			if (commonActorCompStargazing._0024fNC(item2) != null)
			{
				_0024ZKd(item2);
				break;
			}
		}
	}

	private void _0024pQb()
	{
		_0024oQb();
		_0024OQb();
	}

	protected void _0024PQb(int _1)
	{
		int num = m_owner._0024SGd()._0024MIC();
		_0024nQb(_1, 0);
		_0024RQb(num, _1);
	}

	private CharacterStargazingStepInfo _0024qQb(int _1, bool _1)
	{
		ICommonActorCompStargazing commonActorCompStargazing = m_owner._0024DfC();
		if (_1)
		{
			return commonActorCompStargazing._0024fNC(_1);
		}
		return commonActorCompStargazing._0024eNC(_1);
	}

	private bool _0024QQb(CharacterStargazingStepInfo _1)
	{
		return _1?._0024Rgb() ?? false;
	}

	protected virtual void _0024cld(int _1, int _1)
	{
	}

	protected virtual void _0024Cld(int _1, int _1)
	{
	}

	private void _0024rQb(int _1, int _1, int _1)
	{
		if (_0024czA != null)
		{
			_0024czA(_1, _1, _1);
		}
	}

	private void _0024RQb(int _1, int _1)
	{
		if (_0024CzA != null)
		{
			_0024CzA(_1, _1);
		}
	}
}
