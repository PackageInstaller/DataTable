namespace VGame.YIUI.Common
{
	public sealed class Item_Tab : Item_TabBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayAnimByName>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Item_Tab <>4__this;

			public bool selected;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Item_Tab item_Tab = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 4);
					ETTask eTTask = default;
					UIAnimationAdapter uIAnimationAdapter2 = default;
					UIAnimationAdapter uIAnimationAdapter4 = default;
					object obj = default;
					while (true)
					{
						UIAnimationAdapter uIAnimationAdapter3;
						string text;
						switch (num2)
						{
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							uIAnimationAdapter3 = uIAnimationAdapter2;
							text = "UI_TabItem_Select_Switch";
							goto IL_01c2;
						case 0:
							uIAnimationAdapter3 = uIAnimationAdapter2;
							text = "UI_TabItem_Normal_Switch";
							goto IL_01c2;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_019a;
						case 3:
							eTTask = ((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter4)).Play((string)(obj), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_019a;
						default:
						{
							((Item_Tab)(item_Tab)).PrepareSwitchPlay(((selected ? ((byte)1) : ((byte)0))) != 0);
							UIAnimationAdapter uIAnimationAdapter = ((Item_TabBase)(item_Tab)).u_ComTabItemUIAnimationAdapter;
							if (!selected)
							{
								uIAnimationAdapter2 = uIAnimationAdapter;
								num2 = 6;
							}
							else
							{
								uIAnimationAdapter2 = uIAnimationAdapter;
								num2 = 0;
							}
							continue;
						}
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((Item_Tab)(item_Tab)).SetSelected(((selected ? ((byte)1) : ((byte)0))) != 0);
								break;
							}
							IL_01c2:
							obj = text;
							uIAnimationAdapter4 = uIAnimationAdapter3;
							num2 = 3;
							continue;
							IL_019a:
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

		private int _scriptId;

		private const string SwitchToSelectClip = "UI_TabItem_Normal_Switch";

		private const string SwitchToNormalClip = "UI_TabItem_Select_Switch";

		private UnityEngine.Animation _tabAnimation;

		private unsafe UnityEngine.Animation TabAnimation
		{
			get
			{
								goto __obf_state_1286_default;
				__obf_state_1286_3:
					if ((UnityEngine.Object)(((Item_TabBase)(this)).u_ComTabItemUIAnimationAdapter) != (UnityEngine.Object)(null))
					{
						goto __obf_state_1286_1;
					}
					goto IL_0083;
				__obf_state_1286_default:
					if ((UnityEngine.Object)(_tabAnimation) == (UnityEngine.Object)(null))
					{
						goto __obf_state_1286_3;
					}
					goto IL_0083;
				__obf_state_1286_1:
					((UnityEngine.Component)(((Item_TabBase)(this)).u_ComTabItemUIAnimationAdapter)).TryGetComponent(out _tabAnimation);
					goto IL_0083;
				__obf_state_1286_0:
					{
						return _tabAnimation;
					}
				IL_0083:
					goto __obf_state_1286_0;


			}
		}

		public int ScriptId => _scriptId;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			((Item_Tab)(this)).HideUnassignedRedDot();
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void SetTabName(cfg.Cultivation.CCultivationScript scriptCfg, bool isSelect)
		{
			int num = 2;
			Item_Tab item_Tab3 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			object obj2 = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			string[] array = default;
			string text = default;
			Item_Tab item_Tab = default;
			int num2 = default;
			while (true)
			{
				Item_Tab item_Tab2;
				int num3;
				TextMeshProUGUI textMeshProUGUI;
				object obj;
				switch (num)
				{
				case 0:
					item_Tab2 = item_Tab3;
					num3 = 0;
					goto IL_0127;
				case 4:
					((TMP_Text)(textMeshProUGUI3)).text = (string)(obj2);
					if (!isSelect)
					{
						item_Tab3 = this;
						num = 0;
					}
					else
					{
						item_Tab3 = this;
						num = 3;
					}
					continue;
				case 3:
					item_Tab2 = item_Tab3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0127;
				case 1:
					textMeshProUGUI = textMeshProUGUI2;
					obj = array[array.Length - (1)];
					goto IL_00fe;
				case 6:
					textMeshProUGUI = textMeshProUGUI2;
					obj = text;
					goto IL_00fe;
				case 5:
					{
						((Item_TabBase)(item_Tab)).ApplyStateTabStatus((Item_TabBase.ETabStatus)(num2));
						((Item_Tab)(this)).ApplySwitchEndPose(((isSelect ? ((byte)1) : ((byte)0))) != 0);
						((Item_Tab)(this)).HideUnassignedRedDot();
						return;
					}
					IL_00fe:
					obj2 = obj;
					textMeshProUGUI3 = textMeshProUGUI;
					num = 4;
					continue;
					IL_0127:
					num2 = num3;
					item_Tab = item_Tab2;
					num = 5;
					continue;
				}
				_scriptId = ((cfg.Cultivation.CCultivationScript)(scriptCfg)).ID;
				text = CultivationViewUtil.GetChapterNameByScriptID((((cfg.Cultivation.CCultivationScript)(scriptCfg)).ID));
				array = text.Split((char)183, (StringSplitOptions)(0));
				TextMeshProUGUI textMeshProUGUI4 = ((Item_TabBase)(this)).u_ComTxt_NameTextMeshProUGUI;
				if (array.Length <= (1))
				{
					textMeshProUGUI2 = textMeshProUGUI4;
					num = 6;
				}
				else
				{
					textMeshProUGUI2 = textMeshProUGUI4;
					num = 1;
				}
			}
		}

		public void SetSelected(bool selected)
		{
			int num = 1;
			Item_Tab item_Tab3 = default;
			Item_Tab item_Tab = default;
			int num2 = default;
			while (true)
			{
				Item_Tab item_Tab2;
				int num3;
				switch (num)
				{
				case 0:
					item_Tab2 = item_Tab3;
					num3 = 0;
					goto IL_005a;
				case 2:
					item_Tab2 = item_Tab3;
					num3 = 1;
					goto IL_005a;
				case 3:
					{
						((Item_TabBase)(item_Tab)).ApplyStateTabStatus((Item_TabBase.ETabStatus)(num2));
						((Item_Tab)(this)).ApplySwitchEndPose(((selected ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_005a:
					num2 = num3;
					item_Tab = item_Tab2;
					num = 3;
					continue;
				}
				if (!selected)
				{
					item_Tab3 = this;
					num = 0;
				}
				else
				{
					item_Tab3 = this;
					num = 2;
				}
			}
		}

		private unsafe void ApplySwitchEndPose(bool selected)
		{
			int num = 4;
			UnityEngine.Animation animation = default;
			string text = default;
			AnimationClip animationClip = default;
			UnityEngine.AnimationState animationState2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if ((UnityEngine.Object)(((UnityEngine.Animation)(animation)).GetClip((string)(text))) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_002d;
				default:
					if (((Item_Tab)(this)).TryGetSwitchClip(((selected ? ((byte)1) : ((byte)0))) != 0, out text, out animationClip))
					{
						num = 1;
						break;
					}
					return;
				case 1:
					animation = ((Item_Tab)(this)).TabAnimation;
					if (!(UnityEngine.Object)(animation) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 0:
					((AnimationClip)(animationClip)).legacy = (((byte)(1))) != 0;
					((UnityEngine.Animation)(animation)).AddClip((AnimationClip)(animationClip), (string)(text));
					goto IL_002d;
				case 2:
					{
						IEnumerator enumerator = animation.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00e8:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00d7;
										}
										num = 1;
										continue;
									}
									UnityEngine.AnimationState animationState = (UnityEngine.AnimationState)enumerator.Current;
									((UnityEngine.AnimationState)(animationState)).enabled = (((byte)(0))) != 0;
									((UnityEngine.AnimationState)(animationState)).weight = (1913848805);
									goto IL_00e8;
									continue;
									end_IL_00d7:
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
								if (enumerator is IDisposable disposable)
								{
									disposable.Dispose();
								}
								break;
							}
						}
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								animationState2 = ((UnityEngine.Animation)(animation))[(string)(text)];
								if ((TrackedReference)(animationState2) == (TrackedReference)(null))
								{
									return;
								}
								break;
							case 0:
							{
								WrapMode wrapMode = ((UnityEngine.AnimationState)(animationState2)).wrapMode;
								((UnityEngine.AnimationState)(animationState2)).wrapMode = (WrapMode)(8);
								((UnityEngine.AnimationState)(animationState2)).weight = (1908845755);
								((UnityEngine.AnimationState)(animationState2)).enabled = (((byte)(1))) != 0;
								((UnityEngine.AnimationState)(animationState2)).speed = (1913848805);
								((UnityEngine.AnimationState)(animationState2)).time = (((UnityEngine.AnimationState)(animationState2)).length);
								((UnityEngine.Animation)(animation)).Sample();
								((UnityEngine.AnimationState)(animationState2)).enabled = (((byte)(0))) != 0;
								((UnityEngine.AnimationState)(animationState2)).weight = (1913848805);
								((UnityEngine.AnimationState)(animationState2)).speed = (1908845755);
								((UnityEngine.AnimationState)(animationState2)).wrapMode = (WrapMode)((int)wrapMode);
								return;
							}
							}
							num = 0;
						}
					}
					IL_002d:
					num = 2;
					break;
				}
			}
		}

		private bool TryGetSwitchClip(bool selected, out string stateName, out AnimationClip clip)
		{
			int num = 1;
			UIAnimationAdapter uIAnimationAdapter = default;
			ref string reference = default;
			AnimMappingItem value = default;
			ref string reference3 = default;
			object obj = default;
			while (true)
			{
				ref string reference2;
				string text;
				switch (num)
				{
				case 7:
					if ((UnityEngine.Object)(uIAnimationAdapter.animSetting) == (UnityEngine.Object)(null))
					{
						goto IL_011b;
					}
					num = 2;
					break;
				case 4:
					reference2 = ref reference;
					text = "UI_TabItem_Select_Switch";
					goto IL_0156;
				case 10:
					return (byte)(0) != 0;
				case 8:
					reference2 = ref reference;
					text = "UI_TabItem_Normal_Switch";
					goto IL_0156;
				case 9:
					if ((UnityEngine.Object)(value.runtimeAnimClip) == (UnityEngine.Object)(null))
					{
						goto IL_0045;
					}
					num = 6;
					break;
				case 2:
					if (uIAnimationAdapter.animSetting.animationMappings.TryGetValue(stateName, out value) && value != null)
					{
						num = 3;
						break;
					}
					goto IL_0045;
				case 5:
					reference3 = (string)obj;
					clip = null;
					uIAnimationAdapter = ((Item_TabBase)(this)).u_ComTabItemUIAnimationAdapter;
					if (!(UnityEngine.Object)(uIAnimationAdapter) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_011b;
				default:
					if (!selected)
					{
						reference = ref stateName;
						num = 4;
					}
					else
					{
						reference = ref stateName;
						num = 8;
					}
					break;
				case 0:
					return (byte)(0) != 0;
				case 3:
					if (value.playMode == AnimPlayMode.Animation)
					{
						num = 9;
						break;
					}
					goto IL_0045;
				case 6:
					{
						clip = value.runtimeAnimClip;
						stateName = ((UnityEngine.Object)(clip)).name;
						return (byte)(1) != 0;
					}
					IL_011b:
					num = 0;
					break;
					IL_0156:
					obj = text;
					reference3 = ref reference2;
					num = 5;
					break;
					IL_0045:
					num = 10;
					break;
				}
			}
		}

		private unsafe void PrepareSwitchPlay(bool selected)
		{
			UnityEngine.Animation animation = default;
			string text = default;
			AnimationClip animationClip = default;
						goto __obf_state_1287_default;
			__obf_state_1287_3:
				animation = ((Item_Tab)(this)).TabAnimation;
				if (!(UnityEngine.Object)(animation) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1287_0;
				}
				return;
			__obf_state_1287_0:
				if (!(UnityEngine.Object)(((UnityEngine.Animation)(animation)).GetClip((string)(text))) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1287_2;
				}
				return;
			__obf_state_1287_default:
				if (((Item_Tab)(this)).TryGetSwitchClip(((selected ? ((byte)1) : ((byte)0))) != 0, out text, out animationClip))
				{
					goto __obf_state_1287_3;
				}
				return;
			__obf_state_1287_2:
				{
					UnityEngine.AnimationState animationState = ((UnityEngine.Animation)(animation))[(string)(text)];
					((UnityEngine.AnimationState)(animationState)).weight = (1908845755);
					((UnityEngine.AnimationState)(animationState)).time = (1913848805);
					return;
				}


		}

		[AsyncStateMachine(typeof(<PlayAnimByName>d__18))]
		public unsafe ETTask PlayAnimByName(bool selected)
		{
			<PlayAnimByName>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.selected = selected;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SetData(string name, bool selected)
		{
			int num = 3;
			Item_Tab item_Tab3 = default;
			Item_Tab item_Tab = default;
			int num2 = default;
			while (true)
			{
				Item_Tab item_Tab2;
				int num3;
				switch (num)
				{
				case 2:
					item_Tab2 = item_Tab3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a2;
				case 1:
					item_Tab2 = item_Tab3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00a2;
				case 0:
					{
						((Item_TabBase)(item_Tab)).ApplyStateTabStatus((Item_TabBase.ETabStatus)(num2));
						((Item_Tab)(this)).ApplySwitchEndPose(((selected ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					IL_00a2:
					num2 = num3;
					item_Tab = item_Tab2;
					num = 0;
					continue;
				}
				_scriptId = ExprUtility.Multiply((-1691519837), (0));
				((TMP_Text)(((Item_TabBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(name);
				if (!selected)
				{
					item_Tab3 = this;
					num = 1;
				}
				else
				{
					item_Tab3 = this;
					num = 2;
				}
			}
		}

		public void SetRedDot(ERedDot key)
		{
			int num = 2;
			VGameRedDotBindSingle vGameRedDotBindSingle = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 0:
					((VGameRedDotBindSingle)(vGameRedDotBindSingle)).SetKey((ERedDot)((int)key));
					return;
				}
				VGameRedDotBindSingle vGameRedDotBindSingle2 = ((Item_TabBase)(this)).u_ComVGameRedDotBindSingleVGameRedDotBindSingle;
				if ((object)vGameRedDotBindSingle2 == null)
				{
					vGameRedDotBindSingle = vGameRedDotBindSingle2;
					num = 1;
				}
				else
				{
					vGameRedDotBindSingle = vGameRedDotBindSingle2;
					num = 0;
				}
			}
		}

		private void HideUnassignedRedDot()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((VGameRedDotBindSingle)(((Item_TabBase)(this)).u_ComVGameRedDotBindSingleVGameRedDotBindSingle)).Key == ERedDot.None)
					{
						break;
					}
					return;
				case 1:
					((VGameRedDotBindSingle)(((Item_TabBase)(this)).u_ComVGameRedDotBindSingleVGameRedDotBindSingle)).ApplyCount((0));
					return;
				}
				num = 1;
			}
		}

		public void SetFullTag(bool show)
		{
			GameObject gameObject = default;
						goto __obf_state_1288_default;
			__obf_state_1288_2:
				((GameObject)(gameObject)).SetActive(((show ? ((byte)1) : ((byte)0))) != 0);
				return;
			__obf_state_1288_0:
				gameObject = ((UnityEngine.Component)(((Item_TabBase)(this)).u_ComItem_RedPointFullRectTransform)).gameObject;
				if (((GameObject)(gameObject)).activeSelf != show)
				{
					goto __obf_state_1288_2;
				}
				return;
			__obf_state_1288_default:
				if ((UnityEngine.Object)(((Item_TabBase)(this)).u_ComItem_RedPointFullRectTransform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1288_0;


		}
	}
}
