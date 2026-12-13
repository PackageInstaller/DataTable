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
	private Action<int, int, int> _0024lxA;

	[CompilerGenerated]
	private Action<int, int> _0024LxA;

	public event Action<int, int, int> EventOnStargazingStepLevelUp
	{
		[CompilerGenerated]
		add
		{
			Action<int, int, int> action = _0024lxA;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024lxA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int, int> action = _0024lxA;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024lxA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, int> EventOnStargazingStepUnlock
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024LxA;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024LxA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024LxA;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024LxA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public StaticActorCompStargazing(IStaticActorCompOwner _1, IStaticActorStargazingDataContainer _1)
		: base(_1)
	{
		m_dc = _1;
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		m_compAchievement = m_owner._0024mjd();
		m_actorCompBasic = m_owner._0024Qcd();
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		IStaticActorCompEventDispatcher staticActorCompEventDispatcher = m_owner._0024Njd();
		staticActorCompEventDispatcher._0024lhd(delegate
		{
		});
		staticActorCompEventDispatcher._0024mhd(delegate
		{
		});
		m_owner._0024Njd()._0024ihd(() =>
		{
			_0024KQb();
			_0024lQb();
		});
		_0024KQb();
		_0024lQb();
		return true;
	}

	public bool _0024pgd(int _1, out int _1)
	{
		_1 = 0;
		CharacterStargazingStepInfo characterStargazingStepInfo = m_owner._0024HAC()._0024HjC(_1);
		if (characterStargazingStepInfo == null || characterStargazingStepInfo.Level < 0)
		{
			_1 = 4401;
			return false;
		}
		int num = m_owner._0024Qcd()._0024QeC();
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num) == null)
		{
			_1 = 3200;
			return false;
		}
		if (_0024qgd(_1))
		{
			_1 = 4402;
			return false;
		}
		return true;
	}

	public bool _0024Pgd(int _1, bool _1 = false)
	{
		CharacterStargazingStepInfo characterStargazingStepInfo = m_owner._0024HAC()._0024HjC(_1);
		int level = characterStargazingStepInfo.Level;
		int num = characterStargazingStepInfo.Level + 1;
		ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo = _0024rgd(_1, num);
		if (!_0024jQb(_1))
		{
			return false;
		}
		if (!_1 && configDataCharacterStargazingLevelInfo.Footprint > 0)
		{
			m_compAchievement._0024Jgd(-configDataCharacterStargazingLevelInfo.Footprint, GameFunctionType.GameFunctionType_CharacterStargazingLevelUp, level.ToString());
		}
		return true;
	}

	private bool _0024jQb(int _1)
	{
		CharacterStargazingStepInfo characterStargazingStepInfo = m_owner._0024HAC()._0024HjC(_1);
		int level = characterStargazingStepInfo.Level;
		int num = characterStargazingStepInfo.Level + 1;
		int num2 = m_owner._0024Qcd()._0024QeC();
		_0024JQb(_1, num);
		_0024NQb(num2, _1, num);
		m_env._0024Cjd(new GameEventDefault(GameEventIdDefine.CharacterStargazingLevelUp, num2, _1, level, num));
		return true;
	}

	public bool _0024qgd(int _1)
	{
		CharacterStargazingStepInfo characterStargazingStepInfo = _0024MQb(_1, _1: false);
		return _0024nQb(characterStargazingStepInfo);
	}

	private void _0024JQb(int _1, int _1)
	{
		m_dc._0024lId(_1, _1);
		m_owner._0024HAC()._0024KjC(_1);
	}

	private void _0024kQb(int _1, int _1)
	{
		m_dc._0024NId(_1, _1);
		m_owner._0024HAC()._0024ljC(_1, _1);
	}

	public bool _0024Qgd(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (m_owner._0024HAC()._0024HjC(_1) == null)
		{
			_1 = 4401;
			return false;
		}
		if (_1 < -1)
		{
			_1 = 4400;
			return false;
		}
		int num = m_owner._0024Qcd()._0024QeC();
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
		_0024JQb(_1, _1);
		return true;
	}

	public ConfigDataCharacterStargazingLevelInfo _0024rgd(int _1, int _1)
	{
		return ConfigDataLoader.Instance.GetCharacterStargazingLevelInfo(_1, _1);
	}

	public int _0024Rgd(int _1)
	{
		return _0024MQb(_1, _1: false)?.Level ?? (-1);
	}

	public bool _0024sgd(out int _1)
	{
		_1 = 0;
		int num = m_actorCompBasic._0024QeC();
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
		if (m_dc._0024LId())
		{
			_1 = 4407;
			return false;
		}
		return true;
	}

	public void _0024Sgd()
	{
		m_dc._0024mId(_1: true);
	}

	public int _0024tgd()
	{
		int num = 0;
		foreach (CharacterStargazingStepInfo item in m_dc._0024znC())
		{
			if (item.Level >= 0)
			{
				num += item.Level;
			}
		}
		return num;
	}

	public int _0024Tgd()
	{
		int num = 0;
		foreach (CharacterStargazingStepInfo item in m_dc._0024znC())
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

	public bool _0024ugd(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataCharacterStargazingLevelRewardInfo configDataCharacterStargazingLevelRewardInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingLevelRewardInfo(m_actorCompBasic._0024QeC());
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
		if (m_dc._0024MId(_1))
		{
			_1 = 4410;
			return false;
		}
		if (_0024Tgd() < _1)
		{
			_1 = 4412;
			return false;
		}
		return true;
	}

	public bool _0024Ugd(int _1)
	{
		return m_dc._0024MId(_1);
	}

	public void _0024vgd(int _1)
	{
		m_dc._0024nId(_1);
	}

	public bool _0024Vgd(out int _1)
	{
		if (m_owner._0024mjd()._0024jgd() <= 0)
		{
			_1 = 4414;
			return false;
		}
		int num = m_actorCompBasic._0024QeC();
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
			if (configDataCharacterStargazingStepInfo.NeedCheckForRecycle && !_0024qgd(item))
			{
				_1 = 4415;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024wgd(int _1, out int _1)
	{
		_1 = 0;
		CharacterStargazingStepInfo characterStargazingStepInfo = m_owner._0024HAC()._0024IjC(_1);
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

	public bool _0024Wgd(int _1, bool _1 = false)
	{
		int num = m_owner._0024HAC()._0024IjC(_1).Level + 1;
		_0024kQb(_1, num);
		m_env._0024Cjd(new GameEventDefault(GameEventIdDefine.CharacterBigStarStargazingLevelUp));
		return true;
	}

	public void _0024xgd(int _1)
	{
		m_dc._0024oId(_1);
		m_owner._0024HAC()._0024LjC(_1);
	}

	public bool _0024Xgd(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (m_owner._0024HAC()._0024IjC(_1) == null)
		{
			_1 = -33;
			return false;
		}
		if (_1 < -1)
		{
			_1 = -33;
			return false;
		}
		int num = m_owner._0024Qcd()._0024QeC();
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
		_0024kQb(_1, _1);
		return true;
	}

	public int _0024ygd(int _1)
	{
		return _0024MQb(_1, _1: true)?.Level ?? (-1);
	}

	public bool _0024Ygd(int _1)
	{
		CharacterStargazingStepInfo characterStargazingStepInfo = _0024MQb(_1, _1: true);
		return _0024nQb(characterStargazingStepInfo);
	}

	public void _0024zgd(ConfigDataShenlinjindanInfo _1)
	{
		ICommonActorCompStargazing commonActorCompStargazing = m_owner._0024HAC();
		List<CharacterStargazingStepInfo> list = commonActorCompStargazing._0024hjC().ToList();
		for (int i = 0; i < _1.StargazingStarLevel.Count && i < list.Count; i++)
		{
			int stepId = list.get_Item(i).StepId;
			while (list.get_Item(i).Level < _1.StargazingStarLevel.get_Item(i) && !_0024nQb(list.get_Item(i)))
			{
				if (_0024jQb(stepId))
				{
					_0024Trb("UseShenlinjindan, StargazingStepLevelUp success, stepId={0} level={1}", stepId, _0024Rgd(stepId));
					continue;
				}
				_0024Urb("UseShenlinjindan, StargazingStepLevelUp failed, stepId={0} level={1}", stepId, _0024Rgd(stepId));
				break;
			}
		}
		List<CharacterStargazingStepInfo> list2 = commonActorCompStargazing._0024ijC().ToList();
		for (int j = 0; j < _1.StargazingBigStarLevel.Count && j < list2.Count; j++)
		{
			int stepId2 = list2.get_Item(j).StepId;
			while (list2.get_Item(j).Level < _1.StargazingBigStarLevel.get_Item(j) && !_0024nQb(list2.get_Item(j)))
			{
				if (_0024Wgd(stepId2))
				{
					_0024Trb("UseShenlinjindan, BigStarStepLevelUp success, stepId={0} level={1}", stepId2, commonActorCompStargazing._0024IjC(stepId2).Level);
					continue;
				}
				_0024Urb("UseShenlinjindan, BigStarStepLevelUp failed, stepId={0} level={1}", stepId2, commonActorCompStargazing._0024IjC(stepId2).Level);
				break;
			}
		}
	}

	private void _0024KQb()
	{
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(m_actorCompBasic._0024QeC());
		if (configDataCharacterStargazingInfo == null)
		{
			_0024urb("TryUnlockStargazingStep null,id={0}", m_actorCompBasic._0024QeC());
			return;
		}
		ICommonActorCompStargazing commonActorCompStargazing = m_owner._0024HAC();
		foreach (int item in configDataCharacterStargazingInfo.StepKey)
		{
			CharacterStargazingStepInfo characterStargazingStepInfo = commonActorCompStargazing._0024HjC(item);
			if (characterStargazingStepInfo == null)
			{
				_0024JQb(item, -1);
				characterStargazingStepInfo = commonActorCompStargazing._0024HjC(item);
			}
			if (characterStargazingStepInfo != null && characterStargazingStepInfo.Level < 0)
			{
				ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(item);
				if (m_actorCompBasic._0024fbC() >= configDataCharacterStargazingStepInfo.CharacterLevel)
				{
					_0024mQb(characterStargazingStepInfo.StepId);
				}
			}
		}
	}

	private void _0024lQb()
	{
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(m_actorCompBasic._0024QeC());
		if (configDataCharacterStargazingInfo == null)
		{
			_0024urb("TryUnlockBigStarStep null,id={0}", m_actorCompBasic._0024QeC());
			return;
		}
		ICommonActorCompStargazing commonActorCompStargazing = m_owner._0024HAC();
		foreach (int item in configDataCharacterStargazingInfo.StarStepKey)
		{
			CharacterStargazingStepInfo characterStargazingStepInfo = m_owner._0024HAC()._0024IjC(item);
			if (characterStargazingStepInfo == null)
			{
				_0024kQb(item, -1);
				characterStargazingStepInfo = commonActorCompStargazing._0024IjC(item);
			}
			if (characterStargazingStepInfo != null && characterStargazingStepInfo.Level < 0)
			{
				ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(item);
				if (m_actorCompBasic._0024fbC() >= configDataCharacterStargazingStepInfo.CharacterLevel)
				{
					_0024kQb(item, 0);
				}
			}
		}
		if (commonActorCompStargazing._0024JjC() != 0)
		{
			return;
		}
		foreach (int item2 in configDataCharacterStargazingInfo.StarStepKey)
		{
			if (commonActorCompStargazing._0024IjC(item2) != null)
			{
				_0024xgd(item2);
				break;
			}
		}
	}

	private void _0024LQb()
	{
		_0024KQb();
		_0024lQb();
	}

	protected void _0024mQb(int _1)
	{
		int num = m_owner._0024Qcd()._0024QeC();
		_0024JQb(_1, 0);
		_0024oQb(num, _1);
	}

	private CharacterStargazingStepInfo _0024MQb(int _1, bool _1)
	{
		ICommonActorCompStargazing commonActorCompStargazing = m_owner._0024HAC();
		if (_1)
		{
			return commonActorCompStargazing._0024IjC(_1);
		}
		return commonActorCompStargazing._0024HjC(_1);
	}

	private bool _0024nQb(CharacterStargazingStepInfo _1)
	{
		return _1?._0024pgb() ?? false;
	}

	protected virtual void _0024Zgd(int _1, int _1)
	{
	}

	protected virtual void _0024aGd(int _1, int _1)
	{
	}

	private void _0024NQb(int _1, int _1, int _1)
	{
		if (_0024lxA != null)
		{
			_0024lxA(_1, _1, _1);
		}
	}

	private void _0024oQb(int _1, int _1)
	{
		if (_0024LxA != null)
		{
			_0024LxA(_1, _1);
		}
	}
}
