namespace VGame.YIUI.CultivationMain
{
	public sealed class CultivationCharacterScheduleStatus : CultivationCharacterScheduleStatusBase
	{
		private CultivationCharacterData _data;

		private Action<CultivationCharacterScheduleStatus> _clickAction;

		private Func<CultivationCharacterScheduleStatus, bool> _queryAction;

		public CultivationCharacterData Data => _data;

		public void Update(CultivationCharacterData data, Action<CultivationCharacterScheduleStatus> clickAction)
		{
			int num = ((data != null) ? 1 : 2);
			while (true)
			{
				switch (num)
				{
				case 1:
					_data = data;
					_clickAction = clickAction;
					num = ((!((CultivationCharacterData)(data)).IsScheduledAny()) ? 0 : 3);
					break;
				case 0:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				default:
					Log.Error((string)("CultivationCharacterScheduleStatus::Update: data is null"));
					((UIBase)(this)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 3:
					((UIBase)(this)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((CultivationCharacterScheduleStatus)(this)).UpdateStatus(((((CultivationCharacterData)(data)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(8)) ? ((byte)1) : ((byte)0))) != 0, ((((CultivationCharacterData)(data)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2)) ? ((byte)1) : ((byte)0))) != 0, ((((CultivationCharacterData)(data)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(ExprUtility.Add((2018297415), (-2018297411)))) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			}
		}

		private void UpdateStatus(bool isRest, bool hasLive, bool hasTraining)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((GameObject)(((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(((CultivationCharacterScheduleStatusBase)(this)).u_ComLiveNomalRectTransform)).transform)).parent)).gameObject)).Active((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(((CultivationCharacterScheduleStatusBase)(this)).u_ComTrainingNomalRectTransform)).transform)).parent)).gameObject)).Active((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(((CultivationCharacterScheduleStatusBase)(this)).u_ComRestNomalRectTransform)).transform)).parent)).gameObject)).Active((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				default:
					((GameObject)(((UnityEngine.Component)(((CultivationCharacterScheduleStatusBase)(this)).u_ComLiveSlectedRectTransform)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((CultivationCharacterScheduleStatusBase)(this)).u_ComTrainingSlectedRectTransform)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((CultivationCharacterScheduleStatusBase)(this)).u_ComRestSlectedRectTransform)).gameObject)).Active((((byte)(0))) != 0);
					num = (isRest ? 2 : 1);
					break;
				case 1:
					((GameObject)(((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(((CultivationCharacterScheduleStatusBase)(this)).u_ComLiveNomalRectTransform)).transform)).parent)).gameObject)).Active(((hasLive ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(((CultivationCharacterScheduleStatusBase)(this)).u_ComTrainingNomalRectTransform)).transform)).parent)).gameObject)).Active(((hasTraining ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(((CultivationCharacterScheduleStatusBase)(this)).u_ComRestNomalRectTransform)).transform)).parent)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			}
		}

		public void UpdatePosition(Transform root)
		{
						goto __obf_state_781_default;
			__obf_state_781_default:
				if ((UnityEngine.Object)(root) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_781_2;
			__obf_state_781_2:
				if (_data == null)
				{
					return;
				}
				goto __obf_state_781_1;
			__obf_state_781_1:
				((RectTransform)(OwnerRectTransform)).anchoredPosition = (CultivationHeadHudLayout.GetSlotAnchoredPosition((_data.Position), (EHeadHudSlot)(2), (Transform)(root), (((byte)(0))) != 0, (((byte)(0))) != 0));
				return;


		}

		protected override void OnEventOnClickAction()
		{
			int num = 0;
			Action<CultivationCharacterScheduleStatus> action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					action(this);
					return;
				}
				Action<CultivationCharacterScheduleStatus> clickAction = _clickAction;
				if (clickAction == null)
				{
					action = clickAction;
					num = 1;
				}
				else
				{
					action = clickAction;
					num = 2;
				}
			}
		}
	}
}
