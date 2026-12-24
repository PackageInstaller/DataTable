namespace Patch
{
	public static class DeviceInterceptConfig
	{
		public static int LowGradeMaxInclusive = 2;

		public static int CommonTextId = 380018;

		public static int EmulatorTextId = 380019;

		public static string LowEndTitle = "提示";

		public static string LowEndMessage = "您的设备配置较低，无法保证游戏正常运行，请点击确定退出游戏。";

		public static string LowEndConfirmLabel = "退出游戏";

		public static bool LowEndQuitOnConfirm = true;

		public static string HarmonyTitle = "提示";

		public static string HarmonyMessage = "检测到当前设备为鸿蒙系统，点击确定继续游戏。";

		public static string HarmonyConfirmLabel = "确定";

		public static bool HarmonyQuitOnConfirm = false;

		public static string EmulatorTitle = "提示";

		public static string EmulatorMessage = "检测到当前为安卓模拟器。请使用电脑浏览器打开游戏官网下载 Windows 版本：{url}";

		public static string CopyUrlLabel = "拷贝网址";

		public static string EmulatorConfirmLabel = "确定";

		public static bool EmulatorQuitOnConfirm = false;

		public static string EmulatorOfficialUrl = "";

		public const string DefaultLinkCopiedTip = "（已拷贝链接）";

		public static string LinkCopiedTip = "（已拷贝链接）";

		public static bool EmulatorOpenHostBrowser = false;

		public static bool HarmonyContinued;

		public static bool EmulatorContinued;

		public static bool LowEndContinued;
	}
}
