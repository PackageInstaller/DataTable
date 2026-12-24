namespace VGame.FunctionView
{
	public static class PhoneScanObjectNodeSystem
	{
		public static void OnScanObjectRecognized(this PhoneScanObjectNode node, Evt_ScanObjectRecognized evt)
		{
			PhoneScanObjectNodeHandler.CallScanObjectOutput((PhoneScanObjectNode)(node), (evt.ObjectId));
		}
	}
}
