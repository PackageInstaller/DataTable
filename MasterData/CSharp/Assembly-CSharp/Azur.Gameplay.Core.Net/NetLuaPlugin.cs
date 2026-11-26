using Azur.Gameplay.Log;
using XLua;

namespace Azur.Gameplay.Core.Net;

public class NetLuaPlugin : NetPluginBase
{
	private MainChannel m_MainChannel;

	private readonly LuaFunction m_ReceiveMessage;

	private readonly LuaFunction m_ClearOnceListeners;

	public override ENetPluginType PluginType => ENetPluginType.Lua;

	public NetLuaPlugin(LuaTable luaNet)
	{
		m_ReceiveMessage = luaNet.Get<LuaFunction>("receiveMessageFunc");
		m_ClearOnceListeners = luaNet.Get<LuaFunction>("clearOnceListenersFunc");
	}

	public override void Initialize(IChannel channel)
	{
		base.Initialize(channel);
		m_MainChannel = Channel as MainChannel;
		if (m_MainChannel == null)
		{
			MJLog.LogError("MainHeartPlugin need MainChannel");
		}
		else
		{
			m_MainChannel.AddListenAll(OnMsgReceive);
		}
	}

	private void OnMsgReceive(INetMsg msg)
	{
		if (!(msg is NetMsgData netMsgData) || ClientProtocal.LuaProtoHash.ContainsKey(netMsgData.msgId))
		{
			m_ReceiveMessage?.Action(msg);
		}
	}

	public void ClearOnceListeners()
	{
		m_ClearOnceListeners?.Action();
	}
}
