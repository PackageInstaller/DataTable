namespace GCloud
{
	public class ServiceType
	{
		public static readonly ServiceType Account = new ServiceType(0);

		public static readonly ServiceType Pay = new ServiceType(1);

		public static readonly ServiceType Sns = new ServiceType(2);

		public static readonly ServiceType Common = new ServiceType(3);

		public static readonly ServiceType LBS = new ServiceType(4);

		public static readonly ServiceType Notice = new ServiceType(5);

		public static readonly ServiceType Report = new ServiceType(6);

		public static readonly ServiceType QuickLogin = new ServiceType(7);

		public static readonly ServiceType Network = new ServiceType(1000);

		public int Value { get; private set; }

		protected ServiceType(int value)
		{
			Value = value;
		}

		public static bool operator ==(ServiceType s1, ServiceType s2)
		{
			return s1.Value == s2.Value;
		}

		public static bool operator !=(ServiceType s1, ServiceType s2)
		{
			return s1.Value != s2.Value;
		}

		public override bool Equals(object obj)
		{
			ServiceType serviceType = obj as ServiceType;
			if (null == serviceType)
			{
				return false;
			}
			return Value == serviceType.Value;
		}

		public override int GetHashCode()
		{
			return Value;
		}
	}
}
