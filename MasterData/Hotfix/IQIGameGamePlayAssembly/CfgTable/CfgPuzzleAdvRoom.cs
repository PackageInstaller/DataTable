using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgPuzzleAdvRoom
{
	private string _RoomPrefab1_fullPath;

	private string _RoomPrefab2_fullPath;

	private string _RoomPrefab3_fullPath;

	private string _RoomPrefab4_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public int BGM { get; private set; }

	public string RoomPrefab1 { get; private set; }

	public string RoomPrefab2 { get; private set; }

	public string RoomPrefab3 { get; private set; }

	public string RoomPrefab4 { get; private set; }

	public int Story { get; private set; }

	public string RoomPrefab1_fullPath => _RoomPrefab1_fullPath ?? (_RoomPrefab1_fullPath = "Res/03_Prefabs/UI/PuzzleAdv" + RoomPrefab1);

	public string RoomPrefab2_fullPath => _RoomPrefab2_fullPath ?? (_RoomPrefab2_fullPath = "Res/03_Prefabs/UI/PuzzleAdv" + RoomPrefab2);

	public string RoomPrefab3_fullPath => _RoomPrefab3_fullPath ?? (_RoomPrefab3_fullPath = "Res/03_Prefabs/UI/PuzzleAdv" + RoomPrefab3);

	public string RoomPrefab4_fullPath => _RoomPrefab4_fullPath ?? (_RoomPrefab4_fullPath = "Res/03_Prefabs/UI/PuzzleAdv" + RoomPrefab4);

	private CfgPuzzleAdvRoom(ByteBuf _buf, _TbCommonPuzzleAdvRoom _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		BGM = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		RoomPrefab1 = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		RoomPrefab2 = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		RoomPrefab3 = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		RoomPrefab4 = _commonData._field3.get_Item(index4);
		Story = _buf.ReadInt();
	}

	internal static CfgPuzzleAdvRoom DeserializeCfgPuzzleAdvRoom(ByteBuf _buf, _TbCommonPuzzleAdvRoom _commonData)
	{
		return new CfgPuzzleAdvRoom(_buf, _commonData);
	}
}
