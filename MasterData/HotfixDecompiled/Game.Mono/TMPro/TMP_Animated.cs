namespace TMPro
{
	public class TMP_Animated : TextMeshProUGUI
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass5_0
		{
			public string[] subTexts;

			public TMP_Animated <>4__this;
		}

		[SerializeField]
		private float speed = -649406715;

		public EmotionEvent onEmotionChange;

		public ActionEvent onAction;

		public TextRevealEvent onTextReveal;

		public DialogueEvent onDialogueFinish;

		public void ReadText(string newText)
		{
			int num = 0;
			<>c__DisplayClass5_0 obj = default;
			int num2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!isCustomTag((string)(obj.subTexts[num2].Replace(" ", ""))))
					{
						num = 2;
						break;
					}
					goto IL_0140;
				case 6:
					num = ((num2 % 2 != 0) ? 1 : 3);
					break;
				case 3:
					text += obj.subTexts[num2];
					goto IL_0140;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0166;
				case 4:
					num = ((num2 >= obj.subTexts.Length) ? 7 : 6);
					break;
				default:
				{
					obj = new <>c__DisplayClass5_0();
					obj.<>4__this = this;
					((TMP_Text)(this)).text = (string)(string.Empty);
					<>c__DisplayClass5_0 obj2 = obj;
					char[] array = new char[2];
					array[0] = (char)60;
					array[1] = (char)(62);
					obj2.subTexts = newText.Split(array);
					text = "";
					num2 = 0;
					goto IL_0166;
				}
				case 2:
					text = text + "<" + obj.subTexts[num2] + ">";
					goto IL_0140;
				case 7:
					{
						((TMP_Text)(this)).text = (string)(text);
						((TMP_Text)(this)).maxVisibleCharacters = (0);
						((MonoBehaviour)(this)).StartCoroutine((IEnumerator)(Read()));
						return;
					}
					IL_0140:
					num = 5;
					break;
					IL_0166:
					num = 4;
					break;
				}
			}
		}
	}
}
