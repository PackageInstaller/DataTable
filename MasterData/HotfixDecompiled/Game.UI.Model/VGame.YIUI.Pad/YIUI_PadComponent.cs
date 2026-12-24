namespace VGame.YIUI.Pad
{
	public class YIUI_PadComponent : Entity, IAwake, IDestroy
	{
		public string cameraStartAnim = "Emote_Camera_Start_Cam01";

		public string cameraEndAnim = "Emote_Camera_End_Cam01";

		public int startHash { get; private set; } = Animator.StringToHash((string)("Emote_Sys_PAD_start_01"));

		public int endHash { get; private set; } = Animator.StringToHash((string)("Emote_Sys_PAD_end_01"));
	}
}
