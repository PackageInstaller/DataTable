namespace Slate
{
	public class PrefabActorGroup : ActorGroup, ICutscenePreload
	{
		[Serializable]
		public struct ConditionedPostProcessItem
		{
			public EWeatherType WeatherType;

			public EScheduleMomentType ScheduleMomentType;

			public string ResKey;

			public string ParentPath;
		}

		[Serializable]
		public struct CamTemplateConditionedActor
		{
			[Tooltip("按所属站位模板匹配：填 140000 或 140001、140002… 均归属站位模板 140000，镜头轨道为 140000 时生效")]
			public int CamTemplateId;

			public string ResKey;

			public string ParentPath;

			public List<ConditionedPostProcessItem> ConditionActors;

			private string CamTemplateGroupSuffix => CamTemplateGroupUtility.GetGroupSuffix((CamTemplateId));
		}

		public string ResKey;

		public string ParentPath;

		public List<ConditionedPostProcessItem> ConditionActors = new List<ConditionedPostProcessItem>();

		[Tooltip("当 Cutscene.GetStationTemplateID() 与此列表中某项的 CamTemplateID 属于同一镜头组时，优先使用该项内的 Actor 配置；否则回落到默认的 ResKey/ParentPath / ConditionActors。")]
		public List<CamTemplateConditionedActor> CamTemplateConditionActors = new List<CamTemplateConditionedActor>();

		private PrefabActorGroup()
		{
			((CutsceneGroup)(this)).referenceMode = (CutsceneGroup.ActorReferenceMode)(ExprUtility.Xor((-2097817526), (-2097817525)));
			((CutsceneGroup)(this)).initialTransformation = (CutsceneGroup.ActorInitialTransformation)(0);
		}

		private void OnValidate()
		{
			((CutsceneGroup)(this)).name = (string)(ResKey);
		}

		private Cutscene ResolveOwnerCutscene()
		{
						goto __obf_state_304_default;
			__obf_state_304_default:
				if (!(((CutsceneGroup)(this)).parentCutscene is Cutscene result2))
				{
					goto __obf_state_304_1;
				}
				return result2;
			__obf_state_304_1:
				if (!(((CutsceneGroup)(this)).root is Cutscene result))
				{
					goto __obf_state_304_0;
				}
				return result;
			__obf_state_304_0:
				return ((UnityEngine.Component)(this)).GetComponentInParent<Cutscene>((((byte)(1))) != 0);


		}

		public (string resKey, string parentPath) GetResKeyAndParentPath()
		{
			int num = 0;
			Cutscene cutscene = default;
			string resKey = default;
			string parentPath = default;
			EWeatherType weatherType = default;
			EScheduleMomentType scheduleMomentType = default;
			ConditionedPostProcessItem current = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					cutscene = ((PrefabActorGroup)(this)).ResolveOwnerCutscene();
					resKey = ResKey;
					parentPath = ParentPath;
					CutsceneCultivationCondition cutsceneCultivationCondition = CutsceneCultivationCondition.Resolve((Cutscene)(cutscene));
					weatherType = cutsceneCultivationCondition.WeatherType;
					scheduleMomentType = cutsceneCultivationCondition.ScheduleMomentType;
					if (cutsceneCultivationCondition.LocalMomentOnly)
					{
						num = 2;
						continue;
					}
					num = 1;
					break;
				}
				case 2:
					if (ConditionActors != null)
					{
						num = 1;
						continue;
					}
					goto IL_0165;
				case 1:
					{
						List<ConditionedPostProcessItem>.Enumerator enumerator = ConditionActors.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00fe:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_009a;
										}
										num = 0;
										continue;
									case 1:
										return (resKey: current.ResKey, parentPath: current.ParentPath);
									}
									current = enumerator.Current;
									if (current.ScheduleMomentType == scheduleMomentType)
									{
										num = 1;
										continue;
									}
									goto IL_00fe;
									continue;
									end_IL_009a:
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
						goto IL_0165;
					}
					IL_0165:
					num = 4;
					break;
				}
				break;
			}
			int num2 = default;
			CamTemplateConditionedActor current2 = default;
			ConditionedPostProcessItem current3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					break;
				default:
					return (resKey: resKey, parentPath: parentPath);
				case 5:
					if (CamTemplateConditionActors != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					if (CamTemplateConditionActors.Count > 0)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 = ((Cutscene)(cutscene)).GetStationTemplateID();
					if (num2 > 0)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
				{
					List<CamTemplateConditionedActor>.Enumerator enumerator2 = CamTemplateConditionActors.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0370:
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									return (resKey: current2.ResKey, parentPath: current2.ParentPath);
								case 1:
									if (!enumerator2.MoveNext())
									{
										break;
									}
									num = 2;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (current2.ConditionActors != null)
											{
												num = 0;
												continue;
											}
											goto end_IL_020e;
										case 0:
										{
											List<ConditionedPostProcessItem>.Enumerator enumerator = current2.ConditionActors.GetEnumerator();
											try
											{
												while (true)
												{
													IL_02a4:
													num = 0;
													while (true)
													{
														switch (num)
														{
														case 1:
															if (current3.ScheduleMomentType == scheduleMomentType)
															{
																num = 3;
																continue;
															}
															break;
														default:
															current3 = enumerator.Current;
															if (current3.WeatherType == weatherType)
															{
																num = 1;
																continue;
															}
															break;
														case 0:
															if (enumerator.MoveNext())
															{
																num = 2;
																continue;
															}
															goto end_IL_028b;
														case 3:
															return (resKey: current3.ResKey, parentPath: current3.ParentPath);
														}
														goto IL_02a4;
														continue;
														end_IL_028b:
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
											goto end_IL_020e;
										}
										}
										current2 = enumerator2.Current;
										if (CamTemplateGroupUtility.IsSameGroup((current2.CamTemplateId), (num2)))
										{
											num = 1;
											continue;
										}
										goto IL_0370;
										continue;
										end_IL_020e:
										break;
									}
									num = 0;
									continue;
								}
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
			}
			num = 1;
			ConditionedPostProcessItem current4 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (ConditionActors.Count != 0)
					{
						goto IL_03f0;
					}
					break;
				case 0:
				{
					List<ConditionedPostProcessItem>.Enumerator enumerator = ConditionActors.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0460:
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									current4 = enumerator.Current;
									if (current4.WeatherType == weatherType)
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									if (current4.ScheduleMomentType == scheduleMomentType)
									{
										num = 3;
										continue;
									}
									break;
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_040f;
									}
									num = 1;
									continue;
								case 3:
									resKey = current4.ResKey;
									parentPath = current4.ParentPath;
									goto end_IL_040f;
								}
								goto IL_0460;
								continue;
								end_IL_040f:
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
				}
				break;
				IL_03f0:
				num = 0;
			}
			return 0 switch
			{
				_ => (resKey: resKey, parentPath: parentPath), 
			};
		}

		public override void TryInstantiateLocalActor()
		{
			int num = 4;
			Cutscene cutscene = default;
			string item2 = default;
			string item = default;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					((Transform)(((GameObject)(refDuplicateActor)).transform)).SetParent((Transform)(((UnityEngine.Component)(cutscene)).transform));
					return;
				case 8:
					refDuplicateActor = GameObjectPoolHelper.GetObjectFromPool((string)(item2), ((AutoActiveOnAcquire ? ((byte)1) : ((byte)0))) != 0, (1));
					goto IL_0143;
				case 1:
					num = (string.IsNullOrEmpty(item) ? 6 : 12);
					continue;
				case 3:
					((CutsceneGroup)(this)).actor = (GameObject)(null);
					return;
				case 10:
				{
					cutscene = ((CutsceneGroup)(this)).parentCutscene as Cutscene;
					(string, string) tuple = ((PrefabActorGroup)(this)).GetResKeyAndParentPath();
					item2 = tuple.Item1;
					item = tuple.Item2;
					num = (string.IsNullOrEmpty(item2) ? 3 : 2);
					continue;
				}
				case 2:
					((CutsceneGroup)(this)).actor = (GameObject)(DialogueUtil.GetPreloadedAsset<GameObject>((string)(item2)));
					num = (Application.isPlaying ? 8 : 11);
					continue;
				case 9:
					if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					num = ((UnityEngine.Object)(refDuplicateActor) == (UnityEngine.Object)(null) ? 13 : 9);
					continue;
				case 7:
					((Transform)(((GameObject)(refDuplicateActor)).transform)).SetParent((Transform)(((UnityEngine.Component)(cutscene)).transform));
					return;
				case 5:
					((Transform)(((GameObject)(refDuplicateActor)).transform)).SetParent((Transform)(transform));
					return;
				case 12:
					transform = ((Transform)(((UnityEngine.Component)(cutscene)).transform)).Find((string)(item));
					num = ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null) ? 5 : 7);
					continue;
				case 13:
					Log.Error((string)("PrefabActorGroup: TryInstantiateLocalActor: refDuplicateActor is null"));
					return;
				case 11:
					{
						((CutsceneGroup)(this)).TryInstantiateLocalActor();
						((GameObject)(refDuplicateActor)).SetActive((((byte)(1))) != 0);
						goto IL_0143;
					}
					IL_0143:
					num = 0;
					continue;
				}
				((CutsceneGroup)(this)).referenceMode = (CutsceneGroup.ActorReferenceMode)(ExprUtility.Xor((-2097817526), (-2097817525)));
				((CutsceneGroup)(this)).initialTransformation = (CutsceneGroup.ActorInitialTransformation)(ExprUtility.Multiply((-1691519837), (0)));
				if ((UnityEngine.Object)(refDuplicateActor) == (UnityEngine.Object)(null))
				{
					num = 10;
					continue;
				}
				return;
			}
		}

		public override void ReleaseLocalActorInstance()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((!Application.isPlaying) ? 0 : 4);
					break;
				default:
					if ((UnityEngine.Object)(refDuplicateActor) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0069;
				case 4:
					GameObjectPoolHelper.ReturnObjectToPool((GameObject)(refDuplicateActor), ((AutoInactiveOnRelease ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0044;
				case 5:
					refDuplicateActor = null;
					goto IL_0069;
				case 0:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(refDuplicateActor));
					goto IL_0044;
				case 3:
					{
						((CutsceneGroup)(this)).actor = (GameObject)(null);
						return;
					}
					IL_0044:
					num = 5;
					break;
					IL_0069:
					num = 3;
					break;
				}
			}
		}

		public void GetDependencies(List<string> lstRes)
		{
			int num = 2;
			string item = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!lstRes.Contains(item))
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					lstRes.Add(item);
					return;
				}
				item = ((PrefabActorGroup)(this)).GetResKeyAndParentPath().Item1;
				if (!string.IsNullOrEmpty(item))
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
