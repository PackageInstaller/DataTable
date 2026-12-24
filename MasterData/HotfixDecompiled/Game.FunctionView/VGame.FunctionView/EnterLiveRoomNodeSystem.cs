namespace VGame.FunctionView
{
	public static class EnterLiveRoomNodeSystem
	{
		public static void OnCallBack(this EnterLiveRoomNode self, Evt_OnUIClose<bool> evt)
		{
			int num = 3;
			IBlackboard blackboard = default;
			Variable variable = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					blackboard = ((Node)(self)).graphBlackboard;
					variable = ((IBlackboard)(blackboard)).GetVariable((string)("IsSubLiveRoom"), (System.Type)(null));
					num = ((variable == null) ? 4 : 1);
					break;
				case 4:
				{
					IBlackboard blackboard2 = blackboard;
					bool p = evt.p1;
					TraceRt.ViewEnter((70917692));
					((IBlackboard)(blackboard2)).AddVariable((string)("IsSubLiveRoom"), ((p ? ((byte)1) : ((byte)0))) != 0);
					TraceRt.ViewExit();
					goto IL_00a1;
				}
				case 1:
					((Variable)(variable)).value = (evt.p1);
					goto IL_00a1;
				default:
					if (!(evt.PanelName != "EnterLiveRoomPanel"))
					{
						num = 2;
						break;
					}
					return;
				case 0:
					{
						((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_OnUIClose<bool>>)(new Action<Evt_OnUIClose<bool>>(self.OnCallBack)));
						FlowOutput output = self.output;
						Flow cachedFlow = self.cachedFlow;
						TraceRt.ViewEnter((478843317));
						((FlowOutput)(output)).Call((cachedFlow));
						TraceRt.ViewExit();
						return;
					}
					IL_00a1:
					num = 0;
					break;
				}
			}
		}
	}
}
