namespace VGame.FunctionView.NewbieGuide
{
	public static class GuideCompositeNodeSystem
	{
		public static void OnNotifyFinish(this GuideCompositeNode self, Evt_NewbieGuideNotifyFinish param)
		{
			Log.Info((string)(ZString.Format((string)("[新手引导][诊断] 完成事件到达节点委托 UID:{0}"), (string)(self._UID))));
			TraceRt.ViewEnter((429245978));
			GuideCompositeNodeHandler guideCompositeNodeHandler = ((Node)(self)).GetHandler<GuideCompositeNodeHandler>();
			TraceRt.ViewExit();
			((GuideCompositeNodeHandler)(guideCompositeNodeHandler)).OnNodeFinish((GuideCompositeNode)(self));
		}

		public static void OnNotifyFailure(this GuideCompositeNode self, Evt_NewbieGuideNotifyFailure param)
		{
			Log.Info((string)(ZString.Format((string)("[新手引导][诊断] 失败事件到达节点委托 UID:{0} 原因:{1}"), (string)(self._UID), (string)(param.Reason))));
			TraceRt.ViewEnter((ExprUtility.Xor((-5559439), (-109116017))));
			GuideCompositeNodeHandler guideCompositeNodeHandler = ((Node)(self)).GetHandler<GuideCompositeNodeHandler>();
			TraceRt.ViewExit();
			((GuideCompositeNodeHandler)(guideCompositeNodeHandler)).OnNodeFailure((GuideCompositeNode)(self), (string)(param.Reason));
		}
	}
}
