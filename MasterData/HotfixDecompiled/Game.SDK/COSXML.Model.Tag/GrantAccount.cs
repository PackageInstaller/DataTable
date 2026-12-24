namespace COSXML.Model.Tag
{
	public sealed class GrantAccount
	{
		internal List<string> idList;

		public GrantAccount()
		{
			idList = new List<string>();
		}

		public void AddGrantAccount(string ownerUin, string subUin)
		{
			if (ownerUin != null && subUin != null)
			{
				idList.Add($"id=\"qcs::cam::uin/{ownerUin}:uin/{subUin}\"");
			}
		}

		public string GetGrantAccounts()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string id in idList)
			{
				stringBuilder.Append(id).Append(",");
			}
			string text = stringBuilder.ToString();
			int num = text.LastIndexOf(",");
			if (num > 0)
			{
				return text.Substring(0, num);
			}
			return null;
		}
	}
}
