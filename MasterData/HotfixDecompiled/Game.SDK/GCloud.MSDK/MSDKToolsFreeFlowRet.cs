namespace GCloud.MSDK
{
	public class MSDKToolsFreeFlowRet : MSDKBaseRet
	{
		private MSDKToolsFreeFlowInfo freeFlowInfo;

		[JsonProp("freeflow_info")]
		public MSDKToolsFreeFlowInfo FreeFlowInfo
		{
			get
			{
				return freeFlowInfo;
			}
			set
			{
				freeFlowInfo = value;
			}
		}

		public MSDKToolsFreeFlowRet()
		{
		}

		public MSDKToolsFreeFlowRet(string param)
			: base(param)
		{
		}

		public MSDKToolsFreeFlowRet(object json)
			: base(json)
		{
		}
	}
}
