namespace VGame.YIUI.ReflectionCardShop
{
	public sealed class Item_BasicContentText : Item_BasicContentTextBase, IUIBasePoolable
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

		public void OnRelease()
		{
			Image image = default;
			TextMeshProUGUI textMeshProUGUI = default;
						goto __obf_state_267_default;
			__obf_state_267_4:
				((GameObject)(((UnityEngine.Component)(image)).gameObject)).SetActive((((byte)(0))) != 0);
				return;
			__obf_state_267_2:
				if ((UnityEngine.Object)(((Item_BasicContentTextBase)(this)).u_ComImg_PointRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_267_0;
				}
				return;
			__obf_state_267_3:
				((TMP_Text)(textMeshProUGUI)).text = (string)("");
				goto IL_00a0;
			__obf_state_267_default:
				if ((UnityEngine.Object)(((Item_BasicContentTextBase)(this)).u_ComTxt_BasicContentRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_267_5;
				}
				goto IL_00a0;
			__obf_state_267_0:
				image = ((UnityEngine.Component)(((Item_BasicContentTextBase)(this)).u_ComImg_PointRectTransform)).GetComponent<Image>();
				if ((UnityEngine.Object)(image) != (UnityEngine.Object)(null))
				{
					goto __obf_state_267_4;
				}
				return;
			__obf_state_267_5:
				{
					textMeshProUGUI = ((UnityEngine.Component)(((Item_BasicContentTextBase)(this)).u_ComTxt_BasicContentRectTransform)).GetComponent<TextMeshProUGUI>();
					if ((UnityEngine.Object)(textMeshProUGUI) != (UnityEngine.Object)(null))
					{
						goto __obf_state_267_3;
					}
					goto IL_00a0;
				}
			IL_00a0:
				goto __obf_state_267_2;


		}
	}
}
