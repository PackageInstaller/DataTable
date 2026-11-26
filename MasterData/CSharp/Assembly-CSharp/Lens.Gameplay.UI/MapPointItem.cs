using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapPointItem
{
	public uint mapId;

	public uint markId;

	public Vector3 pos;

	public uint guid;

	public string notes;

	public int posX;

	public int posY;

	public int posZ;

	public bool isSetPosY;

	public void InitOrUpdate(MapMarkInfo markInfo)
	{
		mapId = markInfo.mapId;
		markId = markInfo.markId;
		guid = markInfo.guid;
		notes = (string.IsNullOrEmpty(markInfo.notes) ? TDWordsTable.GetValue("residual_code_mapstore_01") : markInfo.notes);
		posX = markInfo.posX;
		posY = markInfo.posY;
		posZ = markInfo.posZ;
		string[] array = markInfo.pos.Split(",");
		pos = new Vector3(array[0].ToFloat(), array[1].ToFloat(), array[2].ToFloat());
		isSetPosY = markInfo.isSetPosY;
	}
}
