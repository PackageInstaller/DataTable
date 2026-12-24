namespace GUA
{
	public class GUAIDTokenResult : GUABaseResult
	{
		private string id_token;

		public string IdToken
		{
			get
			{
				return id_token;
			}
			set
			{
				id_token = value;
			}
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\n");
			stringBuilder.Append(" base:").Append(base.ToString()).Append(",\n");
			stringBuilder.Append(" id_token:").Append(id_token).Append(",\n");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
