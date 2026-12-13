using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorCompWeaponPropertiesProvider : ActorCompPropertiesProvider
{
	private readonly ConfigDataCharacterWeaponInfo _0024zk;

	private int _0024Zk;

	private readonly CharacterWeaponEnhancePropertiesProvider _0024aK;

	private readonly CharacterWeaponSoulPropertiesProvider _0024AK;

	private readonly CharacterWeaponGradePropertiesProvider _0024bK;

	public ActorCompWeaponPropertiesProvider(ICommonActorCompOwner _1, int _1, int _1, int _1, IEnumerable<SoulItemInfo> _1)
		: base(_1)
	{
		_0024zk = ConfigDataLoader.Instance.GetConfigDataCharacterWeaponInfo(_1);
		if (_0024zk != null)
		{
			_0024aK = new CharacterWeaponEnhancePropertiesProvider();
			_0024aK._0024Ibb(_1);
			_0024PV(_0024aK);
			if (_0024zk.GradeInfos.Count > _1)
			{
				_0024bK = new CharacterWeaponGradePropertiesProvider();
				_0024bK._0024hbb(_0024zk.GradeInfos.get_Item(_1));
				_0024PV(_0024bK);
			}
			_0024AK = new CharacterWeaponSoulPropertiesProvider();
			_0024AK._0024kbb(_1);
			_0024PV(_0024AK);
		}
	}

	public void _0024vV(int _1)
	{
		_0024aK._0024jbb(_1);
		_0024Zk = _1;
	}

	public void _0024VV(int _1)
	{
		if (_0024zk.GradeInfos.Count > _1)
		{
			_0024bK._0024Hbb(_0024zk.GradeInfos.get_Item(_1));
		}
		else
		{
			DebugUtility._0024Pdb("武器品阶大于最大品阶 weaponId:" + _0024zk.ID + " grade:" + _1);
		}
	}

	public void _0024wV(IEnumerable<SoulItemInfo> _1)
	{
		_0024AK._0024Lbb(_1);
	}

	public void _0024WV(IEnumerable<SoulItemInfo> _1)
	{
		_0024AK._0024mbb(_1);
	}

	public void _0024xV(IEnumerable<SoulItemInfo> _1)
	{
		_0024AK._0024Mbb(_1);
	}

	public void _0024XV(IEnumerable<SoulItemInfo> _1)
	{
		_0024AK._0024nbb(_1);
	}
}
