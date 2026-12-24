namespace VGame.UniScript.Impl
{
	public class AT_ChangeCharMaterialHandler : ASimpleTaskHandler<AT_ChangeCharMaterial>
	{
		protected override void OnExecute(AT_ChangeCharMaterial task)
		{
			int num = 14;
			UnitView unitView = default;
			GameObjectComponent gameObjectComponent = default;
			GameObject gameObject = default;
			object obj = default;
			CharMaterialController charMaterialController = default;
			List<Renderer> list = default;
			EChangeCharMaterialMode mode = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 6:
					obj2 = null;
					goto IL_0248;
				case 10:
				{
					GameObjectComponent gameObjectComponent2 = ((Entity)(unitView)).GetComponent<GameObjectComponent>();
					if (gameObjectComponent2 == null)
					{
						gameObjectComponent = gameObjectComponent2;
						num = 6;
					}
					else
					{
						gameObjectComponent = gameObjectComponent2;
						num = 2;
					}
					break;
				}
				case 12:
					Log.Error((string)(ZString.Format((string)("[AT_ChangeCharMaterial] MaterialType={0} 未找到对应 Renderer"), (CharMaterialController.MaterialType)((int)task.MaterialType))));
					return;
				default:
				{
					UnitView unitView2 = BattleViewActor.ViewOf((IUniAgent)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(task)).agent));
					if (unitView2 == null)
					{
						unitView = unitView2;
						num = 7;
					}
					else
					{
						unitView = unitView2;
						num = 10;
					}
					break;
				}
				case 3:
					gameObject = (GameObject)obj;
					num = ((!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null)) ? 9 : 13);
					break;
				case 4:
					AT_ChangeCharMaterialHandler.ExecuteReplaceAll((CharMaterialController)(charMaterialController), (List<Renderer>)(list), (AT_ChangeCharMaterial)(task));
					return;
				case 7:
					obj2 = null;
					goto IL_0248;
				case 13:
					Log.Error((string)("[AT_ChangeCharMaterial] 未获取到 Owner GameObject"));
					return;
				case 5:
					Log.Error((string)(ZString.Format((string)("[AT_ChangeCharMaterial] 未找到 CharMaterialController: {0}"), (string)(((UnityEngine.Object)(gameObject)).name))));
					return;
				case 15:
					if (mode == (EChangeCharMaterialMode)(1))
					{
						num = 11;
						break;
					}
					return;
				case 8:
					mode = task.Mode;
					num = ((mode != EChangeCharMaterialMode.ReplaceAll) ? 15 : 4);
					break;
				case 0:
					list = ((CharMaterialController)(charMaterialController)).GetMaterialTypeRenderer((CharMaterialController.MaterialType)((int)task.MaterialType), ((task.OnlyCurrentLod ? ((byte)1) : ((byte)0))) != 0);
					if (list != null)
					{
						num = 1;
						break;
					}
					goto IL_0101;
				case 1:
					if (list.Count == 0)
					{
						goto IL_0101;
					}
					num = 8;
					break;
				case 2:
					obj2 = ((GameObjectComponent)(gameObjectComponent)).GameObject;
					goto IL_0248;
				case 9:
					charMaterialController = ((GameObject)(gameObject)).GetComponentInChildren<CharMaterialController>();
					num = ((!(UnityEngine.Object)(charMaterialController) == (UnityEngine.Object)(null)) ? 0 : 5);
					break;
				case 11:
					{
						AT_ChangeCharMaterialHandler.ExecuteByIndex((CharMaterialController)(charMaterialController), (List<Renderer>)(list), (AT_ChangeCharMaterial)(task));
						return;
					}
					IL_0101:
					num = 12;
					break;
					IL_0248:
					obj = obj2;
					num = 3;
					break;
				}
			}
		}

		private static void ExecuteReplaceAll(CharMaterialController cmc, List<Renderer> renderers, AT_ChangeCharMaterial task)
		{
			int num = 3;
			Renderer current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.Error((string)("[AT_ChangeCharMaterial] MaterialPaths 未配置"));
					return;
				default:
					if (task.MaterialPaths != null)
					{
						num = 1;
						break;
					}
					goto IL_0046;
				case 1:
					if (task.MaterialPaths.Count != 0)
					{
						num = 0;
						break;
					}
					goto IL_0046;
				case 0:
					{
						string[] array = task.MaterialPaths.ToArray();
						List<Renderer>.Enumerator enumerator = renderers.GetEnumerator();
						try
						{
							while (true)
							{
								num = 2;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
										{
											num = 0;
											continue;
										}
										break;
									case 2:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 1;
										continue;
									case 0:
										((CharMaterialController)(cmc)).ChangeMaterialByRenderer((Renderer)(current), (array));
										break;
									}
									break;
								}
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
					IL_0046:
					num = 2;
					break;
				}
			}
		}

		private static void ExecuteByIndex(CharMaterialController cmc, List<Renderer> renderers, AT_ChangeCharMaterial task)
		{
			int num = 0;
			Renderer current = default;
			KeyValuePair<int, string> current2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (task.IndexMaterials.Count != 0)
					{
						num = 2;
						break;
					}
					goto IL_0020;
				default:
					if (task.IndexMaterials != null)
					{
						num = 1;
						break;
					}
					goto IL_0020;
				case 3:
					Log.Error((string)("[AT_ChangeCharMaterial] IndexMaterials 未配置"));
					return;
				case 2:
					{
						List<Renderer>.Enumerator enumerator = renderers.GetEnumerator();
						try
						{
							while (true)
							{
								switch (0)
								{
								}
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
										{
											goto IL_009c;
										}
										break;
									case 0:
									{
										Dictionary<int, string>.Enumerator enumerator2 = task.IndexMaterials.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0139:
												num = 0;
												while (true)
												{
													switch (num)
													{
													case 2:
														if (!string.IsNullOrEmpty(current2.Value))
														{
															num = 1;
															continue;
														}
														break;
													case 1:
														((CharMaterialController)(cmc)).ChangeMaterialByRenderer((Renderer)(current), (string)(current2.Value), (current2.Key));
														break;
													default:
														current2 = enumerator2.Current;
														if (current2.Key >= 0)
														{
															num = 2;
															continue;
														}
														break;
													case 0:
														if (enumerator2.MoveNext())
														{
															num = 3;
															continue;
														}
														goto end_IL_00d8;
													}
													goto IL_0139;
													continue;
													end_IL_00d8:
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
										break;
									}
									}
									break;
									IL_009c:
									num = 0;
								}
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
					IL_0020:
					num = 3;
					break;
				}
			}
		}
	}
}
