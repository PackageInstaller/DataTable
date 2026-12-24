namespace RemoteFileExplorer
{
	public sealed class RelayChannelHub
	{
		private const int ChunkBytes = 262144;

		private const char Separator = '|';

		private const int PartCount = 5;

		private readonly Action<string> sendPayload;

		private readonly Dictionary<string, Action<byte[]>> handlers = new Dictionary<string, Action<byte[]>>();

		private readonly Dictionary<(string channel, int messageId), byte[][]> partials = new Dictionary<(string, int), byte[][]>();

		private readonly StringBuilder builder = new StringBuilder();

		private int lastMessageId;

		public RelayChannelHub(Action<string> sendPayload)
		{
			this.sendPayload = sendPayload;
		}

		public void Register(string channel, Action<byte[]> handler)
		{
			ValidateChannel(channel);
			handlers[channel] = handler;
		}

		public void Unregister(string channel)
		{
			handlers.Remove(channel);
		}

		public void Send(string channel, byte[] data)
		{
			ValidateChannel(channel);
			int value = ++lastMessageId;
			int num = Math.Max(1, (data.Length + 262144 - 1) / 262144);
			for (int i = 0; i < num; i++)
			{
				int num2 = i * 262144;
				builder.Clear().Append(channel).Append('|')
					.Append(value)
					.Append('|')
					.Append(i)
					.Append('|')
					.Append(num)
					.Append('|')
					.Append(Convert.ToBase64String(data, num2, Math.Min(262144, data.Length - num2)));
				sendPayload(builder.ToString());
			}
		}

		public bool TryDispatch(string payload)
		{
			if (string.IsNullOrEmpty(payload) || payload.IndexOf('|') < 0)
			{
				return false;
			}
			string[] array = payload.Split('|');
			if (array.Length != 5 || !int.TryParse(array[1], out var result) || !int.TryParse(array[2], out var result2) || !int.TryParse(array[3], out var result3) || result3 <= 0 || result2 < 0 || result2 >= result3)
			{
				return false;
			}
			string text = array[0];
			byte[] array2 = Convert.FromBase64String(array[4]);
			if (result3 == 1)
			{
				Deliver(text, array2);
				return true;
			}
			(string, int) key = (text, result);
			if (!partials.TryGetValue(key, out var value) || value.Length != result3)
			{
				value = new byte[result3][];
				partials[key] = value;
			}
			value[result2] = array2;
			if (Array.IndexOf(value, null) >= 0)
			{
				return true;
			}
			partials.Remove(key);
			Deliver(text, Concat(value));
			return true;
		}

		public void Reset()
		{
			partials.Clear();
		}

		private void Deliver(string channel, byte[] data)
		{
			if (!handlers.TryGetValue(channel, out var value))
			{
				UnityEngine.Debug.LogWarning("[Relay] 未注册的频道: " + channel);
				return;
			}
			try
			{
				value(data);
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogException(exception);
			}
		}

		private static byte[] Concat(byte[][] chunks)
		{
			int num = 0;
			byte[][] array = chunks;
			foreach (byte[] array2 in array)
			{
				num += array2.Length;
			}
			byte[] array3 = new byte[num];
			int num2 = 0;
			array = chunks;
			foreach (byte[] array4 in array)
			{
				Buffer.BlockCopy(array4, 0, array3, num2, array4.Length);
				num2 += array4.Length;
			}
			return array3;
		}

		private static void ValidateChannel(string channel)
		{
			if (string.IsNullOrEmpty(channel) || channel.IndexOf('|') >= 0)
			{
				throw new ArgumentException($"频道名不能为空且不能包含 '{'|'}'", "channel");
			}
		}
	}
}
