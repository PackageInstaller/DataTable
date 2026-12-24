namespace VGame.YIUI.Common
{
	public sealed class Item_PVPPeak_Head : Item_PVPPeak_HeadBase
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

		public void LoadHeadImg(cfg.ip_character.IPCharacterEnum ip)
		{
			switch ((ip == cfg.ip_character.IPCharacterEnum.None) ? 0 : 1)
			{
			default:
				((GameObject)(((UnityEngine.Component)(((Item_PVPPeak_HeadBase)(this)).u_ComImg_HeadImage)).gameObject)).SetActive((((byte)(0))) != 0);
				break;
			case 1:
				((GameObject)(((UnityEngine.Component)(((Item_PVPPeak_HeadBase)(this)).u_ComImg_HeadImage)).gameObject)).SetActive((((byte)(1))) != 0);
				((ETTask)(((Image)(((Item_PVPPeak_HeadBase)(this)).u_ComImg_HeadImage)).SetCharacterIconByIP((cfg.ip_character.IPCharacterEnum)((int)ip), (((byte)(0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(0)))).Coroutine();
				break;
			}
		}
	}
}
