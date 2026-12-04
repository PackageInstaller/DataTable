using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgVotingOptions
{
	public int Id { get; private set; }

	public int Group { get; private set; }

	public string Title { get; private set; }

	private CfgVotingOptions(ByteBuf _buf, _TbCommonVotingOptions _commonData)
	{
		Id = _buf.ReadInt();
		Group = _buf.ReadInt();
		Title = TableCenter.GetI18NText(_buf.ReadInt());
	}

	internal static CfgVotingOptions DeserializeCfgVotingOptions(ByteBuf _buf, _TbCommonVotingOptions _commonData)
	{
		return new CfgVotingOptions(_buf, _commonData);
	}
}
