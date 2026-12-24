namespace VGame.AutoTest
{
	public static class AutoTestConfig
	{
		public const float AUTO_SAVE_INTERVAL = 30f;

		public const int AUTO_SAVE_EVENT_COUNT = 50;

		public const float SCENE_WAIT_TIMEOUT = 30f;

		public const float DEFAULT_SPEED = 1f;

		public const int MAX_EVENTS = 100000;

		public const string STORAGE_FOLDER = "AutoTestCases";

		public const string AUTO_RUN_CONFIG_NAME = "auto_test_init";

		public const int HANDLER_EXCEPTION_QUEUE_CAP = 50;

		public const int REPLAY_LOG_QUEUE_CAP = 100;

		public const int POINTER_POOL_CAP = 8;

		public const float DEFAULT_RETRY_INTERVAL = 2f;

		public const float DEFAULT_RETRY_MAX_DURATION = 10f;

		public const float DEFAULT_PEEK_AHEAD_DELAY = 5f;

		public const float NOISE_RETRY_MAX_DURATION = 2f;

		public const string TAG_LIKELY_NOISE = "likely-noise";

		public const string TAG_CRITICAL_DIALOGUE_CHOICE = "critical-dialogue-choice";

		public const string TAG_ALLOW_DIALOGUE_DRAIN = "allow-dialogue-drain";

		public const string TAG_SKIPPABLE_IF_PANEL_ABSENT = "skippable-if-panel-absent";

		public const float NOISE_REPEAT_WINDOW_S = 8f;

		public const int NOISE_REPEAT_THRESHOLD = 3;

		public const int LOG_ERROR_SAMPLE_CAP = 50;

		public const string SELF_LOG_PREFIX = "[AutoTest]";

		public const bool RECORD_CLICK_DEBUG_SNAPSHOTS = false;

		public const int CLICK_DEBUG_HIERARCHY_DEPTH = 5;
	}
}
