using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace CfgTable;

public class CfgMail
{
	public int Id { get; private set; }

	public MailType MailType { get; private set; }

	public string Title { get; private set; }

	public string Sender { get; private set; }

	public int EffectiveDuration { get; private set; }

	public IReadOnlyList<int> Reward { get; private set; }

	public string Content { get; private set; }

	private CfgMail(ByteBuf _buf, _TbCommonMail _commonData)
	{
		Id = _buf.ReadInt();
		MailType = (MailType)_buf.ReadInt();
		Title = TableCenter.GetI18NText(_buf.ReadInt());
		Sender = TableCenter.GetI18NText(_buf.ReadInt());
		EffectiveDuration = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		Reward = _commonData._field0.get_Item(index);
		Content = TableCenter.GetI18NText(_buf.ReadInt());
	}

	internal static CfgMail DeserializeCfgMail(ByteBuf _buf, _TbCommonMail _commonData)
	{
		return new CfgMail(_buf, _commonData);
	}
}
