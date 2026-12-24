namespace VGame.Battle.Model
{
	public static class UIHelper
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public TipsWildcardContext c;

			internal string <ApplyTipsWildcards>b__0(Match m)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_000b;
				}
				goto IL_0142;
				IL_0142:
				num = 1;
				goto IL_000b;
				IL_000b:
				string text = default;
				while (true)
				{
					switch (num)
					{
					case 5:
						if (c.HasValueChange)
						{
							num = 3;
							continue;
						}
						return "";
					case 4:
						num = ((text == "ValueChange_tips") ? 5 : 8);
						continue;
					case 2:
						return UIHelper.GetStatusTips((c));
					case 3:
						return c.ValueChange.ToString();
					case 1:
						text = ((Capture)(((GroupCollection)(((Match)(m)).Groups))[(1)])).Value;
						num = ((!(text == "spname_tips")) ? 4 : 7);
						continue;
					case 8:
						num = ((text == "Status_tips") ? 2 : 6);
						continue;
					case 7:
						return UIHelper.GetSpNameTips((c));
					case 6:
						return ((Capture)(m)).Value;
					}
					break;
				}
				TraceRt.E0((299764418));
				goto IL_0142;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass9_0
		{
			public bool completed;

			public ETTask<bool> tcs;

			public Action<bool> complete;

			internal void <ShowMessageBoxAsync>b__0(bool result)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (completed)
						{
							return;
						}
						break;
					case 0:
						completed = (byte)(1) != 0;
						((ETTask<bool>)(tcs)).SetResult(((result ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					num = 0;
				}
			}

			internal void <ShowMessageBoxAsync>b__1(MessageBoxCallbackData data)
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					complete(data.style == (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525)));
					return;
				}
				TraceRt.E0((471421837));
				goto IL_0029;
			}

			internal void <ShowMessageBoxAsync>b__2()
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					complete((byte)(0) != 0);
					return;
				}
				TraceRt.E0((513092738));
				goto IL_0029;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ShowMessageBoxAsync>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public string content;

			public MessageBoxStyle style;

			public MessageBoxType type;

			public string okLabel;

			public string cancelLabel;

			public bool enableUIBlur;

			public BtnColor okButtonColor;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 21 : 1);
					MessageBoxData messageBoxData24 = default;
					MessageBoxData messageBoxData26 = default;
					int num6 = default;
					MessageBoxData messageBoxData10 = default;
					MessageBoxData messageBoxData11 = default;
					object obj = default;
					MessageBoxData messageBoxData34 = default;
					MessageBoxData messageBoxData33 = default;
					int num10 = default;
					<>c__DisplayClass9_0 obj6 = default;
					Action<MessageBoxCallbackData> action5 = default;
					object obj5 = default;
					MessageBoxData messageBoxData18 = default;
					MessageBoxData messageBoxData16 = default;
					MessageBoxData messageBoxData20 = default;
					MessageBoxData messageBoxData22 = default;
					System.Action action4 = default;
					MessageBoxData messageBoxData14 = default;
					MessageBoxData messageBoxData13 = default;
					object obj3 = default;
					int num4 = default;
					MessageBoxData messageBoxData8 = default;
					MessageBoxData messageBoxData6 = default;
					MessageBoxData messageBoxData28 = default;
					MessageBoxData messageBoxData30 = default;
					int num8 = default;
					ETTask<bool> eTTask = default;
					Action<MessageBoxCallbackData> action2 = default;
					MessageBoxData messageBoxData4 = default;
					MessageBoxData messageBoxData2 = default;
					while (true)
					{
						MessageBoxData messageBoxData23;
						MessageBoxData messageBoxData25;
						int num5;
						MessageBoxData messageBoxData35;
						MessageBoxData messageBoxData36;
						object obj7;
						MessageBoxData messageBoxData15;
						MessageBoxData messageBoxData17;
						object obj4;
						MessageBoxData messageBoxData31;
						MessageBoxData messageBoxData32;
						int num9;
						MessageBoxData messageBoxData5;
						MessageBoxData messageBoxData7;
						int num3;
						MessageBoxData messageBoxData27;
						MessageBoxData messageBoxData29;
						int num7;
						MessageBoxData messageBoxData9;
						MessageBoxData messageBoxData12;
						object obj2;
						MessageBoxData messageBoxData;
						MessageBoxData messageBoxData3;
						Action<MessageBoxCallbackData> action;
						MessageBoxData messageBoxData19;
						MessageBoxData messageBoxData21;
						System.Action action3;
						switch (num2)
						{
						case 5:
							messageBoxData23 = messageBoxData24;
							messageBoxData25 = messageBoxData26;
							num5 = TraceRt.WI((num6), (61038755));
							goto IL_049a;
						case 11:
							messageBoxData35 = messageBoxData10;
							messageBoxData36 = messageBoxData11;
							obj7 = obj;
							TraceRt.WO((obj7), (237265358));
							goto IL_04e2;
						case 10:
							messageBoxData35 = messageBoxData34;
							messageBoxData33.type = (MessageBoxType)num10;
							messageBoxData36 = messageBoxData35;
							obj7 = okLabel;
							if (TraceRt.On)
							{
								obj = obj7;
								messageBoxData11 = messageBoxData36;
								messageBoxData10 = messageBoxData35;
								num2 = 11;
								continue;
							}
							goto IL_04e2;
						default:
							obj6 = new <>c__DisplayClass9_0();
							obj6.tcs = ETTask<bool>.Create((((byte)(1))) != 0);
							obj6.completed = (byte)(0) != 0;
							obj6.complete = obj6.<ShowMessageBoxAsync>b__0;
							action5 = obj6.<ShowMessageBoxAsync>b__1;
							messageBoxData15 = new MessageBoxData();
							messageBoxData17 = messageBoxData15;
							obj4 = content;
							if (TraceRt.On)
							{
								obj5 = obj4;
								messageBoxData18 = messageBoxData17;
								messageBoxData16 = messageBoxData15;
								num2 = 13;
								continue;
							}
							goto IL_042e;
						case 13:
							messageBoxData15 = messageBoxData16;
							messageBoxData17 = messageBoxData18;
							obj4 = obj5;
							TraceRt.WO((obj4), (466100951));
							goto IL_042e;
						case 8:
							messageBoxData31 = messageBoxData34;
							messageBoxData32 = messageBoxData33;
							num9 = TraceRt.WI((num10), (351788176));
							goto IL_04be;
						case 9:
							messageBoxData23 = messageBoxData20;
							messageBoxData22.onDismiss = action4;
							messageBoxData25 = messageBoxData23;
							num5 = (int)style;
							if (TraceRt.On)
							{
								num6 = num5;
								messageBoxData26 = messageBoxData25;
								messageBoxData24 = messageBoxData23;
								num2 = 5;
								continue;
							}
							goto IL_049a;
						case 12:
							messageBoxData5 = messageBoxData14;
							messageBoxData13.cancelLabel = (string)obj3;
							messageBoxData7 = messageBoxData5;
							num3 = (enableUIBlur ? 1 : 0);
							if (TraceRt.On)
							{
								num4 = num3;
								messageBoxData8 = messageBoxData7;
								messageBoxData6 = messageBoxData5;
								num2 = 4;
								continue;
							}
							goto IL_052a;
						case 6:
						{
							MessageBoxData messageBoxData37 = messageBoxData28;
							messageBoxData30.okButtonColor = (BtnColor)num8;
							MessageBoxData p = messageBoxData37;
							((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(SceneUtil.FirstClientScene()), (new Evt_ShowUIPanel<MessageBoxData>
							{
								PanelName = "MessageBoxPanel",
								p1 = p
							}));
							eTTask = ((ETTask<bool>)(obj6.tcs)).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_01af;
						}
						case 14:
							messageBoxData27 = messageBoxData6;
							messageBoxData8.enableUIBlur = (byte)num4 != 0;
							messageBoxData29 = messageBoxData27;
							num7 = (int)okButtonColor;
							if (TraceRt.On)
							{
								num8 = num7;
								messageBoxData30 = messageBoxData29;
								messageBoxData28 = messageBoxData27;
								num2 = 18;
								continue;
							}
							goto IL_054e;
						case 3:
							messageBoxData9 = messageBoxData14;
							messageBoxData12 = messageBoxData13;
							obj2 = obj3;
							TraceRt.WO((obj2), (59060682));
							goto IL_0506;
						case 7:
							messageBoxData31 = messageBoxData24;
							messageBoxData26.style = (MessageBoxStyle)num6;
							messageBoxData32 = messageBoxData31;
							num9 = (int)type;
							if (TraceRt.On)
							{
								num10 = num9;
								messageBoxData33 = messageBoxData32;
								messageBoxData34 = messageBoxData31;
								num2 = 8;
								continue;
							}
							goto IL_04be;
						case 18:
							messageBoxData27 = messageBoxData28;
							messageBoxData29 = messageBoxData30;
							num7 = TraceRt.WI((num8), (92644155));
							goto IL_054e;
						case 15:
							messageBoxData = messageBoxData16;
							messageBoxData18.content = (string)obj5;
							messageBoxData3 = messageBoxData;
							action = action5;
							if (TraceRt.On)
							{
								action2 = action;
								messageBoxData4 = messageBoxData3;
								messageBoxData2 = messageBoxData;
								num2 = 17;
								continue;
							}
							goto IL_0452;
						case 0:
							messageBoxData19 = messageBoxData2;
							messageBoxData4.callback = action2;
							messageBoxData21 = messageBoxData19;
							action3 = obj6.<ShowMessageBoxAsync>b__2;
							if (TraceRt.On)
							{
								action4 = action3;
								messageBoxData22 = messageBoxData21;
								messageBoxData20 = messageBoxData19;
								num2 = 19;
								continue;
							}
							goto IL_0476;
						case 19:
							messageBoxData19 = messageBoxData20;
							messageBoxData21 = messageBoxData22;
							action3 = action4;
							TraceRt.WO((action3), (ExprUtility.Add((-553264362), (600784823))));
							goto IL_0476;
						case 2:
							messageBoxData9 = messageBoxData10;
							messageBoxData11.okLabel = (string)obj;
							messageBoxData12 = messageBoxData9;
							obj2 = cancelLabel;
							if (TraceRt.On)
							{
								obj3 = obj2;
								messageBoxData13 = messageBoxData12;
								messageBoxData14 = messageBoxData9;
								num2 = 3;
								continue;
							}
							goto IL_0506;
						case 4:
							messageBoxData5 = messageBoxData6;
							messageBoxData7 = messageBoxData8;
							num3 = TraceRt.WI((num4), (480925980));
							goto IL_052a;
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01af;
						case 16:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 17:
							messageBoxData = messageBoxData2;
							messageBoxData3 = messageBoxData4;
							action = action2;
							TraceRt.WO((action), (ExprUtility.Add((-1412179620), (1818895175))));
							goto IL_0452;
						case 20:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0476:
							action4 = action3;
							messageBoxData22 = messageBoxData21;
							messageBoxData20 = messageBoxData19;
							num2 = 9;
							continue;
							IL_0452:
							action2 = action;
							messageBoxData4 = messageBoxData3;
							messageBoxData2 = messageBoxData;
							num2 = 0;
							continue;
							IL_042e:
							obj5 = obj4;
							messageBoxData18 = messageBoxData17;
							messageBoxData16 = messageBoxData15;
							num2 = 15;
							continue;
							IL_0506:
							obj3 = obj2;
							messageBoxData13 = messageBoxData12;
							messageBoxData14 = messageBoxData9;
							num2 = 12;
							continue;
							IL_054e:
							num8 = num7;
							messageBoxData30 = messageBoxData29;
							messageBoxData28 = messageBoxData27;
							num2 = 6;
							continue;
							IL_049a:
							num6 = num5;
							messageBoxData26 = messageBoxData25;
							messageBoxData24 = messageBoxData23;
							num2 = 7;
							continue;
							IL_01af:
							num2 = 20;
							continue;
							IL_052a:
							num4 = num3;
							messageBoxData8 = messageBoxData7;
							messageBoxData6 = messageBoxData5;
							num2 = 14;
							continue;
							IL_04e2:
							obj = obj7;
							messageBoxData11 = messageBoxData36;
							messageBoxData10 = messageBoxData35;
							num2 = 2;
							continue;
							IL_04be:
							num10 = num9;
							messageBoxData33 = messageBoxData32;
							messageBoxData34 = messageBoxData31;
							num2 = 10;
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		public static Func<string, string> TipsTextPreprocessor;

		private static readonly Regex s_TipsWildcardRegex = new Regex("\\{(spname_tips|ValueChange_tips|Status_tips)\\}", (RegexOptions)8);

		public static void ShowTips(string tips, TipsMode mode = TipsMode.Static, int holdMilliseconds = 0)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((holdMilliseconds <= 0) ? 1 : 2);
					break;
				case 2:
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(SceneUtil.FirstClientScene()), (new Evt_ShowUIPanel<string, TipsMode, int>
					{
						PanelName = "TipsPanel",
						p1 = tips,
						p2 = mode,
						p3 = holdMilliseconds
					}));
					return;
				case 1:
					((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(SceneUtil.FirstClientScene()), (new Evt_ShowUIPanel<string, TipsMode>
					{
						PanelName = "TipsPanel",
						p1 = tips,
						p2 = mode
					}));
					return;
				}
			}
		}

		public static void ShowTipsLeftTop(LeftTopTipsArgs args)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0068;
			IL_0068:
			num = 6;
			goto IL_000b;
			IL_000b:
			ref LeftTopTipsArgs reference3 = default;
			object obj3 = default;
			TipsWildcardContext? tipsWildcardContext2 = default;
			object obj2 = default;
			ref LeftTopTipsArgs reference2 = default;
			while (true)
			{
				ref LeftTopTipsArgs reference;
				object obj;
				TipsWildcardContext? tipsWildcardContext;
				switch (num)
				{
				case 4:
					reference3.Tips = UIHelper.ApplyTipsWildcards((string)(obj3), (tipsWildcardContext2));
					if (TipsTextPreprocessor != null)
					{
						num = 0;
						continue;
					}
					goto IL_00a8;
				case 6:
				{
					string tips = args.Tips;
					if (!args.HasWildcardCtx)
					{
						obj2 = tips;
						reference2 = ref args;
						num = 2;
					}
					else
					{
						obj2 = tips;
						reference2 = ref args;
						num = 1;
					}
					continue;
				}
				case 0:
					args.Tips = TipsTextPreprocessor(args.Tips);
					goto IL_00a8;
				case 2:
					reference = ref reference2;
					obj = obj2;
					tipsWildcardContext = null;
					goto IL_00f3;
				case 1:
					reference = ref reference2;
					obj = obj2;
					tipsWildcardContext = args.WildcardCtx;
					goto IL_00f3;
				case 3:
					{
						((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(SceneUtil.FirstClientScene()), (new Evt_ShowUIPanel<LeftTopTipsArgs>
						{
							PanelName = "LeftTopTipsPanel",
							p1 = args
						}));
						return;
					}
					IL_00f3:
					tipsWildcardContext2 = tipsWildcardContext;
					obj3 = obj;
					reference3 = ref reference;
					num = 4;
					continue;
					IL_00a8:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((422197703));
			goto IL_0068;
		}

		public static string ApplyTipsWildcards(string text, TipsWildcardContext? ctx)
		{
			<>c__DisplayClass4_0 obj = default;
						goto __obf_state_2509_default;
			__obf_state_2509_2:
				if (!ctx.HasValue)
				{
					goto IL_003d;
				}
				goto __obf_state_2509_1;
			__obf_state_2509_default:
				obj = new <>c__DisplayClass4_0();
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_2509_2;
				}
				goto IL_003d;
			__obf_state_2509_1:
				{
					obj.c = ctx.Value;
					return ((Regex)(s_TipsWildcardRegex)).Replace((string)(text), (MatchEvaluator)(new MatchEvaluator(obj.<ApplyTipsWildcards>b__0)));
				}
			IL_003d:
				return text;


		}

		private static string GetSpNameTips(TipsWildcardContext ctx)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0037;
			IL_0037:
			num = 7;
			goto IL_000b;
			IL_000b:
			cfg.ip_character.TbIPCharacter tbIPCharacter = default;
			object result = default;
			object obj = default;
			Tables tables = default;
			while (true)
			{
				string text;
				object obj2;
				switch (num)
				{
				case 1:
					text = ((cfg.ip_character.TbIPCharacter)(tbIPCharacter)).GetCharacterName((ctx.IpId));
					if (text == null)
					{
						result = text;
						num = 8;
						continue;
					}
					goto IL_011f;
				case 6:
					tbIPCharacter = (cfg.ip_character.TbIPCharacter)obj;
					if (tbIPCharacter != null)
					{
						num = 1;
						continue;
					}
					return "";
				case 5:
				{
					Tables tables2 = CfgManager.tables;
					if (tables2 == null)
					{
						tables = tables2;
						num = 4;
					}
					else
					{
						tables = tables2;
						num = 2;
					}
					continue;
				}
				case 4:
					obj2 = null;
					goto IL_0106;
				case 2:
					obj2 = ((Tables)(tables)).TbIPCharacter;
					goto IL_0106;
				case 7:
					if (ctx.IpId == 0)
					{
						return "";
					}
					num = 5;
					continue;
				case 8:
					text = "";
					goto IL_011f;
				case 3:
					{
						return (string)result;
					}
					IL_011f:
					result = text;
					num = 3;
					continue;
					IL_0106:
					obj = obj2;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1235524405), (-1383741597))));
			goto IL_0037;
		}

		private static string GetStatusTips(TipsWildcardContext ctx)
		{
			int num;
			if (TraceRt.On)
			{
				num = 14;
				goto IL_000b;
			}
			goto IL_0140;
			IL_0140:
			num = 7;
			goto IL_000b;
			IL_000b:
			TbText tbText2 = default;
			cfg.Cultivation.CCultivationStatus cCultivationStatus = default;
			Text text = default;
			object obj4 = default;
			Tables tables3 = default;
			cfg.Cultivation.TbCultivationStatus tbCultivationStatus2 = default;
			Tables tables2 = default;
			object obj3 = default;
			while (true)
			{
				object obj;
				object obj2;
				switch (num)
				{
				case 10:
					obj = ((TbText)(tbText2)).GetOrDefault((((cfg.Cultivation.CCultivationStatus)(cCultivationStatus)).NameTextID));
					goto IL_01f3;
				case 4:
					text = (Text)obj4;
					if (text != null)
					{
						num = 0;
						continue;
					}
					return "找不到该状态";
				case 1:
					obj2 = null;
					goto IL_01b2;
				case 13:
				{
					cfg.Cultivation.TbCultivationStatus tbCultivationStatus = ((Tables)(tables3)).TbCultivationStatus;
					if (tbCultivationStatus == null)
					{
						tbCultivationStatus2 = tbCultivationStatus;
						num = 1;
					}
					else
					{
						tbCultivationStatus2 = tbCultivationStatus;
						num = 2;
					}
					continue;
				}
				case 6:
					obj = null;
					goto IL_01f3;
				case 11:
				{
					Tables tables = CfgManager.tables;
					if (tables == null)
					{
						tables2 = tables;
						num = 8;
					}
					else
					{
						tables2 = tables;
						num = 9;
					}
					continue;
				}
				case 5:
				{
					Tables tables4 = CfgManager.tables;
					if (tables4 == null)
					{
						tables3 = tables4;
						num = 12;
					}
					else
					{
						tables3 = tables4;
						num = 13;
					}
					continue;
				}
				case 2:
					obj2 = ((cfg.Cultivation.TbCultivationStatus)(tbCultivationStatus2)).GetOrDefault((ctx.StatusID));
					goto IL_01b2;
				case 3:
					cCultivationStatus = (cfg.Cultivation.CCultivationStatus)obj3;
					if (cCultivationStatus != null)
					{
						num = 11;
						continue;
					}
					return "找不到该状态";
				case 9:
				{
					TbText tbText = ((Tables)(tables2)).TbText;
					if (tbText == null)
					{
						tbText2 = tbText;
						num = 6;
					}
					else
					{
						tbText2 = tbText;
						num = 10;
					}
					continue;
				}
				case 7:
					if (ctx.HasStatus)
					{
						num = 5;
						continue;
					}
					return "";
				case 12:
					obj2 = null;
					goto IL_01b2;
				case 8:
					obj = null;
					goto IL_01f3;
				case 0:
					{
						return ((Text)(text)).Zh;
					}
					IL_01b2:
					obj3 = obj2;
					num = 3;
					continue;
					IL_01f3:
					obj4 = obj;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((109429375));
			goto IL_0140;
		}

		public static void ShowTipsLeftTop_30075(LeftTopTipsArgs args)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				args.SoundID = ExprUtility.Multiply((-306137355), (-1519430481));
				UIHelper.ShowTipsLeftTop((args));
				return;
			}
			TraceRt.E0((464356365));
			goto IL_0031;
		}

		public static void ShowMessageBox(string content, Action<MessageBoxCallbackData> callback = null, MessageBoxStyle style = MessageBoxStyle.BTN_OK, MessageBoxType type = MessageBoxType.Normal, string okLabel = "确 认", string cancelLabel = "取 消", bool enableUIBlur = true, BtnColor okButtonColor = BtnColor.Yellow, System.Action onDismiss = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 19;
				goto IL_000b;
			}
			goto IL_0066;
			IL_0066:
			num = 14;
			goto IL_000b;
			IL_000b:
			MessageBoxData messageBoxData31 = default;
			MessageBoxData messageBoxData33 = default;
			int num8 = default;
			object obj2 = default;
			MessageBoxData messageBoxData7 = default;
			MessageBoxData messageBoxData5 = default;
			MessageBoxData messageBoxData9 = default;
			MessageBoxData messageBoxData10 = default;
			Action<MessageBoxCallbackData> action2 = default;
			MessageBoxData messageBoxData13 = default;
			MessageBoxData messageBoxData12 = default;
			int num3 = default;
			object obj5 = default;
			MessageBoxData messageBoxData24 = default;
			MessageBoxData messageBoxData26 = default;
			MessageBoxData messageBoxData2 = default;
			MessageBoxData messageBoxData3 = default;
			System.Action action = default;
			MessageBoxData messageBoxData19 = default;
			MessageBoxData messageBoxData20 = default;
			int num4 = default;
			MessageBoxData messageBoxData23 = default;
			MessageBoxData messageBoxData22 = default;
			int num6 = default;
			MessageBoxData messageBoxData15 = default;
			MessageBoxData messageBoxData17 = default;
			object obj4 = default;
			while (true)
			{
				MessageBoxData messageBoxData4;
				MessageBoxData messageBoxData6;
				object obj;
				MessageBoxData messageBoxData36;
				MessageBoxData messageBoxData37;
				Action<MessageBoxCallbackData> action4;
				MessageBoxData messageBoxData8;
				MessageBoxData messageBoxData11;
				int num2;
				MessageBoxData messageBoxData27;
				MessageBoxData messageBoxData25;
				object obj6;
				MessageBoxData messageBoxData28;
				MessageBoxData messageBoxData29;
				System.Action action3;
				MessageBoxData messageBoxData34;
				MessageBoxData messageBoxData35;
				int num9;
				MessageBoxData messageBoxData30;
				MessageBoxData messageBoxData32;
				int num7;
				MessageBoxData messageBoxData18;
				MessageBoxData messageBoxData21;
				int num5;
				MessageBoxData messageBoxData14;
				MessageBoxData messageBoxData16;
				object obj3;
				switch (num)
				{
				case 2:
					messageBoxData4 = messageBoxData31;
					messageBoxData33.type = (MessageBoxType)num8;
					messageBoxData6 = messageBoxData4;
					obj = okLabel;
					if (TraceRt.On)
					{
						obj2 = obj;
						messageBoxData7 = messageBoxData6;
						messageBoxData5 = messageBoxData4;
						num = 9;
						continue;
					}
					goto IL_0357;
				case 13:
					messageBoxData36 = messageBoxData9;
					messageBoxData37 = messageBoxData10;
					action4 = action2;
					TraceRt.WO((action4), (ExprUtility.Multiply((-1636383029), (1454919864))));
					goto IL_02f1;
				case 8:
					messageBoxData8 = messageBoxData13;
					messageBoxData11 = messageBoxData12;
					num2 = TraceRt.WI((num3), (121202278));
					goto IL_0313;
				case 14:
					messageBoxData27 = new MessageBoxData();
					messageBoxData25 = messageBoxData27;
					obj6 = content;
					if (TraceRt.On)
					{
						obj5 = obj6;
						messageBoxData24 = messageBoxData25;
						messageBoxData26 = messageBoxData27;
						num = 0;
						continue;
					}
					goto IL_02d0;
				case 3:
					messageBoxData28 = messageBoxData2;
					messageBoxData29 = messageBoxData3;
					action3 = action;
					TraceRt.WO((action3), (0x7ED26CAF ^ 1639337859));
					goto IL_03df;
				case 1:
					messageBoxData34 = messageBoxData19;
					messageBoxData35 = messageBoxData20;
					num9 = TraceRt.WI((num4), (63888479));
					goto IL_039b;
				case 6:
					messageBoxData30 = messageBoxData13;
					messageBoxData12.style = (MessageBoxStyle)num3;
					messageBoxData32 = messageBoxData30;
					num7 = (int)type;
					if (TraceRt.On)
					{
						num8 = num7;
						messageBoxData33 = messageBoxData32;
						messageBoxData31 = messageBoxData30;
						num = 5;
						continue;
					}
					goto IL_0335;
				case 18:
					messageBoxData36 = messageBoxData26;
					messageBoxData24.content = (string)obj5;
					messageBoxData37 = messageBoxData36;
					action4 = callback;
					if (TraceRt.On)
					{
						action2 = action4;
						messageBoxData10 = messageBoxData37;
						messageBoxData9 = messageBoxData36;
						num = 13;
						continue;
					}
					goto IL_02f1;
				case 10:
					messageBoxData18 = messageBoxData23;
					messageBoxData21 = messageBoxData22;
					num5 = TraceRt.WI((num6), (226842486));
					goto IL_03bd;
				case 0:
					messageBoxData27 = messageBoxData26;
					messageBoxData25 = messageBoxData24;
					obj6 = obj5;
					TraceRt.WO((obj6), (251517970));
					goto IL_02d0;
				case 15:
					messageBoxData34 = messageBoxData15;
					messageBoxData17.cancelLabel = (string)obj4;
					messageBoxData35 = messageBoxData34;
					num9 = (enableUIBlur ? 1 : 0);
					if (TraceRt.On)
					{
						num4 = num9;
						messageBoxData20 = messageBoxData35;
						messageBoxData19 = messageBoxData34;
						num = 1;
						continue;
					}
					goto IL_039b;
				case 7:
					messageBoxData14 = messageBoxData5;
					messageBoxData7.okLabel = (string)obj2;
					messageBoxData16 = messageBoxData14;
					obj3 = cancelLabel;
					if (TraceRt.On)
					{
						obj4 = obj3;
						messageBoxData17 = messageBoxData16;
						messageBoxData15 = messageBoxData14;
						num = 11;
						continue;
					}
					goto IL_0379;
				case 5:
					messageBoxData30 = messageBoxData31;
					messageBoxData32 = messageBoxData33;
					num7 = TraceRt.WI((num8), (405754367));
					goto IL_0335;
				case 16:
					messageBoxData28 = messageBoxData23;
					messageBoxData22.okButtonColor = (BtnColor)num6;
					messageBoxData29 = messageBoxData28;
					action3 = onDismiss;
					if (TraceRt.On)
					{
						action = action3;
						messageBoxData3 = messageBoxData29;
						messageBoxData2 = messageBoxData28;
						num = 3;
						continue;
					}
					goto IL_03df;
				case 4:
					messageBoxData18 = messageBoxData19;
					messageBoxData20.enableUIBlur = (byte)num4 != 0;
					messageBoxData21 = messageBoxData18;
					num5 = (int)okButtonColor;
					if (TraceRt.On)
					{
						num6 = num5;
						messageBoxData22 = messageBoxData21;
						messageBoxData23 = messageBoxData18;
						num = 10;
						continue;
					}
					goto IL_03bd;
				case 11:
					messageBoxData14 = messageBoxData15;
					messageBoxData16 = messageBoxData17;
					obj3 = obj4;
					TraceRt.WO((obj3), (0x5AB8DD7C ^ 1416058559));
					goto IL_0379;
				case 17:
					messageBoxData8 = messageBoxData9;
					messageBoxData10.callback = action2;
					messageBoxData11 = messageBoxData8;
					num2 = (int)style;
					if (TraceRt.On)
					{
						num3 = num2;
						messageBoxData12 = messageBoxData11;
						messageBoxData13 = messageBoxData8;
						num = 8;
						continue;
					}
					goto IL_0313;
				case 9:
					messageBoxData4 = messageBoxData5;
					messageBoxData6 = messageBoxData7;
					obj = obj2;
					TraceRt.WO((obj), (0x4B7655D0 ^ 1152838951));
					goto IL_0357;
				case 12:
					{
						MessageBoxData messageBoxData = messageBoxData2;
						messageBoxData3.onDismiss = action;
						MessageBoxData p = messageBoxData;
						((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(SceneUtil.FirstClientScene()), (new Evt_ShowUIPanel<MessageBoxData>
						{
							PanelName = "MessageBoxPanel",
							p1 = p
						}));
						return;
					}
					IL_0357:
					obj2 = obj;
					messageBoxData7 = messageBoxData6;
					messageBoxData5 = messageBoxData4;
					num = 7;
					continue;
					IL_02d0:
					obj5 = obj6;
					messageBoxData24 = messageBoxData25;
					messageBoxData26 = messageBoxData27;
					num = 18;
					continue;
					IL_0313:
					num3 = num2;
					messageBoxData12 = messageBoxData11;
					messageBoxData13 = messageBoxData8;
					num = 6;
					continue;
					IL_0379:
					obj4 = obj3;
					messageBoxData17 = messageBoxData16;
					messageBoxData15 = messageBoxData14;
					num = 15;
					continue;
					IL_03bd:
					num6 = num5;
					messageBoxData22 = messageBoxData21;
					messageBoxData23 = messageBoxData18;
					num = 16;
					continue;
					IL_02f1:
					action2 = action4;
					messageBoxData10 = messageBoxData37;
					messageBoxData9 = messageBoxData36;
					num = 17;
					continue;
					IL_0335:
					num8 = num7;
					messageBoxData33 = messageBoxData32;
					messageBoxData31 = messageBoxData30;
					num = 2;
					continue;
					IL_039b:
					num4 = num9;
					messageBoxData20 = messageBoxData35;
					messageBoxData19 = messageBoxData34;
					num = 4;
					continue;
					IL_03df:
					action = action3;
					messageBoxData3 = messageBoxData29;
					messageBoxData2 = messageBoxData28;
					num = 12;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Multiply((1183164041), (-514794682))), (enableUIBlur ? 1 : 0));
			goto IL_0066;
		}

		[AsyncStateMachine(typeof(<ShowMessageBoxAsync>d__9))]
		public unsafe static ETTask<bool> ShowMessageBoxAsync(string content, MessageBoxStyle style = MessageBoxStyle.BTN_OK, MessageBoxType type = MessageBoxType.Normal, string okLabel = "确 认", string cancelLabel = "取 消", bool enableUIBlur = true, BtnColor okButtonColor = BtnColor.Yellow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002b;
			IL_002b:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				<ShowMessageBoxAsync>d__9 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
				obj.content = content;
				obj.style = style;
				obj.type = type;
				obj.okLabel = okLabel;
				obj.cancelLabel = cancelLabel;
				obj.enableUIBlur = enableUIBlur;
				obj.okButtonColor = okButtonColor;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
			}
			}
			TraceRt.E1((416366979), (enableUIBlur ? 1 : 0));
			goto IL_002b;
		}

		public static void ShowMessageBoxWithSubtitle(string subtitle, string content, Action<MessageBoxCallbackData> callback = null, MessageBoxStyle style = MessageBoxStyle.BTN_OK, MessageBoxType type = MessageBoxType.Normal, string title = "提示", string okLabel = "确 认", string cancelLabel = "取 消", bool enableUIBlur = true, BtnColor cancelButtonColor = BtnColor.Black, BtnColor okButtonColor = BtnColor.Yellow)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0097;
			IL_0097:
			num = 18;
			goto IL_000b;
			IL_000b:
			MessageBoxData messageBoxData39 = default;
			MessageBoxData messageBoxData41 = default;
			Action<MessageBoxCallbackData> action2 = default;
			MessageBoxData messageBoxData19 = default;
			MessageBoxData messageBoxData21 = default;
			object obj6 = default;
			MessageBoxData messageBoxData9 = default;
			MessageBoxData messageBoxData8 = default;
			int num4 = default;
			int num10 = default;
			MessageBoxData messageBoxData34 = default;
			MessageBoxData messageBoxData35 = default;
			MessageBoxData messageBoxData27 = default;
			MessageBoxData messageBoxData29 = default;
			object obj8 = default;
			object obj9 = default;
			MessageBoxData messageBoxData37 = default;
			MessageBoxData messageBoxData36 = default;
			MessageBoxData messageBoxData5 = default;
			MessageBoxData messageBoxData6 = default;
			object obj = default;
			MessageBoxData messageBoxData15 = default;
			MessageBoxData messageBoxData16 = default;
			int num5 = default;
			int num6 = default;
			MessageBoxData messageBoxData24 = default;
			MessageBoxData messageBoxData23 = default;
			int num2 = default;
			MessageBoxData messageBoxData3 = default;
			MessageBoxData messageBoxData2 = default;
			MessageBoxData messageBoxData11 = default;
			MessageBoxData messageBoxData12 = default;
			object obj2 = default;
			while (true)
			{
				MessageBoxData messageBoxData38;
				MessageBoxData messageBoxData40;
				Action<MessageBoxCallbackData> action;
				MessageBoxData messageBoxData32;
				MessageBoxData messageBoxData33;
				int num9;
				MessageBoxData messageBoxData18;
				MessageBoxData messageBoxData20;
				object obj5;
				MessageBoxData messageBoxData4;
				MessageBoxData messageBoxData7;
				int num3;
				MessageBoxData messageBoxData44;
				MessageBoxData messageBoxData45;
				object obj10;
				MessageBoxData messageBoxData10;
				MessageBoxData messageBoxData13;
				object obj3;
				MessageBoxData messageBoxData22;
				MessageBoxData messageBoxData25;
				int num7;
				MessageBoxData messageBoxData42;
				MessageBoxData messageBoxData43;
				int num11;
				MessageBoxData messageBoxData30;
				MessageBoxData messageBoxData31;
				int num8;
				MessageBoxData messageBoxData26;
				MessageBoxData messageBoxData28;
				object obj7;
				MessageBoxData messageBoxData14;
				MessageBoxData messageBoxData17;
				object obj4;
				switch (num)
				{
				case 1:
					messageBoxData38 = messageBoxData39;
					messageBoxData40 = messageBoxData41;
					action = action2;
					TraceRt.WO((action), (0x5DFC5F5F ^ 1375276387));
					goto IL_03cc;
				case 22:
					messageBoxData38 = messageBoxData19;
					messageBoxData21.content = (string)obj6;
					messageBoxData40 = messageBoxData38;
					action = callback;
					if (TraceRt.On)
					{
						action2 = action;
						messageBoxData41 = messageBoxData40;
						messageBoxData39 = messageBoxData38;
						num = 1;
						continue;
					}
					goto IL_03cc;
				case 20:
					messageBoxData32 = messageBoxData9;
					messageBoxData8.enableUIBlur = (byte)num4 != 0;
					messageBoxData33 = messageBoxData32;
					num9 = (int)cancelButtonColor;
					if (TraceRt.On)
					{
						num10 = num9;
						messageBoxData34 = messageBoxData33;
						messageBoxData35 = messageBoxData32;
						num = 0;
						continue;
					}
					goto IL_0498;
				case 11:
					messageBoxData18 = messageBoxData19;
					messageBoxData20 = messageBoxData21;
					obj5 = obj6;
					TraceRt.WO((obj5), (324327342));
					goto IL_03aa;
				case 15:
					messageBoxData4 = messageBoxData9;
					messageBoxData7 = messageBoxData8;
					num3 = TraceRt.WI((num4), (ExprUtility.Add((747283940), (-737997273))));
					goto IL_0476;
				case 12:
					messageBoxData44 = messageBoxData27;
					messageBoxData29.title = (string)obj8;
					messageBoxData45 = messageBoxData44;
					obj10 = subtitle;
					if (TraceRt.On)
					{
						obj9 = obj10;
						messageBoxData37 = messageBoxData45;
						messageBoxData36 = messageBoxData44;
						num = 14;
						continue;
					}
					goto IL_0388;
				case 17:
					messageBoxData10 = messageBoxData5;
					messageBoxData13 = messageBoxData6;
					obj3 = obj;
					TraceRt.WO((obj3), (362385263));
					goto IL_0454;
				case 23:
					messageBoxData22 = messageBoxData15;
					messageBoxData25 = messageBoxData16;
					num7 = TraceRt.WI((num5), (10819843));
					goto IL_0410;
				case 16:
					messageBoxData42 = messageBoxData39;
					messageBoxData41.callback = action2;
					messageBoxData43 = messageBoxData42;
					num11 = (int)style;
					if (TraceRt.On)
					{
						num6 = num11;
						messageBoxData24 = messageBoxData43;
						messageBoxData23 = messageBoxData42;
						num = 8;
						continue;
					}
					goto IL_03ee;
				case 14:
					messageBoxData44 = messageBoxData36;
					messageBoxData45 = messageBoxData37;
					obj10 = obj9;
					TraceRt.WO((obj10), (ExprUtility.Xor((-52787760), (-453800665))));
					goto IL_0388;
				case 10:
					messageBoxData30 = messageBoxData35;
					messageBoxData34.cancelButtonColor = (BtnColor)num10;
					messageBoxData31 = messageBoxData30;
					num8 = (int)okButtonColor;
					if (TraceRt.On)
					{
						num2 = num8;
						messageBoxData3 = messageBoxData31;
						messageBoxData2 = messageBoxData30;
						num = 2;
						continue;
					}
					goto IL_04ba;
				case 8:
					messageBoxData42 = messageBoxData23;
					messageBoxData43 = messageBoxData24;
					num11 = TraceRt.WI((num6), (ExprUtility.Add((829805293), (-639937203))));
					goto IL_03ee;
				case 7:
					messageBoxData18 = messageBoxData36;
					messageBoxData37.subtitle = (string)obj9;
					messageBoxData20 = messageBoxData18;
					obj5 = content;
					if (TraceRt.On)
					{
						obj6 = obj5;
						messageBoxData21 = messageBoxData20;
						messageBoxData19 = messageBoxData18;
						num = 11;
						continue;
					}
					goto IL_03aa;
				case 0:
					messageBoxData32 = messageBoxData35;
					messageBoxData33 = messageBoxData34;
					num9 = TraceRt.WI((num10), (364464190));
					goto IL_0498;
				case 18:
					messageBoxData26 = new MessageBoxData();
					messageBoxData28 = messageBoxData26;
					obj7 = title;
					if (TraceRt.On)
					{
						obj8 = obj7;
						messageBoxData29 = messageBoxData28;
						messageBoxData27 = messageBoxData26;
						num = 4;
						continue;
					}
					goto IL_0367;
				case 2:
					messageBoxData30 = messageBoxData2;
					messageBoxData31 = messageBoxData3;
					num8 = TraceRt.WI((num2), (0x4BCFB69D ^ 1139632087));
					goto IL_04ba;
				case 4:
					messageBoxData26 = messageBoxData27;
					messageBoxData28 = messageBoxData29;
					obj7 = obj8;
					TraceRt.WO((obj7), (58652649));
					goto IL_0367;
				case 6:
					messageBoxData22 = messageBoxData23;
					messageBoxData24.style = (MessageBoxStyle)num6;
					messageBoxData25 = messageBoxData22;
					num7 = (int)type;
					if (TraceRt.On)
					{
						num5 = num7;
						messageBoxData16 = messageBoxData25;
						messageBoxData15 = messageBoxData22;
						num = 23;
						continue;
					}
					goto IL_0410;
				case 9:
					messageBoxData14 = messageBoxData11;
					messageBoxData17 = messageBoxData12;
					obj4 = obj2;
					TraceRt.WO((obj4), (106561475));
					goto IL_0432;
				case 19:
					messageBoxData14 = messageBoxData15;
					messageBoxData16.type = (MessageBoxType)num5;
					messageBoxData17 = messageBoxData14;
					obj4 = okLabel;
					if (TraceRt.On)
					{
						obj2 = obj4;
						messageBoxData12 = messageBoxData17;
						messageBoxData11 = messageBoxData14;
						num = 9;
						continue;
					}
					goto IL_0432;
				case 21:
					messageBoxData10 = messageBoxData11;
					messageBoxData12.okLabel = (string)obj2;
					messageBoxData13 = messageBoxData10;
					obj3 = cancelLabel;
					if (TraceRt.On)
					{
						obj = obj3;
						messageBoxData6 = messageBoxData13;
						messageBoxData5 = messageBoxData10;
						num = 17;
						continue;
					}
					goto IL_0454;
				case 13:
					messageBoxData4 = messageBoxData5;
					messageBoxData6.cancelLabel = (string)obj;
					messageBoxData7 = messageBoxData4;
					num3 = (enableUIBlur ? 1 : 0);
					if (TraceRt.On)
					{
						num4 = num3;
						messageBoxData8 = messageBoxData7;
						messageBoxData9 = messageBoxData4;
						num = 15;
						continue;
					}
					goto IL_0476;
				case 5:
					{
						MessageBoxData messageBoxData = messageBoxData2;
						messageBoxData3.okButtonColor = (BtnColor)num2;
						MessageBoxData p = messageBoxData;
						((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(SceneUtil.FirstClientScene()), (new Evt_ShowUIPanel<MessageBoxData>
						{
							PanelName = "MessageBoxPanel",
							p1 = p
						}));
						return;
					}
					IL_0476:
					num4 = num3;
					messageBoxData8 = messageBoxData7;
					messageBoxData9 = messageBoxData4;
					num = 20;
					continue;
					IL_0432:
					obj2 = obj4;
					messageBoxData12 = messageBoxData17;
					messageBoxData11 = messageBoxData14;
					num = 21;
					continue;
					IL_03aa:
					obj6 = obj5;
					messageBoxData21 = messageBoxData20;
					messageBoxData19 = messageBoxData18;
					num = 22;
					continue;
					IL_0367:
					obj8 = obj7;
					messageBoxData29 = messageBoxData28;
					messageBoxData27 = messageBoxData26;
					num = 12;
					continue;
					IL_0498:
					num10 = num9;
					messageBoxData34 = messageBoxData33;
					messageBoxData35 = messageBoxData32;
					num = 10;
					continue;
					IL_04ba:
					num2 = num8;
					messageBoxData3 = messageBoxData31;
					messageBoxData2 = messageBoxData30;
					num = 5;
					continue;
					IL_03ee:
					num6 = num11;
					messageBoxData24 = messageBoxData43;
					messageBoxData23 = messageBoxData42;
					num = 6;
					continue;
					IL_0410:
					num5 = num7;
					messageBoxData16 = messageBoxData25;
					messageBoxData15 = messageBoxData22;
					num = 19;
					continue;
					IL_0454:
					obj = obj3;
					messageBoxData6 = messageBoxData13;
					messageBoxData5 = messageBoxData10;
					num = 13;
					continue;
					IL_03cc:
					action2 = action;
					messageBoxData41 = messageBoxData40;
					messageBoxData39 = messageBoxData38;
					num = 16;
					continue;
					IL_0388:
					obj9 = obj10;
					messageBoxData37 = messageBoxData45;
					messageBoxData36 = messageBoxData44;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E1((429915235), (enableUIBlur ? 1 : 0));
			goto IL_0097;
		}

		public static void ClearMessageBox()
		{
			((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(SceneUtil.FirstClientScene()), (default));
		}

		public static void ShowLoadingTipsStack(string tips)
		{
		}

		public static void HideLoadingTipsStack()
		{
		}

		public static void ShowPopup(PopupData data)
		{
			((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(SceneUtil.FirstClientScene()), (new Evt_ShowUIPanel<PopupData>
			{
				PanelName = "PopupPanel",
				p1 = data
			}));
		}

		public static void ShowTopPopup(PopupData data)
		{
			((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(SceneUtil.FirstClientScene()), (new Evt_ShowUIPanel<PopupData>
			{
				PanelName = "TopPopupPanel",
				p1 = data
			}));
		}

		public static void ShowContentPopupStyle1(ContentPopupStyle1Data data)
		{
			((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(SceneUtil.FirstClientScene()), (new Evt_ShowUIPanel<ContentPopupStyle1Data>
			{
				PanelName = "ContentPopupStyle1Panel",
				p1 = data
			}));
		}

		public static void ShowMessagePopup(string content, Action<CommonPopupCallbackData> callback = null, MessageBoxStyle style = MessageBoxStyle.BTN_OK, string titleLabel = "提示", string okLabel = "确 认", string cancelLabel = "取 消", bool enableUIBlur = true, object[] args = null, CommonPopupState commonPopupState = CommonPopupState.SmallPopup)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				UIHelper.ShowCommonPopup((string)(content), (Action<CommonPopupCallbackData>)(callback), (MessageBoxStyle)((int)style), (string)(titleLabel), (string)(okLabel), (string)(cancelLabel), ((enableUIBlur ? ((byte)1) : ((byte)0))) != 0, (CommonPopupState)((int)commonPopupState), (List<CommonItemData>)(null), (Action<int, Action<string>>)(null), (string)(""), (args), (string)(""), (Action<bool>)(null));
				return;
			}
			TraceRt.E1((318166111), (enableUIBlur ? 1 : 0));
			goto IL_0021;
		}

		public static void ShowBattleMessagePopup(string content, Action<CommonPopupCallbackData> callback = null, MessageBoxStyle style = MessageBoxStyle.BTN_OK, string titleLabel = "提示", string okLabel = "确 认", string cancelLabel = "取 消", string contentCheckbox = "", bool enableUIBlur = true, object[] args = null, CommonPopupState commonPopupState = CommonPopupState.SmallPopup)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0033;
			IL_0033:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				UIHelper.ShowBattleCommonPopup((string)(content), (Action<CommonPopupCallbackData>)(callback), (MessageBoxStyle)((int)style), (string)(titleLabel), (string)(okLabel), (string)(cancelLabel), ((enableUIBlur ? ((byte)1) : ((byte)0))) != 0, (CommonPopupState)((int)commonPopupState), (List<CommonItemData>)(null), (Action<int, Action<string>>)(null), (string)(""), (args), (string)(contentCheckbox), (Action<bool>)(null));
				return;
			}
			TraceRt.E1((110478677), (enableUIBlur ? 1 : 0));
			goto IL_0033;
		}

		public static void ShowGuideLevelMessagePopup(int TextID, System.Action cb = null)
		{
			((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(SceneUtil.FirstClientScene()), (new Evt_ShowUIPanel<int, System.Action>
			{
				PanelName = "BattleCommonPopupPanel",
				p1 = TextID,
				p2 = cb
			}));
		}

		[Obsolete("Use ShowPopup instead")]
		public static void ShowCommonPopup(string content, Action<CommonPopupCallbackData> callback = null, MessageBoxStyle style = MessageBoxStyle.BTN_OK, string titleLabel = "提示", string okLabel = "确 认", string cancelLabel = "取 消", bool enableUIBlur = true, CommonPopupState commonPopupState = CommonPopupState.SmallPopup, List<CommonItemData> itemCouponDataList = null, Action<int, Action<string>> onItemSelected = null, string contentSmallTips = "", object[] args = null, string contentCheckbox = "", Action<bool> onCheckboxChanged = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 29;
				goto IL_000b;
			}
			goto IL_0378;
			IL_0378:
			num = 17;
			goto IL_000b;
			IL_000b:
			CommonPopupData commonPopupData24 = default;
			CommonPopupData commonPopupData22 = default;
			List<CommonItemData> list = default;
			CommonPopupData commonPopupData47 = default;
			CommonPopupData commonPopupData49 = default;
			object obj12 = default;
			object obj6 = default;
			CommonPopupData commonPopupData18 = default;
			CommonPopupData commonPopupData17 = default;
			CommonPopupData commonPopupData51 = default;
			CommonPopupData commonPopupData53 = default;
			int num6 = default;
			int num4 = default;
			CommonPopupData commonPopupData41 = default;
			CommonPopupData commonPopupData40 = default;
			CommonPopupData commonPopupData31 = default;
			CommonPopupData commonPopupData30 = default;
			int num3 = default;
			object obj = default;
			CommonPopupData commonPopupData6 = default;
			CommonPopupData commonPopupData5 = default;
			CommonPopupData commonPopupData11 = default;
			CommonPopupData commonPopupData12 = default;
			object[] array = default;
			object obj5 = default;
			CommonPopupData commonPopupData14 = default;
			CommonPopupData commonPopupData15 = default;
			CommonPopupData commonPopupData2 = default;
			CommonPopupData commonPopupData3 = default;
			Action<bool> action = default;
			CommonPopupData commonPopupData9 = default;
			CommonPopupData commonPopupData8 = default;
			object obj3 = default;
			CommonPopupData commonPopupData21 = default;
			CommonPopupData commonPopupData20 = default;
			object obj8 = default;
			Action<CommonPopupCallbackData> action2 = default;
			CommonPopupData commonPopupData28 = default;
			CommonPopupData commonPopupData27 = default;
			Action<int, Action<string>> action3 = default;
			CommonPopupData commonPopupData34 = default;
			CommonPopupData commonPopupData33 = default;
			while (true)
			{
				CommonPopupData commonPopupData25;
				CommonPopupData commonPopupData23;
				List<CommonItemData> list2;
				CommonPopupData commonPopupData43;
				CommonPopupData commonPopupData42;
				object obj10;
				CommonPopupData commonPopupData54;
				CommonPopupData commonPopupData55;
				int num7;
				CommonPopupData commonPopupData36;
				CommonPopupData commonPopupData37;
				object obj9;
				CommonPopupData commonPopupData10;
				CommonPopupData commonPopupData13;
				object obj4;
				CommonPopupData commonPopupData56;
				CommonPopupData commonPopupData57;
				Action<bool> action6;
				CommonPopupData commonPopupData50;
				CommonPopupData commonPopupData52;
				int num5;
				CommonPopupData commonPopupData32;
				CommonPopupData commonPopupData35;
				object[] array2;
				CommonPopupData commonPopupData44;
				CommonPopupData commonPopupData45;
				Action<CommonPopupCallbackData> action5;
				CommonPopupData commonPopupData26;
				CommonPopupData commonPopupData29;
				int num2;
				CommonPopupData commonPopupData38;
				CommonPopupData commonPopupData39;
				Action<int, Action<string>> action4;
				CommonPopupData commonPopupData46;
				CommonPopupData commonPopupData48;
				object obj11;
				CommonPopupData commonPopupData4;
				CommonPopupData commonPopupData7;
				object obj2;
				CommonPopupData commonPopupData16;
				CommonPopupData commonPopupData19;
				object obj7;
				switch (num)
				{
				case 22:
					commonPopupData25 = commonPopupData24;
					commonPopupData23 = commonPopupData22;
					list2 = list;
					TraceRt.WO((list2), (283448585));
					goto IL_053d;
				case 12:
					commonPopupData43 = commonPopupData47;
					commonPopupData49.Title = (string)obj12;
					commonPopupData42 = commonPopupData43;
					obj10 = content;
					if (TraceRt.On)
					{
						obj6 = obj10;
						commonPopupData18 = commonPopupData42;
						commonPopupData17 = commonPopupData43;
						num = 21;
						continue;
					}
					goto IL_042d;
				case 27:
					commonPopupData54 = commonPopupData51;
					commonPopupData53.EnableUIBlur = (byte)num6 != 0;
					commonPopupData55 = commonPopupData54;
					num7 = (int)commonPopupState;
					if (TraceRt.On)
					{
						num4 = num7;
						commonPopupData41 = commonPopupData55;
						commonPopupData40 = commonPopupData54;
						num = 2;
						continue;
					}
					goto IL_051b;
				case 14:
					commonPopupData36 = commonPopupData31;
					commonPopupData30.Style = (MessageBoxStyle)num3;
					commonPopupData37 = commonPopupData36;
					obj9 = okLabel;
					if (TraceRt.On)
					{
						obj = obj9;
						commonPopupData6 = commonPopupData37;
						commonPopupData5 = commonPopupData36;
						num = 5;
						continue;
					}
					goto IL_04b5;
				case 13:
					commonPopupData10 = commonPopupData11;
					commonPopupData12.Args = array;
					commonPopupData13 = commonPopupData10;
					obj4 = contentCheckbox;
					if (TraceRt.On)
					{
						obj5 = obj4;
						commonPopupData14 = commonPopupData13;
						commonPopupData15 = commonPopupData10;
						num = 0;
						continue;
					}
					goto IL_05a3;
				case 2:
					commonPopupData54 = commonPopupData40;
					commonPopupData55 = commonPopupData41;
					num7 = TraceRt.WI((num4), (528015514));
					goto IL_051b;
				case 28:
					commonPopupData56 = commonPopupData2;
					commonPopupData57 = commonPopupData3;
					action6 = action;
					TraceRt.WO((action6), (57120687));
					goto IL_05c5;
				case 0:
					commonPopupData10 = commonPopupData15;
					commonPopupData13 = commonPopupData14;
					obj4 = obj5;
					TraceRt.WO((obj4), (347075006));
					goto IL_05a3;
				case 9:
					commonPopupData56 = commonPopupData15;
					commonPopupData14.ContentCheckBox = (string)obj5;
					commonPopupData57 = commonPopupData56;
					action6 = onCheckboxChanged;
					if (TraceRt.On)
					{
						action = action6;
						commonPopupData3 = commonPopupData57;
						commonPopupData2 = commonPopupData56;
						num = 28;
						continue;
					}
					goto IL_05c5;
				case 10:
					commonPopupData50 = commonPopupData9;
					commonPopupData8.CancelLabel = (string)obj3;
					commonPopupData52 = commonPopupData50;
					num5 = (enableUIBlur ? 1 : 0);
					if (TraceRt.On)
					{
						num6 = num5;
						commonPopupData53 = commonPopupData52;
						commonPopupData51 = commonPopupData50;
						num = 4;
						continue;
					}
					goto IL_04f9;
				case 11:
					commonPopupData32 = commonPopupData11;
					commonPopupData35 = commonPopupData12;
					array2 = array;
					TraceRt.WO((array2), (318187853));
					goto IL_0581;
				case 25:
					commonPopupData44 = commonPopupData21;
					commonPopupData20.ContentSmallTips = (string)obj8;
					commonPopupData45 = commonPopupData44;
					action5 = callback;
					if (TraceRt.On)
					{
						action2 = action5;
						commonPopupData28 = commonPopupData45;
						commonPopupData27 = commonPopupData44;
						num = 7;
						continue;
					}
					goto IL_0471;
				case 26:
					commonPopupData26 = commonPopupData31;
					commonPopupData29 = commonPopupData30;
					num2 = TraceRt.WI((num3), (ExprUtility.Add((62069252), (1688615))));
					goto IL_0493;
				case 15:
					commonPopupData38 = commonPopupData24;
					commonPopupData22.ItemCouponDataList = list;
					commonPopupData39 = commonPopupData38;
					action4 = onItemSelected;
					if (TraceRt.On)
					{
						action3 = action4;
						commonPopupData34 = commonPopupData39;
						commonPopupData33 = commonPopupData38;
						num = 20;
						continue;
					}
					goto IL_055f;
				case 17:
					commonPopupData46 = new CommonPopupData();
					commonPopupData48 = commonPopupData46;
					obj11 = titleLabel;
					if (TraceRt.On)
					{
						obj12 = obj11;
						commonPopupData49 = commonPopupData48;
						commonPopupData47 = commonPopupData46;
						num = 23;
						continue;
					}
					goto IL_040e;
				case 4:
					commonPopupData50 = commonPopupData51;
					commonPopupData52 = commonPopupData53;
					num5 = TraceRt.WI((num6), (11089556));
					goto IL_04f9;
				case 23:
					commonPopupData46 = commonPopupData47;
					commonPopupData48 = commonPopupData49;
					obj11 = obj12;
					TraceRt.WO((obj11), (ExprUtility.Xor((1034682143), (691795171))));
					goto IL_040e;
				case 21:
					commonPopupData43 = commonPopupData17;
					commonPopupData42 = commonPopupData18;
					obj10 = obj6;
					TraceRt.WO((obj10), (398096079));
					goto IL_042d;
				case 5:
					commonPopupData36 = commonPopupData5;
					commonPopupData37 = commonPopupData6;
					obj9 = obj;
					TraceRt.WO((obj9), (193309590));
					goto IL_04b5;
				case 8:
					commonPopupData4 = commonPopupData9;
					commonPopupData7 = commonPopupData8;
					obj2 = obj3;
					TraceRt.WO((obj2), (328727602));
					goto IL_04d7;
				case 7:
					commonPopupData44 = commonPopupData27;
					commonPopupData45 = commonPopupData28;
					action5 = action2;
					TraceRt.WO((action5), (236473067));
					goto IL_0471;
				case 16:
					commonPopupData25 = commonPopupData40;
					commonPopupData41.CommonPopupState = (CommonPopupState)num4;
					commonPopupData23 = commonPopupData25;
					list2 = itemCouponDataList;
					if (TraceRt.On)
					{
						list = list2;
						commonPopupData22 = commonPopupData23;
						commonPopupData24 = commonPopupData25;
						num = 22;
						continue;
					}
					goto IL_053d;
				case 20:
					commonPopupData38 = commonPopupData33;
					commonPopupData39 = commonPopupData34;
					action4 = action3;
					TraceRt.WO((action4), (237911611));
					goto IL_055f;
				case 6:
					commonPopupData32 = commonPopupData33;
					commonPopupData34.OnItemSelected = action3;
					commonPopupData35 = commonPopupData32;
					array2 = args;
					if (TraceRt.On)
					{
						array = array2;
						commonPopupData12 = commonPopupData35;
						commonPopupData11 = commonPopupData32;
						num = 11;
						continue;
					}
					goto IL_0581;
				case 24:
					commonPopupData16 = commonPopupData21;
					commonPopupData19 = commonPopupData20;
					obj7 = obj8;
					TraceRt.WO((obj7), (72918518));
					goto IL_044f;
				case 1:
					commonPopupData26 = commonPopupData27;
					commonPopupData28.Callback = action2;
					commonPopupData29 = commonPopupData26;
					num2 = (int)style;
					if (TraceRt.On)
					{
						num3 = num2;
						commonPopupData30 = commonPopupData29;
						commonPopupData31 = commonPopupData26;
						num = 26;
						continue;
					}
					goto IL_0493;
				case 3:
					commonPopupData16 = commonPopupData17;
					commonPopupData18.Content = (string)obj6;
					commonPopupData19 = commonPopupData16;
					obj7 = contentSmallTips;
					if (TraceRt.On)
					{
						obj8 = obj7;
						commonPopupData20 = commonPopupData19;
						commonPopupData21 = commonPopupData16;
						num = 24;
						continue;
					}
					goto IL_044f;
				case 19:
					commonPopupData4 = commonPopupData5;
					commonPopupData6.OkLabel = (string)obj;
					commonPopupData7 = commonPopupData4;
					obj2 = cancelLabel;
					if (TraceRt.On)
					{
						obj3 = obj2;
						commonPopupData8 = commonPopupData7;
						commonPopupData9 = commonPopupData4;
						num = 8;
						continue;
					}
					goto IL_04d7;
				case 18:
					{
						CommonPopupData commonPopupData = commonPopupData2;
						commonPopupData3.OnCheckBoxValueChanged = action;
						UIHelper.ShowCommonPopup((CommonPopupData)(commonPopupData));
						return;
					}
					IL_053d:
					list = list2;
					commonPopupData22 = commonPopupData23;
					commonPopupData24 = commonPopupData25;
					num = 15;
					continue;
					IL_05a3:
					obj5 = obj4;
					commonPopupData14 = commonPopupData13;
					commonPopupData15 = commonPopupData10;
					num = 9;
					continue;
					IL_044f:
					obj8 = obj7;
					commonPopupData20 = commonPopupData19;
					commonPopupData21 = commonPopupData16;
					num = 25;
					continue;
					IL_042d:
					obj6 = obj10;
					commonPopupData18 = commonPopupData42;
					commonPopupData17 = commonPopupData43;
					num = 3;
					continue;
					IL_04d7:
					obj3 = obj2;
					commonPopupData8 = commonPopupData7;
					commonPopupData9 = commonPopupData4;
					num = 10;
					continue;
					IL_04b5:
					obj = obj9;
					commonPopupData6 = commonPopupData37;
					commonPopupData5 = commonPopupData36;
					num = 19;
					continue;
					IL_040e:
					obj12 = obj11;
					commonPopupData49 = commonPopupData48;
					commonPopupData47 = commonPopupData46;
					num = 12;
					continue;
					IL_055f:
					action3 = action4;
					commonPopupData34 = commonPopupData39;
					commonPopupData33 = commonPopupData38;
					num = 6;
					continue;
					IL_0493:
					num3 = num2;
					commonPopupData30 = commonPopupData29;
					commonPopupData31 = commonPopupData26;
					num = 14;
					continue;
					IL_0471:
					action2 = action5;
					commonPopupData28 = commonPopupData45;
					commonPopupData27 = commonPopupData44;
					num = 1;
					continue;
					IL_0581:
					array = array2;
					commonPopupData12 = commonPopupData35;
					commonPopupData11 = commonPopupData32;
					num = 13;
					continue;
					IL_051b:
					num4 = num7;
					commonPopupData41 = commonPopupData55;
					commonPopupData40 = commonPopupData54;
					num = 16;
					continue;
					IL_04f9:
					num6 = num5;
					commonPopupData53 = commonPopupData52;
					commonPopupData51 = commonPopupData50;
					num = 27;
					continue;
					IL_05c5:
					action = action6;
					commonPopupData3 = commonPopupData57;
					commonPopupData2 = commonPopupData56;
					num = 18;
					continue;
				}
				break;
			}
			TraceRt.E1((115610799), (enableUIBlur ? 1 : 0));
			goto IL_0378;
		}

		public static void ShowBattleCommonPopup(string content, Action<CommonPopupCallbackData> callback = null, MessageBoxStyle style = MessageBoxStyle.BTN_OK, string titleLabel = "提示", string okLabel = "确 认", string cancelLabel = "取 消", bool enableUIBlur = true, CommonPopupState commonPopupState = CommonPopupState.SmallPopup, List<CommonItemData> itemCouponDataList = null, Action<int, Action<string>> onItemSelected = null, string contentSmallTips = "", object[] args = null, string contentCheckbox = "", Action<bool> onCheckboxChanged = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 18;
				goto IL_000b;
			}
			goto IL_01b0;
			IL_01b0:
			num = 10;
			goto IL_000b;
			IL_000b:
			CommonPopupData commonPopupData11 = default;
			CommonPopupData commonPopupData12 = default;
			object obj4 = default;
			Action<CommonPopupCallbackData> action3 = default;
			CommonPopupData commonPopupData14 = default;
			CommonPopupData commonPopupData15 = default;
			CommonPopupData commonPopupData2 = default;
			CommonPopupData commonPopupData3 = default;
			Action<bool> action = default;
			CommonPopupData commonPopupData22 = default;
			CommonPopupData commonPopupData20 = default;
			int num2 = default;
			int num5 = default;
			CommonPopupData commonPopupData42 = default;
			CommonPopupData commonPopupData43 = default;
			CommonPopupData commonPopupData17 = default;
			CommonPopupData commonPopupData18 = default;
			object obj5 = default;
			CommonPopupData commonPopupData29 = default;
			CommonPopupData commonPopupData28 = default;
			object obj8 = default;
			List<CommonItemData> list2 = default;
			CommonPopupData commonPopupData47 = default;
			CommonPopupData commonPopupData45 = default;
			CommonPopupData commonPopupData9 = default;
			CommonPopupData commonPopupData8 = default;
			object obj3 = default;
			CommonPopupData commonPopupData57 = default;
			CommonPopupData commonPopupData56 = default;
			int num7 = default;
			object obj6 = default;
			CommonPopupData commonPopupData26 = default;
			CommonPopupData commonPopupData25 = default;
			Action<int, Action<string>> action6 = default;
			CommonPopupData commonPopupData51 = default;
			CommonPopupData commonPopupData49 = default;
			object[] array2 = default;
			CommonPopupData commonPopupData35 = default;
			CommonPopupData commonPopupData33 = default;
			CommonPopupData commonPopupData5 = default;
			CommonPopupData commonPopupData6 = default;
			object obj = default;
			while (true)
			{
				CommonPopupData commonPopupData10;
				CommonPopupData commonPopupData13;
				Action<CommonPopupCallbackData> action2;
				CommonPopupData commonPopupData16;
				CommonPopupData commonPopupData19;
				Action<bool> action4;
				CommonPopupData commonPopupData38;
				CommonPopupData commonPopupData39;
				object obj11;
				CommonPopupData commonPopupData40;
				CommonPopupData commonPopupData41;
				int num4;
				CommonPopupData commonPopupData30;
				CommonPopupData commonPopupData31;
				object obj9;
				CommonPopupData commonPopupData23;
				CommonPopupData commonPopupData21;
				int num3;
				CommonPopupData commonPopupData44;
				CommonPopupData commonPopupData46;
				List<CommonItemData> list;
				CommonPopupData commonPopupData4;
				CommonPopupData commonPopupData7;
				object obj2;
				CommonPopupData commonPopupData52;
				CommonPopupData commonPopupData53;
				object obj12;
				CommonPopupData commonPopupData48;
				CommonPopupData commonPopupData50;
				Action<int, Action<string>> action5;
				CommonPopupData commonPopupData54;
				CommonPopupData commonPopupData55;
				int num6;
				CommonPopupData commonPopupData32;
				CommonPopupData commonPopupData34;
				object[] array;
				CommonPopupData commonPopupData36;
				CommonPopupData commonPopupData37;
				object obj10;
				CommonPopupData commonPopupData24;
				CommonPopupData commonPopupData27;
				object obj7;
				switch (num)
				{
				case 0:
					commonPopupData10 = commonPopupData11;
					commonPopupData12.ContentSmallTips = (string)obj4;
					commonPopupData13 = commonPopupData10;
					action2 = callback;
					if (TraceRt.On)
					{
						action3 = action2;
						commonPopupData14 = commonPopupData13;
						commonPopupData15 = commonPopupData10;
						num = 23;
						continue;
					}
					goto IL_0488;
				case 4:
					commonPopupData16 = commonPopupData2;
					commonPopupData19 = commonPopupData3;
					action4 = action;
					TraceRt.WO((action4), (218094282));
					goto IL_05dc;
				case 14:
					commonPopupData38 = commonPopupData11;
					commonPopupData39 = commonPopupData12;
					obj11 = obj4;
					TraceRt.WO((obj11), (115001531));
					goto IL_0466;
				case 24:
					commonPopupData40 = commonPopupData22;
					commonPopupData20.EnableUIBlur = (byte)num2 != 0;
					commonPopupData41 = commonPopupData40;
					num4 = (int)commonPopupState;
					if (TraceRt.On)
					{
						num5 = num4;
						commonPopupData42 = commonPopupData41;
						commonPopupData43 = commonPopupData40;
						num = 2;
						continue;
					}
					goto IL_0532;
				case 17:
					commonPopupData30 = commonPopupData17;
					commonPopupData31 = commonPopupData18;
					obj9 = obj5;
					TraceRt.WO((obj9), (74407569));
					goto IL_05ba;
				case 19:
					commonPopupData23 = commonPopupData29;
					commonPopupData28.CancelLabel = (string)obj8;
					commonPopupData21 = commonPopupData23;
					num3 = (enableUIBlur ? 1 : 0);
					if (TraceRt.On)
					{
						num2 = num3;
						commonPopupData20 = commonPopupData21;
						commonPopupData22 = commonPopupData23;
						num = 8;
						continue;
					}
					goto IL_0510;
				case 2:
					commonPopupData40 = commonPopupData43;
					commonPopupData41 = commonPopupData42;
					num4 = TraceRt.WI((num5), (186200935));
					goto IL_0532;
				case 12:
					commonPopupData44 = commonPopupData43;
					commonPopupData42.CommonPopupState = (CommonPopupState)num5;
					commonPopupData46 = commonPopupData44;
					list = itemCouponDataList;
					if (TraceRt.On)
					{
						list2 = list;
						commonPopupData47 = commonPopupData46;
						commonPopupData45 = commonPopupData44;
						num = 1;
						continue;
					}
					goto IL_0554;
				case 7:
					commonPopupData4 = commonPopupData9;
					commonPopupData7 = commonPopupData8;
					obj2 = obj3;
					TraceRt.WO((obj2), (471808944));
					goto IL_0444;
				case 28:
					commonPopupData52 = commonPopupData57;
					commonPopupData56.Style = (MessageBoxStyle)num7;
					commonPopupData53 = commonPopupData52;
					obj12 = okLabel;
					if (TraceRt.On)
					{
						obj6 = obj12;
						commonPopupData26 = commonPopupData53;
						commonPopupData25 = commonPopupData52;
						num = 29;
						continue;
					}
					goto IL_04cc;
				case 11:
					commonPopupData48 = commonPopupData45;
					commonPopupData47.ItemCouponDataList = list2;
					commonPopupData50 = commonPopupData48;
					action5 = onItemSelected;
					if (TraceRt.On)
					{
						action6 = action5;
						commonPopupData51 = commonPopupData50;
						commonPopupData49 = commonPopupData48;
						num = 9;
						continue;
					}
					goto IL_0576;
				case 3:
					commonPopupData54 = commonPopupData57;
					commonPopupData55 = commonPopupData56;
					num6 = TraceRt.WI((num7), (ExprUtility.Xor((1824868539), (1988790147))));
					goto IL_04aa;
				case 27:
					commonPopupData32 = commonPopupData49;
					commonPopupData51.OnItemSelected = action6;
					commonPopupData34 = commonPopupData32;
					array = args;
					if (TraceRt.On)
					{
						array2 = array;
						commonPopupData35 = commonPopupData34;
						commonPopupData33 = commonPopupData32;
						num = 26;
						continue;
					}
					goto IL_0598;
				case 22:
					commonPopupData54 = commonPopupData15;
					commonPopupData14.Callback = action3;
					commonPopupData55 = commonPopupData54;
					num6 = (int)style;
					if (TraceRt.On)
					{
						num7 = num6;
						commonPopupData56 = commonPopupData55;
						commonPopupData57 = commonPopupData54;
						num = 3;
						continue;
					}
					goto IL_04aa;
				case 29:
					commonPopupData52 = commonPopupData25;
					commonPopupData53 = commonPopupData26;
					obj12 = obj6;
					TraceRt.WO((obj12), (408168705));
					goto IL_04cc;
				case 13:
					commonPopupData30 = commonPopupData33;
					commonPopupData35.Args = array2;
					commonPopupData31 = commonPopupData30;
					obj9 = contentCheckbox;
					if (TraceRt.On)
					{
						obj5 = obj9;
						commonPopupData18 = commonPopupData31;
						commonPopupData17 = commonPopupData30;
						num = 17;
						continue;
					}
					goto IL_05ba;
				case 16:
					commonPopupData36 = commonPopupData5;
					commonPopupData37 = commonPopupData6;
					obj10 = obj;
					TraceRt.WO((obj10), (ExprUtility.Add((2053185844), (-1843600505))));
					goto IL_0423;
				case 23:
					commonPopupData10 = commonPopupData15;
					commonPopupData13 = commonPopupData14;
					action2 = action3;
					TraceRt.WO((action2), (469251146));
					goto IL_0488;
				case 9:
					commonPopupData48 = commonPopupData49;
					commonPopupData50 = commonPopupData51;
					action5 = action6;
					TraceRt.WO((action5), (163417922));
					goto IL_0576;
				case 1:
					commonPopupData44 = commonPopupData45;
					commonPopupData46 = commonPopupData47;
					list = list2;
					TraceRt.WO((list), (ExprUtility.Add((1673667111), (-1538904387))));
					goto IL_0554;
				case 25:
					commonPopupData38 = commonPopupData9;
					commonPopupData8.Content = (string)obj3;
					commonPopupData39 = commonPopupData38;
					obj11 = contentSmallTips;
					if (TraceRt.On)
					{
						obj4 = obj11;
						commonPopupData12 = commonPopupData39;
						commonPopupData11 = commonPopupData38;
						num = 14;
						continue;
					}
					goto IL_0466;
				case 10:
					commonPopupData36 = new CommonPopupData();
					commonPopupData37 = commonPopupData36;
					obj10 = titleLabel;
					if (TraceRt.On)
					{
						obj = obj10;
						commonPopupData6 = commonPopupData37;
						commonPopupData5 = commonPopupData36;
						num = 16;
						continue;
					}
					goto IL_0423;
				case 15:
					commonPopupData24 = commonPopupData29;
					commonPopupData27 = commonPopupData28;
					obj7 = obj8;
					TraceRt.WO((obj7), (385756025));
					goto IL_04ee;
				case 26:
					commonPopupData32 = commonPopupData33;
					commonPopupData34 = commonPopupData35;
					array = array2;
					TraceRt.WO((array), (265380776));
					goto IL_0598;
				case 8:
					commonPopupData23 = commonPopupData22;
					commonPopupData21 = commonPopupData20;
					num3 = TraceRt.WI((num2), (275488673));
					goto IL_0510;
				case 20:
					commonPopupData24 = commonPopupData25;
					commonPopupData26.OkLabel = (string)obj6;
					commonPopupData27 = commonPopupData24;
					obj7 = cancelLabel;
					if (TraceRt.On)
					{
						obj8 = obj7;
						commonPopupData28 = commonPopupData27;
						commonPopupData29 = commonPopupData24;
						num = 15;
						continue;
					}
					goto IL_04ee;
				case 21:
					commonPopupData16 = commonPopupData17;
					commonPopupData18.ContentCheckBox = (string)obj5;
					commonPopupData19 = commonPopupData16;
					action4 = onCheckboxChanged;
					if (TraceRt.On)
					{
						action = action4;
						commonPopupData3 = commonPopupData19;
						commonPopupData2 = commonPopupData16;
						num = 4;
						continue;
					}
					goto IL_05dc;
				case 5:
					commonPopupData4 = commonPopupData5;
					commonPopupData6.Title = (string)obj;
					commonPopupData7 = commonPopupData4;
					obj2 = content;
					if (TraceRt.On)
					{
						obj3 = obj2;
						commonPopupData8 = commonPopupData7;
						commonPopupData9 = commonPopupData4;
						num = 7;
						continue;
					}
					goto IL_0444;
				case 6:
					{
						CommonPopupData commonPopupData = commonPopupData2;
						commonPopupData3.OnCheckBoxValueChanged = action;
						CommonPopupData p = commonPopupData;
						((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(SceneUtil.FirstClientScene()), (new Evt_ShowUIPanel<CommonPopupData>
						{
							PanelName = "BattleCommonPopupPanel",
							p1 = p
						}));
						return;
					}
					IL_0510:
					num2 = num3;
					commonPopupData20 = commonPopupData21;
					commonPopupData22 = commonPopupData23;
					num = 24;
					continue;
					IL_04ee:
					obj8 = obj7;
					commonPopupData28 = commonPopupData27;
					commonPopupData29 = commonPopupData24;
					num = 19;
					continue;
					IL_05ba:
					obj5 = obj9;
					commonPopupData18 = commonPopupData31;
					commonPopupData17 = commonPopupData30;
					num = 21;
					continue;
					IL_0423:
					obj = obj10;
					commonPopupData6 = commonPopupData37;
					commonPopupData5 = commonPopupData36;
					num = 5;
					continue;
					IL_0488:
					action3 = action2;
					commonPopupData14 = commonPopupData13;
					commonPopupData15 = commonPopupData10;
					num = 22;
					continue;
					IL_0532:
					num5 = num4;
					commonPopupData42 = commonPopupData41;
					commonPopupData43 = commonPopupData40;
					num = 12;
					continue;
					IL_0598:
					array2 = array;
					commonPopupData35 = commonPopupData34;
					commonPopupData33 = commonPopupData32;
					num = 13;
					continue;
					IL_04aa:
					num7 = num6;
					commonPopupData56 = commonPopupData55;
					commonPopupData57 = commonPopupData54;
					num = 28;
					continue;
					IL_0466:
					obj4 = obj11;
					commonPopupData12 = commonPopupData39;
					commonPopupData11 = commonPopupData38;
					num = 0;
					continue;
					IL_0576:
					action6 = action5;
					commonPopupData51 = commonPopupData50;
					commonPopupData49 = commonPopupData48;
					num = 27;
					continue;
					IL_04cc:
					obj6 = obj12;
					commonPopupData26 = commonPopupData53;
					commonPopupData25 = commonPopupData52;
					num = 20;
					continue;
					IL_0444:
					obj3 = obj2;
					commonPopupData8 = commonPopupData7;
					commonPopupData9 = commonPopupData4;
					num = 25;
					continue;
					IL_05dc:
					action = action4;
					commonPopupData3 = commonPopupData19;
					commonPopupData2 = commonPopupData16;
					num = 6;
					continue;
					IL_0554:
					list2 = list;
					commonPopupData47 = commonPopupData46;
					commonPopupData45 = commonPopupData44;
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E1((286169613), (enableUIBlur ? 1 : 0));
			goto IL_01b0;
		}

		[Obsolete("Use ShowPopup instead")]
		public static void ShowCommonPopup(CommonPopupData data)
		{
			((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(SceneUtil.FirstClientScene()), (new Evt_ShowUIPanel<CommonPopupData>
			{
				PanelName = "CommonPopupPanel",
				p1 = data
			}));
		}

		public static void ShowCommonTips(string content, int duration = 2000, string source = "", CommonTipsPanelType panelType = CommonTipsPanelType.Normal)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0099;
			IL_0099:
			num = 7;
			goto IL_000b;
			IL_000b:
			CommonTipsData commonTipsData2 = default;
			CommonTipsData commonTipsData4 = default;
			int num3 = default;
			object obj5 = default;
			CommonTipsData commonTipsData17 = default;
			CommonTipsData commonTipsData15 = default;
			CommonTipsData commonTipsData10 = default;
			CommonTipsData commonTipsData12 = default;
			int num5 = default;
			CommonTipsData p = default;
			object obj = default;
			CommonTipsData commonTipsData6 = default;
			CommonTipsData commonTipsData8 = default;
			object obj3 = default;
			while (true)
			{
				CommonTipsData commonTipsData14;
				CommonTipsData commonTipsData16;
				object obj4;
				CommonTipsData commonTipsData9;
				CommonTipsData commonTipsData11;
				int num4;
				CommonTipsData commonTipsData;
				CommonTipsData commonTipsData3;
				int num2;
				CommonTipsData commonTipsData5;
				CommonTipsData commonTipsData7;
				object obj2;
				switch (num)
				{
				case 3:
					commonTipsData14 = commonTipsData2;
					commonTipsData4.duration = num3;
					commonTipsData16 = commonTipsData14;
					obj4 = source;
					if (TraceRt.On)
					{
						obj5 = obj4;
						commonTipsData17 = commonTipsData16;
						commonTipsData15 = commonTipsData14;
						num = 1;
						continue;
					}
					goto IL_01dc;
				case 6:
				{
					CommonTipsData commonTipsData13 = commonTipsData10;
					commonTipsData12.panelType = (CommonTipsPanelType)num5;
					p = commonTipsData13;
					obj = ((panelType != (CommonTipsPanelType)(1)) ? "CommonTipsPanel" : "CommonTips_SmallPanel");
					num = 2;
					continue;
				}
				case 8:
					commonTipsData9 = commonTipsData15;
					commonTipsData17.source = (string)obj5;
					commonTipsData11 = commonTipsData9;
					num4 = (int)panelType;
					if (TraceRt.On)
					{
						num5 = num4;
						commonTipsData12 = commonTipsData11;
						commonTipsData10 = commonTipsData9;
						num = 9;
						continue;
					}
					goto IL_01fe;
				case 10:
					commonTipsData = commonTipsData6;
					commonTipsData8.content = (string)obj3;
					commonTipsData3 = commonTipsData;
					num2 = duration;
					if (TraceRt.On)
					{
						num3 = num2;
						commonTipsData4 = commonTipsData3;
						commonTipsData2 = commonTipsData;
						num = 0;
						continue;
					}
					goto IL_01ba;
				case 1:
					commonTipsData14 = commonTipsData15;
					commonTipsData16 = commonTipsData17;
					obj4 = obj5;
					TraceRt.WO((obj4), (134989809));
					goto IL_01dc;
				case 7:
					commonTipsData5 = new CommonTipsData();
					commonTipsData7 = commonTipsData5;
					obj2 = content;
					if (TraceRt.On)
					{
						obj3 = obj2;
						commonTipsData8 = commonTipsData7;
						commonTipsData6 = commonTipsData5;
						num = 5;
						continue;
					}
					goto IL_0198;
				case 9:
					commonTipsData9 = commonTipsData10;
					commonTipsData11 = commonTipsData12;
					num4 = TraceRt.WI((num5), (487458912));
					goto IL_01fe;
				case 5:
					commonTipsData5 = commonTipsData6;
					commonTipsData7 = commonTipsData8;
					obj2 = obj3;
					TraceRt.WO((obj2), (321318439));
					goto IL_0198;
				case 0:
					commonTipsData = commonTipsData2;
					commonTipsData3 = commonTipsData4;
					num2 = TraceRt.WI((num3), (0x7468123B ^ 1707693955));
					goto IL_01ba;
				case 2:
					{
						string panelName = (string)obj;
						((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(SceneUtil.FirstClientScene()), (new Evt_ShowUIPanel<CommonTipsData>
						{
							PanelName = panelName,
							p1 = p
						}));
						return;
					}
					IL_0198:
					obj3 = obj2;
					commonTipsData8 = commonTipsData7;
					commonTipsData6 = commonTipsData5;
					num = 10;
					continue;
					IL_01ba:
					num3 = num2;
					commonTipsData4 = commonTipsData3;
					commonTipsData2 = commonTipsData;
					num = 3;
					continue;
					IL_01dc:
					obj5 = obj4;
					commonTipsData17 = commonTipsData16;
					commonTipsData15 = commonTipsData14;
					num = 8;
					continue;
					IL_01fe:
					num5 = num4;
					commonTipsData12 = commonTipsData11;
					commonTipsData10 = commonTipsData9;
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E1((56818323), (duration));
			goto IL_0099;
		}

		public static void ShowCommonTipsSmall(string content, int duration = 2000, string source = "")
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				UIHelper.ShowCommonTips((string)(content), (duration), (string)(source), (CommonTipsPanelType)(1));
				return;
			}
			TraceRt.E1((192432312), (duration));
			goto IL_0021;
		}

		public static void ShowCommonTipsWithIcon(string content, string iconName, int duration = 2000, string source = "", CommonTipsPanelType panelType = CommonTipsPanelType.Normal)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_00ae;
			IL_00ae:
			num = 4;
			goto IL_000b;
			IL_000b:
			CommonTipsData commonTipsData9 = default;
			CommonTipsData commonTipsData7 = default;
			object obj3 = default;
			CommonTipsData p = default;
			object obj = default;
			CommonTipsData commonTipsData12 = default;
			CommonTipsData commonTipsData13 = default;
			int num4 = default;
			object obj2 = default;
			CommonTipsData commonTipsData3 = default;
			CommonTipsData commonTipsData2 = default;
			CommonTipsData commonTipsData18 = default;
			CommonTipsData commonTipsData17 = default;
			object obj7 = default;
			CommonTipsData commonTipsData6 = default;
			CommonTipsData commonTipsData5 = default;
			int num3 = default;
			while (true)
			{
				CommonTipsData commonTipsData11;
				CommonTipsData commonTipsData14;
				object obj5;
				CommonTipsData commonTipsData10;
				CommonTipsData commonTipsData8;
				object obj4;
				CommonTipsData commonTipsData15;
				CommonTipsData commonTipsData16;
				object obj6;
				CommonTipsData commonTipsData20;
				CommonTipsData commonTipsData21;
				int num5;
				CommonTipsData commonTipsData;
				CommonTipsData commonTipsData4;
				int num2;
				switch (num)
				{
				case 2:
				{
					CommonTipsData commonTipsData19 = commonTipsData9;
					commonTipsData7.iconName = (string)obj3;
					p = commonTipsData19;
					obj = ((panelType != (CommonTipsPanelType)(1)) ? "CommonTipsPanel" : "CommonTips_SmallPanel");
					num = 5;
					continue;
				}
				case 8:
					commonTipsData11 = commonTipsData12;
					commonTipsData13.duration = num4;
					commonTipsData14 = commonTipsData11;
					obj5 = source;
					if (TraceRt.On)
					{
						obj2 = obj5;
						commonTipsData3 = commonTipsData14;
						commonTipsData2 = commonTipsData11;
						num = 10;
						continue;
					}
					goto IL_021a;
				case 6:
					commonTipsData10 = commonTipsData9;
					commonTipsData8 = commonTipsData7;
					obj4 = obj3;
					TraceRt.WO((obj4), (48349084));
					goto IL_025e;
				case 1:
					commonTipsData15 = commonTipsData18;
					commonTipsData16 = commonTipsData17;
					obj6 = obj7;
					TraceRt.WO((obj6), (277927573));
					goto IL_01d6;
				case 12:
					commonTipsData20 = commonTipsData18;
					commonTipsData17.content = (string)obj7;
					commonTipsData21 = commonTipsData20;
					num5 = duration;
					if (TraceRt.On)
					{
						num4 = num5;
						commonTipsData13 = commonTipsData21;
						commonTipsData12 = commonTipsData20;
						num = 3;
						continue;
					}
					goto IL_01f8;
				case 3:
					commonTipsData20 = commonTipsData12;
					commonTipsData21 = commonTipsData13;
					num5 = TraceRt.WI((num4), (491406614));
					goto IL_01f8;
				case 0:
					commonTipsData = commonTipsData6;
					commonTipsData4 = commonTipsData5;
					num2 = TraceRt.WI((num3), (242816666));
					goto IL_023c;
				case 10:
					commonTipsData11 = commonTipsData2;
					commonTipsData14 = commonTipsData3;
					obj5 = obj2;
					TraceRt.WO((obj5), (177069107));
					goto IL_021a;
				case 4:
					commonTipsData15 = new CommonTipsData();
					commonTipsData16 = commonTipsData15;
					obj6 = content;
					if (TraceRt.On)
					{
						obj7 = obj6;
						commonTipsData17 = commonTipsData16;
						commonTipsData18 = commonTipsData15;
						num = 1;
						continue;
					}
					goto IL_01d6;
				case 7:
					commonTipsData10 = commonTipsData6;
					commonTipsData5.panelType = (CommonTipsPanelType)num3;
					commonTipsData8 = commonTipsData10;
					obj4 = iconName;
					if (TraceRt.On)
					{
						obj3 = obj4;
						commonTipsData7 = commonTipsData8;
						commonTipsData9 = commonTipsData10;
						num = 6;
						continue;
					}
					goto IL_025e;
				case 11:
					commonTipsData = commonTipsData2;
					commonTipsData3.source = (string)obj2;
					commonTipsData4 = commonTipsData;
					num2 = (int)panelType;
					if (TraceRt.On)
					{
						num3 = num2;
						commonTipsData5 = commonTipsData4;
						commonTipsData6 = commonTipsData;
						num = 0;
						continue;
					}
					goto IL_023c;
				case 5:
					{
						string panelName = (string)obj;
						((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(SceneUtil.FirstClientScene()), (new Evt_ShowUIPanel<CommonTipsData>
						{
							PanelName = panelName,
							p1 = p
						}));
						return;
					}
					IL_025e:
					obj3 = obj4;
					commonTipsData7 = commonTipsData8;
					commonTipsData9 = commonTipsData10;
					num = 2;
					continue;
					IL_023c:
					num3 = num2;
					commonTipsData5 = commonTipsData4;
					commonTipsData6 = commonTipsData;
					num = 7;
					continue;
					IL_021a:
					obj2 = obj5;
					commonTipsData3 = commonTipsData14;
					commonTipsData2 = commonTipsData11;
					num = 11;
					continue;
					IL_01f8:
					num4 = num5;
					commonTipsData13 = commonTipsData21;
					commonTipsData12 = commonTipsData20;
					num = 8;
					continue;
					IL_01d6:
					obj7 = obj6;
					commonTipsData17 = commonTipsData16;
					commonTipsData18 = commonTipsData15;
					num = 12;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Multiply((-222670513), (1873719924))), (duration));
			goto IL_00ae;
		}

		public static void ShowVideoBg(bool bshow)
		{
			((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(SceneUtil.FirstClientScene()), (new Evt_ShowVideoBg
			{
				show = bshow
			}));
		}

		public static void GoToLogin()
		{
			((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(SceneUtil.FirstClientScene()), (default));
		}

		public static void SmallPopupTips(string content, Action<bool> onConfirm, System.Action onCancel = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_0008;
			}
			goto IL_0178;
			IL_0178:
			num = 3;
			goto IL_0008;
			IL_0008:
			EventSystem eventSystem6 = default;
			Scene scene6 = default;
			ref Evt_ShowUIPanel<SmallPopupParam> reference6 = default;
			SmallPopupParam smallPopupParam8 = default;
			SmallPopupParam smallPopupParam10 = default;
			object obj2 = default;
			Action<bool> action3 = default;
			SmallPopupParam smallPopupParam6 = default;
			SmallPopupParam smallPopupParam4 = default;
			ref Evt_ShowUIPanel<SmallPopupParam> reference4 = default;
			Scene scene4 = default;
			EventSystem eventSystem4 = default;
			EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_ShowUIPanel<SmallPopupParam> reference2 = default;
			SmallPopupParam smallPopupParam = default;
			SmallPopupParam smallPopupParam2 = default;
			System.Action action = default;
			EventSystem eventSystem8 = default;
			Scene scene8 = default;
			ref Evt_ShowUIPanel<SmallPopupParam> reference8 = default;
			SmallPopupParam smallPopupParam12 = default;
			SmallPopupParam smallPopupParam14 = default;
			int num3 = default;
			Evt_ShowUIPanel<SmallPopupParam> evt_ShowUIPanel = default;
			while (true)
			{
				EventSystem eventSystem3;
				Scene scene3;
				ref Evt_ShowUIPanel<SmallPopupParam> reference3;
				SmallPopupParam smallPopupParam3;
				SmallPopupParam smallPopupParam5;
				Action<bool> action2;
				EventSystem eventSystem9;
				Scene scene9;
				ref Evt_ShowUIPanel<SmallPopupParam> reference9;
				SmallPopupParam smallPopupParam16;
				SmallPopupParam smallPopupParam15;
				System.Action action4;
				EventSystem eventSystem5;
				Scene scene5;
				ref Evt_ShowUIPanel<SmallPopupParam> reference5;
				SmallPopupParam smallPopupParam7;
				SmallPopupParam smallPopupParam9;
				object obj;
				EventSystem eventSystem7;
				Scene scene7;
				ref Evt_ShowUIPanel<SmallPopupParam> reference7;
				SmallPopupParam smallPopupParam11;
				SmallPopupParam smallPopupParam13;
				int num2;
				switch (num)
				{
				case 8:
					eventSystem3 = eventSystem6;
					scene3 = scene6;
					reference3 = ref reference6;
					smallPopupParam3 = smallPopupParam8;
					smallPopupParam10.Content = (string)obj2;
					smallPopupParam5 = smallPopupParam3;
					action2 = onConfirm;
					if (TraceRt.On)
					{
						action3 = action2;
						smallPopupParam6 = smallPopupParam5;
						smallPopupParam4 = smallPopupParam3;
						reference4 = ref reference3;
						scene4 = scene3;
						eventSystem4 = eventSystem3;
						num = 1;
						continue;
					}
					goto IL_023a;
				case 2:
					eventSystem9 = eventSystem2;
					scene9 = scene2;
					reference9 = ref reference2;
					smallPopupParam16 = smallPopupParam;
					smallPopupParam15 = smallPopupParam2;
					action4 = action;
					TraceRt.WO((action4), (ExprUtility.Multiply((30932217), (-1054485514))));
					goto IL_0268;
				case 0:
					eventSystem9 = eventSystem4;
					scene9 = scene4;
					reference9 = ref reference4;
					smallPopupParam16 = smallPopupParam4;
					smallPopupParam6.OnTipsConfirm = action3;
					smallPopupParam15 = smallPopupParam16;
					action4 = onCancel;
					if (TraceRt.On)
					{
						action = action4;
						smallPopupParam2 = smallPopupParam15;
						smallPopupParam = smallPopupParam16;
						reference2 = ref reference9;
						scene2 = scene9;
						eventSystem2 = eventSystem9;
						num = 2;
						continue;
					}
					goto IL_0268;
				case 9:
					eventSystem5 = eventSystem8;
					scene5 = scene8;
					reference5 = ref reference8;
					smallPopupParam7 = smallPopupParam12;
					smallPopupParam14.Mode = (ESmallPopupMode)num3;
					smallPopupParam9 = smallPopupParam7;
					obj = content;
					if (TraceRt.On)
					{
						obj2 = obj;
						smallPopupParam10 = smallPopupParam9;
						smallPopupParam8 = smallPopupParam7;
						reference6 = ref reference5;
						scene6 = scene5;
						eventSystem6 = eventSystem5;
						num = 7;
						continue;
					}
					goto IL_020c;
				case 3:
					eventSystem7 = Singleton<EventSystem>.Instance;
					scene7 = SceneUtil.FirstClientScene();
					evt_ShowUIPanel = new Evt_ShowUIPanel<SmallPopupParam>
					{
						PanelName = "SmallPopupPanel"
					};
					reference7 = ref evt_ShowUIPanel;
					smallPopupParam11 = new SmallPopupParam();
					smallPopupParam13 = smallPopupParam11;
					num2 = 0;
					if (TraceRt.On)
					{
						num3 = num2;
						smallPopupParam14 = smallPopupParam13;
						smallPopupParam12 = smallPopupParam11;
						reference8 = ref reference7;
						scene8 = scene7;
						eventSystem8 = eventSystem7;
						num = 5;
						continue;
					}
					goto IL_01e0;
				case 5:
					eventSystem7 = eventSystem8;
					scene7 = scene8;
					reference7 = ref reference8;
					smallPopupParam11 = smallPopupParam12;
					smallPopupParam13 = smallPopupParam14;
					num2 = TraceRt.WI((num3), (ExprUtility.Multiply((1776240925), (624142802))));
					goto IL_01e0;
				case 7:
					eventSystem5 = eventSystem6;
					scene5 = scene6;
					reference5 = ref reference6;
					smallPopupParam7 = smallPopupParam8;
					smallPopupParam9 = smallPopupParam10;
					obj = obj2;
					TraceRt.WO((obj), (374713960));
					goto IL_020c;
				case 1:
					eventSystem3 = eventSystem4;
					scene3 = scene4;
					reference3 = ref reference4;
					smallPopupParam3 = smallPopupParam4;
					smallPopupParam5 = smallPopupParam6;
					action2 = action3;
					TraceRt.WO((action2), (418562476));
					goto IL_023a;
				case 4:
					{
						EventSystem eventSystem = eventSystem2;
						Scene scene = scene2;
						ref Evt_ShowUIPanel<SmallPopupParam> reference = ref reference2;
						SmallPopupParam p = smallPopupParam;
						smallPopupParam2.OnCancel = action;
						reference.p1 = p;
						((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowUIPanel));
						return;
					}
					IL_0268:
					action = action4;
					smallPopupParam2 = smallPopupParam15;
					smallPopupParam = smallPopupParam16;
					reference2 = ref reference9;
					scene2 = scene9;
					eventSystem2 = eventSystem9;
					num = 4;
					continue;
					IL_01e0:
					num3 = num2;
					smallPopupParam14 = smallPopupParam13;
					smallPopupParam12 = smallPopupParam11;
					reference8 = ref reference7;
					scene8 = scene7;
					eventSystem8 = eventSystem7;
					num = 9;
					continue;
					IL_020c:
					obj2 = obj;
					smallPopupParam10 = smallPopupParam9;
					smallPopupParam8 = smallPopupParam7;
					reference6 = ref reference5;
					scene6 = scene5;
					eventSystem6 = eventSystem5;
					num = 8;
					continue;
					IL_023a:
					action3 = action2;
					smallPopupParam6 = smallPopupParam5;
					smallPopupParam4 = smallPopupParam3;
					reference4 = ref reference3;
					scene4 = scene3;
					eventSystem4 = eventSystem3;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((362090428), (-153990329))));
			goto IL_0178;
		}

		public static void SmallPopupInput(string title, int maxLength, Action<string> onConfirm, System.Action onCancel = null, bool checkSensitiveWord = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0253;
			IL_0253:
			num = 2;
			goto IL_000b;
			IL_000b:
			EventSystem eventSystem5 = default;
			Scene scene5 = default;
			ref Evt_ShowUIPanel<SmallPopupParam> reference5 = default;
			SmallPopupParam smallPopupParam9 = default;
			SmallPopupParam smallPopupParam7 = default;
			int num2 = default;
			object obj = default;
			SmallPopupParam smallPopupParam20 = default;
			SmallPopupParam smallPopupParam19 = default;
			ref Evt_ShowUIPanel<SmallPopupParam> reference11 = default;
			Scene scene11 = default;
			EventSystem eventSystem11 = default;
			EventSystem eventSystem10 = default;
			Scene scene10 = default;
			ref Evt_ShowUIPanel<SmallPopupParam> reference10 = default;
			SmallPopupParam smallPopupParam16 = default;
			SmallPopupParam smallPopupParam18 = default;
			int num6 = default;
			EventSystem eventSystem2 = default;
			Scene scene2 = default;
			ref Evt_ShowUIPanel<SmallPopupParam> reference2 = default;
			SmallPopupParam smallPopupParam = default;
			SmallPopupParam smallPopupParam2 = default;
			System.Action action = default;
			int num4 = default;
			SmallPopupParam smallPopupParam13 = default;
			SmallPopupParam smallPopupParam12 = default;
			ref Evt_ShowUIPanel<SmallPopupParam> reference8 = default;
			Scene scene8 = default;
			EventSystem eventSystem8 = default;
			EventSystem eventSystem4 = default;
			Scene scene4 = default;
			ref Evt_ShowUIPanel<SmallPopupParam> reference4 = default;
			SmallPopupParam smallPopupParam4 = default;
			SmallPopupParam smallPopupParam5 = default;
			Action<string> action2 = default;
			Evt_ShowUIPanel<SmallPopupParam> evt_ShowUIPanel = default;
			while (true)
			{
				EventSystem eventSystem12;
				Scene scene12;
				ref Evt_ShowUIPanel<SmallPopupParam> reference12;
				SmallPopupParam smallPopupParam21;
				SmallPopupParam smallPopupParam22;
				object obj2;
				EventSystem eventSystem9;
				Scene scene9;
				ref Evt_ShowUIPanel<SmallPopupParam> reference9;
				SmallPopupParam smallPopupParam15;
				SmallPopupParam smallPopupParam17;
				int num5;
				EventSystem eventSystem6;
				Scene scene6;
				ref Evt_ShowUIPanel<SmallPopupParam> reference6;
				SmallPopupParam smallPopupParam10;
				SmallPopupParam smallPopupParam8;
				int num3;
				EventSystem eventSystem3;
				Scene scene3;
				ref Evt_ShowUIPanel<SmallPopupParam> reference3;
				SmallPopupParam smallPopupParam3;
				SmallPopupParam smallPopupParam6;
				System.Action action3;
				EventSystem eventSystem13;
				Scene scene13;
				ref Evt_ShowUIPanel<SmallPopupParam> reference13;
				SmallPopupParam smallPopupParam23;
				SmallPopupParam smallPopupParam24;
				int num7;
				EventSystem eventSystem7;
				Scene scene7;
				ref Evt_ShowUIPanel<SmallPopupParam> reference7;
				SmallPopupParam smallPopupParam11;
				SmallPopupParam smallPopupParam14;
				Action<string> action4;
				switch (num)
				{
				case 8:
					eventSystem12 = eventSystem5;
					scene12 = scene5;
					reference12 = ref reference5;
					smallPopupParam21 = smallPopupParam9;
					smallPopupParam7.Mode = (ESmallPopupMode)num2;
					smallPopupParam22 = smallPopupParam21;
					obj2 = title;
					if (TraceRt.On)
					{
						obj = obj2;
						smallPopupParam20 = smallPopupParam22;
						smallPopupParam19 = smallPopupParam21;
						reference11 = ref reference12;
						scene11 = scene12;
						eventSystem11 = eventSystem12;
						num = 6;
						continue;
					}
					goto IL_02aa;
				case 12:
					eventSystem9 = eventSystem10;
					scene9 = scene10;
					reference9 = ref reference10;
					smallPopupParam15 = smallPopupParam16;
					smallPopupParam17 = smallPopupParam18;
					num5 = TraceRt.WI((num6), (520280615));
					goto IL_02d8;
				case 0:
					eventSystem6 = eventSystem5;
					scene6 = scene5;
					reference6 = ref reference5;
					smallPopupParam10 = smallPopupParam9;
					smallPopupParam8 = smallPopupParam7;
					num3 = TraceRt.WI((num2), (476791594));
					goto IL_027e;
				case 13:
					eventSystem3 = eventSystem2;
					scene3 = scene2;
					reference3 = ref reference2;
					smallPopupParam3 = smallPopupParam;
					smallPopupParam6 = smallPopupParam2;
					action3 = action;
					TraceRt.WO((action3), (429867878));
					goto IL_0362;
				case 10:
					eventSystem13 = eventSystem10;
					scene13 = scene10;
					reference13 = ref reference10;
					smallPopupParam23 = smallPopupParam16;
					smallPopupParam18.MaxLength = num6;
					smallPopupParam24 = smallPopupParam23;
					num7 = (checkSensitiveWord ? 1 : 0);
					if (TraceRt.On)
					{
						num4 = num7;
						smallPopupParam13 = smallPopupParam24;
						smallPopupParam12 = smallPopupParam23;
						reference8 = ref reference13;
						scene8 = scene13;
						eventSystem8 = eventSystem13;
						num = 5;
						continue;
					}
					goto IL_0306;
				case 1:
					eventSystem7 = eventSystem4;
					scene7 = scene4;
					reference7 = ref reference4;
					smallPopupParam11 = smallPopupParam4;
					smallPopupParam14 = smallPopupParam5;
					action4 = action2;
					TraceRt.WO((action4), (485924620));
					goto IL_0334;
				case 5:
					eventSystem13 = eventSystem8;
					scene13 = scene8;
					reference13 = ref reference8;
					smallPopupParam23 = smallPopupParam12;
					smallPopupParam24 = smallPopupParam13;
					num7 = TraceRt.WI((num4), (96984289));
					goto IL_0306;
				case 6:
					eventSystem12 = eventSystem11;
					scene12 = scene11;
					reference12 = ref reference11;
					smallPopupParam21 = smallPopupParam19;
					smallPopupParam22 = smallPopupParam20;
					obj2 = obj;
					TraceRt.WO((obj2), (ExprUtility.Add((537970396), (-67164089))));
					goto IL_02aa;
				case 2:
					eventSystem6 = Singleton<EventSystem>.Instance;
					scene6 = SceneUtil.FirstClientScene();
					evt_ShowUIPanel = new Evt_ShowUIPanel<SmallPopupParam>
					{
						PanelName = "SmallPopupPanel"
					};
					reference6 = ref evt_ShowUIPanel;
					smallPopupParam10 = new SmallPopupParam();
					smallPopupParam8 = smallPopupParam10;
					num3 = 1;
					if (TraceRt.On)
					{
						num2 = num3;
						smallPopupParam7 = smallPopupParam8;
						smallPopupParam9 = smallPopupParam10;
						reference5 = ref reference6;
						scene5 = scene6;
						eventSystem5 = eventSystem6;
						num = 0;
						continue;
					}
					goto IL_027e;
				case 11:
					eventSystem9 = eventSystem11;
					scene9 = scene11;
					reference9 = ref reference11;
					smallPopupParam15 = smallPopupParam19;
					smallPopupParam20.Title = (string)obj;
					smallPopupParam17 = smallPopupParam15;
					num5 = maxLength;
					if (TraceRt.On)
					{
						num6 = num5;
						smallPopupParam18 = smallPopupParam17;
						smallPopupParam16 = smallPopupParam15;
						reference10 = ref reference9;
						scene10 = scene9;
						eventSystem10 = eventSystem9;
						num = 12;
						continue;
					}
					goto IL_02d8;
				case 7:
					eventSystem7 = eventSystem8;
					scene7 = scene8;
					reference7 = ref reference8;
					smallPopupParam11 = smallPopupParam12;
					smallPopupParam13.CheckSensitiveWord = (byte)num4 != 0;
					smallPopupParam14 = smallPopupParam11;
					action4 = onConfirm;
					if (TraceRt.On)
					{
						action2 = action4;
						smallPopupParam5 = smallPopupParam14;
						smallPopupParam4 = smallPopupParam11;
						reference4 = ref reference7;
						scene4 = scene7;
						eventSystem4 = eventSystem7;
						num = 1;
						continue;
					}
					goto IL_0334;
				case 3:
					eventSystem3 = eventSystem4;
					scene3 = scene4;
					reference3 = ref reference4;
					smallPopupParam3 = smallPopupParam4;
					smallPopupParam5.OnInputConfirm = action2;
					smallPopupParam6 = smallPopupParam3;
					action3 = onCancel;
					if (TraceRt.On)
					{
						action = action3;
						smallPopupParam2 = smallPopupParam6;
						smallPopupParam = smallPopupParam3;
						reference2 = ref reference3;
						scene2 = scene3;
						eventSystem2 = eventSystem3;
						num = 13;
						continue;
					}
					goto IL_0362;
				case 9:
					{
						EventSystem eventSystem = eventSystem2;
						Scene scene = scene2;
						ref Evt_ShowUIPanel<SmallPopupParam> reference = ref reference2;
						SmallPopupParam p = smallPopupParam;
						smallPopupParam2.OnCancel = action;
						reference.p1 = p;
						((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowUIPanel));
						return;
					}
					IL_027e:
					num2 = num3;
					smallPopupParam7 = smallPopupParam8;
					smallPopupParam9 = smallPopupParam10;
					reference5 = ref reference6;
					scene5 = scene6;
					eventSystem5 = eventSystem6;
					num = 8;
					continue;
					IL_02d8:
					num6 = num5;
					smallPopupParam18 = smallPopupParam17;
					smallPopupParam16 = smallPopupParam15;
					reference10 = ref reference9;
					scene10 = scene9;
					eventSystem10 = eventSystem9;
					num = 10;
					continue;
					IL_0334:
					action2 = action4;
					smallPopupParam5 = smallPopupParam14;
					smallPopupParam4 = smallPopupParam11;
					reference4 = ref reference7;
					scene4 = scene7;
					eventSystem4 = eventSystem7;
					num = 3;
					continue;
					IL_02aa:
					obj = obj2;
					smallPopupParam20 = smallPopupParam22;
					smallPopupParam19 = smallPopupParam21;
					reference11 = ref reference12;
					scene11 = scene12;
					eventSystem11 = eventSystem12;
					num = 11;
					continue;
					IL_0306:
					num4 = num7;
					smallPopupParam13 = smallPopupParam24;
					smallPopupParam12 = smallPopupParam23;
					reference8 = ref reference13;
					scene8 = scene13;
					eventSystem8 = eventSystem13;
					num = 7;
					continue;
					IL_0362:
					action = action3;
					smallPopupParam2 = smallPopupParam6;
					smallPopupParam = smallPopupParam3;
					reference2 = ref reference3;
					scene2 = scene3;
					eventSystem2 = eventSystem3;
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E2((ExprUtility.Xor((-1908564889), (-1675283133))), (maxLength), (checkSensitiveWord ? 1 : 0));
			goto IL_0253;
		}

		public static void SmallPopupInput(string title, int maxLength, string initialText, Action<string> onConfirm, System.Action onCancel = null, bool checkSensitiveWord = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0292;
			IL_0292:
			num = 15;
			goto IL_000b;
			IL_000b:
			EventSystem eventSystem13 = default;
			Scene scene13 = default;
			ref Evt_ShowUIPanel<SmallPopupParam> reference13 = default;
			SmallPopupParam smallPopupParam22 = default;
			SmallPopupParam smallPopupParam24 = default;
			object obj2 = default;
			int num6 = default;
			SmallPopupParam smallPopupParam13 = default;
			SmallPopupParam smallPopupParam15 = default;
			ref Evt_ShowUIPanel<SmallPopupParam> reference8 = default;
			Scene scene8 = default;
			EventSystem eventSystem8 = default;
			EventSystem eventSystem7 = default;
			Scene scene7 = default;
			ref Evt_ShowUIPanel<SmallPopupParam> reference7 = default;
			SmallPopupParam smallPopupParam12 = default;
			SmallPopupParam smallPopupParam11 = default;
			int num5 = default;
			EventSystem eventSystem11 = default;
			Scene scene11 = default;
			ref Evt_ShowUIPanel<SmallPopupParam> reference11 = default;
			SmallPopupParam smallPopupParam20 = default;
			SmallPopupParam smallPopupParam19 = default;
			Action<string> action4 = default;
			System.Action action = default;
			SmallPopupParam smallPopupParam2 = default;
			SmallPopupParam smallPopupParam = default;
			ref Evt_ShowUIPanel<SmallPopupParam> reference2 = default;
			Scene scene2 = default;
			EventSystem eventSystem2 = default;
			EventSystem eventSystem15 = default;
			Scene scene15 = default;
			ref Evt_ShowUIPanel<SmallPopupParam> reference15 = default;
			SmallPopupParam smallPopupParam28 = default;
			SmallPopupParam smallPopupParam27 = default;
			object obj4 = default;
			int num3 = default;
			SmallPopupParam smallPopupParam8 = default;
			SmallPopupParam smallPopupParam6 = default;
			ref Evt_ShowUIPanel<SmallPopupParam> reference5 = default;
			Scene scene5 = default;
			EventSystem eventSystem5 = default;
			Evt_ShowUIPanel<SmallPopupParam> evt_ShowUIPanel = default;
			while (true)
			{
				EventSystem eventSystem9;
				Scene scene9;
				ref Evt_ShowUIPanel<SmallPopupParam> reference9;
				SmallPopupParam smallPopupParam16;
				SmallPopupParam smallPopupParam14;
				int num7;
				EventSystem eventSystem6;
				Scene scene6;
				ref Evt_ShowUIPanel<SmallPopupParam> reference6;
				SmallPopupParam smallPopupParam9;
				SmallPopupParam smallPopupParam10;
				int num4;
				EventSystem eventSystem3;
				Scene scene3;
				ref Evt_ShowUIPanel<SmallPopupParam> reference3;
				SmallPopupParam smallPopupParam3;
				SmallPopupParam smallPopupParam4;
				System.Action action2;
				EventSystem eventSystem12;
				Scene scene12;
				ref Evt_ShowUIPanel<SmallPopupParam> reference12;
				SmallPopupParam smallPopupParam21;
				SmallPopupParam smallPopupParam23;
				object obj;
				EventSystem eventSystem4;
				Scene scene4;
				ref Evt_ShowUIPanel<SmallPopupParam> reference4;
				SmallPopupParam smallPopupParam5;
				SmallPopupParam smallPopupParam7;
				int num2;
				EventSystem eventSystem10;
				Scene scene10;
				ref Evt_ShowUIPanel<SmallPopupParam> reference10;
				SmallPopupParam smallPopupParam17;
				SmallPopupParam smallPopupParam18;
				Action<string> action3;
				EventSystem eventSystem14;
				Scene scene14;
				ref Evt_ShowUIPanel<SmallPopupParam> reference14;
				SmallPopupParam smallPopupParam25;
				SmallPopupParam smallPopupParam26;
				object obj3;
				switch (num)
				{
				case 14:
					eventSystem9 = eventSystem13;
					scene9 = scene13;
					reference9 = ref reference13;
					smallPopupParam16 = smallPopupParam22;
					smallPopupParam24.Title = (string)obj2;
					smallPopupParam14 = smallPopupParam16;
					num7 = maxLength;
					if (TraceRt.On)
					{
						num6 = num7;
						smallPopupParam13 = smallPopupParam14;
						smallPopupParam15 = smallPopupParam16;
						reference8 = ref reference9;
						scene8 = scene9;
						eventSystem8 = eventSystem9;
						num = 13;
						continue;
					}
					goto IL_0333;
				case 11:
					eventSystem6 = eventSystem7;
					scene6 = scene7;
					reference6 = ref reference7;
					smallPopupParam9 = smallPopupParam12;
					smallPopupParam10 = smallPopupParam11;
					num4 = TraceRt.WI((num5), (ExprUtility.Xor((-1156249937), (-1457439869))));
					goto IL_02d9;
				case 1:
					eventSystem3 = eventSystem11;
					scene3 = scene11;
					reference3 = ref reference11;
					smallPopupParam3 = smallPopupParam20;
					smallPopupParam19.OnInputConfirm = action4;
					smallPopupParam4 = smallPopupParam3;
					action2 = onCancel;
					if (TraceRt.On)
					{
						action = action2;
						smallPopupParam2 = smallPopupParam4;
						smallPopupParam = smallPopupParam3;
						reference2 = ref reference3;
						scene2 = scene3;
						eventSystem2 = eventSystem3;
						num = 4;
						continue;
					}
					goto IL_03eb;
				case 6:
					eventSystem12 = eventSystem7;
					scene12 = scene7;
					reference12 = ref reference7;
					smallPopupParam21 = smallPopupParam12;
					smallPopupParam11.Mode = (ESmallPopupMode)num5;
					smallPopupParam23 = smallPopupParam21;
					obj = title;
					if (TraceRt.On)
					{
						obj2 = obj;
						smallPopupParam24 = smallPopupParam23;
						smallPopupParam22 = smallPopupParam21;
						reference13 = ref reference12;
						scene13 = scene12;
						eventSystem13 = eventSystem12;
						num = 0;
						continue;
					}
					goto IL_0305;
				case 13:
					eventSystem9 = eventSystem8;
					scene9 = scene8;
					reference9 = ref reference8;
					smallPopupParam16 = smallPopupParam15;
					smallPopupParam14 = smallPopupParam13;
					num7 = TraceRt.WI((num6), (316932465));
					goto IL_0333;
				case 7:
					eventSystem4 = eventSystem15;
					scene4 = scene15;
					reference4 = ref reference15;
					smallPopupParam5 = smallPopupParam28;
					smallPopupParam27.InitialText = (string)obj4;
					smallPopupParam7 = smallPopupParam5;
					num2 = (checkSensitiveWord ? 1 : 0);
					if (TraceRt.On)
					{
						num3 = num2;
						smallPopupParam8 = smallPopupParam7;
						smallPopupParam6 = smallPopupParam5;
						reference5 = ref reference4;
						scene5 = scene4;
						eventSystem5 = eventSystem4;
						num = 2;
						continue;
					}
					goto IL_038f;
				case 12:
					eventSystem10 = eventSystem11;
					scene10 = scene11;
					reference10 = ref reference11;
					smallPopupParam17 = smallPopupParam20;
					smallPopupParam18 = smallPopupParam19;
					action3 = action4;
					TraceRt.WO((action3), (ExprUtility.Xor((976121749), (967863319))));
					goto IL_03bd;
				case 3:
					eventSystem14 = eventSystem15;
					scene14 = scene15;
					reference14 = ref reference15;
					smallPopupParam25 = smallPopupParam28;
					smallPopupParam26 = smallPopupParam27;
					obj3 = obj4;
					TraceRt.WO((obj3), (521663832));
					goto IL_0361;
				case 9:
					eventSystem14 = eventSystem8;
					scene14 = scene8;
					reference14 = ref reference8;
					smallPopupParam25 = smallPopupParam15;
					smallPopupParam13.MaxLength = num6;
					smallPopupParam26 = smallPopupParam25;
					obj3 = initialText;
					if (TraceRt.On)
					{
						obj4 = obj3;
						smallPopupParam27 = smallPopupParam26;
						smallPopupParam28 = smallPopupParam25;
						reference15 = ref reference14;
						scene15 = scene14;
						eventSystem15 = eventSystem14;
						num = 3;
						continue;
					}
					goto IL_0361;
				case 0:
					eventSystem12 = eventSystem13;
					scene12 = scene13;
					reference12 = ref reference13;
					smallPopupParam21 = smallPopupParam22;
					smallPopupParam23 = smallPopupParam24;
					obj = obj2;
					TraceRt.WO((obj), (523510877));
					goto IL_0305;
				case 8:
					eventSystem10 = eventSystem5;
					scene10 = scene5;
					reference10 = ref reference5;
					smallPopupParam17 = smallPopupParam6;
					smallPopupParam8.CheckSensitiveWord = (byte)num3 != 0;
					smallPopupParam18 = smallPopupParam17;
					action3 = onConfirm;
					if (TraceRt.On)
					{
						action4 = action3;
						smallPopupParam19 = smallPopupParam18;
						smallPopupParam20 = smallPopupParam17;
						reference11 = ref reference10;
						scene11 = scene10;
						eventSystem11 = eventSystem10;
						num = 12;
						continue;
					}
					goto IL_03bd;
				case 15:
					eventSystem6 = Singleton<EventSystem>.Instance;
					scene6 = SceneUtil.FirstClientScene();
					evt_ShowUIPanel = new Evt_ShowUIPanel<SmallPopupParam>
					{
						PanelName = "SmallPopupPanel"
					};
					reference6 = ref evt_ShowUIPanel;
					smallPopupParam9 = new SmallPopupParam();
					smallPopupParam10 = smallPopupParam9;
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num5 = num4;
						smallPopupParam11 = smallPopupParam10;
						smallPopupParam12 = smallPopupParam9;
						reference7 = ref reference6;
						scene7 = scene6;
						eventSystem7 = eventSystem6;
						num = 11;
						continue;
					}
					goto IL_02d9;
				case 2:
					eventSystem4 = eventSystem5;
					scene4 = scene5;
					reference4 = ref reference5;
					smallPopupParam5 = smallPopupParam6;
					smallPopupParam7 = smallPopupParam8;
					num2 = TraceRt.WI((num3), (ExprUtility.Add((-2121029200), (-1764218841))));
					goto IL_038f;
				case 4:
					eventSystem3 = eventSystem2;
					scene3 = scene2;
					reference3 = ref reference2;
					smallPopupParam3 = smallPopupParam;
					smallPopupParam4 = smallPopupParam2;
					action2 = action;
					TraceRt.WO((action2), (418684728));
					goto IL_03eb;
				case 10:
					{
						EventSystem eventSystem = eventSystem2;
						Scene scene = scene2;
						ref Evt_ShowUIPanel<SmallPopupParam> reference = ref reference2;
						SmallPopupParam p = smallPopupParam;
						smallPopupParam2.OnCancel = action;
						reference.p1 = p;
						((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowUIPanel));
						return;
					}
					IL_0333:
					num6 = num7;
					smallPopupParam13 = smallPopupParam14;
					smallPopupParam15 = smallPopupParam16;
					reference8 = ref reference9;
					scene8 = scene9;
					eventSystem8 = eventSystem9;
					num = 9;
					continue;
					IL_03eb:
					action = action2;
					smallPopupParam2 = smallPopupParam4;
					smallPopupParam = smallPopupParam3;
					reference2 = ref reference3;
					scene2 = scene3;
					eventSystem2 = eventSystem3;
					num = 10;
					continue;
					IL_0361:
					obj4 = obj3;
					smallPopupParam27 = smallPopupParam26;
					smallPopupParam28 = smallPopupParam25;
					reference15 = ref reference14;
					scene15 = scene14;
					eventSystem15 = eventSystem14;
					num = 7;
					continue;
					IL_03bd:
					action4 = action3;
					smallPopupParam19 = smallPopupParam18;
					smallPopupParam20 = smallPopupParam17;
					reference11 = ref reference10;
					scene11 = scene10;
					eventSystem11 = eventSystem10;
					num = 1;
					continue;
					IL_02d9:
					num5 = num4;
					smallPopupParam11 = smallPopupParam10;
					smallPopupParam12 = smallPopupParam9;
					reference7 = ref reference6;
					scene7 = scene6;
					eventSystem7 = eventSystem6;
					num = 6;
					continue;
					IL_038f:
					num3 = num2;
					smallPopupParam8 = smallPopupParam7;
					smallPopupParam6 = smallPopupParam5;
					reference5 = ref reference4;
					scene5 = scene4;
					eventSystem5 = eventSystem4;
					num = 8;
					continue;
					IL_0305:
					obj2 = obj;
					smallPopupParam24 = smallPopupParam23;
					smallPopupParam22 = smallPopupParam21;
					reference13 = ref reference12;
					scene13 = scene12;
					eventSystem13 = eventSystem12;
					num = 14;
					continue;
				}
				break;
			}
			TraceRt.E2((536482836), (maxLength), (checkSensitiveWord ? 1 : 0));
			goto IL_0292;
		}

		public static void ShowCommonConsumePopup(int itemId, int ownedCount, int consumedCount, string content, System.Action onConfirm, string extraContent = "")
		{
			CommonConsumeData p = new CommonConsumeData
			{
				ItemId = itemId,
				OwnedCount = ownedCount,
				ConsumedCount = consumedCount,
				Content = content,
				ExtraContent = extraContent,
				OnConfirm = onConfirm
			};
			((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(SceneUtil.FirstClientScene()), (new Evt_ShowUIPanel<CommonConsumeData>
			{
				PanelName = "CommonConsumePopupPanel",
				p1 = p
			}));
		}
	}
}
