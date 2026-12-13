using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompGodDemonNpc : CommonActorCompBase, ICommonActorCompGodDemon, ICommonActorComp, ICommonActorGodDemon
{
	private class OverrideNPCGodDemonLinkSlotInfo
	{
		[CompilerGenerated]
		private ActorSign? _0024vJ;

		[CompilerGenerated]
		private int? _0024VJ;

		[CompilerGenerated]
		private ActorSign? _0024wJ;

		[CompilerGenerated]
		private int? _0024WJ;

		public ActorSign? AttackSign
		{
			[CompilerGenerated]
			get
			{
				return _0024vJ;
			}
			[CompilerGenerated]
			set
			{
				_0024vJ = value;
			}
		}

		public int? AttackLinkCount
		{
			[CompilerGenerated]
			get
			{
				return _0024VJ;
			}
			[CompilerGenerated]
			set
			{
				_0024VJ = value;
			}
		}

		public ActorSign? DefendSign
		{
			[CompilerGenerated]
			get
			{
				return _0024wJ;
			}
			[CompilerGenerated]
			set
			{
				_0024wJ = value;
			}
		}

		public int? DefendLinkCount
		{
			[CompilerGenerated]
			get
			{
				return _0024WJ;
			}
			[CompilerGenerated]
			set
			{
				_0024WJ = value;
			}
		}
	}

	private ICommonActorCompBasic _0024tJ;

	[CompilerGenerated]
	private ConfigDataCharacterBaseGodDemonInfo _0024TJ;

	[CompilerGenerated]
	private ConfigDataNPCCharacterGodDemonLinkSlotInfo _0024uJ;

	[CompilerGenerated]
	private OverrideNPCGodDemonLinkSlotInfo _0024UJ;

	private ConfigDataCharacterBaseGodDemonInfo _0024a
	{
		[CompilerGenerated]
		get
		{
			return _0024TJ;
		}
		[CompilerGenerated]
		set
		{
			_0024TJ = value;
		}
	}

	private ConfigDataNPCCharacterGodDemonLinkSlotInfo _0024A
	{
		[CompilerGenerated]
		get
		{
			return _0024uJ;
		}
		[CompilerGenerated]
		set
		{
			_0024uJ = value;
		}
	}

	private OverrideNPCGodDemonLinkSlotInfo _0024b
	{
		[CompilerGenerated]
		get
		{
			return _0024UJ;
		}
		[CompilerGenerated]
		set
		{
			_0024UJ = value;
		}
	}

	public CommonActorCompGodDemonNpc(ICommonActorCompOwner _1)
		: base(_1)
	{
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024tJ = m_owner._0024SGd();
		_0024A = ConfigDataLoader.Instance.GetConfigDataNPCCharacterGodDemonLinkSlotInfo(_0024tJ._0024ZMC().GodDemonSlotInfoID);
		return true;
	}

	public bool _0024UiC()
	{
		ActorSign actorSign = _0024tJ._0024cFC();
		if (actorSign != ActorSign.ActorSign_God)
		{
			return actorSign == ActorSign.ActorSign_Demon;
		}
		return true;
	}

	public CharInstanceGodDemonRefInfo _0024GoC()
	{
		return null;
	}

	public ConfigDataCharacterBaseGodDemonInfo _0024viC()
	{
		if (!_0024UiC())
		{
			return null;
		}
		if (_0024a == null)
		{
			_0024a = ConfigDataLoader.Instance.GetConfigDataCharacterBaseGodDemonInfo((int)_0024tJ._0024cFC());
		}
		return _0024a;
	}

	public bool _0024ViC(bool _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024UiC() || !_0024tv())
		{
			_1 = 15151;
			return false;
		}
		int num = _0024Sv(_1);
		if (_1 > 0 && _1 <= num)
		{
			return true;
		}
		_1 = 15152;
		return false;
	}

	public int _0024wiC(bool _1, int _1)
	{
		return 0;
	}

	public int _0024WiC(bool _1, int _1)
	{
		return 0;
	}

	public Dictionary<ActorSign, int> _0024hoC(bool _1, List<int> _1)
	{
		Dictionary<ActorSign, int> dictionary = new Dictionary<ActorSign, int>(EqualityComparer.s_actorSignComparer);
		if (!_0024UiC() || !_0024tv())
		{
			return dictionary;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024viC();
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return dictionary;
		}
		ActorSign actorSign = _0024sv(_1);
		if (actorSign == ActorSign.ActorSign_None)
		{
			return dictionary;
		}
		int num = _0024Sv(_1);
		RepeatedField<int> repeatedField = configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds;
		if (_1)
		{
			repeatedField = configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds;
		}
		foreach (int item in repeatedField)
		{
			if (num-- <= 0)
			{
				break;
			}
			ConfigDataGodDemonLinkSlotRatioInfo ratioByParam = ConfigDataLoader.Instance.GetConfigDataCharGodDemonLinkSlotInfo(item).GetRatioByParam(Rarity.Rarity_SSR, 6);
			if (ratioByParam != null)
			{
				int value = 0;
				dictionary.TryGetValue(actorSign, out value);
				value += ratioByParam.Ratio;
				dictionary.set_Item(actorSign, value);
			}
		}
		return dictionary;
	}

	public bool _0024xiC(bool _1, out ActorSign _1)
	{
		_1 = ActorSign.ActorSign_Fire;
		if (!_0024UiC() || !_0024tv())
		{
			return false;
		}
		_1 = _0024sv(_1);
		if (_1 != ActorSign.ActorSign_None)
		{
			return _1 != ActorSign.ActorSign_Unknow;
		}
		return false;
	}

	public int _0024XiC(bool _1, List<int> _1 = null)
	{
		if (!_0024UiC() || !_0024tv())
		{
			return 0;
		}
		return _0024Sv(_1);
	}

	public bool _0024HoC(bool _1, List<int> _1, out int _1)
	{
		_1 = 0;
		if (!_0024UiC() || !_0024tv())
		{
			return false;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024viC();
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return false;
		}
		List<int> list = configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds;
		if (_1)
		{
			list = configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds;
		}
		if (_0024Sv(_1) < list.Count)
		{
			return false;
		}
		ActorSign actorSign = _0024sv(_1);
		if (actorSign == ActorSign.ActorSign_None)
		{
			return false;
		}
		List<LinkExtInfo> list2 = configDataCharacterBaseGodDemonInfo.DefendLinkExtRatioes;
		if (_1)
		{
			list2 = configDataCharacterBaseGodDemonInfo.AttackLinkExtRatioes;
		}
		if (list2 == null)
		{
			return false;
		}
		foreach (LinkExtInfo item in list2)
		{
			if (item.Sign == actorSign)
			{
				_1 = item.Ratio;
				return true;
			}
		}
		return false;
	}

	public int _0024yiC(bool _1, List<int> _1, ActorSign _1)
	{
		if (!_0024UiC() || !_0024tv())
		{
			return 0;
		}
		if (!_0024xiC(_1, out var _2))
		{
			return 0;
		}
		if (ActorSignMultHelper.GetActorSignRestraint(_2, _1) <= 0)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<ActorSign, int> item in _0024hoC(_1, _1))
		{
			num += item.Value;
		}
		if (num > 0 && _0024HoC(_1, _1, out var _3))
		{
			num += _3;
		}
		return num;
	}

	public bool _0024aIC(bool _1, int _1, int _1, int _1, out int _1)
	{
		_1 = 15151;
		return false;
	}

	public int _0024AIC(bool _1, int _1, int _1, int _1)
	{
		return 0;
	}

	public void _0024bIC(int _1)
	{
	}

	public IEnumerable<int> _0024BIC()
	{
		yield break;
	}

	public int _0024cIC(int _1, int _1, out int _1)
	{
		_1 = 15151;
		return 0;
	}

	public List<int> _0024YiC(bool _1)
	{
		return new List<int>();
	}

	public List<int> _0024ziC(bool _1)
	{
		return new List<int>();
	}

	public void _0024ZiC(bool _1, ActorSign? _1, int? _1)
	{
		if (_0024b == null)
		{
			_0024b = new OverrideNPCGodDemonLinkSlotInfo();
		}
		if (_1)
		{
			_0024b.AttackSign = _1;
			_0024b.AttackLinkCount = _1;
		}
		else
		{
			_0024b.DefendSign = _1;
			_0024b.DefendLinkCount = _1;
		}
	}

	private ActorSign _0024sv(bool _1)
	{
		if (_1)
		{
			if (_0024b != null && _0024b.AttackSign.HasValue)
			{
				return _0024b.AttackSign.Value;
			}
			if (_0024A != null)
			{
				return _0024A.AttackSign;
			}
		}
		else
		{
			if (_0024b != null && _0024b.DefendSign.HasValue)
			{
				return _0024b.DefendSign.Value;
			}
			if (_0024A != null)
			{
				return _0024A.DefendSign;
			}
		}
		return ActorSign.ActorSign_None;
	}

	private int _0024Sv(bool _1)
	{
		if (_1)
		{
			if (_0024b != null && _0024b.AttackLinkCount.HasValue)
			{
				return _0024b.AttackLinkCount.Value;
			}
			if (_0024A != null)
			{
				return _0024A.AttackLinkCount;
			}
		}
		else
		{
			if (_0024b != null && _0024b.DefendLinkCount.HasValue)
			{
				return _0024b.DefendLinkCount.Value;
			}
			if (_0024A != null)
			{
				return _0024A.DefendLinkCount;
			}
		}
		return 0;
	}

	private bool _0024tv()
	{
		if (_0024A == null)
		{
			return _0024b != null;
		}
		return true;
	}
}
