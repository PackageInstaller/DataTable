using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Framework.Managers;

public class ForbidInAirShip : ForbidTagManager.IForbidTagUnit
{
	private ForbidTagManager.EForbidType m_ForbidType = ForbidTagManager.EForbidType.AirShip;

	public ForbidTagManager.EForbidType ForbidType
	{
		get
		{
			return m_ForbidType;
		}
		set
		{
			m_ForbidType = value;
		}
	}

	public bool CheckForbid(ForbidTagManager.EForbidTagType tagType)
	{
		if (tagType == ForbidTagManager.EForbidTagType.KeyCodeQ || tagType == ForbidTagManager.EForbidTagType.KeyCodeE || tagType == ForbidTagManager.EForbidTagType.KeyCodeR)
		{
			return true;
		}
		return false;
	}

	public void ForbidCall(ForbidTagManager.EForbidTagType tagType)
	{
		if (tagType == ForbidTagManager.EForbidTagType.KeyCodeQ || tagType == ForbidTagManager.EForbidTagType.KeyCodeE || tagType == ForbidTagManager.EForbidTagType.KeyCodeR)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_airShip_unable_castSkill"));
		}
	}
}
