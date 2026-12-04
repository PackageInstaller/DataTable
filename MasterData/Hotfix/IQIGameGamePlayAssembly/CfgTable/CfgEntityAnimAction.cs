using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgEntityAnimAction
{
	public int Id { get; private set; }

	private string Remark { get; set; }

	public string ActionName { get; private set; }

	public AniActionType ActionType { get; private set; }

	public int ActionValue { get; private set; }

	public int EndValue { get; private set; }

	public int TransitionDuration { get; private set; }

	public int ActionDuration { get; private set; }

	public int Layer { get; private set; }

	public int GameArea { get; private set; }

	public int SaveId { get; private set; }

	private CfgEntityAnimAction(ByteBuf _buf, _TbCommonEntityAnimAction _commonData)
	{
		Id = _buf.ReadInt();
		Remark = _buf.ReadString();
		int index = _buf.ReadInt() - 1;
		ActionName = _commonData._field0.get_Item(index);
		ActionType = (AniActionType)_buf.ReadInt();
		ActionValue = _buf.ReadInt();
		EndValue = _buf.ReadInt();
		TransitionDuration = _buf.ReadInt();
		ActionDuration = _buf.ReadInt();
		Layer = _buf.ReadInt();
		GameArea = _buf.ReadInt();
		SaveId = _buf.ReadInt();
	}

	internal static CfgEntityAnimAction DeserializeCfgEntityAnimAction(ByteBuf _buf, _TbCommonEntityAnimAction _commonData)
	{
		return new CfgEntityAnimAction(_buf, _commonData);
	}
}
