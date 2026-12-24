namespace uLipSync
{
	public static class MicUtil
	{
		public static List<MicDevice> GetDeviceList()
		{
			List<MicDevice> list = new List<MicDevice>();
			for (int i = 0; i < Microphone.devices.Length; i++)
			{
				MicDevice item = new MicDevice
				{
					name = Microphone.devices[i],
					index = i
				};
				Microphone.GetDeviceCaps(item.name, out item.minFreq, out item.maxFreq);
				list.Add(item);
			}
			return list;
		}
	}
}
