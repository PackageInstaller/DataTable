namespace RedSaw.CommandLineInterface.UnityImpl
{
	public class UserInput : IConsoleInput
	{
		public bool Focus
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return Input.GetKeyDown((KeyCode)(99));
					case 0:
						return (byte)(0) != 0;
					}
					num = (Input.GetKey((KeyCode)(ExprUtility.Add((-724322651), (724322957)))) ? 2 : 0);
				}
			}
		}

		public bool MoveUp => Input.GetKeyDown((KeyCode)(273));

		public bool MoveDown => Input.GetKeyDown((KeyCode)(ExprUtility.Multiply((-35779707), (369167466))));

		public bool QuitFocus => Input.GetKeyDown((KeyCode)(ExprUtility.Xor((1715253908), (1715253903))));

		public bool ShowOrHide => Input.GetKeyDown((KeyCode)(282));
	}
}
