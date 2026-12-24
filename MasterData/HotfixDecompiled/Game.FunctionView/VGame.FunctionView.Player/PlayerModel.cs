namespace VGame.FunctionView.Player
{
	public class PlayerModel
	{
		private static PlayerModel _instance;

		public string PlayerName;

		public static PlayerModel Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = new PlayerModel();
				}
				return _instance;
			}
		}
	}
}
