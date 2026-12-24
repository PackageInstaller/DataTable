namespace VGame.YIUI.CultivationSchedule
{
	public sealed class CultivationSpeciality : CultivationSpecialityBase
	{
		private Dictionary<int, RectTransform> _specialityComponents = new Dictionary<int, RectTransform>();

		private cfg.Cultivation.ESpecialityType _type;

		private int _level;

		protected override void Initialize()
		{
			((CultivationSpeciality)(this)).InitSpecialityComponents();
		}

		protected override void OnEventClickAction()
		{
			string text = CultivationViewUtil.GetCharacterMedalName((cfg.Cultivation.ESpecialityType)((int)_type));
			string text2 = CultivationViewUtil.GetCharacterMedalDesc((cfg.Cultivation.ESpecialityType)((int)_type));
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Popup_EXPTipsPanel, RectTransform, string, string>((RectTransform)(OwnerRectTransform), (string)(text), (string)(text2), (EWindowOpenOption)(0)))).Coroutine();
		}

		private void InitSpecialityComponents()
		{
			_specialityComponents = new Dictionary<int, RectTransform>
			{
				{
					0,
					((CultivationSpecialityBase)(this)).u_ComIcon_SingRectTransform
				},
				{
					1,
					((CultivationSpecialityBase)(this)).u_ComIcon_DanceRectTransform
				},
				{
					2,
					((CultivationSpecialityBase)(this)).u_ComIcon_GameRectTransform
				},
				{
					3,
					((CultivationSpecialityBase)(this)).u_ComIcon_TalkRectTransform
				}
			};
			((CultivationSpeciality)(this)).SetSpecialityComponentActive((((byte)(0))) != 0);
		}

		private void SetSpecialityComponentActive(bool active)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, RectTransform>.Enumerator enumerator = _specialityComponents.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							}
							break;
						}
						var (num3, _) = enumerator.Current;
						((CultivationSpeciality)(this)).SetSpecialityComponentActive((num3), ((active ? ((byte)1) : ((byte)0))) != 0);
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

		private void SetSpecialityComponentActive(int specialityType, bool active)
		{
			int num = 0;
			RectTransform value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_specialityComponents.TryGetValue(specialityType, out value))
					{
						return;
					}
					break;
				case 1:
					((GameObject)(((UnityEngine.Component)(value)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		public void Update(cfg.Cultivation.ESpecialityType type, int level)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((level > 0) ? 0 : 1);
					break;
				case 1:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				case 0:
					((UIBase)(this)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((CultivationSpeciality)(this)).Update((cfg.Cultivation.ESpecialityType)((int)type), (level), (((byte)(1))) != 0);
					return;
				}
			}
		}

		public void Update(cfg.Cultivation.ESpecialityType type, int level, bool isActive)
		{
			_type = type;
			_level = level;
			((CultivationSpeciality)(this)).UpdateSpeciality();
			((CultivationSpeciality)(this)).UpdateActiveState(((isActive ? ((byte)1) : ((byte)0))) != 0);
		}

		private void UpdateSpeciality()
		{
			((CultivationSpeciality)(this)).SetSpecialityComponentActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((CultivationSpeciality)(this)).SetSpecialityComponentActive(((int)_type), (((byte)(1))) != 0);
			((TMP_Text)(((CultivationSpecialityBase)(this)).u_ComText_LevelTextMeshProUGUI)).text = (string)(_level.ToString());
		}

		public void UpdateActiveState(bool isActive)
		{
			((GameObject)(((UnityEngine.Component)(((CultivationSpecialityBase)(this)).u_ComImg_ActiveRectTransform)).gameObject)).Active(((isActive ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CultivationSpecialityBase)(this)).u_ComImg_InactiveRectTransform)).gameObject)).Active(((((isActive ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
