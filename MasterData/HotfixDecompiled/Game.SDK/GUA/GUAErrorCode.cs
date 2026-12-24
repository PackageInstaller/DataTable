namespace GUA
{
	public class GUAErrorCode
	{
		public const int INVALID = -1;

		public const int UNKNOWN = -2;

		public const int SUCCESS = 0;

		public const int NO_ASSIGN = 1;

		public const int CANCEL = 2;

		public const int SYSTEM_ERROR = 3;

		public const int NETWORK_ERROR = 4;

		public const int SERVER_ERROR = 5;

		public const int TIMEOUT = 6;

		public const int NOT_SUPPORT = 7;

		public const int OPERATION_SYSTEM_ERROR = 8;

		public const int NEED_PLUGIN = 9;

		public const int NEED_LOGIN = 10;

		public const int INVALID_ARGUMENT = 11;

		public const int NEED_SYSTEM_PERMISSION = 12;

		public const int NEED_CONFIG = 13;

		public const int SERVICE_REFUSE = 14;

		public const int NEED_INSTALL_APP = 15;

		public const int APP_NEED_UPGRADE = 16;

		public const int INITIALIZE_FAILED = 17;

		public const int EMPTY_CHANNEL = 18;

		public const int FUNCTION_DISABLE = 19;

		public const int NEED_REALNAME = 20;

		public const int REALNAME_FAIL = 21;

		public const int IN_PROGRESS = 22;

		public const int API_DEPRECATED = 23;

		public const int LIBCURL_ERROR = 24;

		public const int FREQUENCY_LIMIT = 25;

		public const int DINED_BY_APP = 26;

		public const int NEED_LOGIN_AND_QUERY_ID_TOKEN = 31;

		public const int LOGIN_UNKNOWN_ERROR = 1000;

		public const int LOGIN_NO_CACHED_DATA = 1001;

		public const int LOGIN_CACHED_DATA_EXPIRED = 1002;

		public const int LOGIN_KEY_STORE_VERIFY_ERROR = 1004;

		public const int LOGIN_NEED_USER_DATA = 1005;

		public const int LOGIN_CODE_FOR_CONNECT = 1006;

		public const int LOGIN_NEED_USER_DATA_SERVER = 1010;

		public const int LOGIN_URL_USER_LOGIN = 1011;

		public const int LOGIN_NEED_LOGIN = 1012;

		public const int LOGIN_NEED_SELECT_ACCOUNT = 1013;

		public const int LOGIN_ACCOUNT_REFRESH = 1014;

		public const int CONNECT_NO_CACHED_DATA = 1021;

		public const int CONNECT_CACHED_DATA_EXPIRED = 1022;

		public const int CONNECT_NO_MATCH_MAIN_OPENID = 1023;

		public const int FRIEND_UNKNOWN_ERROR = 1100;

		public const int GROUP_UNKNOWN_ERROR = 1200;

		public const int NOTICE_UNKNOWN_ERROR = 1300;

		public const int PUSH_RECEIVER_TEXT = 1400;

		public const int PUSH_NOTIFICATION_CLICK = 1401;

		public const int PUSH_NOTIFICATION_SHOW = 1402;

		public const int OPENID_HAS_BIND = 1403;

		public const int WEBVIEW_UNKNOWN_ERROR = 1500;

		public const int THIRD_ERROR = 9999;

		public const int INVALID_PASSWORD = 1600;

		public const int UPDATE_UNKNOWN_ERROR = 1700;
	}
}
