namespace VGame.FunctionView
{
	public static class UIInputComponentSystem
	{
		public static void RegisterInput(this UIInputComponent self, UIInputTypeEnum inputType, UIInputInfo inputInfo)
		{
			((UIInputComponent)(self)).InputMap[(int)inputType] = inputInfo;
		}
	}
}
