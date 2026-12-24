namespace VGame.Battle.Model
{
	[ComponentOf(typeof(Scene))]
	[OutsideBattleWorld]
	public class RouterAddressComponent : Entity, IAwake
	{
		public IPAddress RouterManagerIPAddress
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 0;
				RouterAddressComponent routerAddressComponent = default;
				IPAddress iPAddress = default;
				while (true)
				{
					RouterAddressComponent routerAddressComponent2;
					IPAddress iPAddress2;
					switch (num)
					{
					case 1:
						routerAddressComponent2 = routerAddressComponent;
						iPAddress2 = iPAddress;
						TraceRt.WO((iPAddress2), (464153254));
						goto IL_0051;
					default:
						routerAddressComponent2 = this;
						iPAddress2 = value;
						if (TraceRt.On)
						{
							iPAddress = iPAddress2;
							routerAddressComponent = routerAddressComponent2;
							num = 1;
							break;
						}
						goto IL_0051;
					case 2:
						{
							routerAddressComponent.<RouterManagerIPAddress>k__BackingField = iPAddress;
							return;
						}
						IL_0051:
						iPAddress = iPAddress2;
						routerAddressComponent = routerAddressComponent2;
						num = 2;
						break;
					}
				}
			}
		}
	}
}
