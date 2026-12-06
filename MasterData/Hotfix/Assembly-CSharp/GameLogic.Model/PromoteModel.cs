using Framework.Helper;
using GameLogic.GameModules.MessageModule;
using HttpProto;

namespace GameLogic.Model;

public class PromoteModel : IDataModel
{
	public EnumEquipProcess process { get; set; }

	public ProtoData_Item current { get; private set; }

	public void Dispose()
	{
	}

	public void Reset()
	{
		process = EnumEquipProcess.Null;
		WeaponModel weaponModel = Singleton<DataModelManager>.Get().ReferModel<WeaponModel>();
		if (weaponModel != null && weaponModel.referModel == ReferModel.Weapon)
		{
			if (weaponModel.CurrentCore != null)
			{
				current = weaponModel.CurrentCore;
			}
		}
		else
		{
			EquipWearModel equipWearModel = Singleton<DataModelManager>.Get().ReferModel<EquipWearModel>();
			if (equipWearModel != null && equipWearModel.SelectEquip != null)
			{
				current = equipWearModel.SelectEquip;
			}
		}
		if (current != null)
		{
			process = Singleton<EquipManager>.Get().GetEquipLevelProcess(current.itemId, out var _, out var _);
		}
	}
}
