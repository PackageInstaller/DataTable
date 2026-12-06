using GameLogic.GameModules.MessageModule;
using HttpProto;

namespace GameLogic.Model;

public class EquipViewModel : IDataModel
{
	public ProtoData_Item ShowEquip { get; set; }

	public void Dispose()
	{
		ShowEquip = null;
	}

	public void Reset()
	{
	}
}
