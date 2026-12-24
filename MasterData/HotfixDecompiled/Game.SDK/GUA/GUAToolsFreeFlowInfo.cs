namespace GUA
{
	public class GUAToolsFreeFlowInfo
	{
		private string ipAll;

		private string ipConnect;

		private int isFree;

		private int ccType;

		public string IPAll
		{
			get
			{
				return ipAll;
			}
			set
			{
				ipAll = value;
			}
		}

		public string IPConnect
		{
			get
			{
				return ipConnect;
			}
			set
			{
				ipConnect = value;
			}
		}

		public int ISFree
		{
			get
			{
				return isFree;
			}
			set
			{
				isFree = value;
			}
		}

		public int CCType
		{
			get
			{
				return ccType;
			}
			set
			{
				ccType = value;
			}
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" GUAToolsFreeFlowInfo:").Append("{\n");
			stringBuilder.Append(" ipAll:").Append(ipAll).Append(",\n");
			stringBuilder.Append(" ipConnect:").Append(ipConnect).Append(",\n");
			stringBuilder.Append(" isFree:").Append(isFree).Append(",\n");
			stringBuilder.Append(" ccType:").Append(ccType).Append(",\n");
			stringBuilder.Append("}\n");
			stringBuilder.Append(base.ToString()).Append("\n");
			return stringBuilder.ToString();
		}
	}
}
