namespace CSnap.Client;

public class GMEOperateRemoteDeviceInfo
{
	public string sender_id;

	public string receiver_id;

	public int operate_type;

	public int result;

	public bool operate_value;

	public GMEOperateRemoteDeviceInfo()
	{
		sender_id = "";
		receiver_id = "";
	}
}
