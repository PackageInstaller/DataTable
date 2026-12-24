namespace VGame.YIUI.BoardEditorPanel
{
	public sealed class Tips_Character : Tips_CharacterBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Hide>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Tips_Character <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Tips_Character tips_Character = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							tips_Character.bLogicShow = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Tips_CharacterBase)(tips_Character)).u_ComUIAnimationAdapter)).PlayByCustomAnimEvent((string)("Hide")))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_013d;
						case 0:
							((ETTask)(eTTask)).GetResult();
							if (!tips_Character.bLogicShow)
							{
								num2 = 2;
								continue;
							}
							break;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_013d;
						case 2:
							{
								((GameObject)(tips_Character.OwnerGameObject)).SetActive((((byte)(0))) != 0);
								break;
							}
							IL_013d:
							num2 = 0;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Show>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Tips_Character <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Tips_Character tips_Character = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f8;
						default:
							tips_Character.bLogicShow = (byte)(1) != 0;
							((GameObject)(tips_Character.OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Tips_CharacterBase)(tips_Character)).u_ComUIAnimationAdapter)).PlayByCustomAnimEvent((string)("Show")))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00f8;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00f8:
							num2 = 2;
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

		protected bool bLogicShow;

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

		[AsyncStateMachine(typeof(<Show>d__6))]
		public unsafe ETTask Show()
		{
			<Show>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<Hide>d__7))]
		public unsafe ETTask Hide()
		{
			<Hide>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public FP GetAttrValue(Dictionary<cfg.numeric.ENumericId, FP> dic, cfg.numeric.ENumericId id)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return dic[id];
				case 0:
					return (FP)(ExprUtility.Multiply((-1691519837), (0)));
				}
				num = (dic.ContainsKey(id) ? 2 : 0);
			}
		}

		public string GetAttrStr(TeamAttrBuildReult result, int configID, cfg.numeric.ENumericId nid)
		{
			int num = 3;
			FP fP = default;
			string text = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((!(fP) > ((FP)(0))) ? 1 : 2);
					continue;
				case 2:
					return ZString.Format((string)("<color=#fffe72ff>{0}</color> <color=#7ff0a3ff>(+{1})</color>"), (string)(text), (string)(text2));
				case 1:
					return ZString.Format((string)("<color=#fffe72ff>{0}</color> <color=#ff4ba3ff>({1})</color>"), (string)(text), (string)(text2));
				}
				Dictionary<cfg.numeric.ENumericId, FP> dictionary = result.result[configID];
				Dictionary<cfg.numeric.ENumericId, FP> dictionary2 = result.baseResult[configID];
				FP fP2 = ((Tips_Character)(this)).GetAttrValue((Dictionary<cfg.numeric.ENumericId, FP>)(dictionary), (cfg.numeric.ENumericId)((int)nid));
				FP fP3 = ((Tips_Character)(this)).GetAttrValue((Dictionary<cfg.numeric.ENumericId, FP>)(dictionary2), (cfg.numeric.ENumericId)((int)nid));
				fP = (fP2) - (fP3);
				text = BattleAPI.GetNumericFinalValueStr((cfg.numeric.ENumericId)((int)nid), (fP2));
				text2 = BattleAPI.GetNumericFinalValueStr((cfg.numeric.ENumericId)((int)nid), (fP));
				if ((fP) == ((FP)(ExprUtility.Multiply((-1691519837), (0)))))
				{
					return text;
				}
				num = 0;
			}
		}

		public unsafe void SetData(int configID, BattleBuildConf curBattleConf)
		{
			int num = 4;
			Dictionary<cfg.numeric.ENumericId, FP> dictionary = default;
			cfg.numeric.ENumericId[] array = default;
			int num3 = default;
			cfg.Cultivation.EAttributeType[] array2 = default;
			cfg.Cultivation.AttributeGrade attributeGrade = default;
			TextMeshProUGUI[] array3 = default;
			TeamAttrBuildReult teamAttrBuildReult = default;
			CCharacterAttrShowConf current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					FP fP = ((Tips_Character)(this)).GetAttrValue((Dictionary<cfg.numeric.ENumericId, FP>)(dictionary), (cfg.numeric.ENumericId)((int)array[num3]));
					CultivationUtil.TryGetAttributeGrade((cfg.Cultivation.EAttributeType)((int)array2[num3]), (((FP*)((nint)(&fP)))->AsInt()), out attributeGrade);
					string text = BattleAPI.GetNumericFinalValueStr((cfg.numeric.ENumericId)((int)array[num3]), (fP));
					string text2 = UnityEngine.ColorUtility.ToHtmlStringRGBA((CultivationViewUtil.GetAttributeGradeTextColor((cfg.Cultivation.EAttributeGradeType)((int)((cfg.Cultivation.AttributeGrade)(attributeGrade)).GradeType))));
					((TMP_Text)(array3[num3])).SetText((string)(ZString.Format((string)("<color=#{0}>{1}</color>  ({2})"), (string)(text2), (string)(((cfg.Cultivation.AttributeGrade)(attributeGrade)).Name), (string)(text))), (((byte)(1))) != 0);
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00eb;
				}
				case 5:
					num = ((num3 >= 3) ? 1 : 0);
					break;
				case 2:
					((GameObject)(OwnerGameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 3:
				{
					dictionary = teamAttrBuildReult.result[configID];
					cfg.numeric.ENumericId[] array4 = new cfg.numeric.ENumericId[3];
					EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array4, __ldtoken(<PrivateImplementationDetails>.F8ABFC3E825B83215F20F675570FAB81969DB869469B509482D7AADAEBA17063), 12, 29, -705726329);
					array = array4;
					cfg.Cultivation.EAttributeType[] array5 = new cfg.Cultivation.EAttributeType[3];
					array5[1] = (cfg.Cultivation.EAttributeType)(1);
					array5[2] = (cfg.Cultivation.EAttributeType)2;
					array2 = array5;
					TextMeshProUGUI[] array6 = new TextMeshProUGUI[3];
					array6[0] = ((Tips_CharacterBase)(this)).u_ComCAttr1TextMeshProUGUI;
					array6[1] = ((Tips_CharacterBase)(this)).u_ComCAttr2TextMeshProUGUI;
					array6[2] = ((Tips_CharacterBase)(this)).u_ComCAttr3TextMeshProUGUI;
					array3 = array6;
					num3 = 0;
					goto IL_00eb;
				}
				default:
				{
					TeamPresetComponent teamPresetComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
					TraceRt.ViewEnter((0x21C950E9 ^ 904398655));
					TeamAttrBuildReult teamAttrBuildReult2 = BattleAPI.GetAttrData((TeamPresetComponent)(teamPresetComponent), (BattleBuildConf)(curBattleConf));
					TraceRt.ViewExit();
					teamAttrBuildReult = teamAttrBuildReult2;
					num = (teamAttrBuildReult.result.ContainsKey(configID) ? 3 : 2);
					break;
				}
				case 1:
					{
						int num2 = 0;
						Transform transform = ((Transform)(((Tips_CharacterBase)(this)).u_ComAttrRectTransform)).parent;
						List<CCharacterAttrShowConf>.Enumerator enumerator = ((TbCharacterAttrShowConf)(((Tables)(CfgManager.tables)).TbCharacterAttrShowConf)).DataList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02e3:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 3:
									{
										Transform transform2 = ((Transform)(transform)).GetChild((num2));
										((GameObject)(((UnityEngine.Component)(transform2)).gameObject)).SetActive((((byte)(1))) != 0);
										TextMeshProUGUI textMeshProUGUI = ((UnityEngine.Component)(((Transform)(transform2)).Find((string)("Txt_Name")))).GetComponent<TextMeshProUGUI>();
										TextMeshProUGUI textMeshProUGUI2 = ((UnityEngine.Component)(((Transform)(transform2)).Find((string)("Value")))).GetComponent<TextMeshProUGUI>();
										((TMP_Text)(textMeshProUGUI)).SetText((string)(((CCharacterAttrShowConf)(current)).Name), (((byte)(1))) != 0);
										((TMP_Text)(textMeshProUGUI2)).SetText((string)(((Tips_Character)(this)).GetAttrStr((teamAttrBuildReult), (configID), (cfg.numeric.ENumericId)((int)((CCharacterAttrShowConf)(current)).Numeric))), (((byte)(1))) != 0);
										num2 += ExprUtility.Xor((-2097817526), (-2097817525));
										break;
									}
									case 0:
										if (num2 >= ((Transform)(((Transform)(((Tips_CharacterBase)(this)).u_ComAttrRectTransform)).parent)).childCount)
										{
											num = 4;
											continue;
										}
										goto IL_02ec;
									case 4:
										((Transform)(((GameObject)(UnityEngine.Object.Instantiate((GameObject)(((UnityEngine.Component)(((Tips_CharacterBase)(this)).u_ComAttrRectTransform)).gameObject), (Transform)(transform)))).transform)).SetAsLastSibling();
										goto IL_02ec;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_02ba;
									default:
										{
											current = enumerator.Current;
											if (((CCharacterAttrShowConf)(current)).ShowType == cfg.Board.EAttrShowType.Noraml)
											{
												num = 0;
												continue;
											}
											break;
										}
										IL_02ec:
										num = 3;
										continue;
									}
									goto IL_02e3;
									continue;
									end_IL_02ba:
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
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								((TMP_Text)(((Tips_CharacterBase)(this)).u_ComTxt_DecoTextMeshProUGUI)).SetText((teamAttrBuildReult.AttrTotalScore[configID]));
								return;
							case 2:
								((TMP_Text)(((Tips_CharacterBase)(this)).u_ComTxt_DecoTextMeshProUGUI)).SetText((ExprUtility.Multiply((-1691519837), (0))));
								return;
							}
							((TMP_Text)(((Tips_CharacterBase)(this)).u_ComAganist1TextMeshProUGUI)).SetText((string)(((Tips_Character)(this)).GetAttrStr((teamAttrBuildReult), (configID), (cfg.numeric.ENumericId)(110))), (((byte)(1))) != 0);
							((TMP_Text)(((Tips_CharacterBase)(this)).u_ComAganist2TextMeshProUGUI)).SetText((string)(((Tips_Character)(this)).GetAttrStr((teamAttrBuildReult), (configID), (cfg.numeric.ENumericId)(112))), (((byte)(1))) != 0);
							((TMP_Text)(((Tips_CharacterBase)(this)).u_ComAganist3TextMeshProUGUI)).SetText((string)(((Tips_Character)(this)).GetAttrStr((teamAttrBuildReult), (configID), (cfg.numeric.ENumericId)(116))), (((byte)(1))) != 0);
							((TMP_Text)(((Tips_CharacterBase)(this)).u_ComAganist4TextMeshProUGUI)).SetText((string)(((Tips_Character)(this)).GetAttrStr((teamAttrBuildReult), (configID), (cfg.numeric.ENumericId)(114))), (((byte)(1))) != 0);
							num = ((!teamAttrBuildReult.AttrTotalScore.ContainsKey(configID)) ? 2 : 1);
						}
					}
					IL_00eb:
					num = 5;
					break;
				}
			}
		}
	}
}
