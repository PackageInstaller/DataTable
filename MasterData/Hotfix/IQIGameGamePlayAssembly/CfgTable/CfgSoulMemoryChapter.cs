using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgSoulMemoryChapter
{
	private string _Icon_fullPath;

	private string _ImageCover_fullPath;

	private string _Movie_fullPath;

	private string _BookPic_fullPath;

	private string _BookTable_fullPath;

	private string _PageFlip_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public string Order { get; private set; }

	public int Level { get; private set; }

	public int SoulId { get; private set; }

	public int UnlockFavorDegreeLevel { get; private set; }

	public int PreMemoryChapter { get; private set; }

	public IReadOnlyList<int> UnlockCostItem { get; private set; }

	public string Icon { get; private set; }

	public string BookPic { get; private set; }

	public int MemoryType { get; private set; }

	public string PageFlip { get; private set; }

	public string PageUp { get; private set; }

	public string PageDown { get; private set; }

	public string BookTable { get; private set; }

	public string ImageCover { get; private set; }

	public string Movie { get; private set; }

	public IReadOnlyList<string> MemoryBook { get; private set; }

	public IReadOnlyList<IReadOnlyList<int>> MemoryBookCVId { get; private set; }

	public string ResourceSize { get; private set; }

	public IReadOnlyList<int> AttributeType { get; private set; }

	public IReadOnlyList<int> AttributeNum { get; private set; }

	public IReadOnlyList<int> MemoryReward { get; private set; }

	public int HeroFateTrajectoryStage { get; private set; }

	public string Icon_fullPath => _Icon_fullPath ?? (_Icon_fullPath = "Res/03_Prefabs/Memory/BookWrapper/" + Icon + ".prefab");

	public string ImageCover_fullPath => _ImageCover_fullPath ?? (_ImageCover_fullPath = "Res/03_Prefabs/Memory/" + ImageCover);

	public string Movie_fullPath => _Movie_fullPath ?? (_Movie_fullPath = "Memory/" + Movie);

	public string BookPic_fullPath => _BookPic_fullPath ?? (_BookPic_fullPath = "Res/03_Prefabs/Memory/BookWrapper/" + BookPic + ".prefab");

	public string BookTable_fullPath => _BookTable_fullPath ?? (_BookTable_fullPath = "Res/03_Prefabs/Memory/BookWrapper/" + BookTable + ".prefab");

	public string PageFlip_fullPath => _PageFlip_fullPath ?? (_PageFlip_fullPath = "Res/03_Prefabs/Memory/" + PageFlip + ".prefab");

	private CfgSoulMemoryChapter(ByteBuf _buf, _TbCommonSoulMemoryChapter _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		Order = TableCenter.GetI18NText(_buf.ReadInt());
		Level = _buf.ReadInt();
		SoulId = _buf.ReadInt();
		UnlockFavorDegreeLevel = _buf.ReadInt();
		PreMemoryChapter = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		UnlockCostItem = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		Icon = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		BookPic = _commonData._field2.get_Item(index3);
		MemoryType = _buf.ReadInt();
		int index4 = _buf.ReadInt() - 1;
		PageFlip = _commonData._field3.get_Item(index4);
		int index5 = _buf.ReadInt() - 1;
		PageUp = _commonData._field4.get_Item(index5);
		int index6 = _buf.ReadInt() - 1;
		PageDown = _commonData._field5.get_Item(index6);
		int index7 = _buf.ReadInt() - 1;
		BookTable = _commonData._field6.get_Item(index7);
		int index8 = _buf.ReadInt() - 1;
		ImageCover = _commonData._field7.get_Item(index8);
		int index9 = _buf.ReadInt() - 1;
		Movie = _commonData._field8.get_Item(index9);
		int index10 = _buf.ReadInt() - 1;
		MemoryBook = _commonData._field9.get_Item(index10);
		int index11 = _buf.ReadInt() - 1;
		MemoryBookCVId = _commonData._field10.get_Item(index11);
		int index12 = _buf.ReadInt() - 1;
		ResourceSize = _commonData._field11.get_Item(index12);
		int index13 = _buf.ReadInt() - 1;
		AttributeType = _commonData._field12.get_Item(index13);
		int index14 = _buf.ReadInt() - 1;
		AttributeNum = _commonData._field13.get_Item(index14);
		int index15 = _buf.ReadInt() - 1;
		MemoryReward = _commonData._field14.get_Item(index15);
		HeroFateTrajectoryStage = _buf.ReadInt();
	}

	internal static CfgSoulMemoryChapter DeserializeCfgSoulMemoryChapter(ByteBuf _buf, _TbCommonSoulMemoryChapter _commonData)
	{
		return new CfgSoulMemoryChapter(_buf, _commonData);
	}
}
