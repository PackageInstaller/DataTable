namespace VGame.FunctionView
{
	public static class SendPhoneMsgNodeSystem
	{
		public static void OnChoiceSelected(this SendPhoneMsgNode node, Evt_OnChoiceSelected evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((EventDispatcherComponent)(node.eventDispatcherComp)).UnRegisterEvent((Action<Evt_OnChoiceSelected>)(new Action<Evt_OnChoiceSelected>(node.OnChoiceSelected)));
					if (!node.sendChoices[evt.SelectIdx])
					{
						return;
					}
					break;
				case 1:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Scene scene = SceneUtil.FirstClientScene();
					Evt_AddPhoneMsg evt_AddPhoneMsg = new Evt_AddPhoneMsg
					{
						chatItemData = evt.chatItemData
					};
					TraceRt.ViewEnter((486866160));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_AddPhoneMsg));
					TraceRt.ViewExit();
					return;
				}
				}
				num = 1;
			}
		}
	}
}
