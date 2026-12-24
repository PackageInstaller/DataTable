namespace VGame.Function
{
	public sealed class QuestionnaireDisplayData
	{
		public int ActId;

		public int TaskId;

		public int QuestionnaireKey;

		public int Priority;

		public string Title;

		public string Url;

		public int RewardItemId;

		public long RewardCount;

		public QuestionnaireState State;

		public bool Actionable
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return State == (QuestionnaireState)(1);
					case 0:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					num = ((State != QuestionnaireState.Fill) ? 1 : 0);
				}
			}
		}
	}
}
