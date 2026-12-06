using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using HttpProto;

namespace GameLogic.Model;

public class WeaponModel : IDataModel
{
	public ReferModel referModel { get; set; }

	public ProtoData_Item CurrentCore
	{
		get
		{
			GrowupModel growupModel = Singleton<DataModelManager>.Get().ReferModel<GrowupModel>();
			if (growupModel != null)
			{
				long in_itemId = 0L;
				Buddy buddy = Singleton<PlayerManager>.Get().Master.BuddySubSystem.GetBuddy(growupModel.Current);
				if (buddy != null)
				{
					in_itemId = buddy.EquipWear[EnumEquipSlot.Core];
				}
				return Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItem(in_itemId);
			}
			return null;
		}
	}

	public Character Owner => Singleton<DataModelManager>.Get().ReferModel<GrowupModel>()?.CurrentBuddy?.BindChar;

	public void Reset()
	{
		referModel = ReferModel.Weapon;
	}

	public void Dispose()
	{
	}
}
