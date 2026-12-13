using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompBasicFake : CommonActorCompBase, ICommonActorCompBasic, ICommonActorComp, ICommonActorBasic
{
	private readonly ConfigDataCharacterInfo _0024Xj;

	public CommonActorCompBasicFake(ICommonActorCompOwner _1, int _1)
		: base(_1)
	{
		_0024Xj = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
	}

	public int _0024MIC()
	{
		return _0024Xj.ID;
	}

	public int _0024bFC()
	{
		return 1;
	}

	public int _0024BFC()
	{
		return 0;
	}

	public ActorSign _0024cFC()
	{
		return _0024Xj.ActorSign;
	}

	public EthnicType _0024CFC()
	{
		return _0024Xj.Ethnic;
	}

	public List<CliqueType> _0024dFC()
	{
		return _0024Xj.Clique;
	}

	public ActorGender _0024DFC()
	{
		return _0024Xj.Gender;
	}

	public CareerType _0024eFC()
	{
		return _0024Xj.Career;
	}

	public Rarity _0024EFC()
	{
		return _0024Xj.GetRarity(_0024BFC());
	}

	public Rarity _0024nIC()
	{
		return _0024Xj.Rarity;
	}

	public int _0024NIC()
	{
		return _0024Xj.CharacterShowId;
	}

	public int _0024oIC()
	{
		return 0;
	}

	public int _0024OIC()
	{
		return 0;
	}

	public int _0024pIC()
	{
		return 0;
	}

	public int _0024vMC()
	{
		return 0;
	}

	public void _0024VMC()
	{
	}

	public void _0024wMC(int _1)
	{
	}

	public void _0024WMC()
	{
	}

	public void _0024XMC(Action _1)
	{
	}

	public void _0024yMC(Action _1)
	{
	}

	public void _0024YMC(Action _1)
	{
	}

	public ConfigDataCharacterBaseInfo _0024zMC()
	{
		return null;
	}

	public ConfigDataCharacterInfo _0024ZMC()
	{
		return _0024Xj;
	}

	private void _0024mnC(ActorSign? _1)
	{
	}

	void ICommonActorCompBasic._0024anC(ActorSign? _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mnC
		this._0024mnC(_1);
	}

	private void _0024MnC(CareerType? _1)
	{
	}

	void ICommonActorCompBasic._0024AnC(CareerType? _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MnC
		this._0024MnC(_1);
	}

	private void _0024nnC(List<int> _1)
	{
	}

	void ICommonActorCompBasic._0024bnC(List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nnC
		this._0024nnC(_1);
	}

	private void _0024NnC(int? _1)
	{
	}

	void ICommonActorCompBasic._0024BnC(int? _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NnC
		this._0024NnC(_1);
	}

	private void _0024onC(int _1)
	{
	}

	void ICommonActorCompBasic._0024cnC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $onC
		this._0024onC(_1);
	}

	private void _0024OnC(int _1)
	{
	}

	void ICommonActorCompBasic._0024CnC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OnC
		this._0024OnC(_1);
	}

	public void _0024xMC(Action _1)
	{
	}
}
