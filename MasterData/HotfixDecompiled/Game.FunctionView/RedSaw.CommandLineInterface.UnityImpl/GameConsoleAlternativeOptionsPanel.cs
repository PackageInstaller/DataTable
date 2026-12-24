namespace RedSaw.CommandLineInterface.UnityImpl
{
	public class GameConsoleAlternativeOptionsPanel : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI textPanel;

		private List<string> options;

		public int SelectionIndex
		{
			set
			{
				int num = 2;
				string text = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						text += ZString.Concat((string)(options[num2]), (string)("\n"));
						goto IL_012a;
					case 4:
						text = string.Empty;
						num2 = options.Count - (1);
						goto IL_00fe;
					case 5:
						text += ZString.Format((string)("<color=#92e8c0>{0}</color>\n"), (string)(options[num2]));
						goto IL_012a;
					case 1:
						num = ((num2 < 0) ? 6 : 7);
						continue;
					case 8:
						if (options.Count != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 3:
						num2 -= 1;
						goto IL_00fe;
					case 7:
						num = ((num2 != value) ? 0 : 5);
						continue;
					case 6:
						{
							((TMP_Text)(textPanel)).text = (string)(text);
							return;
						}
						IL_012a:
						num = 3;
						continue;
						IL_00fe:
						num = 1;
						continue;
					}
					((TMP_Text)(textPanel)).text = (string)(string.Empty);
					if (options != null)
					{
						num = 8;
						continue;
					}
					return;
				}
			}
		}

		public void SetOptions(List<string> values)
		{
			options = values;
		}
	}
}
