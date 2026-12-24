namespace VGame.Model.Network
{
	public class NetWorkUtils
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CAuditServerInfo, IEnumerable<ZoneInfo>> <>9__7_0;

			public static Func<CAuditServerInfo, string> <>9__7_1;

			public static Func<ZoneInfo, int> <>9__7_2;

			public static Func<ZoneInfo, string> <>9__7_3;

			public static Func<CPubServerInfo, IEnumerable<ZoneInfo>> <>9__7_4;

			public static Func<CPubServerInfo, string> <>9__7_5;

			public static Func<ZoneInfo, int> <>9__7_6;

			public static Func<ZoneInfo, string> <>9__7_7;

			public static Func<CServerInfo, IEnumerable<ZoneInfo>> <>9__7_8;

			public static Func<CServerInfo, string> <>9__7_9;

			public static Func<ZoneInfo, int> <>9__7_10;

			public static Func<ZoneInfo, string> <>9__7_11;

			internal IEnumerable<ZoneInfo> <GetServerAndZoneName>b__7_0(CAuditServerInfo s)
			{
				return ((CAuditServerInfo)(s)).ZoneList;
			}

			internal string <GetServerAndZoneName>b__7_1(CAuditServerInfo s)
			{
				return ((CAuditServerInfo)(s)).Name;
			}

			internal int <GetServerAndZoneName>b__7_2(ZoneInfo z)
			{
				return ((ZoneInfo)(z)).ZoneID;
			}

			internal string <GetServerAndZoneName>b__7_3(ZoneInfo z)
			{
				return ((ZoneInfo)(z)).Name;
			}

			internal IEnumerable<ZoneInfo> <GetServerAndZoneName>b__7_4(CPubServerInfo s)
			{
				return ((CPubServerInfo)(s)).ZoneList;
			}

			internal string <GetServerAndZoneName>b__7_5(CPubServerInfo s)
			{
				return ((CPubServerInfo)(s)).Name;
			}

			internal int <GetServerAndZoneName>b__7_6(ZoneInfo z)
			{
				return ((ZoneInfo)(z)).ZoneID;
			}

			internal string <GetServerAndZoneName>b__7_7(ZoneInfo z)
			{
				return ((ZoneInfo)(z)).Name;
			}

			internal IEnumerable<ZoneInfo> <GetServerAndZoneName>b__7_8(CServerInfo s)
			{
				return ((CServerInfo)(s)).ZoneList;
			}

			internal string <GetServerAndZoneName>b__7_9(CServerInfo s)
			{
				return ((CServerInfo)(s)).Name;
			}

			internal int <GetServerAndZoneName>b__7_10(ZoneInfo z)
			{
				return ((ZoneInfo)(z)).ZoneID;
			}

			internal string <GetServerAndZoneName>b__7_11(ZoneInfo z)
			{
				return ((ZoneInfo)(z)).Name;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public System.Action clickCallback;

			internal void <ShowErrorMessage>b__0(CommonPopupCallbackData _)
			{
				int num = 1;
				System.Action action = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						return;
					case 0:
						action();
						return;
					}
					System.Action action2 = clickCallback;
					if (action2 == null)
					{
						action = action2;
						num = 2;
					}
					else
					{
						action = action2;
						num = 0;
					}
				}
			}

			internal void <ShowErrorMessage>b__1(CommonPopupCallbackData _)
			{
				int num = 2;
				System.Action action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return;
					case 0:
						action();
						return;
					}
					System.Action action2 = clickCallback;
					if (action2 == null)
					{
						action = action2;
						num = 1;
					}
					else
					{
						action = action2;
						num = 0;
					}
				}
			}
		}

		public static bool IsTokenError(ConnectorErrorCode errorcode)
		{
			return NetErrorUtils.IsTokenError((ConnectorErrorCode)((int)errorcode));
		}

		public static bool IsClientTokenError(int ret_code)
		{
						goto __obf_state_1246_default;
			__obf_state_1246_0:
				return ret_code == (-300113);
			__obf_state_1246_1:
				if (ret_code != ExprUtility.Multiply((2095140911), (-721463276)))
				{
					goto __obf_state_1246_0;
				}
				goto IL_008d;
			__obf_state_1246_default:
				if (ret_code != ExprUtility.Add((2088064144), (-2088364249)))
				{
					goto __obf_state_1246_2;
				}
				goto IL_008d;
			__obf_state_1246_2:
				if (ret_code != -300104)
				{
					goto __obf_state_1246_1;
				}
				goto IL_008d;
			__obf_state_1246_3:
				{
					return (byte)(1) != 0;
				}
			IL_008d:
				goto __obf_state_1246_3;


		}

		public static bool IsLoginTicketExpired(int code)
		{
						goto __obf_state_1247_default;
			__obf_state_1247_4:
				if (code != -300108)
				{
					goto __obf_state_1247_2;
				}
				goto IL_002c;
			__obf_state_1247_default:
				if (!NetWorkUtils.IsTokenError((ConnectorErrorCode)(code)))
				{
					goto __obf_state_1247_1;
				}
				goto IL_002c;
			__obf_state_1247_1:
				if (code != -300104)
				{
					goto __obf_state_1247_4;
				}
				goto IL_002c;
			__obf_state_1247_2:
				return code == -300107;
			__obf_state_1247_0:
				{
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_002c:
				goto __obf_state_1247_0;


		}

		public static void ShowErrorMessageFromServer(string retMsg, int errorCode, Scene clientScene = null, System.Action clickCallback = null)
		{
			int num = 7;
			string text = default;
			CErrorInfo cErrorInfo = default;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				default:
					num = (string.IsNullOrEmpty(retMsg) ? 5 : 3);
					break;
				case 3:
					text = retMsg;
					goto IL_00ce;
				case 4:
					if (string.IsNullOrEmpty(((CErrorInfo)(cErrorInfo)).Text))
					{
						goto IL_0063;
					}
					num = 1;
					break;
				case 0:
					text = (string)obj;
					goto IL_00ce;
				case 5:
					cErrorInfo = ((TbErrorInfo)(((Tables)(CfgManager.tables)).TbErrorInfo)).GetOrDefault((errorCode));
					if (cErrorInfo != null)
					{
						num = 4;
						break;
					}
					goto IL_0063;
				case 6:
					text2 = ZString.Format((string)("操作失败，错误码：{0}"), (errorCode));
					goto IL_00d9;
				case 1:
					text2 = ((CErrorInfo)(cErrorInfo)).Text;
					goto IL_00d9;
				case 2:
					{
						NetWorkUtils.ShowErrorMessage((string)(text), (errorCode), (Scene)(clientScene), (System.Action)(clickCallback));
						return;
					}
					IL_00d9:
					obj = text2;
					num = 0;
					break;
					IL_00ce:
					num = 2;
					break;
					IL_0063:
					num = 6;
					break;
				}
			}
		}

		public unsafe static void ShowErrorMessage(string content, int errorCode, Scene clientScene = null, System.Action clickCallback = null)
		{
			int num = 2;
			<>c__DisplayClass4_0 obj21 = default;
			ref Utf8ValueStringBuilder reference2 = default;
			object obj17 = default;
			object obj18 = default;
			BattleStateComponent battleStateComponent = default;
			NetworkComponent networkComponent = default;
			ZoneSession zoneSession = default;
			string text2 = default;
			string text3 = default;
			ref Utf8ValueStringBuilder reference = default;
			object obj3 = default;
			object obj20 = default;
			PlayerComponent playerComponent = default;
			Scene scene = default;
			string text4 = default;
			string text = default;
			int num2 = default;
			Uri uri = default;
			int num3 = default;
			object value2 = default;
			FieldInfo field = default;
			object value = default;
			PropertyInfo property = default;
			string text5 = default;
			string text6 = default;
			TbAuditServerInfo tbAuditServerInfo2 = default;
			List<CAuditServerInfo> list = default;
			object obj7 = default;
			CAuditServerInfo current = default;
			object obj6 = default;
			ZoneInfo current2 = default;
			List<CPubServerInfo> list2 = default;
			object obj12 = default;
			TbPubServerInfo tbPubServerInfo = default;
			CPubServerInfo current3 = default;
			object obj10 = default;
			ZoneInfo current4 = default;
			List<CServerInfo> list3 = default;
			object obj16 = default;
			TbServerInfo tbServerInfo = default;
			CServerInfo current5 = default;
			object obj14 = default;
			ZoneInfo current6 = default;
			PromptType promptType = default;
			CErrorInfo cErrorInfo = default;
			string text9 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				default:
					obj21 = new <>c__DisplayClass4_0();
					obj21.clickCallback = clickCallback;
					num = ((errorCode != 4) ? 0 : 1);
					break;
				case 1:
				{
					Action<CommonPopupCallbackData> action2 = obj21.<ShowErrorMessage>b__0;
					int num10 = 1;
					int num11 = 1;
					int num12 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((246219967));
					UIHelper.ShowMessagePopup((string)(content), (Action<CommonPopupCallbackData>)(action2), (MessageBoxStyle)(num10), (string)("提示"), (string)("确 认"), (string)("取 消"), (((byte)num11)) != 0, (null), (CommonPopupState)(num12));
					TraceRt.ViewExit();
					return;
				}
				case 0:
				{
					Utf8ValueStringBuilder utf8ValueStringBuilder = ZString.CreateUtf8StringBuilder();
					try
					{
						num = 12;
						while (true)
						{
							ref Utf8ValueStringBuilder reference3;
							object obj19;
							string text7;
							object obj2;
							string text10;
							switch (num)
							{
							case 7:
								((Utf8ValueStringBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference2)))->AppendLine((string)(ZString.Format((string)(obj17), (string)(obj18))));
								goto IL_02f1;
							default:
								((Utf8ValueStringBuilder*)((nint)(&utf8ValueStringBuilder)))->AppendLine((string)(content));
								if (Define.ShowEnvSelect)
								{
									num = 0;
									continue;
								}
								goto IL_140a;
							case 9:
								((Utf8ValueStringBuilder*)((nint)(&utf8ValueStringBuilder)))->AppendLine((string)(ZString.Format((string)("Game SID: {0}"), (((BattleStateComponent)(battleStateComponent)).gameSid))));
								goto IL_0214;
							case 4:
								networkComponent = ((Entity)(clientScene)).GetComponent<NetworkComponent>();
								zoneSession = ((Entity)(clientScene)).GetComponent<ZoneSession>();
								text2 = "未知";
								text3 = "未知";
								if (zoneSession != null)
								{
									num = 8;
									continue;
								}
								goto IL_0599;
							case 13:
								reference3 = ref reference;
								obj19 = obj3;
								text7 = Define.editorOpenId;
								goto IL_0331;
							case 3:
								battleStateComponent = (BattleStateComponent)obj20;
								if (battleStateComponent != null)
								{
									num = 9;
									continue;
								}
								goto IL_0214;
							case 10:
								playerComponent = ((Entity)(clientScene)).GetComponent<PlayerComponent>();
								if (playerComponent != null)
								{
									num = 2;
									continue;
								}
								goto IL_02f1;
							case 1:
								reference3 = ref reference;
								obj19 = obj3;
								text7 = ((PlayerComponent)(playerComponent)).OpenID;
								goto IL_0331;
							case 0:
								((Utf8ValueStringBuilder*)((nint)(&utf8ValueStringBuilder)))->AppendLine((string)(ZString.Format((string)("错误码：{0}"), (errorCode))));
								if (clientScene != null)
								{
									num = 10;
									continue;
								}
								goto IL_140a;
							case 6:
							{
								Scene scene2 = ((Scene)(clientScene)).CurrentScene();
								if (scene2 == null)
								{
									scene = scene2;
									num = 5;
								}
								else
								{
									scene = scene2;
									num = 11;
								}
								continue;
							}
							case 2:
								((Utf8ValueStringBuilder*)((nint)(&utf8ValueStringBuilder)))->AppendLine((string)(ZString.Format((string)("玩家名称：{0}"), (string)(((PlayerComponent)(playerComponent)).Name))));
								((Utf8ValueStringBuilder*)((nint)(&utf8ValueStringBuilder)))->AppendLine((string)(ZString.Format((string)("GID：{0}"), (((PlayerComponent)(playerComponent)).GID))));
								if (string.IsNullOrEmpty(((PlayerComponent)(playerComponent)).OpenID))
								{
									obj3 = "Open ID：{0}";
									reference = ref utf8ValueStringBuilder;
									num = 13;
								}
								else
								{
									obj3 = "Open ID：{0}";
									reference = ref utf8ValueStringBuilder;
									num = 1;
								}
								continue;
							case 5:
								obj2 = null;
								break;
							case 11:
								obj2 = ((Entity)(scene)).GetComponent<BattleStateComponent>();
								break;
							case 8:
								{
									if (((ZoneSession)(zoneSession)).ZoneConn != null)
									{
										try
										{
											num = 1;
											while (true)
											{
												switch (num)
												{
												case 4:
													if (text4.StartsWith("tcp://"))
													{
														num = 7;
														break;
													}
													goto end_IL_0385;
												case 6:
													text2 = text.Substring(0, num2);
													text3 = text.Substring(num2 + ExprUtility.Xor((-2097817526), (-2097817525)));
													goto end_IL_0385;
												default:
													text4 = ((GCloudConnection)(((ZoneSession)(zoneSession)).ZoneConn)).URL;
													if (!string.IsNullOrEmpty(text4))
													{
														num = 0;
														break;
													}
													goto end_IL_0385;
												case 3:
													text3 = ((Uri)(uri)).Port.ToString();
													goto end_IL_0385;
												case 2:
													text2 = ((Uri)(uri)).Host;
													if (((Uri)(uri)).Port > 0)
													{
														num = 3;
														break;
													}
													goto end_IL_0385;
												case 0:
													num = (Uri.TryCreate((string)(text4), (UriKind)(1), out *(Uri*)((UIntPtr)(&uri))) ? 2 : 4);
													break;
												case 7:
													text = text4.Substring(6);
													num2 = text.LastIndexOf((char)ExprUtility.Multiply((1449687789), (-2044524574)));
													if (num2 > 0)
													{
														num = 5;
														break;
													}
													goto IL_0480;
												case 5:
													{
														if (num2 < text.Length - ExprUtility.Xor((-2097817526), (-2097817525)))
														{
															num = 6;
															break;
														}
														goto IL_0480;
													}
													IL_0480:
													text2 = text;
													goto end_IL_0385;
												}
												continue;
												end_IL_0385:
												break;
											}
										}
										catch
										{
											switch (0)
											{
											case 0:
												break;
											}
										}
									}
									goto IL_0599;
								}
								IL_0599:
								switch (0)
								{
								}
								num3 = ExprUtility.Multiply((-1691519837), (0));
								if (networkComponent != null)
								{
									try
									{
										num = 3;
										while (true)
										{
											switch (num)
											{
											case 2:
												value2 = field.GetValue(networkComponent);
												if (value2 != null)
												{
													num = 0;
													continue;
												}
												break;
											case 1:
												num3 = Convert.ToInt32(value);
												if (num3 < 0)
												{
													num = 5;
													continue;
												}
												break;
											case 0:
												property = value2.GetType().GetProperty("ZoneId");
												if (property != null)
												{
													num = 4;
													continue;
												}
												break;
											default:
												field = networkComponent.GetType().GetField("transportComponent", (BindingFlags)(20));
												if (field != null)
												{
													num = 2;
													continue;
												}
												break;
											case 4:
												value = property.GetValue(value2);
												if (value != null)
												{
													num = 1;
													continue;
												}
												break;
											case 5:
												num3 = ExprUtility.Multiply((-1691519837), (0));
												break;
											}
											break;
										}
									}
									catch
									{
										switch (0)
										{
										case 0:
											break;
										}
									}
								}
								switch (0)
								{
								}
								text5 = "未知";
								text6 = "未知";
								if (num3 > ExprUtility.Multiply((-1691519837), (0)))
								{
									try
									{
										num = 0;
										while (true)
										{
											object obj8;
											switch (num)
											{
											case 5:
												obj8 = ((TbAuditServerInfo)(tbAuditServerInfo2)).DataList;
												goto IL_07f2;
											case 1:
												list = (List<CAuditServerInfo>)obj7;
												if (list != null)
												{
													num = 2;
													continue;
												}
												break;
											case 4:
												obj8 = null;
												goto IL_07f2;
											case 2:
												if (list.Count > 0)
												{
													num = 3;
													continue;
												}
												break;
											default:
											{
												TbAuditServerInfo tbAuditServerInfo = ((Tables)(CfgManager.tables)).TbAuditServerInfo;
												if (tbAuditServerInfo == null)
												{
													tbAuditServerInfo2 = tbAuditServerInfo;
													num = 4;
												}
												else
												{
													tbAuditServerInfo2 = tbAuditServerInfo;
													num = 5;
												}
												continue;
											}
											case 3:
												{
													List<CAuditServerInfo>.Enumerator enumerator = list.GetEnumerator();
													try
													{
														while (true)
														{
															IL_0a3a:
															num = 2;
															while (true)
															{
																switch (num)
																{
																case 2:
																{
																	if (!enumerator.MoveNext())
																	{
																		goto end_IL_0a05;
																	}
																	num = 1;
																	while (true)
																	{
																		object obj5;
																		switch (num)
																		{
																		case 3:
																			break;
																		default:
																			current = enumerator.Current;
																			if (current == null)
																			{
																				obj5 = null;
																				goto IL_08b3;
																			}
																			num = 0;
																			continue;
																		case 0:
																			obj5 = ((CAuditServerInfo)(current)).ZoneList;
																			goto IL_08b3;
																		case 2:
																			goto IL_08a5;
																		case 4:
																			goto end_IL_0815;
																			IL_08b3:
																			obj6 = obj5;
																			num = 2;
																			continue;
																		}
																		if (((CAuditServerInfo)(current)).ZoneList.Count <= ExprUtility.Multiply((-1691519837), (0)))
																		{
																			goto end_IL_0a07;
																		}
																		num = 4;
																		continue;
																		IL_08a5:
																		if (obj6 == null)
																		{
																			goto end_IL_0a07;
																		}
																		num = 3;
																		continue;
																		end_IL_0815:
																		break;
																	}
																	List<ZoneInfo>.Enumerator enumerator2 = ((CAuditServerInfo)(current)).ZoneList.GetEnumerator();
																	try
																	{
																		while (true)
																		{
																			IL_0966:
																			num = 2;
																			while (true)
																			{
																				switch (num)
																				{
																				case 2:
																					if (!enumerator2.MoveNext())
																					{
																						goto end_IL_08dd;
																					}
																					num = 3;
																					continue;
																				case 6:
																					if (!string.IsNullOrEmpty(((ZoneInfo)(current2)).Name))
																					{
																						num = 5;
																						continue;
																					}
																					goto end_IL_08dd;
																				case 4:
																					if (((ZoneInfo)(current2)).ZoneID == num3)
																					{
																						num = 0;
																						continue;
																					}
																					break;
																				case 0:
																					if (!string.IsNullOrEmpty(((CAuditServerInfo)(current)).Name))
																					{
																						num = 1;
																						continue;
																					}
																					goto IL_095a;
																				case 1:
																					text5 = ((CAuditServerInfo)(current)).Name;
																					goto IL_095a;
																				default:
																					current2 = enumerator2.Current;
																					if (current2 != null)
																					{
																						num = 4;
																						continue;
																					}
																					break;
																				case 5:
																					{
																						text6 = ((ZoneInfo)(current2)).Name;
																						goto end_IL_08dd;
																					}
																					IL_095a:
																					num = 6;
																					continue;
																				}
																				goto IL_0966;
																				continue;
																				end_IL_08dd:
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
																			((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
																			break;
																		}
																	}
																	num = 1;
																	continue;
																}
																case 0:
																	if (!(text6 != "未知"))
																	{
																		break;
																	}
																	goto end_IL_0a05;
																default:
																	{
																		if (!(text5 != "未知"))
																		{
																			num = 0;
																			continue;
																		}
																		goto end_IL_0a05;
																	}
																	end_IL_0a07:
																	break;
																}
																goto IL_0a3a;
																continue;
																end_IL_0a05:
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
													break;
												}
												IL_07f2:
												obj7 = obj8;
												num = 1;
												continue;
											}
											break;
										}
										num = 7;
										while (true)
										{
											object obj11;
											switch (num)
											{
											case 5:
												list2 = (List<CPubServerInfo>)obj12;
												if (list2 != null)
												{
													num = 3;
													continue;
												}
												break;
											default:
												if (!(text5 == "未知"))
												{
													num = 2;
													continue;
												}
												goto IL_0b27;
											case 2:
												if (!(text6 == "未知"))
												{
													break;
												}
												goto IL_0b27;
											case 1:
												obj11 = null;
												goto IL_0b8e;
											case 3:
												if (list2.Count > 0)
												{
													num = 6;
													continue;
												}
												break;
											case 4:
											{
												TbPubServerInfo tbPubServerInfo2 = ((Tables)(CfgManager.tables)).TbPubServerInfo;
												if (tbPubServerInfo2 == null)
												{
													tbPubServerInfo = tbPubServerInfo2;
													num = 1;
												}
												else
												{
													tbPubServerInfo = tbPubServerInfo2;
													num = 0;
												}
												continue;
											}
											case 0:
												obj11 = ((TbPubServerInfo)(tbPubServerInfo)).DataList;
												goto IL_0b8e;
											case 6:
												{
													List<CPubServerInfo>.Enumerator enumerator3 = list2.GetEnumerator();
													try
													{
														while (true)
														{
															IL_0da7:
															num = 0;
															while (true)
															{
																switch (num)
																{
																default:
																	if (!(text5 != "未知"))
																	{
																		num = 1;
																		continue;
																	}
																	goto end_IL_0d92;
																case 1:
																	if (!(text6 != "未知"))
																	{
																		break;
																	}
																	goto end_IL_0d92;
																case 0:
																	{
																		if (!enumerator3.MoveNext())
																		{
																			goto end_IL_0d92;
																		}
																		num = 2;
																		while (true)
																		{
																			object obj9;
																			switch (num)
																			{
																			case 4:
																				break;
																			default:
																				current3 = enumerator3.Current;
																				if (current3 == null)
																				{
																					obj9 = null;
																					goto IL_0c43;
																				}
																				num = 1;
																				continue;
																			case 3:
																				goto IL_0c20;
																			case 1:
																				obj9 = ((CPubServerInfo)(current3)).ZoneList;
																				goto IL_0c43;
																			case 0:
																				goto end_IL_0bae;
																				IL_0c43:
																				obj10 = obj9;
																				num = 3;
																				continue;
																			}
																			if (((CPubServerInfo)(current3)).ZoneList.Count <= 0)
																			{
																				goto end_IL_0d94;
																			}
																			num = 0;
																			continue;
																			IL_0c20:
																			if (obj10 == null)
																			{
																				goto end_IL_0d94;
																			}
																			num = 4;
																			continue;
																			end_IL_0bae:
																			break;
																		}
																		List<ZoneInfo>.Enumerator enumerator2 = ((CPubServerInfo)(current3)).ZoneList.GetEnumerator();
																		try
																		{
																			while (true)
																			{
																				IL_0d50:
																				num = 6;
																				while (true)
																				{
																					switch (num)
																					{
																					case 2:
																						text6 = ((ZoneInfo)(current4)).Name;
																						goto end_IL_0c70;
																					case 5:
																						text5 = ((CPubServerInfo)(current3)).Name;
																						goto IL_0ca1;
																					case 0:
																						if (((ZoneInfo)(current4)).ZoneID == num3)
																						{
																							num = 1;
																							continue;
																						}
																						break;
																					case 3:
																						if (!string.IsNullOrEmpty(((ZoneInfo)(current4)).Name))
																						{
																							num = 2;
																							continue;
																						}
																						goto end_IL_0c70;
																					case 1:
																						if (!string.IsNullOrEmpty(((CPubServerInfo)(current3)).Name))
																						{
																							num = 5;
																							continue;
																						}
																						goto IL_0ca1;
																					case 6:
																						if (enumerator2.MoveNext())
																						{
																							num = 4;
																							continue;
																						}
																						goto end_IL_0c70;
																					default:
																						{
																							current4 = enumerator2.Current;
																							if (current4 != null)
																							{
																								num = 0;
																								continue;
																							}
																							break;
																						}
																						IL_0ca1:
																						num = 3;
																						continue;
																					}
																					goto IL_0d50;
																					continue;
																					end_IL_0c70:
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
																				((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
																				break;
																			}
																		}
																		num = 2;
																		continue;
																	}
																	end_IL_0d94:
																	break;
																}
																goto IL_0da7;
																continue;
																end_IL_0d92:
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
															((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
															break;
														}
													}
													break;
												}
												IL_0b27:
												num = 4;
												continue;
												IL_0b8e:
												obj12 = obj11;
												num = 5;
												continue;
											}
											break;
										}
										num = 0;
										while (true)
										{
											object obj15;
											switch (num)
											{
											case 1:
												obj15 = null;
												goto IL_0f2a;
											case 5:
												list3 = (List<CServerInfo>)obj16;
												if (list3 != null)
												{
													num = 7;
													continue;
												}
												break;
											case 7:
												if (list3.Count > ExprUtility.Multiply((-1691519837), (0)))
												{
													num = 6;
													continue;
												}
												break;
											case 3:
											{
												TbServerInfo tbServerInfo2 = ((Tables)(CfgManager.tables)).TbServerInfo;
												if (tbServerInfo2 == null)
												{
													tbServerInfo = tbServerInfo2;
													num = 1;
												}
												else
												{
													tbServerInfo = tbServerInfo2;
													num = 2;
												}
												continue;
											}
											case 2:
												obj15 = ((TbServerInfo)(tbServerInfo)).DataList;
												goto IL_0f2a;
											default:
												if (!(text5 == "未知"))
												{
													num = 4;
													continue;
												}
												goto IL_0f02;
											case 4:
												if (text6 == "未知")
												{
													goto IL_0f02;
												}
												break;
											case 6:
												{
													List<CServerInfo>.Enumerator enumerator4 = list3.GetEnumerator();
													try
													{
														while (true)
														{
															IL_1185:
															num = 1;
															while (true)
															{
																switch (num)
																{
																default:
																	if (!(text5 != "未知"))
																	{
																		num = 2;
																		continue;
																	}
																	goto end_IL_1140;
																case 1:
																{
																	if (!enumerator4.MoveNext())
																	{
																		goto end_IL_1140;
																	}
																	num = 4;
																	while (true)
																	{
																		object obj13;
																		switch (num)
																		{
																		case 3:
																			break;
																		default:
																			current5 = enumerator4.Current;
																			if (current5 == null)
																			{
																				obj13 = null;
																				goto IL_0feb;
																			}
																			num = 1;
																			continue;
																		case 2:
																			goto IL_0fb3;
																		case 1:
																			obj13 = ((CServerInfo)(current5)).ZoneList;
																			goto IL_0feb;
																		case 0:
																			goto end_IL_0f4a;
																			IL_0feb:
																			obj14 = obj13;
																			num = 2;
																			continue;
																		}
																		if (((CServerInfo)(current5)).ZoneList.Count <= ExprUtility.Multiply((-1691519837), (0)))
																		{
																			goto end_IL_1142;
																		}
																		num = 0;
																		continue;
																		IL_0fb3:
																		if (obj14 == null)
																		{
																			goto end_IL_1142;
																		}
																		num = 3;
																		continue;
																		end_IL_0f4a:
																		break;
																	}
																	List<ZoneInfo>.Enumerator enumerator2 = ((CServerInfo)(current5)).ZoneList.GetEnumerator();
																	try
																	{
																		while (true)
																		{
																			IL_10ef:
																			num = 0;
																			while (true)
																			{
																				switch (num)
																				{
																				case 6:
																					text6 = ((ZoneInfo)(current6)).Name;
																					goto end_IL_1018;
																				case 5:
																					text5 = ((CServerInfo)(current5)).Name;
																					goto IL_10d7;
																				case 1:
																					if (((ZoneInfo)(current6)).ZoneID == num3)
																					{
																						num = 3;
																						continue;
																					}
																					break;
																				case 4:
																					if (!string.IsNullOrEmpty(((ZoneInfo)(current6)).Name))
																					{
																						num = 6;
																						continue;
																					}
																					goto end_IL_1018;
																				case 0:
																					if (!enumerator2.MoveNext())
																					{
																						goto end_IL_1018;
																					}
																					num = 2;
																					continue;
																				case 3:
																					if (!string.IsNullOrEmpty(((CServerInfo)(current5)).Name))
																					{
																						num = 5;
																						continue;
																					}
																					goto IL_10d7;
																				default:
																					{
																						current6 = enumerator2.Current;
																						if (current6 != null)
																						{
																							num = 1;
																							continue;
																						}
																						break;
																					}
																					IL_10d7:
																					num = 4;
																					continue;
																				}
																				goto IL_10ef;
																				continue;
																				end_IL_1018:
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
																			((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
																			break;
																		}
																	}
																	num = 0;
																	continue;
																}
																case 2:
																	{
																		if (!(text6 != "未知"))
																		{
																			break;
																		}
																		goto end_IL_1140;
																	}
																	end_IL_1142:
																	break;
																}
																goto IL_1185;
																continue;
																end_IL_1140:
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
															((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
															break;
														}
													}
													break;
												}
												IL_0f02:
												num = 3;
												continue;
												IL_0f2a:
												obj16 = obj15;
												num = 5;
												continue;
											}
											break;
										}
									}
									catch (Exception)
									{
										switch (0)
										{
										case 0:
											break;
										}
									}
								}
								num = 1;
								goto IL_1200;
								IL_0214:
								num = 4;
								continue;
								IL_140a:
								num = 5;
								goto IL_1200;
								IL_02f1:
								num = 6;
								continue;
								IL_1200:
								while (true)
								{
									int num7;
									switch (num)
									{
									case 6:
										promptType = ((CErrorInfo)(cErrorInfo)).EPromptType;
										goto IL_138b;
									case 2:
										if (promptType != (PromptType)(1))
										{
											if (Define.ShowEnvSelect)
											{
												num7 = 2;
												goto IL_1422;
											}
											num = 4;
											continue;
										}
										num = 3;
										continue;
									case 3:
									{
										int num8 = 0;
										int num9 = 0;
										TraceRt.ViewEnter((0xA42CA17 ^ 469759523));
										UIHelper.ShowTips((string)(content), (TipsMode)(num8), (num9));
										TraceRt.ViewExit();
										return;
									}
									case 4:
										num7 = ExprUtility.Multiply((-1691519837), (0));
										goto IL_1422;
									case 5:
										text9 = utf8ValueStringBuilder.ToString();
										Log.Info((string)(ZString.Format((string)("[Network] {0}"), (string)(text9))));
										cErrorInfo = ((TbErrorInfo)(((Tables)(CfgManager.tables)).TbErrorInfo)).GetOrDefault((errorCode));
										promptType = (PromptType)(0);
										if (cErrorInfo != null)
										{
											num = 6;
											continue;
										}
										goto IL_138b;
									case 0:
										{
											CommonPopupState commonPopupState = (CommonPopupState)num4;
											string text8 = text9;
											Action<CommonPopupCallbackData> action = obj21.<ShowErrorMessage>b__1;
											int num5 = 1;
											int num6 = 1;
											TraceRt.ViewEnter((282127549));
											UIHelper.ShowMessagePopup((string)(text8), (Action<CommonPopupCallbackData>)(action), (MessageBoxStyle)(num5), (string)("提示"), (string)("确 认"), (string)("取 消"), (((byte)num6)) != 0, (null), (CommonPopupState)((int)commonPopupState));
											TraceRt.ViewExit();
											return;
										}
										IL_138b:
										num = 2;
										continue;
										IL_1422:
										num4 = num7;
										num = 0;
										continue;
									}
									break;
								}
								text10 = NetWorkUtils.GetServerTime((ZoneSession)(zoneSession));
								((Utf8ValueStringBuilder*)((nint)(&utf8ValueStringBuilder)))->AppendLine((string)(ZString.Format((string)("服务器名称：{0}"), (string)(text5))));
								((Utf8ValueStringBuilder*)((nint)(&utf8ValueStringBuilder)))->AppendLine((string)(ZString.Format((string)("区名称：{0}"), (string)(text6))));
								((Utf8ValueStringBuilder*)((nint)(&utf8ValueStringBuilder)))->AppendLine((string)(ZString.Format((string)("服务器IP地址：{0}"), (string)(text2))));
								((Utf8ValueStringBuilder*)((nint)(&utf8ValueStringBuilder)))->AppendLine((string)(ZString.Format((string)("端口号：{0}"), (string)(text3))));
								((Utf8ValueStringBuilder*)((nint)(&utf8ValueStringBuilder)))->AppendLine((string)(ZString.Format((string)("区服ID：{0}"), (num3))));
								((Utf8ValueStringBuilder*)((nint)(&utf8ValueStringBuilder)))->AppendLine((string)(ZString.Format((string)("服务器同步时间：{0}"), (string)(text10))));
								goto IL_140a;
								IL_0331:
								obj18 = text7;
								obj17 = obj19;
								reference2 = ref reference3;
								num = 7;
								continue;
							}
							obj20 = obj2;
							num = 3;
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

		private unsafe static void GetServerIpAndPort(ZoneSession zoneSession, out string serverIp, out string serverPort)
		{
			int num = 7;
			Uri uri = default;
			string text2 = default;
			string text = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					serverPort = ((Uri)(uri)).Port.ToString();
					return;
				case 10:
					if (((ZoneSession)(zoneSession)).ZoneConn == null)
					{
						return;
					}
					num = 9;
					break;
				case 9:
					text2 = ((GCloudConnection)(((ZoneSession)(zoneSession)).ZoneConn)).URL;
					if (string.IsNullOrEmpty(text2))
					{
						return;
					}
					num = 5;
					break;
				case 6:
					text = text2.Substring(6);
					num2 = text.LastIndexOf((char)ExprUtility.Multiply((1449687789), (-2044524574)));
					if (num2 > 0)
					{
						num = 1;
						break;
					}
					goto IL_0218;
				case 5:
					num = ((!Uri.TryCreate((string)(text2), (UriKind)(1), out *(Uri*)((UIntPtr)(&uri)))) ? 2 : 8);
					break;
				default:
					serverIp = "未知";
					serverPort = "未知";
					if (zoneSession != null)
					{
						num = 10;
						break;
					}
					return;
				case 0:
					serverIp = text;
					return;
				case 1:
					if (num2 < ExprUtility.Subtract((text.Length), (ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
						num = 4;
						break;
					}
					goto IL_0218;
				case 2:
					if (text2.StartsWith("tcp://"))
					{
						num = 6;
						break;
					}
					return;
				case 4:
					serverIp = text.Substring(ExprUtility.Multiply((-1691519837), (0)), num2);
					serverPort = text.Substring(num2 + (1));
					return;
				case 8:
					{
						serverIp = ((Uri)(uri)).Host;
						if (((Uri)(uri)).Port > 0)
						{
							num = 3;
							break;
						}
						return;
					}
					IL_0218:
					num = 0;
					break;
				}
			}
		}

		private static int GetZoneId(NetworkComponent networkComp)
		{
			int num = ((networkComp == null) ? 7 : 3);
			object value2 = default;
			FieldInfo field = default;
			object value = default;
			PropertyInfo property = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					value2 = field.GetValue(networkComp);
					num = ((value2 == null) ? 0 : 5);
					break;
				case 10:
				{
					int num2 = Convert.ToInt32(value);
					if (num2 < ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						break;
					}
					return num2;
				}
				case 3:
					field = networkComp.GetType().GetField("transportComponent", (BindingFlags)(20));
					num = ((field == null) ? 1 : 8);
					break;
				case 0:
					return 0;
				case 5:
					property = value2.GetType().GetProperty("ZoneId");
					num = ((!(property == null)) ? 2 : 9);
					break;
				case 2:
					value = property.GetValue(value2);
					num = ((value != null) ? 10 : 6);
					break;
				case 6:
					return 0;
				default:
					return 0;
				case 9:
					return ExprUtility.Multiply((-1691519837), (0));
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				case 4:
					return 0;
				}
			}
		}

		private unsafe static void GetServerAndZoneName(int zoneId, out string serverName, out string zoneName)
		{
			int num = 18;
			object obj6 = default;
			int num4 = default;
			TbServerInfo tbServerInfo2 = default;
			object obj7 = default;
			int num5 = default;
			Func<CAuditServerInfo, IEnumerable<ZoneInfo>> func9 = default;
			Func<CAuditServerInfo, string> func8 = default;
			Func<ZoneInfo, int> func30 = default;
			Func<CAuditServerInfo, string> func28 = default;
			Func<CAuditServerInfo, IEnumerable<ZoneInfo>> func26 = default;
			int num14 = default;
			object obj17 = default;
			object obj12 = default;
			int num9 = default;
			object obj20 = default;
			int num17 = default;
			Func<CPubServerInfo, IEnumerable<ZoneInfo>> func42 = default;
			Func<CPubServerInfo, string> func41 = default;
			Func<ZoneInfo, int> func40 = default;
			Func<ZoneInfo, string> func21 = default;
			Func<ZoneInfo, int> func20 = default;
			Func<CPubServerInfo, string> func19 = default;
			Func<CPubServerInfo, IEnumerable<ZoneInfo>> func18 = default;
			int num10 = default;
			object obj13 = default;
			object obj15 = default;
			int num12 = default;
			Func<CPubServerInfo, IEnumerable<ZoneInfo>> func23 = default;
			Func<CPubServerInfo, string> func38 = default;
			object obj9 = default;
			int num7 = default;
			Func<CServerInfo, IEnumerable<ZoneInfo>> func11 = default;
			Func<CServerInfo, string> func13 = default;
			Func<ZoneInfo, int> func17 = default;
			Func<ZoneInfo, string> func4 = default;
			Func<ZoneInfo, int> func3 = default;
			Func<CServerInfo, string> func2 = default;
			Func<CServerInfo, IEnumerable<ZoneInfo>> func = default;
			int num2 = default;
			object obj2 = default;
			object obj22 = default;
			int num19 = default;
			object obj26 = default;
			int num22 = default;
			Func<CServerInfo, IEnumerable<ZoneInfo>> func50 = default;
			Func<CServerInfo, string> func60 = default;
			Func<CServerInfo, IEnumerable<ZoneInfo>> func16 = default;
			object obj28 = default;
			Func<CPubServerInfo, IEnumerable<ZoneInfo>> func47 = default;
			object obj24 = default;
			Func<CAuditServerInfo, IEnumerable<ZoneInfo>> func6 = default;
			object obj18 = default;
			int num15 = default;
			Func<CAuditServerInfo, IEnumerable<ZoneInfo>> func35 = default;
			Func<CAuditServerInfo, string> func34 = default;
			Func<ZoneInfo, int> func33 = default;
			TbPubServerInfo tbPubServerInfo = default;
			TbAuditServerInfo tbAuditServerInfo = default;
			Func<ZoneInfo, string> func32 = default;
			object obj11 = default;
			while (true)
			{
				object obj23;
				int num20;
				Func<CAuditServerInfo, IEnumerable<ZoneInfo>> func48;
				object obj29;
				int num24;
				Func<CAuditServerInfo, IEnumerable<ZoneInfo>> func56;
				Func<CAuditServerInfo, string> func57;
				Func<ZoneInfo, int> func58;
				object obj10;
				int num8;
				Func<CServerInfo, IEnumerable<ZoneInfo>> func15;
				object obj21;
				int num18;
				Func<CPubServerInfo, IEnumerable<ZoneInfo>> func43;
				Func<CPubServerInfo, string> func44;
				Func<ZoneInfo, int> func45;
				Func<ZoneInfo, string> func46;
				object obj19;
				int num16;
				Func<CPubServerInfo, IEnumerable<ZoneInfo>> func36;
				Func<CPubServerInfo, string> func37;
				Func<ZoneInfo, int> func39;
				object obj8;
				int num6;
				Func<CServerInfo, IEnumerable<ZoneInfo>> func10;
				Func<CServerInfo, string> func12;
				Func<ZoneInfo, int> func14;
				object obj27;
				int num23;
				Func<CServerInfo, IEnumerable<ZoneInfo>> func52;
				Func<CServerInfo, string> func53;
				Func<ZoneInfo, int> func54;
				Func<ZoneInfo, string> func55;
				object obj30;
				int num25;
				Func<CPubServerInfo, IEnumerable<ZoneInfo>> func59;
				object obj25;
				int num21;
				Func<CServerInfo, IEnumerable<ZoneInfo>> func49;
				Func<CServerInfo, string> func51;
				object obj3;
				object obj4;
				object obj16;
				int num13;
				Func<CAuditServerInfo, IEnumerable<ZoneInfo>> func25;
				Func<CAuditServerInfo, string> func27;
				Func<ZoneInfo, int> func29;
				Func<ZoneInfo, string> func31;
				object obj5;
				int num3;
				Func<CAuditServerInfo, IEnumerable<ZoneInfo>> func5;
				Func<CAuditServerInfo, string> func7;
				object obj;
				object obj14;
				int num11;
				Func<CPubServerInfo, IEnumerable<ZoneInfo>> func22;
				Func<CPubServerInfo, string> func24;
				switch (num)
				{
				case 35:
					obj23 = obj6;
					num20 = num4;
					func48 = (<>c.<>9__7_0 = (CAuditServerInfo s) => ((CAuditServerInfo)(s)).ZoneList);
					goto IL_0565;
				case 24:
				{
					TbServerInfo tbServerInfo = ((Tables)(CfgManager.tables)).TbServerInfo;
					if (tbServerInfo == null)
					{
						tbServerInfo2 = tbServerInfo;
						num = 23;
					}
					else
					{
						tbServerInfo2 = tbServerInfo;
						num = 6;
					}
					break;
				}
				case 21:
					obj29 = obj7;
					num24 = num5;
					func56 = func9;
					func57 = func8;
					func58 = <>c.<>9__7_2;
					if (func58 == null)
					{
						func30 = func58;
						func28 = func57;
						func26 = func56;
						num14 = num24;
						obj17 = obj29;
						num = 10;
						break;
					}
					goto IL_05b0;
				case 32:
					if (!(zoneName == "未知"))
					{
						goto IL_00d2;
					}
					goto IL_0487;
				case 31:
					obj10 = obj12;
					num8 = num9;
					func15 = (<>c.<>9__7_8 = (CServerInfo s) => ((CServerInfo)(s)).ZoneList);
					goto IL_06f2;
				case 30:
					obj21 = obj20;
					num18 = num17;
					func43 = func42;
					func44 = func41;
					func45 = func40;
					func46 = <>c.<>9__7_7;
					if (func46 == null)
					{
						func21 = func46;
						func20 = func45;
						func19 = func44;
						func18 = func43;
						num10 = num18;
						obj13 = obj21;
						num = 11;
						break;
					}
					goto IL_06a3;
				case 1:
					obj19 = obj15;
					num16 = num12;
					func36 = func23;
					func37 = func38;
					func39 = <>c.<>9__7_6;
					if (func39 == null)
					{
						func40 = func39;
						func41 = func37;
						func42 = func36;
						num17 = num16;
						obj20 = obj19;
						num = 37;
						break;
					}
					goto IL_0677;
				case 8:
					obj8 = obj9;
					num6 = num7;
					func10 = func11;
					func12 = func13;
					func14 = (<>c.<>9__7_10 = (ZoneInfo z) => ((ZoneInfo)(z)).ZoneID);
					goto IL_073e;
				case 34:
					obj27 = obj9;
					num23 = num7;
					func52 = func11;
					func53 = func13;
					func54 = func17;
					func55 = <>c.<>9__7_11;
					if (func55 == null)
					{
						func4 = func55;
						func3 = func54;
						func2 = func53;
						func = func52;
						num2 = num23;
						obj2 = obj27;
						num = 17;
						break;
					}
					goto IL_076a;
				case 38:
					obj30 = obj22;
					num25 = num19;
					func59 = (<>c.<>9__7_4 = (CPubServerInfo s) => ((CPubServerInfo)(s)).ZoneList);
					goto IL_062b;
				case 16:
					obj8 = obj26;
					num6 = num22;
					func10 = func50;
					func12 = func60;
					func14 = <>c.<>9__7_10;
					if (func14 == null)
					{
						func17 = func14;
						func13 = func12;
						func11 = func10;
						num7 = num6;
						obj9 = obj8;
						num = 8;
						break;
					}
					goto IL_073e;
				case 36:
					obj25 = obj12;
					num21 = num9;
					func49 = func16;
					func51 = <>c.<>9__7_9;
					if (func51 == null)
					{
						func60 = func51;
						func50 = func49;
						num22 = num21;
						obj26 = obj25;
						num = 4;
						break;
					}
					goto IL_0716;
				case 26:
					obj30 = obj28;
					num25 = zoneId;
					func59 = <>c.<>9__7_4;
					if (func59 == null)
					{
						func47 = func59;
						num19 = num25;
						obj22 = obj30;
						num = 38;
						break;
					}
					goto IL_062b;
				case 10:
					obj29 = obj17;
					num24 = num14;
					func56 = func26;
					func57 = func28;
					func58 = (<>c.<>9__7_2 = (ZoneInfo z) => ((ZoneInfo)(z)).ZoneID);
					goto IL_05b0;
				case 2:
					obj3 = null;
					goto IL_060d;
				case 6:
					obj4 = ((TbServerInfo)(tbServerInfo2)).DataList;
					goto IL_06d4;
				case 37:
					obj19 = obj20;
					num16 = num17;
					func36 = func42;
					func37 = func41;
					func39 = (<>c.<>9__7_6 = (ZoneInfo z) => ((ZoneInfo)(z)).ZoneID);
					goto IL_0677;
				case 14:
					obj23 = obj24;
					num20 = zoneId;
					func48 = <>c.<>9__7_0;
					if (func48 == null)
					{
						func6 = func48;
						num4 = num20;
						obj6 = obj23;
						num = 35;
						break;
					}
					goto IL_0565;
				case 29:
					obj16 = obj18;
					num13 = num15;
					func25 = func35;
					func27 = func34;
					func29 = func33;
					func31 = (<>c.<>9__7_3 = (ZoneInfo z) => ((ZoneInfo)(z)).Name);
					goto IL_05dc;
				case 17:
					obj27 = obj2;
					num23 = num2;
					func52 = func;
					func53 = func2;
					func54 = func3;
					func55 = (<>c.<>9__7_11 = (ZoneInfo z) => ((ZoneInfo)(z)).Name);
					goto IL_076a;
				case 5:
					obj5 = obj7;
					num3 = num5;
					func5 = func9;
					func7 = (<>c.<>9__7_1 = (CAuditServerInfo s) => ((CAuditServerInfo)(s)).Name);
					goto IL_0588;
				case 3:
				{
					TbPubServerInfo tbPubServerInfo2 = ((Tables)(CfgManager.tables)).TbPubServerInfo;
					if (tbPubServerInfo2 == null)
					{
						tbPubServerInfo = tbPubServerInfo2;
						num = 2;
					}
					else
					{
						tbPubServerInfo = tbPubServerInfo2;
						num = 13;
					}
					break;
				}
				case 19:
				{
					TbAuditServerInfo tbAuditServerInfo2 = ((Tables)(CfgManager.tables)).TbAuditServerInfo;
					if (tbAuditServerInfo2 == null)
					{
						tbAuditServerInfo = tbAuditServerInfo2;
						num = 12;
					}
					else
					{
						tbAuditServerInfo = tbAuditServerInfo2;
						num = 27;
					}
					break;
				}
				case 4:
					obj25 = obj26;
					num21 = num22;
					func49 = func50;
					func51 = (<>c.<>9__7_9 = (CServerInfo s) => ((CServerInfo)(s)).Name);
					goto IL_0716;
				case 12:
					obj = null;
					goto IL_0549;
				case 0:
					obj14 = obj22;
					num11 = num19;
					func22 = func47;
					func24 = <>c.<>9__7_5;
					if (func24 == null)
					{
						func38 = func24;
						func23 = func22;
						num12 = num11;
						obj15 = obj14;
						num = 25;
						break;
					}
					goto IL_064f;
				default:
					serverName = "未知";
					zoneName = "未知";
					if (zoneId <= 0)
					{
						return;
					}
					num = 19;
					break;
				case 15:
					if (zoneName == "未知")
					{
						goto IL_01bb;
					}
					return;
				case 11:
					obj21 = obj13;
					num18 = num10;
					func43 = func18;
					func44 = func19;
					func45 = func20;
					func46 = (<>c.<>9__7_7 = (ZoneInfo z) => ((ZoneInfo)(z)).Name);
					goto IL_06a3;
				case 28:
					if (!(serverName == "未知"))
					{
						num = 15;
						break;
					}
					goto IL_01bb;
				case 9:
					NetWorkUtils.TryFindZoneInfo<CAuditServerInfo, ZoneInfo>((IEnumerable<CAuditServerInfo>)(obj18), (num15), (Func<CAuditServerInfo, IEnumerable<ZoneInfo>>)(func35), (Func<CAuditServerInfo, string>)(func34), (Func<ZoneInfo, int>)(func33), (Func<ZoneInfo, string>)(func32), ref serverName, ref zoneName);
					if (!(serverName == "未知"))
					{
						num = 32;
						break;
					}
					goto IL_0487;
				case 7:
					obj16 = obj17;
					num13 = num14;
					func25 = func26;
					func27 = func28;
					func29 = func30;
					func31 = <>c.<>9__7_3;
					if (func31 == null)
					{
						func32 = func31;
						func33 = func29;
						func34 = func27;
						func35 = func25;
						num15 = num13;
						obj18 = obj16;
						num = 29;
						break;
					}
					goto IL_05dc;
				case 25:
					obj14 = obj15;
					num11 = num12;
					func22 = func23;
					func24 = (<>c.<>9__7_5 = (CPubServerInfo s) => ((CPubServerInfo)(s)).Name);
					goto IL_064f;
				case 20:
					NetWorkUtils.TryFindZoneInfo<CPubServerInfo, ZoneInfo>((IEnumerable<CPubServerInfo>)(obj13), (num10), (Func<CPubServerInfo, IEnumerable<ZoneInfo>>)(func18), (Func<CPubServerInfo, string>)(func19), (Func<ZoneInfo, int>)(func20), (Func<ZoneInfo, string>)(func21), ref serverName, ref zoneName);
					goto IL_00d2;
				case 39:
					obj10 = obj11;
					num8 = zoneId;
					func15 = <>c.<>9__7_8;
					if (func15 == null)
					{
						func16 = func15;
						num9 = num8;
						obj12 = obj10;
						num = 31;
						break;
					}
					goto IL_06f2;
				case 33:
					obj5 = obj6;
					num3 = num4;
					func5 = func6;
					func7 = <>c.<>9__7_1;
					if (func7 == null)
					{
						func8 = func7;
						func9 = func5;
						num5 = num3;
						obj7 = obj5;
						num = 5;
						break;
					}
					goto IL_0588;
				case 23:
					obj4 = null;
					goto IL_06d4;
				case 13:
					obj3 = ((TbPubServerInfo)(tbPubServerInfo)).DataList;
					goto IL_060d;
				case 22:
					NetWorkUtils.TryFindZoneInfo<CServerInfo, ZoneInfo>((IEnumerable<CServerInfo>)(obj2), (num2), (Func<CServerInfo, IEnumerable<ZoneInfo>>)(func), (Func<CServerInfo, string>)(func2), (Func<ZoneInfo, int>)(func3), (Func<ZoneInfo, string>)(func4), ref serverName, ref zoneName);
					return;
				case 27:
					{
						obj = ((TbAuditServerInfo)(tbAuditServerInfo)).DataList;
						goto IL_0549;
					}
					IL_073e:
					func17 = func14;
					func13 = func12;
					func11 = func10;
					num7 = num6;
					obj9 = obj8;
					num = 34;
					break;
					IL_0677:
					func40 = func39;
					func41 = func37;
					func42 = func36;
					num17 = num16;
					obj20 = obj19;
					num = 30;
					break;
					IL_01bb:
					num = 24;
					break;
					IL_064f:
					func38 = func24;
					func23 = func22;
					num12 = num11;
					obj15 = obj14;
					num = 1;
					break;
					IL_0549:
					obj24 = obj;
					num = 14;
					break;
					IL_06a3:
					func21 = func46;
					func20 = func45;
					func19 = func44;
					func18 = func43;
					num10 = num18;
					obj13 = obj21;
					num = 20;
					break;
					IL_06f2:
					func16 = func15;
					num9 = num8;
					obj12 = obj10;
					num = 36;
					break;
					IL_0588:
					func8 = func7;
					func9 = func5;
					num5 = num3;
					obj7 = obj5;
					num = 21;
					break;
					IL_05dc:
					func32 = func31;
					func33 = func29;
					func34 = func27;
					func35 = func25;
					num15 = num13;
					obj18 = obj16;
					num = 9;
					break;
					IL_0487:
					num = 3;
					break;
					IL_06d4:
					obj11 = obj4;
					num = 39;
					break;
					IL_060d:
					obj28 = obj3;
					num = 26;
					break;
					IL_00d2:
					num = 28;
					break;
					IL_0716:
					func60 = func51;
					func50 = func49;
					num22 = num21;
					obj26 = obj25;
					num = 16;
					break;
					IL_0565:
					func6 = func48;
					num4 = num20;
					obj6 = obj23;
					num = 33;
					break;
					IL_062b:
					func47 = func59;
					num19 = num25;
					obj22 = obj30;
					num = 0;
					break;
					IL_05b0:
					func30 = func58;
					func28 = func57;
					func26 = func56;
					num14 = num24;
					obj17 = obj29;
					num = 7;
					break;
					IL_076a:
					func4 = func55;
					func3 = func54;
					func2 = func53;
					func = func52;
					num2 = num23;
					obj2 = obj27;
					num = 22;
					break;
				}
			}
		}

		private static void TryFindZoneInfo<TServer, TZone>(IEnumerable<TServer> serverList, int zoneId, Func<TServer, IEnumerable<TZone>> getZones, Func<TServer, string> getServerName, Func<TZone, int> getZoneId, Func<TZone, string> getZoneName, ref string serverName, ref string zoneName)
		{
			if (serverList == null)
			{
				return;
			}
			foreach (TServer server in serverList)
			{
				IEnumerable<TZone> enumerable = getZones(server);
				if (enumerable == null)
				{
					continue;
				}
				foreach (TZone item in enumerable)
				{
					if (item != null && getZoneId(item) == zoneId)
					{
						string text = getServerName(server);
						if (!string.IsNullOrEmpty(text))
						{
							serverName = text;
						}
						string text2 = getZoneName(item);
						if (!string.IsNullOrEmpty(text2))
						{
							zoneName = text2;
						}
						return;
					}
				}
			}
		}

		private static string GetServerTime(ZoneSession zoneSession)
		{
			object obj;
			if (zoneSession == null)
			{
				obj = null;
				goto IL_004c;
			}
			int num = 0;
			goto IL_0008;
			IL_0008:
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (obj2 != null)
					{
						goto IL_001c;
					}
					return "未知";
				case 1:
					return ServerTimeDisplayUtility.FormatUtc8((((ServerTimeClock)(((ZoneSession)(zoneSession)).ServerTimeClock)).GetServerTime()));
				}
				break;
				IL_001c:
				num = 1;
			}
			obj = ((ZoneSession)(zoneSession)).ServerTimeClock;
			goto IL_004c;
			IL_004c:
			obj2 = obj;
			num = 2;
			goto IL_0008;
		}
	}
}
