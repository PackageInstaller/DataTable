namespace VGame.YIUI.GloryMemory
{
	public sealed class Item_CharacterDetails : Item_CharacterDetailsBase
	{
		private struct CharacterAttributeData
		{
			public string Name;

			public string Value;

			public cfg.numeric.ENumericId NumericId;

			public bool IsMax;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <MatchStarsAsync>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_CharacterDetails <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_CharacterDetails item_CharacterDetails = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						default:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<int>)(item_CharacterDetails._starDataList), (PooledUIElementCollection<Item_CharacterStar>)(item_CharacterDetails._characterStarList), (Action<int, Item_CharacterStar, int>)(new Action<int, Item_CharacterStar, int>(item_CharacterDetails.SetCharacterStarData)), (RectTransform)(((Item_CharacterDetailsBase)(item_CharacterDetails)).u_ComSlot_CharacterStarsYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0050;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								break;
							}
							IL_0050:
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
		private struct <RefreshAttributesAsync>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_CharacterDetails <>4__this;

			public Dictionary<cfg.numeric.ENumericId, FP> attrDict;

			public GloryMemorySlotMemberDetailData data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_CharacterDetails item_CharacterDetails = <>4__this;
				try
				{
					cfg.numeric.ENumericId eNumericId = default;
					int num2;
					if (num != 0)
					{
						num2 = 1;
						TeamPresetComponent teamPresetComponent2 = default;
						int num4 = default;
						TeamPresetComponent teamPresetComponent3 = default;
						while (true)
						{
							TeamPresetComponent teamPresetComponent5;
							int num5;
							int vtype;
							Dictionary<cfg.numeric.ENumericId, FP> attrResultDict;
							switch (num2)
							{
							default:
								item_CharacterDetails._attrResultDict.Clear();
								if (attrDict != null)
								{
									goto IL_005d;
								}
								num2 = 2;
								goto IL_0137;
							case 0:
								{
									Dictionary<cfg.numeric.ENumericId, FP>.Enumerator enumerator = attrDict.GetEnumerator();
									try
									{
										while (true)
										{
											IL_00a9:
											num2 = 0;
											while (true)
											{
												switch (num2)
												{
												case 0:
													if (!enumerator.MoveNext())
													{
														goto end_IL_008d;
													}
													num2 = 1;
													continue;
												}
												KeyValuePair<cfg.numeric.ENumericId, FP> current = enumerator.Current;
												item_CharacterDetails._attrResultDict[current.Key] = current.Value;
												goto IL_00a9;
												continue;
												end_IL_008d:
												break;
											}
											break;
										}
									}
									finally
									{
										num2 = 0;
										while (true)
										{
											switch (num2)
											{
											default:
												if (num < 0)
												{
													goto IL_00fe;
												}
												break;
											case 1:
												((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
												break;
											}
											break;
											IL_00fe:
											num2 = 1;
										}
									}
									goto IL_0211;
								}
								IL_0211:
								num2 = 1;
								goto IL_0137;
								IL_0137:
								while (true)
								{
									TeamPresetComponent teamPresetComponent;
									int num3;
									switch (num2)
									{
									case 4:
										teamPresetComponent = teamPresetComponent2;
										num3 = ExprUtility.Multiply((-1691519837), (0));
										goto IL_0239;
									case 0:
										teamPresetComponent = teamPresetComponent2;
										num3 = data.AttrList.GetValueOrDefault(ExprUtility.Xor((-2097817526), (-2097817525)));
										goto IL_0239;
									case 3:
										goto end_IL_0137;
									case 1:
										goto end_IL_0036;
										IL_0239:
										num4 = num3;
										teamPresetComponent3 = teamPresetComponent;
										num2 = 3;
										continue;
									}
									TeamPresetComponent teamPresetComponent4 = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
									if (data.AttrList == null)
									{
										teamPresetComponent2 = teamPresetComponent4;
										num2 = 4;
									}
									else
									{
										teamPresetComponent2 = teamPresetComponent4;
										num2 = 0;
									}
									continue;
									end_IL_0137:
									break;
								}
								teamPresetComponent5 = teamPresetComponent3;
								num5 = num4;
								vtype = data.Vtype;
								attrResultDict = item_CharacterDetails._attrResultDict;
								TraceRt.ViewEnter((ExprUtility.Xor((2042280495), (1671171971))));
								BattleAPI.GetOnlyCharacterAttrData((TeamPresetComponent)(teamPresetComponent5), (vtype), (num5), (Dictionary<cfg.numeric.ENumericId, FP>)(attrResultDict));
								TraceRt.ViewExit();
								goto IL_0211;
								end_IL_0036:
								break;
							}
							break;
							IL_005d:
							num2 = 0;
						}
						item_CharacterDetails._attributeDataList.Clear();
						FP fP = FP.MinValue;
						eNumericId = (cfg.numeric.ENumericId)ExprUtility.Multiply((-1691519837), (0));
						List<CCharacterAttrShowConf>.Enumerator enumerator2 = ((TbCharacterAttrShowConf)(((Tables)(CfgManager.tables)).TbCharacterAttrShowConf)).DataList.GetEnumerator();
						try
						{
							FP value = default;
							CCharacterAttrShowConf current2 = default;
							CharacterAttributeData item = default;
							while (true)
							{
								IL_0323:
								num2 = 4;
								while (true)
								{
									switch (num2)
									{
									case 5:
										fP = value;
										eNumericId = ((CCharacterAttrShowConf)(current2)).Numeric;
										break;
									case 0:
										if (((CCharacterAttrShowConf)(current2)).Numeric != cfg.numeric.ENumericId.None)
										{
											num2 = 3;
											continue;
										}
										break;
									case 4:
										if (!enumerator2.MoveNext())
										{
											goto end_IL_029d;
										}
										num2 = 1;
										continue;
									case 2:
										item.Name = ((CCharacterAttrShowConf)(current2)).Name;
										item.Value = BattleAPI.GetNumericFinalValueStr((cfg.numeric.ENumericId)((int)((CCharacterAttrShowConf)(current2)).Numeric), (value));
										item.NumericId = ((CCharacterAttrShowConf)(current2)).Numeric;
										item.IsMax = (byte)(0) != 0;
										item_CharacterDetails._attributeDataList.Add(item);
										if ((fP) < (value))
										{
											num2 = 5;
											continue;
										}
										break;
									default:
										current2 = enumerator2.Current;
										if (((CCharacterAttrShowConf)(current2)).ShowType == (cfg.Board.EAttrShowType)2)
										{
											num2 = 0;
											continue;
										}
										break;
									case 3:
										if (item_CharacterDetails._attrResultDict.TryGetValue(((CCharacterAttrShowConf)(current2)).Numeric, out value))
										{
											num2 = 2;
											continue;
										}
										break;
									}
									goto IL_0323;
									continue;
									end_IL_029d:
									break;
								}
								break;
							}
						}
						finally
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 1:
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									break;
								default:
									if (num < 0)
									{
										num2 = 1;
										continue;
									}
									break;
								}
								break;
							}
						}
						num2 = 6;
					}
					else
					{
						num2 = 8;
					}
					ETTask<YIUIAsyncMatchResult> eTTask = default;
					int num6 = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = ((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<Item_CharacterDetails.CharacterAttributeData>)(item_CharacterDetails._attributeDataList), (PooledUIElementCollection<Item_CharacterAttribute>)(item_CharacterDetails._characterAttributeList), (Action<Item_CharacterDetails.CharacterAttributeData, Item_CharacterAttribute, int>)(new Action<CharacterAttributeData, Item_CharacterAttribute, int>(item_CharacterDetails.SetCharacterAttributeData)), (RectTransform)(((Item_CharacterDetailsBase)(item_CharacterDetails)).u_ComSlot_AttributeYIUIMatchUIElementSlot.rectTransform), (default)))).GetAwaiter();
							if (!((ETTask<YIUIAsyncMatchResult>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0474;
						case 8:
							eTTask = (ETTask<YIUIAsyncMatchResult>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0474;
						default:
							num6 = 0;
							goto IL_05e3;
						case 7:
						{
							CharacterAttributeData value2 = item_CharacterDetails._attributeDataList[num6];
							value2.IsMax = (byte)(1) != 0;
							item_CharacterDetails._attributeDataList[num6] = value2;
							goto IL_0504;
						}
						case 4:
							num6 += 1;
							goto IL_05e3;
						case 5:
							if (num6 >= item_CharacterDetails._attributeDataList.Count)
							{
								goto IL_0504;
							}
							num2 = 1;
							continue;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							num2 = ((item_CharacterDetails._attributeDataList[num6].NumericId == eNumericId) ? 7 : 4);
							continue;
						case 2:
							{
								((ETTask<YIUIAsyncMatchResult>)(eTTask)).GetResult();
								break;
							}
							IL_0474:
							num2 = 2;
							continue;
							IL_0504:
							num2 = 0;
							continue;
							IL_05e3:
							num2 = 5;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		private const int BattleSkillTypeNumeric = 0;

		private const int BattleSkillTypePSkill = 1;

		private const int PassiveSkillDefaultLevel = 1;

		private PooledUIElementCollection<Item_CharacterStar> _characterStarList;

		private List<int> _starDataList = new List<int>();

		private PooledUIElementCollection<Item_CharacterAttribute> _characterAttributeList;

		private List<CharacterAttributeData> _attributeDataList = new List<CharacterAttributeData>();

		private readonly Dictionary<cfg.numeric.ENumericId, FP> _attrResultDict = new Dictionary<cfg.numeric.ENumericId, FP>();

		protected override void Initialize()
		{
			_characterStarList = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_CharacterStar>((UIBase)(this));
			_characterAttributeList = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<Item_CharacterAttribute>((UIBase)(this));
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
			int num = 2;
			PooledUIElementCollection<Item_CharacterAttribute> pooledUIElementCollection = default;
			PooledUIElementCollection<Item_CharacterStar> pooledUIElementCollection2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((PooledUIElementCollection<Item_CharacterAttribute>)(pooledUIElementCollection)).Dispose();
					goto case 1;
				case 6:
					num = 0;
					break;
				default:
				{
					PooledUIElementCollection<Item_CharacterStar> characterStarList = _characterStarList;
					if (characterStarList == null)
					{
						pooledUIElementCollection2 = characterStarList;
						num = 6;
					}
					else
					{
						pooledUIElementCollection2 = characterStarList;
						num = 3;
					}
					break;
				}
				case 3:
					((PooledUIElementCollection<Item_CharacterStar>)(pooledUIElementCollection2)).Dispose();
					goto case 6;
				case 1:
					num = 5;
					break;
				case 0:
				{
					_characterStarList = null;
					PooledUIElementCollection<Item_CharacterAttribute> characterAttributeList = _characterAttributeList;
					if (characterAttributeList == null)
					{
						pooledUIElementCollection = characterAttributeList;
						num = 1;
					}
					else
					{
						pooledUIElementCollection = characterAttributeList;
						num = 4;
					}
					break;
				}
				case 5:
					_characterAttributeList = null;
					return;
				}
			}
		}

		public void SetData(int teamId, GloryMemorySlotMemberDetailData data, Dictionary<cfg.numeric.ENumericId, FP> attrDict = null)
		{
			int num = 0;
			Item_CharacterDetails item_CharacterDetails6 = default;
			Item_CharacterDetails item_CharacterDetails3 = default;
			bool flag = default;
			Item_CharacterDetails item_CharacterDetails4 = default;
			Item_CharacterDetails item_CharacterDetails8 = default;
			int num6 = default;
			Item_CharacterDetails item_CharacterDetails2 = default;
			int num3 = default;
			Item_CharacterDetails item_CharacterDetails = default;
			int num2 = default;
			while (true)
			{
				Item_CharacterDetails item_CharacterDetails5;
				int num4;
				Item_CharacterDetails item_CharacterDetails9;
				int num7;
				Item_CharacterDetails item_CharacterDetails7;
				int num5;
				switch (num)
				{
				case 1:
					item_CharacterDetails5 = item_CharacterDetails6;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01f8;
				case 10:
					item_CharacterDetails9 = item_CharacterDetails3;
					num7 = 1;
					goto IL_0221;
				default:
					((Item_CharacterDetailsBase)(this)).ApplyStateCharacterColor((Item_CharacterDetailsBase.ECharacterColor)(GloryMemoryTeamColorHelper.GetColorState((teamId))));
					flag = data == null;
					if (!flag)
					{
						item_CharacterDetails4 = this;
						num = 7;
					}
					else
					{
						item_CharacterDetails4 = this;
						num = 2;
					}
					break;
				case 2:
					item_CharacterDetails7 = item_CharacterDetails4;
					num5 = 0;
					goto IL_01d0;
				case 9:
					item_CharacterDetails9 = item_CharacterDetails3;
					num7 = 0;
					goto IL_0221;
				case 5:
					((TMP_Text)(((Item_CharacterDetailsBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetCharacterName((data.IpId)));
					((ETTask)(((Image)(((Item_CharacterDetailsBase)(this)).u_ComImg_CharacterImage)).SetCharacterIconByID((data.Vtype), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ECharacterIconSize)(ExprUtility.Xor((-2097817526), (-2097817525)))))).Coroutine();
					if (!data.IsLeader)
					{
						item_CharacterDetails6 = this;
						num = 3;
					}
					else
					{
						item_CharacterDetails6 = this;
						num = 1;
					}
					break;
				case 3:
					item_CharacterDetails5 = item_CharacterDetails6;
					num4 = 1;
					goto IL_01f8;
				case 8:
					((Item_CharacterDetailsBase)(item_CharacterDetails8)).ApplyStateIsEmpty((Item_CharacterDetailsBase.EIsEmpty)(num6));
					if (!flag)
					{
						num = 5;
						break;
					}
					return;
				case 7:
					item_CharacterDetails7 = item_CharacterDetails4;
					num5 = 1;
					goto IL_01d0;
				case 4:
					((Item_CharacterDetailsBase)(item_CharacterDetails2)).ApplyStateIsLeader((Item_CharacterDetailsBase.EIsLeader)(num3));
					if (data.DancePerformance == 0)
					{
						item_CharacterDetails3 = this;
						num = 10;
					}
					else
					{
						item_CharacterDetails3 = this;
						num = 9;
					}
					break;
				case 6:
					{
						((Item_CharacterDetailsBase)(item_CharacterDetails)).ApplyStateIsChampion((Item_CharacterDetailsBase.EIsChampion)(num2));
						((Item_CharacterDetails)(this)).RefreshStars((data.StarLevel));
						((Item_CharacterDetails)(this)).RefreshSkill((data.BattleSkillType), (data.BattleSkillId));
						((ETTask)(((Item_CharacterDetails)(this)).RefreshAttributesAsync((GloryMemorySlotMemberDetailData)(data), (Dictionary<cfg.numeric.ENumericId, FP>)(attrDict)))).Coroutine();
						return;
					}
					IL_01f8:
					num3 = num4;
					item_CharacterDetails2 = item_CharacterDetails5;
					num = 4;
					break;
					IL_0221:
					num2 = num7;
					item_CharacterDetails = item_CharacterDetails9;
					num = 6;
					break;
					IL_01d0:
					num6 = num5;
					item_CharacterDetails8 = item_CharacterDetails7;
					num = 8;
					break;
				}
			}
		}

		private void RefreshSkill(int battleSkillType, int battleSkillId)
		{
			int num = 3;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (battleSkillType != (1))
					{
						goto IL_0043;
					}
					num = 0;
					break;
				case 0:
					flag = ((Item_CharacterDetails)(this)).TryShowPassiveSkill((battleSkillId));
					goto IL_0043;
				case 5:
					flag = ((Item_CharacterDetails)(this)).TryShowNumericSkill((battleSkillId));
					goto IL_0043;
				case 1:
					Log.LogError((string)("[GloryMemory][CharacterDetails] 战斗技能无法展示 type={0} id={1}"), (battleSkillType), (battleSkillId));
					goto IL_003b;
				default:
					((Item_CharacterDetailsBase)(this)).ApplyStateSkillGrade((Item_CharacterDetailsBase.ESkillGrade)(0));
					flag = (byte)(0) != 0;
					if (battleSkillId != 0)
					{
						num = ((battleSkillType != 0) ? 2 : 5);
						break;
					}
					goto IL_0043;
				case 4:
					{
						((GameObject)(((UnityEngine.Component)(((Item_CharacterDetailsBase)(this)).u_ComSkillRectTransform)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_0043:
					if (battleSkillId != 0 && !flag)
					{
						num = 1;
						break;
					}
					goto IL_003b;
					IL_003b:
					num = 4;
					break;
				}
			}
		}

		private bool TryShowNumericSkill(int skillId)
		{
			int num = 2;
			CGloryNumericSkill cGloryNumericSkill = default;
			while (true)
			{
				switch (num)
				{
				default:
					cGloryNumericSkill = ((TBGloryNumericSkill)(((Tables)(CfgManager.tables)).TBGloryNumericSkill)).GetOrDefault((skillId));
					num = ((cGloryNumericSkill == null) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					((Item_CharacterDetailsBase)(this)).ApplyStateSkillGrade((Item_CharacterDetailsBase.ESkillGrade)((int)((CGloryNumericSkill)(cGloryNumericSkill)).Level));
					((ETTask)(((Image)(((Item_CharacterDetailsBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((CGloryNumericSkill)(cGloryNumericSkill)).Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0))).Coroutine();
					((TMP_Text)(((Item_CharacterDetailsBase)(this)).u_ComTxt_SkillNameTextMeshProUGUI)).text = (string)(((CGloryNumericSkill)(cGloryNumericSkill)).Name);
					((TMP_Text)(((Item_CharacterDetailsBase)(this)).u_ComTxt_SkillDescTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(((CGloryNumericSkill)(cGloryNumericSkill)).Desc), (((byte)(1))) != 0);
					return (byte)(1) != 0;
				}
			}
		}

		private bool TryShowPassiveSkill(int skillId)
		{
			int num = 0;
			PassiveSkill passiveSkill = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					passiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((skillId), (ExprUtility.Xor((-2097817526), (-2097817525))));
					num = ((passiveSkill == null) ? 2 : 1);
					break;
				case 1:
					((ETTask)(((Image)(((Item_CharacterDetailsBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(((PassiveSkill)(passiveSkill)).Icon), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					((TMP_Text)(((Item_CharacterDetailsBase)(this)).u_ComTxt_SkillNameTextMeshProUGUI)).text = (string)(((PassiveSkill)(passiveSkill)).Name);
					((TMP_Text)(((Item_CharacterDetailsBase)(this)).u_ComTxt_SkillDescTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(((PassiveSkill)(passiveSkill)).Desc), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return (byte)(1) != 0;
				}
			}
		}

		private void RefreshStars(int starLevel)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					_starDataList.Add(num2);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_004b;
				default:
					_starDataList.Clear();
					num2 = 0;
					goto IL_004b;
				case 2:
					num = ((num2 < starLevel) ? 3 : 0);
					break;
				case 0:
					{
						((ETTask)(((Item_CharacterDetails)(this)).MatchStarsAsync())).Coroutine();
						return;
					}
					IL_004b:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<MatchStarsAsync>d__19))]
		private unsafe ETTask MatchStarsAsync()
		{
			<MatchStarsAsync>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RefreshAttributesAsync>d__20))]
		private unsafe ETTask RefreshAttributesAsync(GloryMemorySlotMemberDetailData data, Dictionary<cfg.numeric.ENumericId, FP> attrDict)
		{
			<RefreshAttributesAsync>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.attrDict = attrDict;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SetCharacterAttributeData(CharacterAttributeData data, Item_CharacterAttribute item, int idx)
		{
			((Item_CharacterAttribute)(item)).SetData((string)(data.Name), (string)(data.Value), (cfg.numeric.ENumericId)((int)data.NumericId), ((data.IsMax ? ((byte)1) : ((byte)0))) != 0);
		}

		private void SetCharacterStarData(int data, Item_CharacterStar item, int idx)
		{
		}
	}
}
