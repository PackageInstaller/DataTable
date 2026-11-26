using AceSdk;

namespace Lens.Gameplay.Managers;

internal sealed class AcePcSdkBridge : IAcePcSdkBridge
{
	private AceSdkClient _client;

	public bool IsInitialized => _client != null;

	public AcePcCallResult Initialize()
	{
		return ToCallResult(AceSdkClient.ace_sdk_client_init(out _client));
	}

	public AcePcCallResult Login(string openId, byte[] ticketData)
	{
		if (_client == null)
		{
			return new AcePcCallResult(success: false, -1);
		}
		string login_ticket = AceSdkTool.get_string_from_bytearray_until_zero(ticketData);
		return ToCallResult(_client.ace_sdk_client_log_in(openId, AceSdkAccountType.ACE_SDK_ACCOUNT_TYPE_COMMON_ID, 0u, login_ticket));
	}

	public void Logout()
	{
		_client?.ace_sdk_client_log_out();
	}

	public void Deinitialize()
	{
		if (_client != null)
		{
			_client.ace_sdk_client_deinit();
			_client = null;
		}
	}

	public AcePcCallResult Receive(byte[] data)
	{
		if (_client == null)
		{
			return new AcePcCallResult(success: false, -1);
		}
		return ToCallResult(_client.ace_sdk_client_on_packet_received(data));
	}

	public AcePcCallResult TryGetPacket(out byte[] packet)
	{
		if (_client == null)
		{
			packet = null;
			return new AcePcCallResult(success: false, -1);
		}
		return ToCallResult(_client.ace_sdk_client_get_packet(out packet));
	}

	private static AcePcCallResult ToCallResult(AceSdkResult result)
	{
		return new AcePcCallResult(result == AceSdkResult.ACE_SDK_RESULT_OK, (int)result);
	}
}
