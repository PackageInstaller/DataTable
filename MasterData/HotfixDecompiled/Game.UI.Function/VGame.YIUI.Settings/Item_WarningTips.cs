namespace VGame.YIUI.Settings
{
	public sealed class Item_WarningTips : Item_WarningTipsBase
	{
		private const int WarningInfoTextID = 301012;

		protected override void Initialize()
		{
			((TMP_Text)(((Item_WarningTipsBase)(this)).u_ComTxt_InfoTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((301012)));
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

		public void SetVisible(bool visible)
		{
						goto __obf_state_245_default;
			__obf_state_245_1:
				((GameObject)(OwnerGameObject)).SetActive(((visible ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_245_0:
				if (((GameObject)(OwnerGameObject)).activeSelf != visible)
				{
					goto __obf_state_245_1;
				}
				return;
			__obf_state_245_default:
				if ((UnityEngine.Object)(OwnerGameObject) != (UnityEngine.Object)(null))
				{
					goto __obf_state_245_0;
				}
				return;


		}
	}
}
