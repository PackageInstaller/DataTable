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
	private Action<int, int, int> _0024ZzA;

	[CompilerGenerated]
	private Action<int, int> _0024aZA;

	public event Action<int, int, int> EventOnStargazingStepLevelUp
	{
		[CompilerGenerated]
		add
		{
			Action<int, int, int> action = _0024ZzA;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024ZzA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int, int> action = _0024ZzA;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024ZzA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, int> EventOnStargazingStepUnlock
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024aZA;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024aZA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024aZA;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024aZA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public StaticActorCompStargazing(IStaticActorCompOwner p1, IStaticActorStargazingDataContainer p2)
		: base(p1)
	{
		m_dc = p2;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		m_compAchievement = m_owner._0024rOd();
		m_actorCompBasic = m_owner._0024UHd();
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		IStaticActorCompEventDispatcher staticActorCompEventDispatcher = m_owner._0024SOd();
		staticActorCompEventDispatcher._0024PMd((int p1, int p2) =>
		{
		});
		staticActorCompEventDispatcher._0024QMd((int p1, int p2) =>
		{
		});
		m_owner._0024SOd()._0024MMd(() =>
		{
			_0024Vrb();
			_0024wrb();
		});
		_0024Vrb();
		_0024wrb();
		return true;
	}

	public bool _0024TLd(int p1, out int p2)
	{
		p2 = 0;
		CharacterStargazingStepInfo characterStargazingStepInfo = m_owner._0024zFC()._0024COC(p1);
		if (characterStargazingStepInfo == null || characterStargazingStepInfo.Level < 0)
		{
			p2 = 4401;
			return false;
		}
		int p3 = m_owner._0024UHd()._0024IJC();
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p3) == null)
		{
			p2 = 3200;
			return false;
		}
		if (_0024ULd(p1))
		{
			p2 = 4402;
			return false;
		}
		return true;
	}

	public bool _0024uLd(int p1, bool p2 = false)
	{
		CharacterStargazingStepInfo characterStargazingStepInfo = m_owner._0024zFC()._0024COC(p1);
		int level = characterStargazingStepInfo.Level;
		int p3 = characterStargazingStepInfo.Level + 1;
		ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo = _0024VLd(p1, p3);
		if (!_0024urb(p1))
		{
			return false;
		}
		if (!p2 && configDataCharacterStargazingLevelInfo.Footprint > 0)
		{
			m_compAchievement._0024oLd(-configDataCharacterStargazingLevelInfo.Footprint, GameFunctionType.GameFunctionType_CharacterStargazingLevelUp, level.ToString());
		}
		return true;
	}

	private bool _0024urb(int p1)
	{
		CharacterStargazingStepInfo characterStargazingStepInfo = m_owner._0024zFC()._0024COC(p1);
		int level = characterStargazingStepInfo.Level;
		int num = characterStargazingStepInfo.Level + 1;
		int num2 = m_owner._0024UHd()._0024IJC();
		_0024Urb(p1, num);
		_0024Yrb(num2, p1, num);
		m_env._0024HOd(new GameEventDefault(GameEventIdDefine.CharacterStargazingLevelUp, num2, p1, level, num));
		return true;
	}

	public bool _0024ULd(int p1)
	{
		CharacterStargazingStepInfo p2 = _0024Xrb(p1, p2: false);
		return _0024yrb(p2);
	}

	private void _0024Urb(int p1, int p2)
	{
		m_dc._0024qod(p1, p2);
		m_owner._0024zFC()._0024FOC(p1);
	}

	private void _0024vrb(int p1, int p2)
	{
		m_dc._0024Sod(p1, p2);
		m_owner._0024zFC()._0024gOC(p1, p2);
	}

	public bool _0024vLd(int p1, int p2, out int p3)
	{
		p3 = 0;
		if (m_owner._0024zFC()._0024COC(p1) == null)
		{
			p3 = 4401;
			return false;
		}
		if (p2 < -1)
		{
			p3 = 4400;
			return false;
		}
		int p4 = m_owner._0024UHd()._0024IJC();
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p4) == null)
		{
			p3 = 3200;
			return false;
		}
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(p1);
		if (p2 > configDataCharacterStargazingStepInfo.LevelNum)
		{
			p3 = 4402;
			return false;
		}
		_0024Urb(p1, p2);
		return true;
	}

	public ConfigDataCharacterStargazingLevelInfo _0024VLd(int p1, int p2)
	{
		return ConfigDataLoader.Instance.GetCharacterStargazingLevelInfo(p1, p2);
	}

	public int _0024wLd(int p1)
	{
		return _0024Xrb(p1, p2: false)?.Level ?? (-1);
	}

	public bool _0024WLd(out int p1)
	{
		p1 = 0;
		int num = m_actorCompBasic._0024IJC();
		if (ComponentConstDefine.Character.LeadingRole.Contains(num))
		{
			p1 = 4406;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterCollectRewardInfo(num) == null)
		{
			p1 = 4408;
			return false;
		}
		if (m_dc._0024Qod())
		{
			p1 = 4407;
			return false;
		}
		return true;
	}

	public void _0024xLd()
	{
		m_dc._0024rod(p1: true);
	}

	public int _0024XLd()
	{
		int num = 0;
		foreach (CharacterStargazingStepInfo item in m_dc._0024USC())
		{
			if (item.Level >= 0)
			{
				num += item.Level;
			}
		}
		return num;
	}

	public int _0024yLd()
	{
		int num = 0;
		foreach (CharacterStargazingStepInfo item in m_dc._0024USC())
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

	public bool _0024YLd(int p1, out int p2)
	{
		p2 = 0;
		ConfigDataCharacterStargazingLevelRewardInfo configDataCharacterStargazingLevelRewardInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingLevelRewardInfo(m_actorCompBasic._0024IJC());
		if (configDataCharacterStargazingLevelRewardInfo == null)
		{
			p2 = -33;
			return false;
		}
		if (configDataCharacterStargazingLevelRewardInfo.GetLevelRewardDropId(p1) <= 0)
		{
			p2 = -33;
			return false;
		}
		if (m_dc._0024Rod(p1))
		{
			p2 = 4410;
			return false;
		}
		if (_0024yLd() < p1)
		{
			p2 = 4412;
			return false;
		}
		return true;
	}

	public bool _0024zLd(int p1)
	{
		return m_dc._0024Rod(p1);
	}

	public void _0024ZLd(int p1)
	{
		m_dc._0024sod(p1);
	}

	public bool _0024amd(out int p1)
	{
		if (m_owner._0024rOd()._0024NLd() <= 0)
		{
			p1 = 4414;
			return false;
		}
		int p2 = m_actorCompBasic._0024IJC();
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(p2);
		if (configDataCharacterStargazingInfo == null)
		{
			p1 = 3101;
			return false;
		}
		foreach (int item in configDataCharacterStargazingInfo.StepKey)
		{
			ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(item);
			if (configDataCharacterStargazingStepInfo == null)
			{
				p1 = 3101;
				return false;
			}
			if (configDataCharacterStargazingStepInfo.NeedCheckForRecycle && !_0024ULd(item))
			{
				p1 = 4415;
				return false;
			}
		}
		p1 = 0;
		return true;
	}

	public bool _0024Amd(int p1, out int p2)
	{
		p2 = 0;
		CharacterStargazingStepInfo characterStargazingStepInfo = m_owner._0024zFC()._0024DOC(p1);
		if (characterStargazingStepInfo == null || characterStargazingStepInfo.Level < 0)
		{
			p2 = -33;
			return false;
		}
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(p1);
		if (characterStargazingStepInfo.Level >= configDataCharacterStargazingStepInfo.LevelNum)
		{
			p2 = 4413;
			return false;
		}
		return true;
	}

	public bool _0024bmd(int p1, bool p2 = false)
	{
		int p3 = m_owner._0024zFC()._0024DOC(p1).Level + 1;
		_0024vrb(p1, p3);
		m_env._0024HOd(new GameEventDefault(GameEventIdDefine.CharacterBigStarStargazingLevelUp));
		return true;
	}

	public void _0024Bmd(int p1)
	{
		m_dc._0024tod(p1);
		m_owner._0024zFC()._0024GOC(p1);
	}

	public bool _0024cmd(int p1, int p2, out int p3)
	{
		p3 = 0;
		if (m_owner._0024zFC()._0024DOC(p1) == null)
		{
			p3 = -33;
			return false;
		}
		if (p2 < -1)
		{
			p3 = -33;
			return false;
		}
		int p4 = m_owner._0024UHd()._0024IJC();
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p4) == null)
		{
			p3 = 3200;
			return false;
		}
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(p1);
		if (p2 > configDataCharacterStargazingStepInfo.LevelNum)
		{
			p3 = 4402;
			return false;
		}
		_0024vrb(p1, p2);
		return true;
	}

	public int _0024Cmd(int p1)
	{
		return _0024Xrb(p1, p2: true)?.Level ?? (-1);
	}

	public bool _0024dmd(int p1)
	{
		CharacterStargazingStepInfo p2 = _0024Xrb(p1, p2: true);
		return _0024yrb(p2);
	}

	public void _0024Dmd(ConfigDataShenlinjindanInfo p1)
	{
		ICommonActorCompStargazing commonActorCompStargazing = m_owner._0024zFC();
		List<CharacterStargazingStepInfo> list = commonActorCompStargazing._0024cOC().ToList();
		for (int i = 0; i < p1.StargazingStarLevel.Count && i < list.Count; i++)
		{
			int stepId = list.get_Item(i).StepId;
			while (list.get_Item(i).Level < p1.StargazingStarLevel.get_Item(i) && !_0024yrb(list.get_Item(i)))
			{
				if (_0024urb(stepId))
				{
					_0024esb("UseShenlinjindan, StargazingStepLevelUp success, stepId={0} level={1}", stepId, _0024wLd(stepId));
					continue;
				}
				_0024fsb("UseShenlinjindan, StargazingStepLevelUp failed, stepId={0} level={1}", stepId, _0024wLd(stepId));
				break;
			}
		}
		List<CharacterStargazingStepInfo> list2 = commonActorCompStargazing._0024dOC().ToList();
		for (int j = 0; j < p1.StargazingBigStarLevel.Count && j < list2.Count; j++)
		{
			int stepId2 = list2.get_Item(j).StepId;
			while (list2.get_Item(j).Level < p1.StargazingBigStarLevel.get_Item(j) && !_0024yrb(list2.get_Item(j)))
			{
				if (_0024bmd(stepId2))
				{
					_0024esb("UseShenlinjindan, BigStarStepLevelUp success, stepId={0} level={1}", stepId2, commonActorCompStargazing._0024DOC(stepId2).Level);
					continue;
				}
				_0024fsb("UseShenlinjindan, BigStarStepLevelUp failed, stepId={0} level={1}", stepId2, commonActorCompStargazing._0024DOC(stepId2).Level);
				break;
			}
		}
	}

	private void _0024Vrb()
	{
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(m_actorCompBasic._0024IJC());
		if (configDataCharacterStargazingInfo == null)
		{
			_0024Esb("TryUnlockStargazingStep null,id={0}", m_actorCompBasic._0024IJC());
			return;
		}
		ICommonActorCompStargazing commonActorCompStargazing = m_owner._0024zFC();
		foreach (int item in configDataCharacterStargazingInfo.StepKey)
		{
			CharacterStargazingStepInfo characterStargazingStepInfo = commonActorCompStargazing._0024COC(item);
			if (characterStargazingStepInfo == null)
			{
				_0024Urb(item, -1);
				characterStargazingStepInfo = commonActorCompStargazing._0024COC(item);
			}
			if (characterStargazingStepInfo != null && characterStargazingStepInfo.Level < 0)
			{
				ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(item);
				if (m_actorCompBasic._0024WgC() >= configDataCharacterStargazingStepInfo.CharacterLevel)
				{
					_0024xrb(characterStargazingStepInfo.StepId);
				}
			}
		}
	}

	private void _0024wrb()
	{
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(m_actorCompBasic._0024IJC());
		if (configDataCharacterStargazingInfo == null)
		{
			_0024Esb("TryUnlockBigStarStep null,id={0}", m_actorCompBasic._0024IJC());
			return;
		}
		ICommonActorCompStargazing commonActorCompStargazing = m_owner._0024zFC();
		foreach (int item in configDataCharacterStargazingInfo.StarStepKey)
		{
			CharacterStargazingStepInfo characterStargazingStepInfo = m_owner._0024zFC()._0024DOC(item);
			if (characterStargazingStepInfo == null)
			{
				_0024vrb(item, -1);
				characterStargazingStepInfo = commonActorCompStargazing._0024DOC(item);
			}
			if (characterStargazingStepInfo != null && characterStargazingStepInfo.Level < 0)
			{
				ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(item);
				if (m_actorCompBasic._0024WgC() >= configDataCharacterStargazingStepInfo.CharacterLevel)
				{
					_0024vrb(item, 0);
				}
			}
		}
		if (commonActorCompStargazing._0024EOC() != 0)
		{
			return;
		}
		foreach (int item2 in configDataCharacterStargazingInfo.StarStepKey)
		{
			if (commonActorCompStargazing._0024DOC(item2) != null)
			{
				_0024Bmd(item2);
				break;
			}
		}
	}

	private void _0024Wrb()
	{
		_0024Vrb();
		_0024wrb();
	}

	protected void _0024xrb(int p1)
	{
		int p2 = m_owner._0024UHd()._0024IJC();
		_0024Urb(p1, 0);
		_0024zrb(p2, p1);
	}

	private CharacterStargazingStepInfo _0024Xrb(int p1, bool p2)
	{
		ICommonActorCompStargazing commonActorCompStargazing = m_owner._0024zFC();
		if (p2)
		{
			return commonActorCompStargazing._0024DOC(p1);
		}
		return commonActorCompStargazing._0024COC(p1);
	}

	private bool _0024yrb(CharacterStargazingStepInfo p1)
	{
		return p1?._0024XGb() ?? false;
	}

	protected virtual void _0024emd(int p1, int p2)
	{
	}

	protected virtual void _0024Emd(int p1, int p2)
	{
	}

	private void _0024Yrb(int p1, int p2, int p3)
	{
		if (_0024ZzA != null)
		{
			_0024ZzA(p1, p2, p3);
		}
	}

	private void _0024zrb(int p1, int p2)
	{
		if (_0024aZA != null)
		{
			_0024aZA(p1, p2);
		}
	}
}
