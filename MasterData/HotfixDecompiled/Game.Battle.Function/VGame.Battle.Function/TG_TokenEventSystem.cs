namespace VGame.Battle.Function
{
	public static class TG_TokenEventSystem
	{
		public unsafe static void OnFireTokenCommon(this TG_TokenCommonEvent self, Evt_TokenCommon evt)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0053;
			IL_0053:
			num = 2;
			goto IL_0008;
			IL_0008:
			TG_TokenCommonEvent tG_TokenCommonEvent = default;
			Evt_TokenCommon evt_TokenCommon = default;
			while (true)
			{
				TG_TokenCommonEvent tG_TokenCommonEvent2;
				Evt_TokenCommon evt_TokenCommon2;
				switch (num)
				{
				case 0:
					tG_TokenCommonEvent2 = tG_TokenCommonEvent;
					evt_TokenCommon2 = evt_TokenCommon;
					TraceRt.WS((530222501 ^ 0x4D95397));
					goto IL_0079;
				case 2:
					tG_TokenCommonEvent2 = self;
					evt_TokenCommon2 = evt;
					if (TraceRt.On)
					{
						evt_TokenCommon = evt_TokenCommon2;
						tG_TokenCommonEvent = tG_TokenCommonEvent2;
						num = 0;
						continue;
					}
					goto IL_0079;
				case 1:
					{
						tG_TokenCommonEvent.evtObj = evt_TokenCommon;
						TG_TokenEventHandlerUtility.Fire((ValueInput<int>)(self.totalTimes), ref *(int*)((UIntPtr)Unsafe.AsPointer(ref self.triggeredTimes)), (ValueInput<FP>)(self.TriggerTimeInterval), ref *(FP*)((UIntPtr)Unsafe.AsPointer(ref self.TriggeredTimestamp)), ref *(int*)((UIntPtr)Unsafe.AsPointer(ref self.fireDepth)), (FlowOutput)(self.exec));
						return;
					}
					IL_0079:
					evt_TokenCommon = evt_TokenCommon2;
					tG_TokenCommonEvent = tG_TokenCommonEvent2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((209984469));
			goto IL_0053;
		}

		public unsafe static void OnFireColliderUseToken(this TG_ColliderUseTokenEvent self, Evt_ColliderUseToken evt)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 1;
			goto IL_0008;
			IL_0008:
			Evt_ColliderUseToken evt_ColliderUseToken = default;
			TG_ColliderUseTokenEvent tG_ColliderUseTokenEvent = default;
			while (true)
			{
				TG_ColliderUseTokenEvent tG_ColliderUseTokenEvent2;
				Evt_ColliderUseToken evt_ColliderUseToken2;
				switch (num)
				{
				case 1:
					tG_ColliderUseTokenEvent2 = self;
					evt_ColliderUseToken2 = evt;
					if (TraceRt.On)
					{
						evt_ColliderUseToken = evt_ColliderUseToken2;
						tG_ColliderUseTokenEvent = tG_ColliderUseTokenEvent2;
						num = 2;
						continue;
					}
					goto IL_007f;
				case 2:
					tG_ColliderUseTokenEvent2 = tG_ColliderUseTokenEvent;
					evt_ColliderUseToken2 = evt_ColliderUseToken;
					TraceRt.WS((277072733));
					goto IL_007f;
				case 3:
					{
						tG_ColliderUseTokenEvent.evtObj = evt_ColliderUseToken;
						TG_TokenEventHandlerUtility.Fire((ValueInput<int>)(self.totalTimes), ref *(int*)((UIntPtr)Unsafe.AsPointer(ref self.triggeredTimes)), (ValueInput<FP>)(self.TriggerTimeInterval), ref *(FP*)((UIntPtr)Unsafe.AsPointer(ref self.TriggeredTimestamp)), ref *(int*)((UIntPtr)Unsafe.AsPointer(ref self.fireDepth)), (FlowOutput)(self.exec));
						return;
					}
					IL_007f:
					evt_ColliderUseToken = evt_ColliderUseToken2;
					tG_ColliderUseTokenEvent = tG_ColliderUseTokenEvent2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((1531537308 ^ 0x4A55687F));
			goto IL_0020;
		}

		public unsafe static void OnFirePreTokenModify(this TG_PreTokenModifyEvent self, Evt_PreTokenModify evt)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0035;
			IL_0035:
			num = 1;
			goto IL_0008;
			IL_0008:
			Evt_PreTokenModify evt_PreTokenModify = default;
			TG_PreTokenModifyEvent tG_PreTokenModifyEvent = default;
			while (true)
			{
				TG_PreTokenModifyEvent tG_PreTokenModifyEvent2;
				Evt_PreTokenModify evt_PreTokenModify2;
				switch (num)
				{
				case 1:
					tG_PreTokenModifyEvent2 = self;
					evt_PreTokenModify2 = evt;
					if (TraceRt.On)
					{
						evt_PreTokenModify = evt_PreTokenModify2;
						tG_PreTokenModifyEvent = tG_PreTokenModifyEvent2;
						num = 0;
						continue;
					}
					goto IL_0073;
				case 0:
					tG_PreTokenModifyEvent2 = tG_PreTokenModifyEvent;
					evt_PreTokenModify2 = evt_PreTokenModify;
					TraceRt.WS((435247712));
					goto IL_0073;
				case 3:
					{
						tG_PreTokenModifyEvent.evtObj = evt_PreTokenModify;
						TG_TokenEventHandlerUtility.Fire((ValueInput<int>)(self.totalTimes), ref *(int*)((UIntPtr)Unsafe.AsPointer(ref self.triggeredTimes)), (ValueInput<FP>)(self.TriggerTimeInterval), ref *(FP*)((UIntPtr)Unsafe.AsPointer(ref self.TriggeredTimestamp)), ref *(int*)((UIntPtr)Unsafe.AsPointer(ref self.fireDepth)), (FlowOutput)(self.exec));
						return;
					}
					IL_0073:
					evt_PreTokenModify = evt_PreTokenModify2;
					tG_PreTokenModifyEvent = tG_PreTokenModifyEvent2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((334035));
			goto IL_0035;
		}

		public unsafe static void OnFireOnTokenModify(this TG_OnTokenModifyEvent self, Evt_OnTokenModify evt)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			Evt_OnTokenModify evt_OnTokenModify = default;
			TG_OnTokenModifyEvent tG_OnTokenModifyEvent = default;
			while (true)
			{
				TG_OnTokenModifyEvent tG_OnTokenModifyEvent2;
				Evt_OnTokenModify evt_OnTokenModify2;
				switch (num)
				{
				case 3:
					tG_OnTokenModifyEvent2 = self;
					evt_OnTokenModify2 = evt;
					if (TraceRt.On)
					{
						evt_OnTokenModify = evt_OnTokenModify2;
						tG_OnTokenModifyEvent = tG_OnTokenModifyEvent2;
						num = 2;
						continue;
					}
					goto IL_0094;
				case 2:
					tG_OnTokenModifyEvent2 = tG_OnTokenModifyEvent;
					evt_OnTokenModify2 = evt_OnTokenModify;
					TraceRt.WS((ExprUtility.Xor((-952481526), (-554640949))));
					goto IL_0094;
				case 1:
					{
						tG_OnTokenModifyEvent.evtObj = evt_OnTokenModify;
						TG_TokenEventHandlerUtility.Fire((ValueInput<int>)(self.totalTimes), ref *(int*)((UIntPtr)Unsafe.AsPointer(ref self.triggeredTimes)), (ValueInput<FP>)(self.TriggerTimeInterval), ref *(FP*)((UIntPtr)Unsafe.AsPointer(ref self.TriggeredTimestamp)), ref *(int*)((UIntPtr)Unsafe.AsPointer(ref self.fireDepth)), (FlowOutput)(self.exec));
						return;
					}
					IL_0094:
					evt_OnTokenModify = evt_OnTokenModify2;
					tG_OnTokenModifyEvent = tG_OnTokenModifyEvent2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-235745778), (-112895957))));
			goto IL_0020;
		}

		public unsafe static void OnFireTokenActive(this TG_TokenActiveEvent self, Evt_TokenActive evt)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0067;
			IL_0067:
			num = 0;
			goto IL_0008;
			IL_0008:
			Evt_TokenActive evt_TokenActive = default;
			TG_TokenActiveEvent tG_TokenActiveEvent = default;
			while (true)
			{
				TG_TokenActiveEvent tG_TokenActiveEvent2;
				Evt_TokenActive evt_TokenActive2;
				switch (num)
				{
				case 0:
					tG_TokenActiveEvent2 = self;
					evt_TokenActive2 = evt;
					if (TraceRt.On)
					{
						evt_TokenActive = evt_TokenActive2;
						tG_TokenActiveEvent = tG_TokenActiveEvent2;
						num = 3;
						continue;
					}
					goto IL_0079;
				case 3:
					tG_TokenActiveEvent2 = tG_TokenActiveEvent;
					evt_TokenActive2 = evt_TokenActive;
					TraceRt.WS((286342148));
					goto IL_0079;
				case 2:
					{
						tG_TokenActiveEvent.evtObj = evt_TokenActive;
						TG_TokenEventHandlerUtility.Fire((ValueInput<int>)(self.totalTimes), ref *(int*)((UIntPtr)Unsafe.AsPointer(ref self.triggeredTimes)), (ValueInput<FP>)(self.TriggerTimeInterval), ref *(FP*)((UIntPtr)Unsafe.AsPointer(ref self.TriggeredTimestamp)), ref *(int*)((UIntPtr)Unsafe.AsPointer(ref self.fireDepth)), (FlowOutput)(self.exec));
						return;
					}
					IL_0079:
					evt_TokenActive = evt_TokenActive2;
					tG_TokenActiveEvent = tG_TokenActiveEvent2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((493732428));
			goto IL_0067;
		}
	}
}
