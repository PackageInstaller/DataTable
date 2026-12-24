namespace Game.Base.Utils
{
	public class UnityUtil
	{
		public static bool IsEditor;

		public static bool IsPlaying => Threader.applicationIsPlaying;

		public static bool IsEditorBatchMode => Threader.editorIsBatchMode;

		public static bool IsEditorPreview => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public static void EditorPause()
		{
		}
	}
}
