namespace VGame.YIUI.CultivationSchedule
{
	public sealed class Item_Cultivation_Head : Item_Cultivation_HeadBase
	{
		private Action<int> m_OnClick;

		private int _position;

		private int _characterID;

		protected override void Initialize()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_Cultivation_HeadBase)(this)).u_ComClickUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnClick)));
		}

		protected override void OnDestroy()
		{
			((UnityEngine.Events.UnityEvent)(((Button)(((Item_Cultivation_HeadBase)(this)).u_ComClickUIButton)).onClick)).RemoveListener((UnityAction)(new UnityAction(OnClick)));
		}

		public void Init(Action<int> onClick, int position, int characterID, cfg.ip_character.IPCharacterEnum ip)
		{
			m_OnClick = onClick;
			_position = position;
			_characterID = characterID;
			((ETTask)(((Image)(((Item_Cultivation_HeadBase)(this)).u_ComImg_HeadImage)).SetCharacterIconByIP((cfg.ip_character.IPCharacterEnum)((int)ip), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(0)))).Coroutine();
			((Item_Cultivation_Head)(this)).UpdateSelected((((byte)(0))) != 0);
		}

		public void Update(int storyCharacterID, bool isArranged, cfg.ip_character.IPCharacterEnum ip)
		{
			((ETTask)(((Image)(((Item_Cultivation_HeadBase)(this)).u_ComImg_HeadImage)).SetCharacterIconByIP((cfg.ip_character.IPCharacterEnum)((int)ip), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ECharacterIconSize)(0)))).Coroutine();
			((UIStateBinder)(((Item_Cultivation_HeadBase)(this)).u_ComArrangeStateBinder)).ApplyState(((isArranged ? ((byte)1) : ((byte)0))) != 0);
		}

		public void UpdateSelected(bool isSelected)
		{
			int num = 3;
			UIStateBinder uIStateBinder3 = default;
			UIStateBinder uIStateBinder = default;
			int num2 = default;
			while (true)
			{
				UIStateBinder uIStateBinder2;
				int num3;
				switch (num)
				{
				case 2:
					uIStateBinder2 = uIStateBinder3;
					num3 = 0;
					goto IL_0064;
				case 1:
					uIStateBinder2 = uIStateBinder3;
					num3 = 1;
					goto IL_0064;
				case 0:
					{
						((UIStateBinder)(uIStateBinder)).ApplyState((num2));
						return;
					}
					IL_0064:
					num2 = num3;
					uIStateBinder = uIStateBinder2;
					num = 0;
					continue;
				}
				UIStateBinder uIStateBinder4 = ((Item_Cultivation_HeadBase)(this)).u_ComSelectedStateBinder;
				if (!isSelected)
				{
					uIStateBinder3 = uIStateBinder4;
					num = 1;
				}
				else
				{
					uIStateBinder3 = uIStateBinder4;
					num = 2;
				}
			}
		}

		private void OnClick()
		{
			int num = 2;
			Action<int> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					action(_position);
					return;
				}
				Action<int> onClick = m_OnClick;
				if (onClick == null)
				{
					action = onClick;
					num = 1;
				}
				else
				{
					action = onClick;
					num = 0;
				}
			}
		}
	}
}
