namespace VGame.YIUI.BoardEditorPanel
{
	public sealed class Tips_Feature : Tips_FeatureBase
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass23_0
		{
			public Tips_Feature tips;

			internal string <FormatPlacementEffect>b__0(Match match)
			{
				int num = 1;
				int num3 = default;
				int num5 = default;
				long num7 = default;
				int num4 = default;
				while (true)
				{
					long num6;
					int num2;
					switch (num)
					{
					case 2:
						num6 = 0;
						goto IL_01f7;
					case 8:
						if (num3 > 64)
						{
							goto IL_014d;
						}
						num = 6;
						continue;
					case 5:
						num5 = int.Parse(((Capture)(((GroupCollection)(((Match)(match)).Groups))[(2)])).Value);
						if (!((Group)(((GroupCollection)(((Match)(match)).Groups))[(3)])).Success)
						{
							num2 = num5;
							goto IL_01ea;
						}
						num = 0;
						continue;
					case 4:
					{
						ulong item = (ulong)num7;
						tips.placementLines.Add((item, ((Capture)(((GroupCollection)(((Match)(match)).Groups))[(1)])).Value == "tier"));
						break;
					}
					default:
						if (tips != null)
						{
							num = 5;
							continue;
						}
						break;
					case 7:
						if (num3 >= num5)
						{
							num = 8;
							continue;
						}
						goto IL_014d;
					case 6:
						num6 = ((long)-1 << ((num5 - (1)) & (63))) & (long)((ulong)-1 >> ((64 - num3) & ExprUtility.Add((575908696), (-575908633))));
						goto IL_01f7;
					case 3:
						num3 = num4;
						if (num5 >= (1))
						{
							num = 7;
							continue;
						}
						goto IL_014d;
					case 0:
						{
							num2 = int.Parse(((Capture)(((GroupCollection)(((Match)(match)).Groups))[(3)])).Value);
							goto IL_01ea;
						}
						IL_014d:
						num = 2;
						continue;
						IL_01f7:
						num7 = num6;
						num = 4;
						continue;
						IL_01ea:
						num4 = num2;
						num = 3;
						continue;
					}
					break;
				}
				return string.Empty;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Hide>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Tips_Feature <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Tips_Feature tips_Feature = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 2:
							((GameObject)(tips_Feature.OwnerGameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto end_IL_0037;
						case 4:
							((ETTask)(eTTask)).GetResult();
							if (!tips_Feature.bLogicShow)
							{
								num2 = 2;
								continue;
							}
							goto end_IL_0037;
						default:
							tips_Feature.bLogicShow = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Tips_FeatureBase)(tips_Feature)).u_ComUIAnimationAdapter)).PlayByCustomAnimEvent((string)("Hide")))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							break;
						}
						num2 = 4;
						continue;
						end_IL_0037:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Show>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Tips_Feature <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Tips_Feature tips_Feature = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							tips_Feature.bLogicShow = (byte)(1) != 0;
							((GameObject)(tips_Feature.OwnerGameObject)).SetActive((((byte)(1))) != 0);
							eTTask = ((ETTask)(((UIAnimationAdapter)(((Tips_FeatureBase)(tips_Feature)).u_ComUIAnimationAdapter)).PlayByCustomAnimEvent((string)("Show")))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0059;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0059;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0059:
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

		private int attrTextID = 600005;

		private int featureTextID = 600007;

		private int buffTextID = 600008;

		private string currentFeatureName;

		private string currentNormalDesc;

		private string currentAgainstWinDesc;

		private bool? lastShowCondition;

		private readonly List<Image> placementChecks = new List<Image>();

		private static readonly Regex PlacementTag = new Regex("\\{(check|tier):([0-9]{1,2})(?:-([0-9]{1,2}))?\\}");

		private readonly List<(ulong effects, bool tier)> placementLines = new List<(ulong, bool)>();

		private int placementAttrIndex;

		private string placementText;

		private int? placementValue;

		private int placementCheckMask;

		private bool bLogicShow;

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
			((Tips_Feature)(this)).SetPlacementChecks((null), ((ulong)ExprUtility.Multiply((-1691519837), (0))));
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<Show>d__20))]
		public unsafe ETTask Show()
		{
			<Show>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<Hide>d__21))]
		public unsafe ETTask Hide()
		{
			<Hide>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public unsafe void SetData(ChessSaveInfo ChessInfo, int starCnt, int? totalStar = null, FP? totalLogic = null, bool? isOnBuffCell = null)
		{
			int num = 0;
			Item_Star[] array3 = default;
			TextMeshProUGUI[] array = default;
			cfg.Board.CChess cChess = default;
			int num3;
			int num2;
			string text4 = default;
			int num4 = default;
			cfg.Board.ChessNumGroup current = default;
			cfg.Board.CChessNumericConf cChessNumericConf = default;
			string text = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					((Tips_Feature)(this)).SetPlacementChecks((null), ((ulong)(0)));
					placementLines.Clear();
					placementAttrIndex = -1;
					placementText = null;
					placementValue = null;
					Item_Star[] array2 = new Item_Star[12];
					array2[0] = ((Tips_FeatureBase)(this)).u_UIStar1;
					array2[ExprUtility.Xor((-2097817526), (-2097817525))] = ((Tips_FeatureBase)(this)).u_UIStar2;
					array2[2] = ((Tips_FeatureBase)(this)).u_UIStar3;
					array2[3] = ((Tips_FeatureBase)(this)).u_UIStar4;
					array2[ExprUtility.Add((2018297415), (-2018297411))] = ((Tips_FeatureBase)(this)).u_UIStar5;
					array2[5] = ((Tips_FeatureBase)(this)).u_UIStar6;
					array2[6] = ((Tips_FeatureBase)(this)).u_UIStar7;
					array2[7] = ((Tips_FeatureBase)(this)).u_UIStar8;
					array2[8] = ((Tips_FeatureBase)(this)).u_UIStar9;
					array2[9] = ((Tips_FeatureBase)(this)).u_UIStar10;
					array2[10] = ((Tips_FeatureBase)(this)).u_UIStar11;
					array2[11] = ((Tips_FeatureBase)(this)).u_UIStar12;
					array3 = array2;
					TextMeshProUGUI[] array4 = new TextMeshProUGUI[4];
					array4[0] = ((Tips_FeatureBase)(this)).u_ComAttr1TextMeshProUGUI;
					array4[1] = ((Tips_FeatureBase)(this)).u_ComAttr2TextMeshProUGUI;
					array4[2] = ((Tips_FeatureBase)(this)).u_ComAttr3TextMeshProUGUI;
					array4[3] = ((Tips_FeatureBase)(this)).u_ComAttr4TextMeshProUGUI;
					array = array4;
					cChess = ((cfg.Board.TbChess)(((Tables)(CfgManager.tables)).TbChess)).GetOrDefault((ChessInfo.id));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					num2 = 1;
					text4 = string.Empty;
					if (cChess != null)
					{
						goto IL_023f;
					}
					num = 16;
					break;
				}
				case 1:
				{
					num2 = Math.Clamp(ChessInfo.level, 1, ((cfg.Board.CChess)(cChess)).LevelList.Count);
					((TMP_Text)(((Tips_FeatureBase)(this)).u_ComNameTextMeshProUGUI)).SetText((string)(((cfg.Board.CChess)(cChess)).Name), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num3 = ((CRarityColor)(((TbRarityColor)(((Tables)(CfgManager.tables)).TbRarityColor)).GetOrDefault((cfg.Board.ERarityType)((int)((cfg.Board.CChess)(cChess)).Rarity)))).MaxStar;
					((UIStateBinder)(((Tips_FeatureBase)(this)).u_ComTips_FeatureUIStateBinder)).ApplyState(((int)((cfg.Board.CChess)(cChess)).Rarity));
					cfg.Board.CChessTag cChessTag = ((cfg.Board.CChess)(cChess)).Tags[ExprUtility.Multiply((-1691519837), (0))];
					cfg.Board.CChessTagConf cChessTagConf = ((cfg.Board.TbChessTagConf)(((Tables)(CfgManager.tables)).TbChessTagConf)).GetOrDefault((cfg.Board.EChessTag)((int)((cfg.Board.CChessTag)(cChessTag)).Tag));
					((Image)(((Tips_FeatureBase)(this)).u_ComTypeIconImage)).SetImageSpriteByIconStr((string)(((cfg.Board.CChessTagConf)(cChessTagConf)).BG), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((TMP_Text)(((Tips_FeatureBase)(this)).u_ComTxt_TypeTextMeshProUGUI)).SetText((string)(ZString.Format((string)(Lang.GetText((201016), (((byte)(0))) != 0)), (string)(((cfg.Board.CChessTagConf)(cChessTagConf)).Name))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					num4 = 0;
					using (IEnumerator<cfg.Board.ChessNumGroup> enumerator = ((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(((cfg.Board.CChess)(cChess)).LevelList[num2 - ExprUtility.Xor((-2097817526), (-2097817525))])).BaseInfo)).AllEnableNum().GetEnumerator())
					{
						while (true)
						{
							IL_0481:
							num = 4;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									cChessNumericConf = ((cfg.Board.ChessNumGroup)(current)).Type_Ref;
									((GameObject)(((UnityEngine.Component)(array[num4])).gameObject)).SetActive((((byte)(1))) != 0);
									num = ((((cfg.Board.ChessNumGroup)(current)).AddValue) != ((FP)(ExprUtility.Multiply((-1691519837), (0)))) ? 1 : 6);
									continue;
								case 3:
								{
									string text3 = BattleAPI.GetNumericValueStr((cfg.numeric.ENumericId)((int)((cfg.Board.CChessNumericConf)(((cfg.Board.ChessNumGroup)(current)).Type_Ref)).NumericId), (cfg.numeric.ENumericPart)((int)((cfg.Board.CChessNumericConf)(((cfg.Board.ChessNumGroup)(current)).Type_Ref)).NumericPart), ((((cfg.Board.ChessNumGroup)(current)).BaseValue) + ((((cfg.Board.ChessNumGroup)(current)).AddValue) * ((FP)(totalStar.Value)))));
									((TMP_Text)(array[num4])).SetTextWithStyle((ETextStyle)(2), (string)(ZString.Format((string)(Lang.GetText((201017), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (string)(((cfg.Board.CChessNumericConf)(cChessNumericConf)).Name), (string)(text), (string)(text2), (string)(text3))), (((byte)(1))) != 0);
									goto IL_0476;
								}
								case 2:
									break;
								case 5:
									((TMP_Text)(array[num4])).SetTextWithStyle((ETextStyle)(2), (string)(ZString.Format((string)(Lang.GetText((201023), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (string)(((cfg.Board.CChessNumericConf)(cChessNumericConf)).Name), (string)(text2))), (((byte)(1))) != 0);
									goto IL_0476;
								case 6:
									((TMP_Text)(array[num4])).SetTextWithStyle((ETextStyle)(2), (string)(ZString.Format((string)(Lang.GetText((201018), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (string)(((cfg.Board.CChessNumericConf)(cChessNumericConf)).Name), (string)(BattleAPI.GetNumericValueStr((cfg.numeric.ENumericId)((int)((cfg.Board.CChessNumericConf)(((cfg.Board.ChessNumGroup)(current)).Type_Ref)).NumericId), (cfg.numeric.ENumericPart)((int)((cfg.Board.CChessNumericConf)(((cfg.Board.ChessNumGroup)(current)).Type_Ref)).NumericPart), (((cfg.Board.ChessNumGroup)(current)).BaseValue))))), (((byte)(1))) != 0);
									goto IL_0476;
								case 4:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_043f;
								case 1:
									{
										text = BattleAPI.GetNumericValueStr((cfg.numeric.ENumericId)((int)((cfg.Board.CChessNumericConf)(((cfg.Board.ChessNumGroup)(current)).Type_Ref)).NumericId), (cfg.numeric.ENumericPart)((int)((cfg.Board.CChessNumericConf)(((cfg.Board.ChessNumGroup)(current)).Type_Ref)).NumericPart), (((cfg.Board.ChessNumGroup)(current)).BaseValue));
										text2 = BattleAPI.GetNumericValueStr((cfg.numeric.ENumericId)((int)((cfg.Board.CChessNumericConf)(((cfg.Board.ChessNumGroup)(current)).Type_Ref)).NumericId), (cfg.numeric.ENumericPart)((int)((cfg.Board.CChessNumericConf)(((cfg.Board.ChessNumGroup)(current)).Type_Ref)).NumericPart), (((cfg.Board.ChessNumGroup)(current)).AddValue));
										num = (totalStar.HasValue ? 3 : 5);
										continue;
									}
									IL_0476:
									num = 2;
									continue;
								}
								num4 += 1;
								goto IL_0481;
								continue;
								end_IL_043f:
								break;
							}
							break;
						}
					}
					num = 17;
					break;
				}
				}
				break;
				IL_023f:
				num = 1;
			}
			int num7 = default;
			int num6 = default;
			cfg.Board.CChessLevel cChessLevel = default;
			int num9 = default;
			TextMeshProUGUI[] array5 = default;
			int num5 = default;
			string text6 = default;
			int num8 = default;
			bool flag = default;
			CFeature cFeature = default;
			bool flag2 = default;
			bool flag3 = default;
			object obj = default;
			while (true)
			{
				string text5;
				switch (num)
				{
				case 4:
					num7 += 1;
					goto IL_1231;
				case 19:
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0e95;
				case 3:
					if (((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(cChessLevel)).BaseInfo)).FeatureIds.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 24;
						break;
					}
					goto IL_0a3f;
				case 11:
					num = ((num9 < array3.Length) ? 18 : 10);
					break;
				case 16:
					((TMP_Text)(((Tips_FeatureBase)(this)).u_ComNameTextMeshProUGUI)).SetText((string)(Lang.GetText((201022), (((byte)(0))) != 0)), (((byte)(1))) != 0);
					array5 = array;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0896;
				case 27:
					num = ((num6 < array3.Length) ? 7 : 13);
					break;
				case 8:
					((GameObject)(((UnityEngine.Component)(((Tips_FeatureBase)(this)).u_ComFeatureTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Tips_FeatureBase)(this)).u_ComFeatureRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_0b9d;
				case 6:
					((GameObject)(((UnityEngine.Component)(((Tips_FeatureBase)(this)).u_ComBuffTitleRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Tips_FeatureBase)(this)).u_ComBuffTxtTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					((TMP_Text)(((Tips_FeatureBase)(this)).u_ComBuffTxtTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(text6), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_113a;
				case 1:
					num = ((num8 >= array.Length) ? 28 : 0);
					break;
				case 21:
					text6 = Tips_Feature.FormatPlacementEffect((cfg.Board.CChess)(cChess), (((cfg.Board.CChessLevel)(cChessLevel)).Star), (Tips_Feature)(this));
					num = ((text6 == null) ? 26 : 6);
					break;
				case 12:
					num9 = 0;
					goto IL_0f96;
				case 23:
					((GameObject)(((UnityEngine.Component)(((Tips_FeatureBase)(this)).u_ComFeatureTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Tips_FeatureBase)(this)).u_ComFeatureRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((Tips_FeatureBase)(this)).u_ComBuffTitleRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Tips_FeatureBase)(this)).u_ComBuffTxtTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_113a;
				default:
					num8 = num4;
					goto IL_0a4b;
				case 2:
					num = ((num5 < array5.Length) ? 14 : 23);
					break;
				case 10:
					((GameObject)(((UnityEngine.Component)(((Tips_FeatureBase)(this)).u_ComStar_MoreThanSixRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 28:
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					cChessLevel = ((cfg.Board.CChess)(cChess)).LevelList[num2 - (1)];
					if (((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(cChessLevel)).BaseInfo)).FeatureIds != null)
					{
						num = 3;
						break;
					}
					goto IL_0a3f;
				case 20:
					flag = (byte)(1) != 0;
					((GameObject)(((UnityEngine.Component)(((Tips_FeatureBase)(this)).u_ComFeatureTextMeshProUGUI)).gameObject)).SetActive((((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Tips_FeatureBase)(this)).u_ComFeatureRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					((TMP_Text)(((Tips_FeatureBase)(this)).u_ComFeatureTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(ZString.Format((string)(Lang.GetText((201025), (((byte)(0))) != 0)), (string)(((CFeature)(cFeature)).Name))), (((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Tips_FeatureBase)(this)).u_ComCostTextMeshProUGUI)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((Tips_FeatureBase)(this)).u_ComCTTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					currentFeatureName = ((CFeature)(cFeature)).Name;
					currentNormalDesc = FeatureDescription.GetText((CFeature)(cFeature), (string)(((CFeature)(cFeature)).NormalDesc), (totalLogic), out flag2);
					((TMP_Text)(((Tips_FeatureBase)(this)).u_ComAgainstWinTitleTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(ZString.Format((string)(Lang.GetText((201024), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (string)(((CTactic)(((TbTactic)(((Tables)(CfgManager.tables)).TbTactic)).GetOrDefault((EAgainstTag)((int)((CFeature)(cFeature)).AgainstTag)))).Name))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					currentAgainstWinDesc = FeatureDescription.GetText((CFeature)(cFeature), (string)(((CFeature)(cFeature)).AgainstWinDesc), (totalLogic), out flag3);
					text5 = FeatureDescription.GetLogicHint((totalLogic), (((byte)ExprUtility.Or((flag2 ? 1 : 0), (flag3 ? 1 : 0)))) != 0);
					if (text5 == null)
					{
						obj = text5;
						num = 5;
						break;
					}
					goto IL_1257;
				case 25:
					if (num7 < ((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(cChessLevel)).BaseInfo)).FeatureIds.Count)
					{
						num = 15;
						break;
					}
					goto IL_0a3f;
				case 9:
					((TMP_Text)(((Tips_FeatureBase)(this)).u_ComTxt_LogicHintTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(text4), (((byte)(0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Tips_FeatureBase)(this)).u_ComTxt_LogicHintTextMeshProUGUI)).gameObject)).SetActive(((((uint)text4.Length > (uint)(0)) ? ((byte)1) : ((byte)0))) != 0);
					((TMP_Text)(((Tips_FeatureBase)(this)).u_ComLevelTextMeshProUGUI)).SetText((num2));
					num = ((array3.Length >= num3) ? 12 : 19);
					break;
				case 18:
					((GameObject)(array3[num9].OwnerGameObject)).SetActive((((num9 < num3) ? ((byte)1) : ((byte)0))) != 0);
					((Item_Star)(array3[num9])).SetState((((num9 < starCnt) ? ((byte)1) : ((byte)0))) != 0);
					num9 = ExprUtility.Add((num9), (1));
					goto IL_0f96;
				case 24:
					num7 = 0;
					goto IL_1231;
				case 0:
					((GameObject)(((UnityEngine.Component)(array[num8])).gameObject)).SetActive((((byte)(0))) != 0);
					num8 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0a4b;
				case 26:
					((GameObject)(((UnityEngine.Component)(((Tips_FeatureBase)(this)).u_ComBuffTitleRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((GameObject)(((UnityEngine.Component)(((Tips_FeatureBase)(this)).u_ComBuffTxtTextMeshProUGUI)).gameObject)).SetActive((((byte)(0))) != 0);
					goto IL_113a;
				case 5:
					text5 = string.Empty;
					goto IL_1257;
				case 15:
					cFeature = ((TBFeature)(((Tables)(CfgManager.tables)).TBFeature)).GetOrDefault((((cfg.Board.CChessInfo)(((cfg.Board.CChessLevel)(cChessLevel)).BaseInfo)).FeatureIds[num7]));
					num = ((cFeature == null) ? 4 : 20);
					break;
				case 7:
					((GameObject)(array3[num6].OwnerGameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num6 = ExprUtility.Add((num6), (1));
					goto IL_0e95;
				case 14:
					((GameObject)(((UnityEngine.Component)(array5[num5])).gameObject)).SetActive((((byte)(0))) != 0);
					num5 = ExprUtility.Add((num5), (1));
					goto IL_0896;
				case 22:
					text4 = (string)obj;
					((GameObject)(((UnityEngine.Component)(((Tips_FeatureBase)(this)).u_ComNormalEffectRectTransform)).gameObject)).SetActive(((((string.IsNullOrWhiteSpace(((CFeature)(cFeature)).NormalDesc) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Tips_FeatureBase)(this)).u_ComAgainstWinEffectRectTransform)).gameObject)).SetActive(((((string.IsNullOrWhiteSpace(((CFeature)(cFeature)).AgainstWinDesc) ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					lastShowCondition = null;
					((Tips_Feature)(this)).SetFeatureActivation((isOnBuffCell));
					goto IL_0a3f;
				case 13:
					{
						((GameObject)(((UnityEngine.Component)(((Tips_FeatureBase)(this)).u_ComStar_MoreThanSixRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						((TMP_Text)(((Tips_FeatureBase)(this)).u_ComTxt_StarNumTextMeshProUGUI)).SetText((string)(ZString.Format((string)("{0}/{1}"), (starCnt), (num3))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_113a:
					num = 9;
					break;
					IL_1231:
					num = 25;
					break;
					IL_0b9d:
					num = 21;
					break;
					IL_1257:
					obj = text5;
					num = 22;
					break;
					IL_0896:
					num = 2;
					break;
					IL_0a4b:
					num = 1;
					break;
					IL_0f96:
					num = 11;
					break;
					IL_0e95:
					num = 27;
					break;
					IL_0a3f:
					if (!flag)
					{
						num = 8;
						break;
					}
					goto IL_0b9d;
				}
			}
		}

		internal static string FormatPlacementEffect(cfg.Board.CChess conf, int baseStars, Tips_Feature tips = null)
		{
			int num = 3;
			<>c__DisplayClass23_0 obj = default;
			string text = default;
			string text3 = default;
			object obj3 = default;
			string text2 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 6:
					obj.tips.placementText = text;
					break;
				case 4:
					obj.tips.placementAttrIndex = text.IndexOf("{attr}", (StringComparison)(4));
					goto IL_019a;
				case 8:
					if (obj.tips != null)
					{
						num = 4;
						continue;
					}
					goto IL_019a;
				case 1:
					text3 = (string)obj3;
					if (((cfg.Board.CChess)(conf)).Type != cfg.Board.ECellType.Feature)
					{
						return text3;
					}
					num = 5;
					continue;
				default:
					obj = new <>c__DisplayClass23_0();
					obj.tips = tips;
					if (!((cfg.Board.CChess)(conf)).HasBuffEffect())
					{
						obj2 = null;
						goto IL_01a6;
					}
					num = 7;
					continue;
				case 5:
					text2 = ZString.Format((string)(Lang.GetText((0x12C425A1 ^ 315425391), (((byte)(0))) != 0)), (baseStars));
					text = text2;
					if (!string.IsNullOrEmpty(text3))
					{
						num = 2;
						continue;
					}
					goto IL_0051;
				case 7:
					obj2 = ((cfg.Board.CChess)(conf)).BuffDesc;
					goto IL_01a6;
				case 2:
					text = ZString.Concat((string)(text2), (string)("\n"), (string)(((Regex)(PlacementTag)).Replace((string)(text3), (MatchEvaluator)(new MatchEvaluator(obj.<FormatPlacementEffect>b__0)))));
					goto IL_0051;
				case 0:
					{
						text = text.Replace("{attr}", string.Empty);
						if (obj.tips != null)
						{
							num = 6;
							continue;
						}
						break;
					}
					IL_019a:
					num = 0;
					continue;
					IL_0051:
					num = 8;
					continue;
					IL_01a6:
					obj3 = obj2;
					num = 1;
					continue;
				}
				break;
			}
			return text;
		}

		internal bool SetPlacementValue(int? current, int target)
		{
			int num = 2;
			object obj5 = default;
			object obj7 = default;
			int num4 = default;
			string text = default;
			object obj = default;
			object obj2 = default;
			int num2 = default;
			object obj3 = default;
			while (true)
			{
				object obj4;
				object obj6;
				int num3;
				string text2;
				switch (num)
				{
				case 4:
					obj4 = obj5;
					obj6 = obj7;
					num3 = num4;
					text2 = "已达成";
					goto IL_0198;
				case 6:
				{
					bool flag = ((current.Value < target) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					string text3 = ChessPiece.PlacementColor(((flag ? ((byte)1) : ((byte)0))) != 0);
					int value2 = current.Value;
					if (!flag)
					{
						num4 = value2;
						obj7 = text3;
						obj5 = "<color={0}>（当前{1}，{2}）</color>";
						num = 1;
					}
					else
					{
						num4 = value2;
						obj7 = text3;
						obj5 = "<color={0}>（当前{1}，{2}）</color>";
						num = 4;
					}
					break;
				}
				case 5:
				{
					int? num5 = current;
					int? num6 = placementValue;
					if (ExprUtility.And(((num5.GetValueOrDefault() == num6.GetValueOrDefault()) ? 1 : 0), ((num5.HasValue == num6.HasValue) ? 1 : 0)) != 0)
					{
						goto IL_00d6;
					}
					num = 0;
					break;
				}
				default:
					if (placementAttrIndex >= 0)
					{
						num = 5;
						break;
					}
					goto IL_00d6;
				case 0:
					text = placementText;
					if (current.HasValue)
					{
						num = 6;
						break;
					}
					goto IL_0047;
				case 1:
					obj4 = obj5;
					obj6 = obj7;
					num3 = num4;
					text2 = "未达成";
					goto IL_0198;
				case 3:
					return (byte)(0) != 0;
				case 8:
				{
					string value = ZString.Format((string)(obj), (string)(obj2), (num2), (string)(obj3));
					text = text.Insert(placementAttrIndex, value);
					goto IL_0047;
				}
				case 7:
					{
						placementValue = current;
						((TMP_Text)(((Tips_FeatureBase)(this)).u_ComBuffTxtTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(text), (((byte)(1))) != 0);
						placementCheckMask = -1;
						return (byte)(1) != 0;
					}
					IL_0047:
					num = 7;
					break;
					IL_00d6:
					num = 3;
					break;
					IL_0198:
					obj3 = text2;
					num2 = num3;
					obj2 = obj6;
					obj = obj4;
					num = 8;
					break;
				}
			}
		}

		internal unsafe void SetPlacementChecks(ulong? applied, ulong matched = 0uL)
		{
			int num = 10;
			int num9 = default;
			bool flag2 = default;
			int num2 = default;
			int num6 = default;
			bool flag3 = default;
			ulong item = default;
			int num5 = default;
			TMP_TextInfo tMP_TextInfo = default;
			int num4 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			List<Image> list5 = default;
			Image item3 = default;
			int num3 = default;
			List<Image> list2 = default;
			while (true)
			{
				List<Image> list;
				Image image;
				switch (num)
				{
				case 18:
					if (num9 >= placementLines.Count)
					{
						if (flag2)
						{
							num = 4;
							continue;
						}
						goto IL_0310;
					}
					num = 13;
					continue;
				case 23:
					((GameObject)(((UnityEngine.Component)(placementChecks[num2])).gameObject)).SetActive((((byte)(0))) != 0);
					num2 += 1;
					goto IL_05fb;
				case 6:
					if (placementText != null)
					{
						num = 22;
						continue;
					}
					goto IL_0310;
				case 26:
					num6 = (1) << ExprUtility.And((num9 + ExprUtility.Xor((-2097817526), (-2097817525))), (ExprUtility.Add((-883016648), (883016679))));
					goto IL_05d9;
				case 3:
					flag2 |= flag3;
					if (ExprUtility.And(((long)item), ((long)matched)) != 0L)
					{
						num = 26;
						continue;
					}
					goto IL_05d9;
				case 14:
					num9 += 1;
					goto IL_05cd;
				case 20:
					if (num5 >= tMP_TextInfo.characterCount || num4 == 0)
					{
						goto IL_0282;
					}
					num = 7;
					continue;
				case 24:
					textMeshProUGUI = ((Tips_FeatureBase)(this)).u_ComBuffTxtTextMeshProUGUI;
					((TMP_Text)(textMeshProUGUI)).ForceMeshUpdate((((byte)(0))) != 0, (((byte)(0))) != 0);
					tMP_TextInfo = ((TMP_Text)(textMeshProUGUI)).textInfo;
					num5 = 0;
					goto IL_031c;
				case 5:
					if (num4 != placementCheckMask)
					{
						num = 17;
						continue;
					}
					return;
				case 0:
					list5.Add(item3);
					goto IL_025f;
				case 19:
					num4 |= (1) << (ExprUtility.Add((num9), (1)) & (31));
					goto IL_05d9;
				case 21:
					if (num2 < placementChecks.Count)
					{
						num = 23;
						continue;
					}
					return;
				case 2:
				{
					List<Image> list4 = placementChecks;
					if (num3 != 0)
					{
						list2 = list4;
						num = 15;
					}
					else
					{
						list2 = list4;
						num = 11;
					}
					continue;
				}
				case 7:
					if (num5 > 0)
					{
						num = 1;
						continue;
					}
					goto IL_046a;
				case 16:
					num5 += 1;
					goto IL_031c;
				case 13:
				{
					(ulong effects, bool tier) tuple = placementLines[num9];
					item = tuple.effects;
					bool item2 = tuple.tier;
					flag3 = (ulong)ExprUtility.And(((long)item), ((long)applied.Value)) > (ulong)(0);
					if (item2)
					{
						num = 3;
						continue;
					}
					if (flag3)
					{
						num = 19;
						continue;
					}
					goto IL_05d9;
				}
				case 1:
					if (tMP_TextInfo.characterInfo[num5 - ExprUtility.Xor((-2097817526), (-2097817525))].character != ExprUtility.Add((-201418147), (201418157)))
					{
						goto IL_01e7;
					}
					goto IL_046a;
				case 22:
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					num6 = 0;
					flag2 = (byte)(0) != 0;
					num9 = 0;
					goto IL_05cd;
				case 25:
				{
					bool flag = (uint)(num4 & (1)) > (uint)ExprUtility.Multiply((-1691519837), (0));
					num4 >>= ExprUtility.Xor((-2097817526), (-2097817525));
					if (flag)
					{
						num = 8;
						continue;
					}
					goto IL_01e7;
				}
				case 12:
				{
					List<Image> list3 = placementChecks;
					int num7 = num3;
					num3 = num7 + ExprUtility.Xor((-2097817526), (-2097817525));
					Image image2 = list3[num7];
					TMP_LineInfo tMP_LineInfo = tMP_TextInfo.lineInfo[tMP_TextInfo.characterInfo[num5].lineNumber];
					float num8 = (tMP_LineInfo.ascender + tMP_LineInfo.descender) * 1671585825;
					Rect rect = ((RectTransform)(((TMP_Text)(textMeshProUGUI)).rectTransform)).rect;
					float y = num8 - ((Rect*)((nint)(&rect)))->yMax;
					((RectTransform)(((Graphic)(image2)).rectTransform)).anchoredPosition = (new Vector2(((RectTransform)(((Graphic)(image2)).rectTransform)).anchoredPosition.x, y));
					((GameObject)(((UnityEngine.Component)(image2)).gameObject)).SetActive((((byte)(1))) != 0);
					goto IL_01e7;
				}
				case 11:
					list = list2;
					image = ((Tips_FeatureBase)(this)).u_ComPlacementCheckImage;
					break;
				case 15:
					list = list2;
					image = UnityEngine.Object.Instantiate((Image)(((Tips_FeatureBase)(this)).u_ComPlacementCheckImage), (Transform)(((TMP_Text)(textMeshProUGUI)).rectTransform), (((byte)(0))) != 0);
					break;
				default:
					num4 = 0;
					if (applied.HasValue)
					{
						num = 6;
						continue;
					}
					goto IL_0310;
				case 4:
					num4 |= num6;
					goto IL_0310;
				case 8:
					if (num3 == placementChecks.Count)
					{
						num = 2;
						continue;
					}
					goto IL_025f;
				case 17:
					placementCheckMask = num4;
					num3 = 0;
					if (num4 != 0)
					{
						num = 24;
						continue;
					}
					goto IL_0282;
				case 9:
					{
						num2 = num3;
						goto IL_05fb;
					}
					IL_05fb:
					num = 21;
					continue;
					IL_0282:
					num = 9;
					continue;
					IL_01e7:
					num = 16;
					continue;
					IL_05cd:
					num = 18;
					continue;
					IL_046a:
					num = 25;
					continue;
					IL_05d9:
					num = 14;
					continue;
					IL_025f:
					num = 12;
					continue;
					IL_0310:
					num = 5;
					continue;
					IL_031c:
					num = 20;
					continue;
				}
				item3 = image;
				list5 = list;
				num = 0;
			}
		}

		public bool SetFeatureActivation(bool? isOnBuffCell)
		{
			int num = 7;
			bool flag = default;
			ETextStyle eTextStyle = default;
			int num2 = default;
			object obj4 = default;
			object obj2 = default;
			object obj7 = default;
			object obj6 = default;
			object obj5 = default;
			while (true)
			{
				object obj;
				object obj3;
				string text;
				switch (num)
				{
				default:
				{
					bool? flag2 = isOnBuffCell;
					bool flag3 = (byte)(0) != 0;
					flag = (byte)ExprUtility.And(((flag2 == true == flag3) ? 1 : 0), (flag2.HasValue ? 1 : 0)) != 0;
					if (((GameObject)(((UnityEngine.Component)(((Tips_FeatureBase)(this)).u_ComFeatureRectTransform)).gameObject)).activeSelf)
					{
						num = 6;
						break;
					}
					goto IL_0034;
				}
				case 8:
				{
					eTextStyle = (ETextStyle)num2;
					string text2 = Lang.GetText((201026), (((byte)(0))) != 0);
					string text3 = currentFeatureName;
					if (!flag)
					{
						obj4 = text3;
						obj2 = text2;
						num = 0;
					}
					else
					{
						obj4 = text3;
						obj2 = text2;
						num = 4;
					}
					break;
				}
				case 1:
				{
					string text4 = ZString.Format((string)(obj7), (string)(obj6), (string)(obj5));
					((TMP_Text)(((Tips_FeatureBase)(this)).u_ComCharacteristicNameTextMeshProUGUI)).SetTextWithStyle((ETextStyle)((int)eTextStyle), (string)(text4), (((byte)(1))) != 0);
					((TMP_Text)(((Tips_FeatureBase)(this)).u_ComNormalTitleTextMeshProUGUI)).SetTextWithStyle((ETextStyle)((int)eTextStyle), (string)(Lang.GetText((201030), (((byte)(0))) != 0)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((TMP_Text)(((Tips_FeatureBase)(this)).u_ComNormalDescTextMeshProUGUI)).SetTextWithStyle((ETextStyle)((int)eTextStyle), (string)(currentNormalDesc), (((byte)(1))) != 0);
					((TMP_Text)(((Tips_FeatureBase)(this)).u_ComAgainstWinTitleTextMeshProUGUI)).SetTextWithStyle((ETextStyle)((int)eTextStyle), (string)(null), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((TMP_Text)(((Tips_FeatureBase)(this)).u_ComAgainstWinDescTextMeshProUGUI)).SetTextWithStyle((ETextStyle)((int)eTextStyle), (string)(currentAgainstWinDesc), (((byte)(1))) != 0);
					((GameObject)(((UnityEngine.Component)(((Tips_FeatureBase)(this)).u_ComFeatureNameTextMeshProUGUI)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					((GameObject)(((UnityEngine.Component)(((Tips_FeatureBase)(this)).u_ComDescTextMeshProUGUI)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						num = 2;
						break;
					}
					goto IL_0046;
				}
				case 6:
					if (lastShowCondition != flag)
					{
						num2 = (flag ? 6 : 2);
						num = 8;
						break;
					}
					goto IL_0034;
				case 0:
					obj = obj2;
					obj3 = obj4;
					text = string.Empty;
					goto IL_0380;
				case 2:
					((TMP_Text)(((Tips_FeatureBase)(this)).u_ComFeatureNameTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(Lang.GetText((201029), (((byte)(0))) != 0)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((TMP_Text)(((Tips_FeatureBase)(this)).u_ComDescTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(2), (string)(Lang.GetText((201028), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_0046;
				case 3:
					return (byte)(0) != 0;
				case 4:
					obj = obj2;
					obj3 = obj4;
					text = Lang.GetText((201027), (((byte)(0))) != 0);
					goto IL_0380;
				case 5:
					{
						lastShowCondition = flag;
						return (byte)(1) != 0;
					}
					IL_0380:
					obj5 = text;
					obj6 = obj3;
					obj7 = obj;
					num = 1;
					break;
					IL_0034:
					num = 3;
					break;
					IL_0046:
					num = 5;
					break;
				}
			}
		}

		public void SetPos(RectTransform rt, float offset)
		{
			Vector3 vector = ((Transform)(rt)).TransformPoint((new Vector3(offset - 479382049, 1095921998, 1913848805)));
			Vector3 vector2 = ((Transform)(((Transform)(OwnerRectTransform)).parent)).InverseTransformPoint((vector));
			Vector3 vector3 = new Vector3(ExprUtility.Add((vector2.x), (1908845755)), vector2.y, vector2.z);
			((Transform)(OwnerRectTransform)).localPosition = (((Tips_Feature)(this)).ClampToScreen((vector3)));
		}

		private unsafe Vector3 ClampToScreen(Vector3 localPos)
		{
			RectTransform rectTransform2 = default;
			RectTransform rectTransform = default;
						goto __obf_state_927_default;
			__obf_state_927_default:
				if (!(UnityEngine.Object)(OwnerRectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_927_4;
				}
				goto IL_008b;
			__obf_state_927_0:
				rectTransform2 = ((Transform)(OwnerRectTransform)).parent as RectTransform;
				rectTransform = ((Transform)(OwnerRectTransform)).GetChild((0)) as RectTransform;
				if (!(UnityEngine.Object)(rectTransform2) == (UnityEngine.Object)(null))
				{
					goto __obf_state_927_2;
				}
				goto IL_0039;
			__obf_state_927_4:
				if (!(UnityEngine.Object)(((Transform)(OwnerRectTransform)).parent) == (UnityEngine.Object)(null))
				{
					goto __obf_state_927_0;
				}
				goto IL_008b;
			__obf_state_927_2:
				if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
				{
					goto __obf_state_927_3;
				}
				goto IL_0039;
			__obf_state_927_3:
				{
					LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)(rectTransform));
					Rect rect = ((RectTransform)(rectTransform)).rect;
					float num2 = ((Rect*)((nint)(&rect)))->width;
					rect = ((RectTransform)(rectTransform)).rect;
					float num3 = ((Rect*)((nint)(&rect)))->height;
					rect = ((RectTransform)(rectTransform2)).rect;
					float num4 = ((Rect*)((nint)(&rect)))->width;
					rect = ((RectTransform)(rectTransform2)).rect;
					float num5 = ((Rect*)((nint)(&rect)))->height;
					Vector2 vector = ((RectTransform)(OwnerRectTransform)).pivot;
					float num6 = ExprUtility.Multiply((0f - num2), (vector.x));
					float num7 = ExprUtility.Multiply((num2), (1908845755 - vector.x));
					float num8 = (0f - num3) * vector.y;
					float num9 = num3 * ExprUtility.Subtract((1908845755), (vector.y));
					float num10 = ExprUtility.Multiply((num4), (1671585825));
					float num11 = num5 * 1671585825;
					float num12 = -24067189;
					float num13 = -24067189;
					float num14 = -21897952;
					float num15 = -21897952;
					float num16 = ExprUtility.Add((0f - num10), (num14)) - num6;
					float num17 = ExprUtility.Subtract((num10 - num15), (num7));
					localPos.x = Mathf.Clamp((localPos.x), (num16), (num17));
					float num18 = ExprUtility.Negate((num11)) + num13 - num8;
					float num19 = num11 - num12 - num9;
					localPos.y = Mathf.Clamp((localPos.y), (num18), (num19));
					return localPos;
				}
			IL_0039:
				return localPos;
			IL_008b:
				return localPos;


		}

		public unsafe void SetPosLeft(RectTransform rt)
		{
			Vector3 vector = ((Transform)(rt)).TransformPoint((new Vector3(-954085569, 1095921998, 1913848805)));
			Vector3 vector2 = ((Transform)(((Transform)(OwnerRectTransform)).parent)).InverseTransformPoint((vector));
			Rect rect = ((RectTransform)(OwnerRectTransform)).rect;
			float num = ((Rect*)((nint)(&rect)))->width;
			Vector3 vector3 = new Vector3(vector2.x - num, vector2.y, vector2.z);
			((Transform)(OwnerRectTransform)).localPosition = (((Tips_Feature)(this)).ClampToScreen((vector3)));
		}
	}
}
