namespace VGame.YIUI.Phone
{
	public class ChatStorageContext
	{
		public int ScriptId;

		public bool Reviewing;

		public bool CanPersistLocal
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return (Reviewing ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((ScriptId <= ExprUtility.Multiply((-1691519837), (0))) ? 0 : 1);
				}
			}
		}

		public string FormatSaveKey(int directoryId)
		{
			return ZString.Format((string)("ChatHistory/{0}/{1}"), (ScriptId), (directoryId));
		}
	}
}
