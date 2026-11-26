using System;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public struct PamiLetterText : IEquatable<PamiLetterText>
{
	public int guid { get; private set; }

	public int textId { get; private set; }

	public int replyId { get; private set; }

	public uint timestamp { get; private set; }

	public uint replyTimestamp { get; private set; }

	public uint replyDisplayTimestamp
	{
		get
		{
			if (replyId == 0 || replyTimestamp == 0)
			{
				return timestamp;
			}
			return replyTimestamp;
		}
	}

	public PamiLetterTextFlag flag { get; private set; }

	public void Populate(PamiMailLetterContent.LetterReply data, uint letterTime)
	{
		guid = (int)data.textId;
		textId = (int)data.textId;
		replyId = (int)data.record;
		TDPamiLetterText data2 = TDBaseTable<TDPamiLetterTextTable, TDPamiLetterText, int>.GetData(textId);
		timestamp = Math.Max(letterTime, data.timestamp) + (uint)data2.time;
		replyTimestamp = data.replyTimestamp;
	}

	public bool Equals(PamiLetterText other)
	{
		return guid == other.guid;
	}

	public void SetFlag(PamiLetter letter)
	{
		flag = PamiMailManager.CalculateTextFlag(letter, this);
	}

	public void SetReply(int selectedReplyId)
	{
		replyId = selectedReplyId;
	}
}
