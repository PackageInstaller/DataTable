using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompGodDemonFake : ICommonActorCompGodDemon, ICommonActorComp, ICommonActorGodDemon
{
	public bool _0024GIC()
	{
		return true;
	}

	public bool _0024hIC()
	{
		return true;
	}

	public bool _0024zDC()
	{
		return false;
	}

	public CharInstanceGodDemonRefInfo _0024kJC()
	{
		return null;
	}

	public ConfigDataCharacterBaseGodDemonInfo _0024ZDC()
	{
		return null;
	}

	public bool _0024aeC(bool _1, int _1, out int _1)
	{
		_1 = 15151;
		return false;
	}

	public int _0024AeC(bool _1, int _1)
	{
		return 0;
	}

	public int _0024beC(bool _1, int _1)
	{
		return 0;
	}

	public Dictionary<ActorSign, int> _0024KJC(bool _1, List<int> _1)
	{
		return new Dictionary<ActorSign, int>(EqualityComparer.s_actorSignComparer);
	}

	public bool _0024BeC(bool _1, out ActorSign _1)
	{
		_1 = ActorSign.ActorSign_Fire;
		return false;
	}

	public int _0024ceC(bool _1, List<int> _1 = null)
	{
		return 0;
	}

	public bool _0024lJC(bool _1, List<int> _1, out int _1)
	{
		_1 = 0;
		return false;
	}

	public int _0024CeC(bool _1, List<int> _1, ActorSign _1)
	{
		return 0;
	}

	public bool _0024EeC(bool _1, int _1, int _1, int _1, out int _1)
	{
		_1 = 15151;
		return false;
	}

	public int _0024feC(bool _1, int _1, int _1, int _1)
	{
		return 0;
	}

	public void _0024FeC(int _1)
	{
	}

	public IEnumerable<int> _0024geC()
	{
		yield break;
	}

	public int _0024GeC(int _1, int _1, out int _1)
	{
		_1 = 15151;
		return 0;
	}

	public List<int> _0024deC(bool _1)
	{
		return new List<int>();
	}

	public List<int> _0024DeC(bool _1)
	{
		return new List<int>();
	}

	public void _0024eeC(bool _1, ActorSign? _1, int? _1)
	{
	}
}
