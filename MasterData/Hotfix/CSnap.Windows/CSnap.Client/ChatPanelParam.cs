using CSnap.UIFramework;
using ProtoObject;

namespace CSnap.Client;

public class ChatPanelParam : IParameterData
{
	public CHAT_CHANNEL_TYPE ChatType;

	public uint iParam;

	public void OnGet()
	{
	}

	public void OnRelease()
	{
		ChatType = CHAT_CHANNEL_TYPE.Null;
		iParam = 0u;
	}

	public void OnDestroy()
	{
		OnRelease();
	}
}
