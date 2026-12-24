namespace GUA
{
	public class GUAToolsFreeFlowResult : GUABaseResult
	{
		private GUAToolsFreeFlowInfo freeFlowInfo;

		public GUAToolsFreeFlowInfo FreeFlowInfo
		{
			get
			{
				return freeFlowInfo;
			}
			set
			{
				freeFlowInfo = value;
			}
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\n");
			stringBuilder.Append(" base:").Append(base.ToString()).Append(",\n");
			stringBuilder.Append(" textInfo:").Append((freeFlowInfo == null) ? string.Empty : freeFlowInfo.ToString()).Append(",\n");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
