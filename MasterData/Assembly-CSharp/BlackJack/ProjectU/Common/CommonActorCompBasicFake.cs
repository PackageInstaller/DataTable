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

	public int _0024QeC()
	{
		return _0024Xj.ID;
	}

	public int _0024fbC()
	{
		return 1;
	}

	public int _0024FbC()
	{
		return 0;
	}

	public ActorSign _0024gbC()
	{
		return _0024Xj.ActorSign;
	}

	public EthnicType _0024GbC()
	{
		return _0024Xj.Ethnic;
	}

	public List<CliqueType> _0024hbC()
	{
		return _0024Xj.Clique;
	}

	public ActorGender _0024HbC()
	{
		return _0024Xj.Gender;
	}

	public CareerType _0024ibC()
	{
		return _0024Xj.Career;
	}

	public Rarity _0024IbC()
	{
		return _0024Xj.GetRarity(_0024FbC());
	}

	public Rarity _0024reC()
	{
		return _0024Xj.Rarity;
	}

	public int _0024ReC()
	{
		return _0024Xj.CharacterShowId;
	}

	public int _0024seC()
	{
		return 0;
	}

	public int _0024SeC()
	{
		return 0;
	}

	public int _0024teC()
	{
		return 0;
	}

	public int _0024YiC()
	{
		return 0;
	}

	public void _0024ziC()
	{
	}

	public void _0024ZiC(int _1)
	{
	}

	public void _0024aIC()
	{
	}

	public void _0024bIC(Action _1)
	{
	}

	public void _0024BIC(Action _1)
	{
	}

	public void _0024cIC(Action _1)
	{
	}

	public ConfigDataCharacterBaseInfo _0024CIC()
	{
		return null;
	}

	public ConfigDataCharacterInfo _0024dIC()
	{
		return _0024Xj;
	}

	private void _0024PIC(ActorSign? _1)
	{
	}

	void ICommonActorCompBasic._0024DIC(ActorSign? _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PIC
		this._0024PIC(_1);
	}

	private void _0024qIC(CareerType? _1)
	{
	}

	void ICommonActorCompBasic._0024eIC(CareerType? _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qIC
		this._0024qIC(_1);
	}

	private void _0024QIC(List<int> _1)
	{
	}

	void ICommonActorCompBasic._0024EIC(List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QIC
		this._0024QIC(_1);
	}

	private void _0024rIC(int? _1)
	{
	}

	void ICommonActorCompBasic._0024fIC(int? _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rIC
		this._0024rIC(_1);
	}

	private void _0024RIC(int _1)
	{
	}

	void ICommonActorCompBasic._0024FIC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RIC
		this._0024RIC(_1);
	}

	private void _0024sIC(int _1)
	{
	}

	void ICommonActorCompBasic._0024gIC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sIC
		this._0024sIC(_1);
	}

	public void _0024AIC(Action _1)
	{
	}
}
