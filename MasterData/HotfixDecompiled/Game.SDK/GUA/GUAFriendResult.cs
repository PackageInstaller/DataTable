namespace GUA
{
	public class GUAFriendResult : GUABaseResult
	{
		private List<GUAPersonInfo> friendInfoList;

		public List<GUAPersonInfo> FriendInfoList
		{
			get
			{
				return friendInfoList;
			}
			set
			{
				friendInfoList = value;
			}
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\n");
			stringBuilder.Append(" base:").Append(base.ToString()).Append(",\n");
			stringBuilder.Append(" friendInfoList:").Append("\n");
			if (friendInfoList != null)
			{
				for (int i = 0; i < friendInfoList.Count; i++)
				{
					stringBuilder.Append("[\n").Append(friendInfoList[i].ToString()).Append("\n],\n");
				}
			}
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
