using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class WarehouseUIParam : IParameterData
{
	public EBagTabType type;

	public WarehouseUIParam(EBagTabType type)
	{
		this.type = type;
	}
}
