namespace VGame.YIUI
{
	public struct NewbieGuidePickResult
	{
		public GameObject Target;

		public string PanelName;

		public string RelativePath;

		public bool Valid
		{
			get
			{
								goto __obf_state_106_default;
				__obf_state_106_default:
					if ((UnityEngine.Object)(Target) != (UnityEngine.Object)(null))
					{
						goto __obf_state_106_1;
					}
					goto IL_0064;
				__obf_state_106_3:
					return RelativePath != null;
				__obf_state_106_1:
					if (!string.IsNullOrEmpty(PanelName))
					{
						goto __obf_state_106_3;
					}
					goto IL_0064;
				__obf_state_106_2:
					{
						return (byte)(0) != 0;
					}
				IL_0064:
					goto __obf_state_106_2;


			}
		}
	}
}
