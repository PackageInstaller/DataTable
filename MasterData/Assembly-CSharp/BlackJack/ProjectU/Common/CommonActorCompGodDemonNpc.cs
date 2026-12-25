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
		private ActorSign? _0024VJ;

		[CompilerGenerated]
		private int? _0024wJ;

		[CompilerGenerated]
		private ActorSign? _0024WJ;

		[CompilerGenerated]
		private int? _0024xJ;

		[CompilerGenerated]
		private Dictionary<ActorSign, int> _0024jnb;

		[CompilerGenerated]
		private Dictionary<ActorSign, int> _0024Jnb;

		[CompilerGenerated]
		private int? _0024knb;

		[CompilerGenerated]
		private int? _0024Knb;

		public ActorSign? AttackSign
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

		public int? AttackLinkCount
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

		public ActorSign? DefendSign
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

		public int? DefendLinkCount
		{
			[CompilerGenerated]
			get
			{
				return _0024xJ;
			}
			[CompilerGenerated]
			set
			{
				_0024xJ = value;
			}
		}

		public Dictionary<ActorSign, int> AttackRatios
		{
			[CompilerGenerated]
			get
			{
				return _0024jnb;
			}
			[CompilerGenerated]
			set
			{
				_0024jnb = value;
			}
		}

		public Dictionary<ActorSign, int> DefendRatios
		{
			[CompilerGenerated]
			get
			{
				return _0024Jnb;
			}
			[CompilerGenerated]
			set
			{
				_0024Jnb = value;
			}
		}

		public int? AttackExtraRatio
		{
			[CompilerGenerated]
			get
			{
				return _0024knb;
			}
			[CompilerGenerated]
			set
			{
				_0024knb = value;
			}
		}

		public int? DefendExtraRatio
		{
			[CompilerGenerated]
			get
			{
				return _0024Knb;
			}
			[CompilerGenerated]
			set
			{
				_0024Knb = value;
			}
		}
	}

	private ICommonActorCompBasic _0024TJ;

	[CompilerGenerated]
	private ConfigDataCharacterBaseGodDemonInfo _0024uJ;

	[CompilerGenerated]
	private ConfigDataNPCCharacterGodDemonLinkSlotInfo _0024UJ;

	[CompilerGenerated]
	private OverrideNPCGodDemonLinkSlotInfo _0024vJ;

	private ConfigDataCharacterBaseGodDemonInfo _0024a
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

	private ConfigDataNPCCharacterGodDemonLinkSlotInfo _0024A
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

	private OverrideNPCGodDemonLinkSlotInfo _0024b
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

	public CommonActorCompGodDemonNpc(ICommonActorCompOwner p1)
		: base(p1)
	{
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024TJ = m_owner._0024UHd();
		_0024A = ConfigDataLoader.Instance.GetConfigDataNPCCharacterGodDemonLinkSlotInfo(_0024TJ._0024yNC().GodDemonSlotInfoID);
		return true;
	}

	public bool _0024QjC()
	{
		ActorSign actorSign = _0024TJ._0024XgC();
		if (actorSign != ActorSign.ActorSign_God)
		{
			return actorSign == ActorSign.ActorSign_Demon;
		}
		return true;
	}

	public CharInstanceGodDemonRefInfo _0024fpC()
	{
		return null;
	}

	public ConfigDataCharacterBaseGodDemonInfo _0024rjC()
	{
		if (!_0024QjC())
		{
			return null;
		}
		if (_0024a == null)
		{
			_0024a = ConfigDataLoader.Instance.GetConfigDataCharacterBaseGodDemonInfo((int)_0024TJ._0024XgC());
		}
		return _0024a;
	}

	public bool _0024RjC(bool p1, int p2, out int p3)
	{
		p3 = 0;
		if (!_0024QjC() || !_0024Uv())
		{
			p3 = 15151;
			return false;
		}
		int num = _0024uv(p1);
		if (p2 > 0 && p2 <= num)
		{
			return true;
		}
		p3 = 15152;
		return false;
	}

	public int _0024sjC(bool p1, int p2)
	{
		return 0;
	}

	public int _0024SjC(bool p1, int p2)
	{
		return 0;
	}

	public Dictionary<ActorSign, int> _0024FpC(bool p1, List<int> p2)
	{
		Dictionary<ActorSign, int> dictionary = new Dictionary<ActorSign, int>(EqualityComparer.s_actorSignComparer);
		if (!_0024QjC() || !_0024Uv())
		{
			return dictionary;
		}
		Dictionary<ActorSign, int> dictionary2 = _0024egA(p1);
		if (dictionary2 != null)
		{
			return new Dictionary<ActorSign, int>(dictionary2, EqualityComparer.s_actorSignComparer);
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024rjC();
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return dictionary;
		}
		ActorSign actorSign = _0024Tv(p1);
		if (actorSign == ActorSign.ActorSign_None)
		{
			return dictionary;
		}
		int num = _0024uv(p1);
		RepeatedField<int> repeatedField = configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds;
		if (p1)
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

	public bool _0024tjC(bool p1, out ActorSign p2)
	{
		p2 = ActorSign.ActorSign_Fire;
		if (!_0024QjC() || !_0024Uv())
		{
			return false;
		}
		p2 = _0024Tv(p1);
		if (p2 != ActorSign.ActorSign_None)
		{
			return p2 != ActorSign.ActorSign_Unknow;
		}
		return false;
	}

	public int _0024TjC(bool p1, List<int> p2 = null)
	{
		if (!_0024QjC() || !_0024Uv())
		{
			return 0;
		}
		return _0024uv(p1);
	}

	public bool _0024gpC(bool p1, List<int> p2, out int p3)
	{
		p3 = 0;
		if (!_0024QjC() || !_0024Uv())
		{
			return false;
		}
		if (_0024egA(p1) != null)
		{
			int? num = (p1 ? _0024b.AttackExtraRatio : _0024b.DefendExtraRatio);
			p3 = num.GetValueOrDefault();
			return num.HasValue;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024rjC();
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return false;
		}
		List<int> list = configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds;
		if (p1)
		{
			list = configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds;
		}
		if (_0024uv(p1) < list.Count)
		{
			return false;
		}
		ActorSign actorSign = _0024Tv(p1);
		if (actorSign == ActorSign.ActorSign_None)
		{
			return false;
		}
		List<LinkExtInfo> list2 = configDataCharacterBaseGodDemonInfo.DefendLinkExtRatioes;
		if (p1)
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
				p3 = item.Ratio;
				return true;
			}
		}
		return false;
	}

	public int _0024ujC(bool p1, List<int> p2, ActorSign p3)
	{
		if (!_0024QjC() || !_0024Uv())
		{
			return 0;
		}
		if (!_0024tjC(p1, out var p4))
		{
			return 0;
		}
		if (ActorSignMultHelper.GetActorSignRestraint(p4, p3) <= 0)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<ActorSign, int> item in _0024FpC(p1, p2))
		{
			num += item.Value;
		}
		if (num > 0 && _0024gpC(p1, p2, out var p5))
		{
			num += p5;
		}
		return num;
	}

	public bool _0024wjC(bool p1, int p2, int p3, int p4, out int p5)
	{
		p5 = 15151;
		return false;
	}

	public int _0024WjC(bool p1, int p2, int p3, int p4)
	{
		return 0;
	}

	public void _0024xjC(int p1)
	{
	}

	public IEnumerable<int> _0024XjC()
	{
		yield break;
	}

	public int _0024yjC(int p1, int p2, out int p3)
	{
		p3 = 15151;
		return 0;
	}

	public List<int> _0024UjC(bool p1)
	{
		return new List<int>();
	}

	public List<int> _0024vjC(bool p1)
	{
		return new List<int>();
	}

	public void _0024CIe(bool p1, ActorSign? p2, int? p3, Dictionary<ActorSign, int> p4 = null, int? p5 = null)
	{
		if (_0024b == null)
		{
			_0024b = new OverrideNPCGodDemonLinkSlotInfo();
		}
		Dictionary<ActorSign, int> dictionary = ((p4 == null) ? null : new Dictionary<ActorSign, int>(p4, EqualityComparer.s_actorSignComparer));
		if (p1)
		{
			_0024b.AttackSign = p2;
			_0024b.AttackLinkCount = p3;
			_0024b.AttackRatios = dictionary;
			_0024b.AttackExtraRatio = p5;
		}
		else
		{
			_0024b.DefendSign = p2;
			_0024b.DefendLinkCount = p3;
			_0024b.DefendRatios = dictionary;
			_0024b.DefendExtraRatio = p5;
		}
	}

	private Dictionary<ActorSign, int> _0024egA(bool p1)
	{
		if (_0024b == null)
		{
			return null;
		}
		if (!p1)
		{
			return _0024b.DefendRatios;
		}
		return _0024b.AttackRatios;
	}

	private ActorSign _0024Tv(bool p1)
	{
		if (p1)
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

	private int _0024uv(bool p1)
	{
		if (p1)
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

	private bool _0024Uv()
	{
		if (_0024A == null)
		{
			return _0024b != null;
		}
		return true;
	}
}
