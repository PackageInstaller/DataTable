namespace GUA
{
	public class GUADeviceLevelResult : GUABaseResult
	{
		private int device_level;

		public int DeviceLevel
		{
			get
			{
				return device_level;
			}
			set
			{
				device_level = value;
			}
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\n");
			stringBuilder.Append(" base:").Append(base.ToString()).Append(",\n");
			stringBuilder.Append(" device_level:").Append(DeviceLevel).Append(",\n");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
