using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompGodDemonFake : ICommonActorCompGodDemon, ICommonActorComp, ICommonActorGodDemon
{
	public bool _0024dnC()
	{
		return true;
	}

	public bool _0024DnC()
	{
		return true;
	}

	public bool _0024UiC()
	{
		return false;
	}

	public CharInstanceGodDemonRefInfo _0024GoC()
	{
		return null;
	}

	public ConfigDataCharacterBaseGodDemonInfo _0024viC()
	{
		return null;
	}

	public bool _0024ViC(bool _1, int _1, out int _1)
	{
		_1 = 15151;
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
		return new Dictionary<ActorSign, int>(EqualityComparer.s_actorSignComparer);
	}

	public bool _0024xiC(bool _1, out ActorSign _1)
	{
		_1 = ActorSign.ActorSign_Fire;
		return false;
	}

	public int _0024XiC(bool _1, List<int> _1 = null)
	{
		return 0;
	}

	public bool _0024HoC(bool _1, List<int> _1, out int _1)
	{
		_1 = 0;
		return false;
	}

	public int _0024yiC(bool _1, List<int> _1, ActorSign _1)
	{
		return 0;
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
	}
}
