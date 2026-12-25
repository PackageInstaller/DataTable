using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufOrConvert4SelfOnStage : ActorBufAttachBufOrConvert
{
	protected override bool OrigRemain
	{
		get
		{
			if (m_confInfo.FuncParams.Count <= 4)
			{
				return false;
			}
			return m_confInfo.FuncParams.get_Item(4) != 0;
		}
	}

	public ActorBufAttachBufOrConvert4SelfOnStage(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override int _0024JlC()
	{
		return 0;
	}

	protected override int _0024klC()
	{
		return 0;
	}

	protected override int _0024llC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024LlC()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected override int _0024SlC()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024tlC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}
}
