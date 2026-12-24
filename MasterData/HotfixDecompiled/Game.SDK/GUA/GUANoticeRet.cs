namespace GUA
{
	public class GUANoticeRet : GUABaseResult
	{
		private List<GUANoticeInfo> noticeInfoList;

		private string reqID;

		public List<GUANoticeInfo> NoticeInfoList
		{
			get
			{
				return noticeInfoList;
			}
			set
			{
				noticeInfoList = value;
			}
		}

		public string ReqID
		{
			get
			{
				return reqID;
			}
			set
			{
				reqID = value;
			}
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\n");
			stringBuilder.Append(" base:").Append(base.ToString()).Append(",\n");
			stringBuilder.Append(" noticeInfoList:").Append(",\n");
			if (noticeInfoList != null)
			{
				for (int i = 0; i < noticeInfoList.Count; i++)
				{
					stringBuilder.Append("[\n").Append(noticeInfoList[i].ToString()).Append("\n],\n");
				}
			}
			stringBuilder.Append(" reqID:").Append(reqID).Append(",\n");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
