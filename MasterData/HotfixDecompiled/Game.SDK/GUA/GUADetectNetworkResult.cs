namespace GUA
{
	public class GUADetectNetworkResult : GUABaseResult
	{
		private double internet_router_time;

		private double local_router_time;

		private int internet_delay;

		public double Internet_router_time
		{
			get
			{
				return internet_router_time;
			}
			set
			{
				internet_router_time = value;
			}
		}

		public double Local_router_time
		{
			get
			{
				return local_router_time;
			}
			set
			{
				local_router_time = value;
			}
		}

		public int Internet_delay
		{
			get
			{
				return internet_delay;
			}
			set
			{
				internet_delay = value;
			}
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\n");
			stringBuilder.Append(" base:").Append(base.ToString()).Append(",\n");
			stringBuilder.Append(" internet_router_time:").Append(internet_router_time).Append(",\n");
			stringBuilder.Append(" local_router_time:").Append(local_router_time).Append(",\n");
			stringBuilder.Append(" internet_delay:").Append(internet_delay).Append(",\n");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
