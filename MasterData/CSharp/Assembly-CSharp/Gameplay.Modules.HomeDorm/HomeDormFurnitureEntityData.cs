using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.World.Tools;
using UnityEngine;

namespace Gameplay.Modules.HomeDorm;

public class HomeDormFurnitureEntityData : AliveData
{
	public int FurnitureId { get; private set; }

	public TDHomeDormFurniture ConfigFurniture { get; private set; }

	public TDHomeObject ConfigHomeObject { get; private set; }

	public EDormInteractionType InteractionType { get; private set; }

	public EDormFurnitureType FurnitureType { get; private set; }

	public void OnInitData(int furnitureId)
	{
		FurnitureId = furnitureId;
		ConfigFurniture = TDBaseTable<TDHomeDormFurnitureTable, TDHomeDormFurniture, int>.GetData(FurnitureId);
		if (ConfigFurniture != null)
		{
			ConfigHomeObject = TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetData(ConfigFurniture.objId);
			InteractionType = (EDormInteractionType)ConfigFurniture.type;
			FurnitureType = (EDormFurnitureType)ConfigFurniture.interactWeight;
		}
	}

	public string OnGetModelPath()
	{
		if (ConfigHomeObject == null)
		{
			return "FieldItem/World/pre_empty.prefab";
		}
		if (!string.IsNullOrEmpty(ConfigHomeObject.objResouce))
		{
			return StringTool.Concat(ConfigHomeObject.objResouce, ".prefab");
		}
		return "FieldItem/World/pre_empty.prefab";
	}

	public void OnGetRolePosRot(out Vector3 pos, out Vector3 rot)
	{
		pos = Vector3.zero;
		rot = Vector3.zero;
		if (!(ConfigFurniture == null))
		{
			ConfigFurniture.interactPos.ToVector3(out pos, out rot);
		}
	}
}
