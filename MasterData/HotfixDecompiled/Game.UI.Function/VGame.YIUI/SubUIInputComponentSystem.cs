namespace VGame.YIUI
{
	public static class SubUIInputComponentSystem
	{
		public static void RegisterInput(this SubUIInputComponent self, UIInputTypeEnum inputType, UIInputInfo inputInfo)
		{
			self.InputMap[(int)inputType] = inputInfo;
		}

		public static void TriggerInput(this SubUIInputComponent self, UIInputTypeEnum inputType, int x = 0, int y = 0)
		{
			UIInputInfo value = default;
						goto __obf_state_73_default;
			__obf_state_73_2:
				if (value.Action != null)
				{
					goto __obf_state_73_1;
				}
				return;
			__obf_state_73_1:
				value.Action();
				return;
			__obf_state_73_default:
				if (self.InputMap.TryGetValue((int)inputType, out value))
				{
					goto __obf_state_73_2;
				}
				return;


		}
	}
}
