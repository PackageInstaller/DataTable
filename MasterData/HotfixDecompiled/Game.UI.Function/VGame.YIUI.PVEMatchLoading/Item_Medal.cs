namespace VGame.YIUI.PVEMatchLoading
{
	public sealed class Item_Medal : Item_MedalBase, IUIBasePoolable
	{
		private int _badgeId;

		public Action<int> OnBadgeClicked;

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

		protected override void OnEventClickAction()
		{
			int num = 2;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action(_badgeId);
					return;
				}
				Action<int> onBadgeClicked = OnBadgeClicked;
				if (onBadgeClicked == null)
				{
					action = onBadgeClicked;
					num = 0;
				}
				else
				{
					action = onBadgeClicked;
					num = 1;
				}
			}
		}

		public void SetData(int badgeId)
		{
			int num = 0;
			CGloryMemoryBadge cGloryMemoryBadge = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.LogError((string)("[PVEMatchLoading][UI] 勋章配置不存在: badgeId={0}"), (badgeId));
					return;
				case 2:
					((ETTask)(((Image)(((Item_MedalBase)(this)).u_ComImg_Medal)).SetImageSpriteByIconStr((string)(((CGloryMemoryBadge)(cGloryMemoryBadge)).IconName), (((byte)(0))) != 0, (((byte)(1))) != 0))).Coroutine();
					return;
				}
				_badgeId = badgeId;
				cGloryMemoryBadge = ((TbGloryMemoryBadge)(((Tables)(CfgManager.tables)).TbGloryMemoryBadge)).GetOrDefault((badgeId));
				num = ((cGloryMemoryBadge != null) ? 2 : 1);
			}
		}

		public void OnRelease()
		{
			OnBadgeClicked = null;
		}
	}
}
