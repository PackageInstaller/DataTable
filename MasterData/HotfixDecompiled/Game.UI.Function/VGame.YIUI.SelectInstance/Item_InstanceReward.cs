namespace VGame.YIUI.SelectInstance
{
	public sealed class Item_InstanceReward : Item_InstanceRewardBase
	{
		private CScriptRewardPreview _data;

		private Action<CScriptRewardPreview, Item_InstanceReward> _clickAction;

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
			_clickAction = null;
		}

		public void SetData(CScriptRewardPreview data)
		{
						goto __obf_state_251_default;
			__obf_state_251_0:
				((ETTask)(((Image)(((Item_InstanceRewardBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CScriptRewardPreview)(data)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
				return;
			__obf_state_251_1:
				((TMP_Text)(((Item_InstanceRewardBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(Lang.GetText((((CScriptRewardPreview)(data)).NameTextID), (((byte)(0))) != 0));
				if (!string.IsNullOrEmpty(((CScriptRewardPreview)(data)).Icon))
				{
					goto __obf_state_251_0;
				}
				return;
			__obf_state_251_default:
				_data = data;
				if (data == null)
				{
					return;
				}
				goto __obf_state_251_1;


		}

		public void SetClickCallback(Action<CScriptRewardPreview, Item_InstanceReward> clickAction)
		{
			_clickAction = clickAction;
		}

		protected override void OnEventBtnRewardClickAction()
		{
			int num = 2;
			Action<CScriptRewardPreview, Item_InstanceReward> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					action(_data, this);
					return;
				}
				Action<CScriptRewardPreview, Item_InstanceReward> clickAction = _clickAction;
				if (clickAction == null)
				{
					action = clickAction;
					num = 1;
				}
				else
				{
					action = clickAction;
					num = 0;
				}
			}
		}
	}
}
