namespace VGame.YIUI.Common
{
	public sealed class CommonStatusTips : CommonStatusTipsBase
	{
		public enum ArrowDirection
		{
			Left,
			Right,
			Down
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseTips>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CommonStatusTips <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CommonStatusTips commonStatusTips = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 4);
					ETTask eTTask = default;
					Action<bool> action = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((Animator)(((CommonStatusTipsBase)(commonStatusTips)).u_ComCommonStatusTipsAnimator)).PlayAndWaitAnimation((Animator.StringToHash((string)("Hide"))), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00d4;
						case 2:
							break;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							action((byte)(0) != 0);
							break;
						case 1:
						{
							((ETTask)(eTTask)).GetResult();
							((UIBase)(commonStatusTips)).SetActive((((byte)(0))) != 0);
							Action<bool> changeAction = commonStatusTips._changeAction;
							if (changeAction == null)
							{
								action = changeAction;
								num2 = 2;
							}
							else
							{
								action = changeAction;
								num2 = 3;
							}
							continue;
						}
						case 4:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00d4;
							}
							IL_00d4:
							num2 = 1;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private HorizontalLayoutGroup _horizontalLayoutGroup;

		private Action<bool> _changeAction;

		protected override void Initialize()
		{
			_horizontalLayoutGroup = ((UnityEngine.Component)(((CommonStatusTipsBase)(this)).u_ComNameRectTransform)).GetComponent<HorizontalLayoutGroup>();
		}

		private void RefreshNameLayout()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((CommonStatusTipsBase)(this)).u_ComNameRectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((CommonStatusTipsBase)(this)).u_ComNameRectTransform));
					return;
				}
				num = 0;
			}
		}

		protected override void OnEnable()
		{
		}

		public void OpenTips(CultivationCharacterStatusData data, int arrowDir = 0)
		{
			int num = 1;
			cfg.Cultivation.CCultivationStatus cCultivationStatus = default;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				default:
					cCultivationStatus = ((cfg.Cultivation.TbCultivationStatus)(((Tables)(CfgManager.tables)).TbCultivationStatus)).GetOrDefault((data.ID));
					num = ((cCultivationStatus == null) ? 3 : 2);
					break;
				case 5:
					text2 = CultivationViewUtil.GetMemoryCardStatusDescription((CultivationCharacterStatusData)(data));
					goto IL_014f;
				case 0:
					text2 = YIUIL10N.GetText((((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).DescriptionTextID));
					goto IL_014f;
				case 3:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				case 2:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					((UIBase)(this)).SetActive((((byte)(1))) != 0);
					((CommonStatusTips)(this)).UpdateStatusType((cfg.Cultivation.CCultivationStatus)(cCultivationStatus));
					((UIStateBinder)(((CommonStatusTipsBase)(this)).u_ComArrowDirection)).ApplyState((arrowDir));
					((TMP_Text)(((CommonStatusTipsBase)(this)).u_ComText_NameTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).NameTextID)));
					num = (CultivationUtil.IsMemoryCardStatus((CultivationCharacterStatusData)(data)) ? 5 : 0);
					break;
				case 4:
					{
						string text = (string)obj;
						((TMP_Text)(((CommonStatusTipsBase)(this)).u_ComText_DescriptionTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(1), (string)(text), (((byte)(1))) != 0);
						((CommonStatusTips)(this)).RefreshNameLayout();
						return;
					}
					IL_014f:
					obj = text2;
					num = 4;
					break;
				}
			}
		}

		public void OpenTips(cfg.Cultivation.CCultivationStatus data, int arrowDir = 0, Action<bool> changeAction = null)
		{
			int num = 6;
			Action<bool> action2 = default;
			Action<bool> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					num = 5;
					break;
				case 7:
					action2((byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
					return;
				case 3:
				{
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					Action<bool> changeAction3 = _changeAction;
					if (changeAction3 == null)
					{
						action2 = changeAction3;
						num = 0;
					}
					else
					{
						action2 = changeAction3;
						num = 7;
					}
					break;
				}
				default:
					_changeAction = changeAction;
					num = ((data == null) ? 3 : 2);
					break;
				case 2:
				{
					((UIBase)(this)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((UIBase)(this)).SetActive((((byte)(1))) != 0);
					((CommonStatusTips)(this)).UpdateStatusType((cfg.Cultivation.CCultivationStatus)(data));
					((UIStateBinder)(((CommonStatusTipsBase)(this)).u_ComArrowDirection)).ApplyState((arrowDir));
					((TMP_Text)(((CommonStatusTipsBase)(this)).u_ComText_NameTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((((cfg.Cultivation.CCultivationStatus)(data)).NameTextID)));
					string text = YIUIL10N.GetText((((cfg.Cultivation.CCultivationStatus)(data)).DescriptionTextID));
					((TMP_Text)(((CommonStatusTipsBase)(this)).u_ComText_DescriptionTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(ExprUtility.Xor((-2097817526), (-2097817525))), (string)(text), (((byte)(1))) != 0);
					Action<bool> changeAction2 = _changeAction;
					if (changeAction2 == null)
					{
						action = changeAction2;
						num = 1;
					}
					else
					{
						action = changeAction2;
						num = 4;
					}
					break;
				}
				case 4:
					action((byte)(1) != 0);
					goto case 1;
				case 5:
					((CommonStatusTips)(this)).RefreshNameLayout();
					return;
				}
			}
		}

		public void OpenTips(CItemConf itemConf, int arrowDir = 0)
		{
			switch ((itemConf == null) ? 0 : 1)
			{
			default:
				((UIBase)(this)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				break;
			case 1:
				((UIBase)(this)).SetActive((((byte)(0))) != 0);
				((UIBase)(this)).SetActive((((byte)(1))) != 0);
				((GameObject)(((UnityEngine.Component)(((Transform)(((TMP_Text)(((CommonStatusTipsBase)(this)).u_ComTxt_StatusTextMeshProUGUI)).transform)).parent)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((UIStateBinder)(((CommonStatusTipsBase)(this)).u_ComArrowDirection)).ApplyState((arrowDir));
				((TMP_Text)(((CommonStatusTipsBase)(this)).u_ComText_NameTextMeshProUGUI)).text = (string)(((CItemConf)(itemConf)).Name);
				((TMP_Text)(((CommonStatusTipsBase)(this)).u_ComText_DescriptionTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(1), (string)(((CItemConf)(itemConf)).Desc), (((byte)(1))) != 0);
				break;
			}
		}

		public void OpenTips(string title, string desc, int arrowDir = 0)
		{
						goto __obf_state_1208_default;
			__obf_state_1208_3:
				((UIBase)(this)).SetActive((((byte)(0))) != 0);
				return;
			__obf_state_1208_2:
				if (string.IsNullOrEmpty(desc))
				{
					goto __obf_state_1208_3;
				}
				goto IL_0035;
			__obf_state_1208_default:
				if (string.IsNullOrEmpty(title))
				{
					goto __obf_state_1208_2;
				}
				goto IL_0035;
			__obf_state_1208_1:
				{
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					((UIBase)(this)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Transform)(((TMP_Text)(((CommonStatusTipsBase)(this)).u_ComTxt_StatusTextMeshProUGUI)).transform)).parent)).gameObject)).SetActive((((byte)(0))) != 0);
					((UIStateBinder)(((CommonStatusTipsBase)(this)).u_ComArrowDirection)).ApplyState((arrowDir));
					((TMP_Text)(((CommonStatusTipsBase)(this)).u_ComText_NameTextMeshProUGUI)).text = (string)(title);
					((TMP_Text)(((CommonStatusTipsBase)(this)).u_ComText_DescriptionTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(ExprUtility.Xor((-2097817526), (-2097817525))), (string)(desc), (((byte)(1))) != 0);
					return;
				}
			IL_0035:
				goto __obf_state_1208_1;


		}

		public void SetArrowDir(int arrowDir)
		{
			((UIStateBinder)(((CommonStatusTipsBase)(this)).u_ComArrowDirection)).ApplyState((arrowDir));
		}

		public void OpenTips(MemoryCardStatusData data, int arrowDir = 0)
		{
			int num = ((data != null) ? 1 : 2);
			cfg.MemoryCard.CMemoryCardEffect cMemoryCardEffect = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UIBase)(this)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 1:
					cMemoryCardEffect = ((cfg.MemoryCard.TbMemoryCardEffect)(((Tables)(CfgManager.tables)).TbMemoryCardEffect)).GetOrDefault((((MemoryCardStatusData)(data)).ID));
					num = ((cMemoryCardEffect == null) ? 0 : 3);
					break;
				default:
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					return;
				case 3:
				{
					((UIBase)(this)).SetActive((((byte)(0))) != 0);
					((UIBase)(this)).SetActive((((byte)(1))) != 0);
					((UIStateBinder)(((CommonStatusTipsBase)(this)).u_ComArrowDirection)).ApplyState((arrowDir));
					((GameObject)(((UnityEngine.Component)(((Transform)(((TMP_Text)(((CommonStatusTipsBase)(this)).u_ComTxt_StatusTextMeshProUGUI)).transform)).parent)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((TMP_Text)(((CommonStatusTipsBase)(this)).u_ComTxt_StatusTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((410051)));
					string text = ZString.Format((string)("{0} Lv.{1}"), (string)(YIUIL10N.GetText((((cfg.MemoryCard.CMemoryCardEffect)(cMemoryCardEffect)).NameTextID))), (((MemoryCardStatusData)(data)).Grade));
					((TMP_Text)(((CommonStatusTipsBase)(this)).u_ComText_NameTextMeshProUGUI)).text = (string)(text);
					string text2 = ((CommonStatusTips)(this)).GetMemoryCardStatusDescription((MemoryCardStatusData)(data));
					string text3 = YIUIL10N.GetText((410050));
					text2 = ZString.Format((string)("{0}\n{1}"), (string)(text3), (string)(text2));
					((TMP_Text)(((CommonStatusTipsBase)(this)).u_ComText_DescriptionTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(ExprUtility.Xor((-2097817526), (-2097817525))), (string)(Lang.ConvertPAndHTags((string)(text2))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((CommonStatusTips)(this)).RefreshNameLayout();
					return;
				}
				}
			}
		}

		private void UpdateStatusType(cfg.Cultivation.CCultivationStatus statusCfg)
		{
			CCultivationStatusTypeName cCultivationStatusTypeName = default;
						goto __obf_state_1209_default;
			__obf_state_1209_2:
				cCultivationStatusTypeName = ((CommonStatusTips)(this)).GetStatusTypeNameConfig((cfg.Cultivation.CultivateStatusTypeBase)(((cfg.Cultivation.CCultivationStatus)(statusCfg)).StatusType));
				if (cCultivationStatusTypeName != null)
				{
					goto __obf_state_1209_1;
				}
				return;
			__obf_state_1209_default:
				((GameObject)(((UnityEngine.Component)(((Transform)(((TMP_Text)(((CommonStatusTipsBase)(this)).u_ComTxt_StatusTextMeshProUGUI)).transform)).parent)).gameObject)).SetActive((((byte)(0))) != 0);
				if (statusCfg != null)
				{
					goto __obf_state_1209_2;
				}
				return;
			__obf_state_1209_1:
				if (((CCultivationStatusTypeName)(cCultivationStatusTypeName)).NameTextID != 0)
				{
					goto __obf_state_1209_0;
				}
				return;
			__obf_state_1209_0:
				((GameObject)(((UnityEngine.Component)(((Transform)(((TMP_Text)(((CommonStatusTipsBase)(this)).u_ComTxt_StatusTextMeshProUGUI)).transform)).parent)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				((TMP_Text)(((CommonStatusTipsBase)(this)).u_ComTxt_StatusTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((((CCultivationStatusTypeName)(cCultivationStatusTypeName)).TypeNameTextID)));
				return;


		}

		[AsyncStateMachine(typeof(<CloseTips>d__13))]
		public unsafe ETTask CloseTips()
		{
			<CloseTips>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private CCultivationStatusTypeName GetStatusTypeNameConfig(cfg.Cultivation.CultivateStatusTypeBase statusType)
		{
			switch (0)
			{
			default:
			{
				List<CCultivationStatusTypeName>.Enumerator enumerator = ((TbCultivationStatusTypeName)(((Tables)(CfgManager.tables)).TbCultivationStatusTypeName)).DataList.GetEnumerator();
				try
				{
					CCultivationStatusTypeName current = default;
					while (true)
					{
						IL_006a:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								return current;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_0046;
							}
							current = enumerator.Current;
							if (((CCultivationStatusTypeName)(current)).CultivateStatusType.GetType() == statusType.GetType())
							{
								num = 1;
								continue;
							}
							goto IL_006a;
							continue;
							end_IL_0046:
							break;
						}
						break;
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
				switch (0)
				{
				default:
					Log.Error((string)(ZString.Format((string)("类型{0}未在表中配置"), (System.Type)(statusType.GetType()))));
					return null;
				}
			}
			}
		}

		private unsafe string GetMemoryCardStatusDescription(MemoryCardStatusData data)
		{
			switch (0)
			{
			default:
			{
				Utf8ValueStringBuilder utf8ValueStringBuilder = ZString.CreateUtf8StringBuilder();
				try
				{
					int num = 5;
					int num2 = default;
					string text = default;
					while (true)
					{
						switch (num)
						{
						default:
							num2 = 0;
							goto IL_009f;
						case 7:
							num = ((num2 != ExprUtility.Subtract((((MemoryCardStatusData)(data)).EffectList.Count), (1))) ? 3 : 0);
							break;
						case 4:
							text = CultivationViewUtil.GetMemoryCardEffectDescription((Cfg.Memorycard.StateEffectType)((int)((MemoryCardStatusEffectData)(((MemoryCardStatusData)(data)).EffectList[num2])).Type), (((MemoryCardStatusEffectData)(((MemoryCardStatusData)(data)).EffectList[num2])).Value), (((byte)(1))) != 0);
							if (!string.IsNullOrEmpty(text))
							{
								num = 7;
								break;
							}
							goto IL_0126;
						case 2:
							num2 += 1;
							goto IL_009f;
						case 0:
							((Utf8ValueStringBuilder*)((nint)(&utf8ValueStringBuilder)))->Append((string)(text));
							goto IL_0126;
						case 1:
							num = ((num2 >= ((MemoryCardStatusData)(data)).EffectList.Count) ? 6 : 4);
							break;
						case 3:
							((Utf8ValueStringBuilder*)((nint)(&utf8ValueStringBuilder)))->Append((string)(ZString.Concat((string)(text), (string)("\n"))));
							goto IL_0126;
						case 6:
							{
								return utf8ValueStringBuilder.ToString();
							}
							IL_009f:
							num = 1;
							break;
							IL_0126:
							num = 2;
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)utf8ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}
	}
}
