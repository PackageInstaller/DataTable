namespace GUA
{
	public class GUAPushResult : GUABaseResult
	{
		private int type;

		private string notification;

		public int Type
		{
			get
			{
				return type;
			}
			set
			{
				type = value;
			}
		}

		public string Notification
		{
			get
			{
				return notification;
			}
			set
			{
				notification = value;
			}
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\n");
			stringBuilder.Append(" base:").Append(base.ToString()).Append(",\n");
			stringBuilder.Append(" type:").Append(type).Append(",\n");
			stringBuilder.Append(" notification:").Append(notification).Append(",\n");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
