namespace VGame.YIUI.Common
{
	public sealed class HeadItem : HeadItemBase
	{
		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void SetIcon(cfg.ip_character.IPCharacterEnum ip, bool isSetNative)
		{
			((ETTask)(((Image)(((HeadItemBase)(this)).u_ComIcon_HostImage)).SetCharacterIconByIP((cfg.ip_character.IPCharacterEnum)((int)ip), ((isSetNative ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(1)))).Coroutine();
		}
	}
}
