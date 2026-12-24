namespace VGame.ModelView.Profile.DeviceProfile
{
	public sealed class IOSDeviceIdRule
	{
		public string CpuId { get; }

		public IReadOnlyList<string> DeviceIds { get; }

		public IOSDeviceIdRule(string cpuId, IEnumerable<string> deviceIds)
		{
			int num = 1;
			IOSDeviceIdRule iOSDeviceIdRule3 = default;
			IOSDeviceIdRule iOSDeviceIdRule = default;
			List<string> list = default;
			while (true)
			{
				IOSDeviceIdRule iOSDeviceIdRule2;
				List<string> list2;
				switch (num)
				{
				case 3:
					iOSDeviceIdRule2 = iOSDeviceIdRule3;
					list2 = new List<string>(deviceIds);
					goto IL_005c;
				case 2:
					iOSDeviceIdRule2 = iOSDeviceIdRule3;
					list2 = new List<string>();
					goto IL_005c;
				case 0:
					{
						iOSDeviceIdRule.DeviceIds = new ReadOnlyCollection<string>(list);
						return;
					}
					IL_005c:
					list = list2;
					iOSDeviceIdRule = iOSDeviceIdRule2;
					num = 0;
					continue;
				}
				base..ctor();
				CpuId = cpuId;
				if (deviceIds != null)
				{
					iOSDeviceIdRule3 = this;
					num = 3;
				}
				else
				{
					iOSDeviceIdRule3 = this;
					num = 2;
				}
			}
		}
	}
}
