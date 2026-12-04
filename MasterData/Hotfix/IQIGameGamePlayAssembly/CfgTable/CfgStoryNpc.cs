using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgStoryNpc
{
	private string _HeadImage_fullPath;

	private string _BodyPrefab_fullPath;

	public int Id { get; private set; }

	public string Name { get; private set; }

	public int MaleStoryNpcId { get; private set; }

	public int Type { get; private set; }

	public string Desc { get; private set; }

	public int EntityType { get; private set; }

	public string WidgetEntityAsset { get; private set; }

	public string EntityAsset { get; private set; }

	public string HeadImage { get; private set; }

	public string Live2D { get; private set; }

	public string Spine { get; private set; }

	public string BodyPrefab { get; private set; }

	public string HeadImage_fullPath => _HeadImage_fullPath ?? (_HeadImage_fullPath = "Res/05_Images/Texture/" + HeadImage);

	public string BodyPrefab_fullPath => _BodyPrefab_fullPath ?? (_BodyPrefab_fullPath = "Res/03_Prefabs/UI/" + BodyPrefab);

	private CfgStoryNpc(ByteBuf _buf, _TbCommonStoryNpc _commonData)
	{
		Id = _buf.ReadInt();
		Name = TableCenter.GetI18NText(_buf.ReadInt());
		MaleStoryNpcId = _buf.ReadInt();
		Type = _buf.ReadInt();
		Desc = TableCenter.GetI18NText(_buf.ReadInt());
		EntityType = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		WidgetEntityAsset = _commonData._field0.get_Item(index);
		int index2 = _buf.ReadInt() - 1;
		EntityAsset = _commonData._field1.get_Item(index2);
		int index3 = _buf.ReadInt() - 1;
		HeadImage = _commonData._field2.get_Item(index3);
		int index4 = _buf.ReadInt() - 1;
		Live2D = _commonData._field3.get_Item(index4);
		int index5 = _buf.ReadInt() - 1;
		Spine = _commonData._field4.get_Item(index5);
		int index6 = _buf.ReadInt() - 1;
		BodyPrefab = _commonData._field5.get_Item(index6);
	}

	internal static CfgStoryNpc DeserializeCfgStoryNpc(ByteBuf _buf, _TbCommonStoryNpc _commonData)
	{
		return new CfgStoryNpc(_buf, _commonData);
	}
}
