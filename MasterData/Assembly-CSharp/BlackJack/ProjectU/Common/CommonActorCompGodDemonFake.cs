using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompGodDemonFake : ICommonActorCompGodDemon, ICommonActorComp, ICommonActorGodDemon
{
	public bool _0024BoC()
	{
		return true;
	}

	public bool _0024coC()
	{
		return true;
	}

	public bool _0024QjC()
	{
		return false;
	}

	public CharInstanceGodDemonRefInfo _0024fpC()
	{
		return null;
	}

	public ConfigDataCharacterBaseGodDemonInfo _0024rjC()
	{
		return null;
	}

	public bool _0024RjC(bool p1, int p2, out int p3)
	{
		p3 = 15151;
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
		return new Dictionary<ActorSign, int>(EqualityComparer.s_actorSignComparer);
	}

	public bool _0024tjC(bool p1, out ActorSign p2)
	{
		p2 = ActorSign.ActorSign_Fire;
		return false;
	}

	public int _0024TjC(bool p1, List<int> p2 = null)
	{
		return 0;
	}

	public bool _0024gpC(bool p1, List<int> p2, out int p3)
	{
		p3 = 0;
		return false;
	}

	public int _0024ujC(bool p1, List<int> p2, ActorSign p3)
	{
		return 0;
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
	}
}
