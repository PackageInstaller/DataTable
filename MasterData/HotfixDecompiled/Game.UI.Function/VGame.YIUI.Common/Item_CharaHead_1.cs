namespace VGame.YIUI.Common
{
	public sealed class Item_CharaHead_1 : Item_CharaHead_1Base
	{
		private Action<cfg.ip_character.IPCharacterEnum> _action;

		private cfg.ip_character.IPCharacterEnum _ipCharacterEnum;

		private List<Image> _starImageList;

		protected override void Initialize()
		{
			_starImageList = new List<Image>
			{
				((Item_CharaHead_1Base)(this)).u_ComStar_1Image,
				((Item_CharaHead_1Base)(this)).u_ComStar_2Image,
				((Item_CharaHead_1Base)(this)).u_ComStar_3Image,
				((Item_CharaHead_1Base)(this)).u_ComStar_4Image,
				((Item_CharaHead_1Base)(this)).u_ComStar_5Image
			};
			((Item_CharaHead_1)(this)).SetStarImageActive((((byte)(0))) != 0);
		}

		protected override void OnDestroy()
		{
			_action = null;
		}

		protected override void OnEventClickAction()
		{
			int num = 0;
			Action<cfg.ip_character.IPCharacterEnum> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					action(_ipCharacterEnum);
					return;
				}
				Action<cfg.ip_character.IPCharacterEnum> action2 = _action;
				if (action2 == null)
				{
					action = action2;
					num = 2;
				}
				else
				{
					action = action2;
					num = 1;
				}
			}
		}

		private void SetStarImageActive(bool active)
		{
			switch (0)
			{
			default:
			{
				List<Image>.Enumerator enumerator = _starImageList.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							}
							break;
						}
						Image current = enumerator.Current;
						((Item_CharaHead_1)(this)).SetStarImageActive((Image)(current), ((active ? ((byte)1) : ((byte)0))) != 0);
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private void SetStarImageActive(Image component, bool active)
		{
			((GameObject)(((UnityEngine.Component)(component)).gameObject)).Active(((active ? ((byte)1) : ((byte)0))) != 0);
		}

		public void Update(cfg.ip_character.IPCharacterEnum ipCharacterEnum, string name, int star, Action<cfg.ip_character.IPCharacterEnum> action)
		{
			_action = action;
			_ipCharacterEnum = ipCharacterEnum;
			((ETTask)(((Image)(((Item_CharaHead_1Base)(this)).u_ComPic_CharaHeadImage)).SetCharacterIconByIP((cfg.ip_character.IPCharacterEnum)((int)_ipCharacterEnum), (((byte)(0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(0)))).Coroutine();
			((TMP_Text)(((Item_CharaHead_1Base)(this)).u_ComNameTextMeshProUGUI)).text = (string)(name);
			((Item_CharaHead_1)(this)).UpdateStar((star));
		}

		private void UpdateStar(int star)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 >= _starImageList.Count)
					{
						return;
					}
					num = 1;
					continue;
				default:
					((Item_CharaHead_1)(this)).SetStarImageActive((((byte)(0))) != 0);
					num2 = 0;
					break;
				case 1:
					((Item_CharaHead_1)(this)).SetStarImageActive((Image)(_starImageList[num2]), (((num2 < star) ? ((byte)1) : ((byte)0))) != 0);
					num2 += 1;
					break;
				}
				num = 2;
			}
		}
	}
}
