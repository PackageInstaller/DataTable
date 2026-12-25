using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorCompWeaponPropertiesProvider : ActorCompPropertiesProvider
{
	private readonly ConfigDataCharacterWeaponInfo _0024Zk;

	private int _0024aK;

	private readonly CharacterWeaponEnhancePropertiesProvider _0024AK;

	private readonly CharacterWeaponSoulPropertiesProvider _0024bK;

	private readonly CharacterWeaponGradePropertiesProvider _0024BK;

	public ActorCompWeaponPropertiesProvider(ICommonActorCompOwner p1, int p2, int p3, int p4, IEnumerable<SoulItemInfo> p5)
		: base(p1)
	{
		_0024Zk = ConfigDataLoader.Instance.GetConfigDataCharacterWeaponInfo(p2);
		if (_0024Zk != null)
		{
			_0024AK = new CharacterWeaponEnhancePropertiesProvider();
			_0024AK._0024pBb(p3);
			_0024QV(_0024AK);
			if (_0024Zk.GradeInfos.Count > p4)
			{
				_0024BK = new CharacterWeaponGradePropertiesProvider();
				_0024BK._0024NBb(_0024Zk.GradeInfos.get_Item(p4));
				_0024QV(_0024BK);
			}
			_0024bK = new CharacterWeaponSoulPropertiesProvider();
			_0024bK._0024QBb(p5);
			_0024QV(_0024bK);
		}
	}

	public void _0024wV(int p1)
	{
		_0024AK._0024PBb(p1);
		_0024aK = p1;
	}

	public void _0024WV(int p1)
	{
		if (_0024Zk.GradeInfos.Count > p1)
		{
			_0024BK._0024oBb(_0024Zk.GradeInfos.get_Item(p1));
		}
		else
		{
			DebugUtility._0024WDb("武器品阶大于最大品阶 weaponId:" + _0024Zk.ID + " grade:" + p1);
		}
	}

	public void _0024xV(IEnumerable<SoulItemInfo> p1)
	{
		_0024bK._0024sBb(p1);
	}

	public void _0024XV(IEnumerable<SoulItemInfo> p1)
	{
		_0024bK._0024SBb(p1);
	}

	public void _0024yV(IEnumerable<SoulItemInfo> p1)
	{
		_0024bK._0024tBb(p1);
	}

	public void _0024YV(IEnumerable<SoulItemInfo> p1)
	{
		_0024bK._0024TBb(p1);
	}
}
