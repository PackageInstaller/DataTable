namespace VGame.YIUI.CultivationSettlement
{
	public sealed class CultivationSettlement_StoryShowView : CultivationSettlement_StoryShowViewBase
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<CultivationCharacterData> <>9__4_0;

			internal int <UpdateMemoryCard>b__4_0(CultivationCharacterData lhs, CultivationCharacterData rhs)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
					{
						int num2 = rhs.RelationToPlayer.CompareTo(lhs.RelationToPlayer);
						if (num2 != 0)
						{
							return num2;
						}
						break;
					}
					case 1:
						return lhs.Position.CompareTo(rhs.Position);
					}
					num = 1;
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationSettlement_StoryShowView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlement_StoryShowView cultivationSettlement_StoryShowView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0089;
						default:
							((UIBase)(cultivationSettlement_StoryShowView)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							eTTask = ((ETTask)(((CultivationSettlement_StoryShowView)(cultivationSettlement_StoryShowView)).UpdateInfo())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0089;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((UIBase)(cultivationSettlement_StoryShowView)).SetActive((((byte)(1))) != 0);
								flag = (byte)(1) != 0;
								break;
							}
							IL_0089:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpenTween>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSettlement_StoryShowView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlement_StoryShowView cultivationSettlement_StoryShowView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cd;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((Animator)(((CultivationSettlement_StoryShowViewBase)(cultivationSettlement_StoryShowView)).u_ComCultivationSettlement_ScreenShowViewAnimator)).PlayAndWaitAnimation((_showAnimHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00cd;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00cd:
							num2 = 3;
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
		private struct <UpdateInfo>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSettlement_StoryShowView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlement_StoryShowView cultivationSettlement_StoryShowView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							CultivationSettlementComponent cultivationSettlementComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).SettlementComp();
							((GameObject)(((UnityEngine.Component)(((CultivationSettlement_StoryShowViewBase)(cultivationSettlement_StoryShowView)).u_ComWinMaskRectTransform)).gameObject)).SetActive(((((CultivationSettlementComponent)(cultivationSettlementComponent)).IsSettleScriptFinalSuccess() ? ((byte)1) : ((byte)0))) != 0);
							((GameObject)(((UnityEngine.Component)(((CultivationSettlement_StoryShowViewBase)(cultivationSettlement_StoryShowView)).u_ComLoseMaskRectTransform)).gameObject)).SetActive(((((((CultivationSettlementComponent)(cultivationSettlementComponent)).IsSettleScriptFinalSuccess() ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
							(string, string) tuple = ((CultivationSettlementComponent)(cultivationSettlementComponent)).GetSettleTeamNameAndIcon();
							((ETTask)(((Image)(((CultivationSettlement_StoryShowViewBase)(cultivationSettlement_StoryShowView)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(tuple.Item2), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
							((TMP_Text)(((CultivationSettlement_StoryShowViewBase)(cultivationSettlement_StoryShowView)).u_ComTxt_TeamTextMeshProUGUI)).text = (string)(tuple.Item1);
							int num3 = ((CultivationSettlementComponent)(cultivationSettlementComponent)).GetSettleResultText();
							((TMP_Text)(((CultivationSettlement_StoryShowViewBase)(cultivationSettlement_StoryShowView)).u_ComTxt_RankingTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((num3)));
							eTTask = ((ETTask)(((CultivationSettlement_StoryShowView)(cultivationSettlement_StoryShowView)).UpdateMemoryCard())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_018b;
						}
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018b;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_018b:
							num2 = 3;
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
		private struct <UpdateMemoryCard>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSettlement_StoryShowView <>4__this;

			private VGame.Core.Pool.PooledObject<List<CultivationCharacterData>> <__characters>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlement_StoryShowView cultivationSettlement_StoryShowView = <>4__this;
				try
				{
					CultivationComponent cultivationComponent = default;
					CultivationScriptComponent cultivationScriptComponent = default;
					CultivationSettlementComponent cultivationSettlementComponent = default;
					List<CultivationCharacterData> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
						cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
						cultivationSettlementComponent = ((CultivationComponent)(cultivationComponent)).SettlementComp();
						<__characters>5__2 = VGame.Core.Pool.ListPool<CultivationCharacterData>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 0 : 4);
						ETTask eTTask = default;
						string text = default;
						List<CultivationCharacterData> list3 = default;
						Comparison<CultivationCharacterData> comparison2 = default;
						while (true)
						{
							List<CultivationCharacterData> list2;
							Comparison<CultivationCharacterData> comparison;
							switch (num2)
							{
							case 5:
								eTTask = ((ETTask)(((MemoryCardComponent)(((Entity)(YIUIComponent.ClientScene)).MemoryCardComp())).SetMemoryCardImageForStoryScript((RawImage)(((CultivationSettlement_StoryShowViewBase)(cultivationSettlement_StoryShowView)).u_ComImg_MemoryCardRawImage), (string)(text), (RectTransform)(((CultivationSettlement_StoryShowViewBase)(cultivationSettlement_StoryShowView)).u_ComMaskRectTransform)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_01d9;
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								list2 = list3;
								comparison = (<>c.<>9__4_0 = (CultivationCharacterData lhs, CultivationCharacterData rhs) =>
								{
									int num3 = 0;
									while (true)
									{
										switch (num3)
										{
										default:
										{
											int num4 = rhs.RelationToPlayer.CompareTo(lhs.RelationToPlayer);
											if (num4 != 0)
											{
												return num4;
											}
											break;
										}
										case 1:
											return lhs.Position.CompareTo(rhs.Position);
										}
										num3 = 1;
									}
								});
								goto IL_0288;
							case 6:
								list3.Sort(comparison2);
								text = string.Empty;
								if (list.Count != 0)
								{
									num2 = 7;
									continue;
								}
								goto IL_01aa;
							case 4:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01d9;
							case 7:
							{
								CultivationCharacterData cultivationCharacterData = list[ExprUtility.Multiply((-1691519837), (0))];
								text = CultivationSettlement_StoryShowView.GetSettleImagePath((((CultivationComponent)(cultivationComponent)).GetScriptID((((byte)(1))) != 0)), ((((CultivationSettlementComponent)(cultivationSettlementComponent)).IsSettleScriptFinalSuccess() ? ((byte)1) : ((byte)0))) != 0, (cfg.ip_character.IPCharacterEnum)((int)cultivationCharacterData.IP));
								goto IL_01aa;
							}
							default:
								list.AddRange(((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacters((Func<CultivationCharacterData, bool>)(null)));
								list2 = list;
								comparison = <>c.<>9__4_0;
								if (comparison == null)
								{
									comparison2 = comparison;
									list3 = list2;
									num2 = 1;
									continue;
								}
								goto IL_0288;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_01d9:
								num2 = 3;
								continue;
								IL_01aa:
								num2 = 5;
								continue;
								IL_0288:
								comparison2 = comparison;
								list3 = list2;
								num2 = 6;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_02da;
								}
								break;
							case 0:
								((IDisposable)<__characters>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_02da:
							num2 = 0;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<__characters>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<__characters>5__2 = default;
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

		private static int _showAnimHash = Animator.StringToHash((string)("Show"));

		[AsyncStateMachine(typeof(<OnOpen>d__1))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__2))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<UpdateInfo>d__3))]
		private unsafe ETTask UpdateInfo()
		{
			<UpdateInfo>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<UpdateMemoryCard>d__4))]
		private unsafe ETTask UpdateMemoryCard()
		{
			<UpdateMemoryCard>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static string GetSettleImagePath(int scriptID, bool isWin, cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 1;
			string text = default;
			cfg.Cultivation.CCultivationScript cCultivationScript = default;
			cfg.Cultivation.StoryScriptSettleWinCfg current = default;
			cfg.common.Texture texture = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					text = string.Empty;
					if (isWin)
					{
						num = 0;
						break;
					}
					num = 3;
					goto IL_0124;
				default:
					cCultivationScript = ((cfg.Cultivation.TbCultivationScript)(((Tables)(CfgManager.tables)).TbCultivationScript)).GetOrDefault((scriptID));
					if (cCultivationScript == null)
					{
						return string.Empty;
					}
					num = 2;
					break;
				case 0:
					{
						List<cfg.Cultivation.StoryScriptSettleWinCfg>.Enumerator enumerator = ((cfg.Cultivation.CCultivationScript)(cCultivationScript)).ScriptSettleWinImageList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00de:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 0:
										text = ((cfg.Cultivation.StoryScriptSettleWinCfg)(current)).WinImage;
										goto end_IL_008a;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_008a;
									}
									current = enumerator.Current;
									if (((cfg.Cultivation.StoryScriptSettleWinCfg)(current)).IPID == characterIP)
									{
										num = 0;
										continue;
									}
									goto IL_00de;
									continue;
									end_IL_008a:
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
						goto IL_014e;
					}
					IL_0124:
					while (true)
					{
						switch (num)
						{
						case 5:
							texture = ((TbTexture)(((Tables)(CfgManager.tables)).TbTexture)).GetByName((string)(text));
							num = ((texture == null) ? 0 : 1);
							continue;
						case 2:
							num = (string.IsNullOrEmpty(text) ? 4 : 5);
							continue;
						case 4:
							Log.LogError((string)("[Cultivation] 剧情本结算不存在指定封面，剧本 ID：{0}，胜利与否：{1}，角色 ID：{2}"), (scriptID), ((isWin ? ((byte)1) : ((byte)0))) != 0, (cfg.ip_character.IPCharacterEnum)((int)characterIP));
							return string.Empty;
						case 0:
							Log.LogError((string)("[Cultivation] 剧情本结算不存在大图配置，名称：{0}"), (string)(text));
							return string.Empty;
						case 1:
							return ((cfg.common.Texture)(texture)).Path;
						}
						break;
					}
					text = ((cfg.Cultivation.CCultivationScript)(cCultivationScript)).ScriptSettleLoseImage;
					goto IL_014e;
					IL_014e:
					num = 2;
					goto IL_0124;
				}
			}
		}
	}
}
