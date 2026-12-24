namespace VGame.YIUI.Common
{
	public sealed class Item_OptionCard : Item_OptionCardBase, IUIBasePoolable
	{
		private cfg.Cultivation.ESpecialityType _type;

		public void OnRelease()
		{
		}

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

		public void Update(cfg.Cultivation.ESpecialityType type, int level)
		{
						goto __obf_state_1268_default;
			__obf_state_1268_1:
				((TMP_Text)(((Item_OptionCardBase)(this)).u_ComText_LevelTextMeshProUGUI)).text = (string)(level.ToString());
				goto IL_001a;
			__obf_state_1268_default:
				_type = type;
				if ((UnityEngine.Object)(((Item_OptionCardBase)(this)).u_ComText_LevelTextMeshProUGUI) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1268_1;
				}
				goto IL_001a;
			__obf_state_1268_2:
				{
					((Item_OptionCard)(this)).RefreshIcon();
					return;
				}
			IL_001a:
				goto __obf_state_1268_2;


		}

		private void RefreshIcon()
		{
			Item_OptionCard.SetIconActive((Image)(((Item_OptionCardBase)(this)).u_ComIcon_SingImage), (((_type == (cfg.Cultivation.ESpecialityType)(0)) ? ((byte)1) : ((byte)0))) != 0);
			Item_OptionCard.SetIconActive((Image)(((Item_OptionCardBase)(this)).u_ComIcon_DanceImage), (((_type == (cfg.Cultivation.ESpecialityType)(1)) ? ((byte)1) : ((byte)0))) != 0);
			Item_OptionCard.SetIconActive((Image)(((Item_OptionCardBase)(this)).u_ComIcon_GameImage), (((_type == (cfg.Cultivation.ESpecialityType)2) ? ((byte)1) : ((byte)0))) != 0);
			Item_OptionCard.SetIconActive((Image)(((Item_OptionCardBase)(this)).u_ComIcon_TalkImage), (((_type == (cfg.Cultivation.ESpecialityType)3) ? ((byte)1) : ((byte)0))) != 0);
		}

		private static void SetIconActive(Image icon, bool active)
		{
						goto __obf_state_1269_default;
			__obf_state_1269_1:
				if (((GameObject)(((UnityEngine.Component)(icon)).gameObject)).activeSelf != active)
				{
					goto __obf_state_1269_0;
				}
				return;
			__obf_state_1269_default:
				if ((UnityEngine.Object)(icon) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1269_1;
			__obf_state_1269_0:
				((GameObject)(((UnityEngine.Component)(icon)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
				return;


		}
	}
}
