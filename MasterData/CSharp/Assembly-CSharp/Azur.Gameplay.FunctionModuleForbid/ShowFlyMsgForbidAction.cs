using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.FunctionModuleForbid;

public class ShowFlyMsgForbidAction : ForbidAction
{
	private string m_MsgKey;

	public override bool allowMultiple => false;

	public override uint objIndex { get; set; }

	public override int version { get; set; }

	internal void Init(string msgKey)
	{
		m_MsgKey = msgKey;
	}

	internal override void OnReqRefuseWhenForbid()
	{
		WorldAdapter.ShowFlyMsg(m_MsgKey, isWordsKey: true);
	}

	public override void OnReset()
	{
		m_MsgKey = null;
	}
}
