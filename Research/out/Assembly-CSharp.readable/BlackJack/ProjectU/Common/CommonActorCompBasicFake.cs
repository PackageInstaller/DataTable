using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompBasicFake : CommonActorCompBase, ICommonActorCompBasic, ICommonActorComp, ICommonActorBasic
{
	private readonly ConfigDataCharacterInfo _0024yj;

	public CommonActorCompBasicFake(ICommonActorCompOwner p1, int p2)
		: base(p1)
	{
		_0024yj = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2);
	}

	public int _0024IJC()
	{
		return _0024yj.ID;
	}

	public int _0024WgC()
	{
		return 1;
	}

	public int _0024xgC()
	{
		return 0;
	}

	public ActorSign _0024XgC()
	{
		return _0024yj.ActorSign;
	}

	public EthnicType _0024ygC()
	{
		return _0024yj.Ethnic;
	}

	public List<CliqueType> _0024YgC()
	{
		return _0024yj.Clique;
	}

	public ActorGender _0024zgC()
	{
		return _0024yj.Gender;
	}

	public CareerType _0024ZgC()
	{
		return _0024yj.Career;
	}

	public Rarity _0024aGC()
	{
		return _0024yj.GetRarity(_0024xgC());
	}

	public Rarity _0024jJC()
	{
		return _0024yj.Rarity;
	}

	public int _0024JJC()
	{
		return _0024yj.CharacterShowId;
	}

	public int _0024kJC()
	{
		return 0;
	}

	public int _0024KJC()
	{
		return 0;
	}

	public int _0024lJC()
	{
		return 0;
	}

	public int _0024TNC()
	{
		return 0;
	}

	public void _0024uNC()
	{
	}

	public void _0024UNC(int p1)
	{
	}

	public void _0024vNC()
	{
	}

	public void _0024wNC(Action p1)
	{
	}

	public void _0024WNC(Action p1)
	{
	}

	public void _0024xNC(Action p1)
	{
	}

	public ConfigDataCharacterBaseInfo _0024XNC()
	{
		return null;
	}

	public ConfigDataCharacterInfo _0024yNC()
	{
		return _0024yj;
	}

	private void _0024KoC(ActorSign? p1)
	{
	}

	void ICommonActorCompBasic._0024YNC(ActorSign? p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KoC
		this._0024KoC(p1);
	}

	private void _0024loC(CareerType? p1)
	{
	}

	void ICommonActorCompBasic._0024zNC(CareerType? p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $loC
		this._0024loC(p1);
	}

	private void _0024LoC(List<int> p1)
	{
	}

	void ICommonActorCompBasic._0024ZNC(List<int> p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LoC
		this._0024LoC(p1);
	}

	private void _0024moC(int? p1)
	{
	}

	void ICommonActorCompBasic._0024aoC(int? p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $moC
		this._0024moC(p1);
	}

	private void _0024MoC(int p1)
	{
	}

	void ICommonActorCompBasic._0024AoC(int p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MoC
		this._0024MoC(p1);
	}

	private void _0024noC(int p1)
	{
	}

	void ICommonActorCompBasic._0024boC(int p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $noC
		this._0024noC(p1);
	}

	public void _0024VNC(Action p1)
	{
	}
}
