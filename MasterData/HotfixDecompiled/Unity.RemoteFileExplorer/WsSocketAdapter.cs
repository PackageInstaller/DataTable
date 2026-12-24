public class WsSocketAdapter : ICommandSender
{
	[Serializable]
	private class WsBinaryMessage
	{
		public string cmd;

		public string payload;
	}

	private readonly Action<string> sendTextCallback;

	private Robot robot;

	public WsSocketAdapter(Action<string> sendTextCallback)
	{
		this.sendTextCallback = sendTextCallback;
	}

	public void SetRobot(Robot robot)
	{
		this.robot = robot;
	}

	public void OnReceivePayload(string payload)
	{
		try
		{
			byte[] array = Convert.FromBase64String(payload);
			Octets octets = new Octets(array, array.Length);
			Package package = new Package();
			package.Deserialize(octets);
			Command command = Serializer.Deserialize(package);
			if (command != null)
			{
				robot.Execute(command);
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("[WsSocketAdapter] OnReceivePayload error: " + ex);
		}
	}

	public CommandHandle Send(Command command)
	{
		try
		{
			string payload = Convert.ToBase64String(Serializer.Serialize(command).Serialize().Buffer);
			string obj = JsonUtility.ToJson(new WsBinaryMessage
			{
				cmd = "resp",
				payload = payload
			});
			sendTextCallback?.Invoke(obj);
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("[WsSocketAdapter] Send error: " + ex);
		}
		return new CommandHandle
		{
			Command = command
		};
	}

	public bool IsConnected()
	{
		return robot != null;
	}
}
