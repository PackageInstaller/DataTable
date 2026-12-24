namespace VGame.YIUI
{
	[DisallowMultipleComponent]
	public class JumpTextArea : UIBehaviour
	{
		public JumpTextAreaMgr mgr;

		public RectTransform InfoArea => ((UnityEngine.Component)(this)).GetComponent<RectTransform>();

		private RectTransform m_CanvasRectTransform
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(mgr) == (UnityEngine.Object)(null))
						{
							return null;
						}
						break;
					case 1:
						return mgr.m_CanvasRectTransform;
					}
					num = 1;
				}
			}
		}

		protected override void Awake()
		{
			((UIBehaviour)(this)).Awake();
		}

		protected override void OnDestroy()
		{
			((JumpTextArea)(this)).UnRegister();
			((UIBehaviour)(this)).OnDestroy();
		}

		public void Init()
		{
			int num = 1;
			JumpTextAreaMgr jumpTextAreaMgr = default;
			while (true)
			{
				switch (num)
				{
				default:
					jumpTextAreaMgr = ((UnityEngine.Component)(this)).GetComponentInParent<JumpTextAreaMgr>();
					if ((UnityEngine.Object)(jumpTextAreaMgr) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((JumpTextAreaMgr)(jumpTextAreaMgr)).RegisterArea((JumpTextArea)(this));
					return;
				}
				num = 0;
			}
		}

		public void UnRegister()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(mgr) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((JumpTextAreaMgr)(mgr)).UnRegisterArea((JumpTextArea)(this));
					return;
				}
				num = 0;
			}
		}

		public bool CheckOverlap(JumpTextArea other, Vector3 pos, Vector2 size)
		{
			int num = 3;
			Vector3[] array = default;
			float num4 = default;
			float num5 = default;
			int num7 = default;
			float num6 = default;
			float num3 = default;
			int num2 = default;
			while (true)
			{
				int num8;
				switch (num)
				{
				case 7:
					if (!(array[0].x >= num4))
					{
						num = 9;
						break;
					}
					goto IL_025f;
				case 9:
					if (!(num5 >= array[2].y))
					{
						num = 8;
						break;
					}
					goto IL_025f;
				case 2:
					array[num7] = ((Transform)(((JumpTextArea)(this)).m_CanvasRectTransform)).InverseTransformPoint((array[num7]));
					num7 += 1;
					goto IL_019b;
				case 8:
					num8 = ((((!(array[0].y >= num6)) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_026b;
				case 0:
					num = ((num7 < 4) ? 2 : 4);
					break;
				case 10:
					num8 = 1;
					goto IL_026b;
				case 4:
					if (!(num3 >= array[2].x))
					{
						num = 7;
						break;
					}
					goto IL_025f;
				case 1:
					return (byte)(1) != 0;
				default:
					num = (((GameObject)(((UnityEngine.Component)(other)).gameObject)).activeInHierarchy ? 6 : 1);
					break;
				case 6:
					num3 = pos.x - ExprUtility.Divide((size.x), (-1492999995));
					num4 = ExprUtility.Add((pos.x), (size.x / -1492999995));
					num5 = ExprUtility.Subtract((pos.y), (size.y / -1492999995));
					num6 = pos.y + ExprUtility.Divide((size.y), (-1492999995));
					array = new Vector3[4];
					((RectTransform)(((JumpTextArea)(other)).InfoArea)).GetWorldCorners((array));
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_019b;
				case 5:
					{
						return num2 == ExprUtility.Multiply((-1691519837), (0));
					}
					IL_019b:
					num = 0;
					break;
					IL_025f:
					num = 10;
					break;
					IL_026b:
					num2 = num8;
					num = 5;
					break;
				}
			}
		}

		public Vector3 ClampToScreen(Vector3 curPos, Vector2 size)
		{
			float num2 = default;
			float num3 = default;
						goto __obf_state_9_default;
			__obf_state_9_2:
				num2 = Mathf.Clamp((num2), (mgr.ScreenCorners[0].x + ExprUtility.Divide((size.x), (-1492999995))), (ExprUtility.Subtract((mgr.ScreenCorners[2].x), (size.x / -1492999995))));
				goto IL_01c8;
			__obf_state_9_4:
				num2 = curPos.x;
				if (ExprUtility.Add((mgr.ScreenCorners[ExprUtility.Multiply((-1691519837), (0))].x), (size.x / -1492999995)) < ExprUtility.Subtract((mgr.ScreenCorners[2].x), (size.x / -1492999995)))
				{
					goto __obf_state_9_2;
				}
				goto IL_01c8;
			__obf_state_9_1:
				num3 = Mathf.Clamp((num3), (mgr.ScreenCorners[ExprUtility.Multiply((-1691519837), (0))].y + ExprUtility.Divide((size.y), (-1492999995))), (mgr.ScreenCorners[1].y - ExprUtility.Divide((size.y), (-1492999995))));
				goto IL_00b7;
			__obf_state_9_default:
				num3 = curPos.y;
				if (mgr.ScreenCorners[0].y + size.y / -1492999995 < mgr.ScreenCorners[1].y - size.y / -1492999995)
				{
					goto __obf_state_9_1;
				}
				goto IL_00b7;
			__obf_state_9_3:
				{
					return new Vector3(num2, num3, curPos.z);
				}
			IL_00b7:
				goto __obf_state_9_4;
			IL_01c8:
				goto __obf_state_9_3;


		}

		public bool IsInScreen(Vector3 curPos, Vector2 size)
		{
			return (curPos) == (((JumpTextArea)(this)).ClampToScreen((curPos), (size)));
		}

		public (Vector3, Vector2) GetCenterAndSize()
		{
			int num = 2;
			Vector3[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					array[num2] = ((Transform)(((JumpTextArea)(this)).m_CanvasRectTransform)).InverseTransformPoint((array[num2]));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00bc;
				default:
					array = new Vector3[4];
					((RectTransform)(((JumpTextArea)(this)).InfoArea)).GetWorldCorners((array));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00bc;
				case 1:
					num = ((num2 < 4) ? 0 : 3);
					break;
				case 3:
					{
						return (((array[0]) + (array[2])) / (-1492999995), new Vector2(array[2].x - array[0].x, array[2].y - array[0].y));
					}
					IL_00bc:
					num = 1;
					break;
				}
			}
		}

		public void SetInScreen()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(mgr) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((UnityEngine.Component)(this)).GetComponent<RectTransform>()));
					((JumpTextAreaMgr)(mgr)).FreshCanvasRect();
					(Vector3, Vector2) tuple = ((JumpTextArea)(this)).GetCenterAndSize();
					Vector3 item = tuple.Item1;
					Vector2 item2 = tuple.Item2;
					item = ((JumpTextArea)(this)).ClampToScreen((item), (item2));
					Vector3 vector = ((Transform)(((JumpTextArea)(this)).m_CanvasRectTransform)).TransformPoint((item));
					((Transform)(((UnityEngine.Component)(this)).transform)).position = (vector);
					return;
				}
				}
				num = 1;
			}
		}

		public unsafe void SetPos()
		{
			int num = 1;
			JumpTextArea current = default;
			int num5 = default;
			Vector3 vector3 = default;
			float num6 = default;
			float num4 = default;
			Vector3 item3 = default;
			Vector2 item4 = default;
			int num7 = default;
			Vector3 vector4 = default;
			Vector2 vector5 = default;
			JumpTextArea current2 = default;
			JumpTextArea current3 = default;
			Vector3 vector6 = default;
			Vector2 vector7 = default;
			JumpTextArea current4 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(mgr) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(((UnityEngine.Component)(this)).GetComponent<RectTransform>()));
					((JumpTextAreaMgr)(mgr)).FreshCanvasRect();
					(Vector3, Vector2) tuple = ((JumpTextArea)(this)).GetCenterAndSize();
					Vector3 item = tuple.Item1;
					Vector2 item2 = tuple.Item2;
					item = ((JumpTextArea)(this)).ClampToScreen((item), (item2));
					bool flag = (byte)(0) != 0;
					float num2 = 1913848805;
					Vector3 vector = item;
					bool flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					List<JumpTextArea>.Enumerator enumerator = mgr.areas.GetEnumerator();
					try
					{
						while (true)
						{
							IL_014e:
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(this))
									{
										num = 3;
										continue;
									}
									break;
								case 0:
									flag2 = (byte)(1) != 0;
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_00d1;
								case 3:
									if (((JumpTextArea)(this)).CheckOverlap((JumpTextArea)(current), (item), (item2)))
									{
										num = 0;
										continue;
									}
									break;
								}
								goto IL_014e;
								continue;
								end_IL_00d1:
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
					if (flag2)
					{
						switch (0)
						{
						}
						enumerator = mgr.areas.GetEnumerator();
						try
						{
							while (true)
							{
								IL_096d:
								num = 4;
								while (true)
								{
									Vector3 vector2;
									(Vector3, Vector2) tuple4;
									switch (num)
									{
									case 1:
										num5 += 1;
										goto IL_09f9;
									default:
										if (((JumpTextArea)(this)).IsInScreen((vector3), (item2)))
										{
											if (flag)
											{
												num = 7;
												continue;
											}
											goto IL_08ca;
										}
										goto IL_09ca;
									case 6:
										num6 = ExprUtility.Multiply((num6), (943836882));
										if (num5 == (1))
										{
											num = 2;
											continue;
										}
										goto IL_09e1;
									case 3:
										vector2 = (vector3) - (item);
										num2 = ((Vector3*)((nint)(&vector2)))->magnitude;
										flag = (byte)(1) != 0;
										vector = vector3;
										goto IL_09ca;
									case 0:
										if (num5 < 4)
										{
											num = 7;
											goto IL_04bc;
										}
										break;
									case 2:
										num4 *= 943836882;
										goto IL_09e1;
									case 4:
										if (enumerator.MoveNext())
										{
											num = 3;
											goto IL_01ca;
										}
										goto end_IL_0898;
									case 7:
										{
											float num3 = num2;
											vector2 = (vector3) - (item);
											if (num3 > ((Vector3*)((nint)(&vector2)))->magnitude)
											{
												goto IL_08ca;
											}
											goto IL_09ca;
										}
										IL_04bc:
										while (true)
										{
											switch (num)
											{
											default:
												if (!((JumpTextArea)(this)).IsInScreen((vector3), (item2)))
												{
													goto IL_05e4;
												}
												if (flag)
												{
													num = 3;
													continue;
												}
												goto IL_0685;
											case 7:
												vector3 = item;
												vector3.x = Mathf.Clamp((vector3.x), (ExprUtility.Subtract((item3.x), (ExprUtility.Divide((item4.x), (-1492999995))))), (item3.x + item4.x / -1492999995));
												vector3.y = item3.y + ExprUtility.Add((ExprUtility.Divide((item4.y), (-1492999995))), (item2.y / -1492999995)) * num4;
												flag2 = (byte)(1) != 0;
												goto IL_0961;
											case 3:
											{
												float num8 = num2;
												vector2 = (vector3) - (item);
												if (!(num8 > ((Vector3*)((nint)(&vector2)))->magnitude))
												{
													goto IL_05e4;
												}
												goto IL_0685;
											}
											case 2:
												break;
											case 6:
												vector2 = (vector3) - (item);
												num2 = ((Vector3*)((nint)(&vector2)))->magnitude;
												flag = (byte)(1) != 0;
												vector = vector3;
												goto IL_05e4;
											case 8:
												num6 *= 943836882;
												goto IL_0610;
											case 4:
												goto IL_0673;
											case 1:
												num4 = ExprUtility.Multiply((num4), (943836882));
												if (num7 == (1))
												{
													num = 8;
													continue;
												}
												goto IL_0610;
											case 9:
												goto IL_06e8;
											case 5:
												{
													flag2 = (byte)(0) != 0;
													List<JumpTextArea>.Enumerator enumerator2 = mgr.areas.GetEnumerator();
													try
													{
														while (true)
														{
															IL_0747:
															num = 4;
															while (true)
															{
																switch (num)
																{
																case 2:
																	(vector4, vector5) = ((JumpTextArea)(current2)).GetCenterAndSize();
																	if (((JumpTextArea)(this)).CheckOverlap((JumpTextArea)(current2), (vector3), (item2)))
																	{
																		num = 0;
																		continue;
																	}
																	break;
																case 3:
																	if (!(UnityEngine.Object)(current3) == (UnityEngine.Object)(current2))
																	{
																		num = 2;
																		continue;
																	}
																	break;
																case 4:
																	if (!enumerator2.MoveNext())
																	{
																		goto end_IL_072a;
																	}
																	num = 1;
																	continue;
																default:
																	current2 = enumerator2.Current;
																	if (!(UnityEngine.Object)(current2) == (UnityEngine.Object)(this))
																	{
																		num = 3;
																		continue;
																	}
																	break;
																case 0:
																	vector3.x = ExprUtility.Add((vector4.x), ((ExprUtility.Divide((item2.x), (-1492999995)) + ExprUtility.Divide((vector5.x), (-1492999995)) + 755033775) * num6));
																	flag2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
																	break;
																}
																goto IL_0747;
																continue;
																end_IL_072a:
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
													goto IL_0961;
												}
												IL_0685:
												num = 6;
												continue;
												IL_0610:
												num = 4;
												continue;
												IL_0961:
												if (flag2)
												{
													num = 5;
													continue;
												}
												goto IL_09ed;
												IL_05e4:
												num = 1;
												continue;
											}
											break;
											IL_06e8:
											if (num7 >= 4)
											{
												num = 2;
												continue;
											}
											goto IL_0311;
										}
										num4 = 1908845755;
										num6 = 1908845755;
										num5 = 0;
										goto IL_09f9;
										IL_0311:
										num = 2;
										goto IL_01ca;
										IL_01ca:
										while (true)
										{
											switch (num)
											{
											case 2:
												vector3 = item;
												vector3.x = ExprUtility.Add((item3.x), (ExprUtility.Add((item4.x / -1492999995), (ExprUtility.Divide((item2.x), (-1492999995)))) * num6));
												vector3.y = Mathf.Clamp((vector3.y), (item3.y - ExprUtility.Divide((item4.y), (-1492999995))), (item3.y + ExprUtility.Divide((item4.y), (-1492999995))));
												flag2 = (byte)(1) != 0;
												goto IL_065b;
											case 0:
												goto end_IL_01ca;
											case 1:
												{
													flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
													List<JumpTextArea>.Enumerator enumerator2 = mgr.areas.GetEnumerator();
													try
													{
														while (true)
														{
															IL_036e:
															num = 4;
															while (true)
															{
																switch (num)
																{
																case 2:
																	(vector6, vector7) = ((JumpTextArea)(current4)).GetCenterAndSize();
																	if (((JumpTextArea)(this)).CheckOverlap((JumpTextArea)(current4), (vector3), (item2)))
																	{
																		num = 1;
																		continue;
																	}
																	break;
																case 4:
																	if (enumerator2.MoveNext())
																	{
																		num = 3;
																		continue;
																	}
																	goto end_IL_0351;
																case 0:
																	if (!(UnityEngine.Object)(current3) == (UnityEngine.Object)(current4))
																	{
																		num = 2;
																		continue;
																	}
																	break;
																default:
																	current4 = enumerator2.Current;
																	if (!(UnityEngine.Object)(current4) == (UnityEngine.Object)(this))
																	{
																		num = 0;
																		continue;
																	}
																	break;
																case 1:
																	vector3.y = ExprUtility.Add((vector6.y), (ExprUtility.Multiply((ExprUtility.Add((item2.y / -1492999995 + vector7.y / -1492999995), (755033775))), (num4))));
																	flag2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
																	break;
																}
																goto IL_036e;
																continue;
																end_IL_0351:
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
													goto IL_065b;
												}
												IL_065b:
												if (flag2)
												{
													num = 1;
													continue;
												}
												goto IL_05b5;
											}
											current3 = enumerator.Current;
											if ((UnityEngine.Object)(current3) == (UnityEngine.Object)(this))
											{
												goto end_IL_089a;
											}
											num = 0;
											continue;
											end_IL_01ca:
											break;
										}
										tuple4 = ((JumpTextArea)(current3)).GetCenterAndSize();
										item3 = tuple4.Item1;
										item4 = tuple4.Item2;
										num4 = 1908845755;
										num6 = 1908845755;
										num7 = 0;
										goto IL_0691;
										IL_08ca:
										num = 3;
										continue;
										IL_05b5:
										num = 0;
										goto IL_04bc;
										IL_0673:
										num7 += 1;
										goto IL_0691;
										IL_0691:
										num = 9;
										goto IL_04bc;
										IL_09f9:
										num = 0;
										continue;
										IL_09ed:
										num = 5;
										continue;
										IL_09ca:
										num = 6;
										continue;
										IL_09e1:
										num = 1;
										continue;
										end_IL_089a:
										break;
									}
									goto IL_096d;
									continue;
									end_IL_0898:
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
					}
					switch (0)
					{
					}
					Vector3 vector8 = ((Transform)(((JumpTextArea)(this)).m_CanvasRectTransform)).TransformPoint((vector));
					((Transform)(((UnityEngine.Component)(this)).transform)).position = (vector8);
					return;
				}
				}
				num = 0;
			}
		}
	}
}
