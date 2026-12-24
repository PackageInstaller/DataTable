namespace VGame.FunctionView
{
	public static class CultivationBlendCutsceneUtil
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayEnterBlend>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int characterID;

			public int characterPosition;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 9 : 6);
					Evt_CultivationPlayBlendCutscene evt_CultivationPlayBlendCutscene = default;
					CultivationResolvedActionGroup cultivationResolvedActionGroup = default;
					ETTask eTTask = default;
					EventDispatcherComponent eventDispatcherComponent = default;
					ECultivationAnimVariant eCultivationAnimVariant = default;
					string text = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 13:
							if (evt_CultivationPlayBlendCutscene.Playback != null)
							{
								num2 = 8;
								break;
							}
							goto end_IL_0030;
						case 10:
							obj = ((CultivationResolvedActionGroup)(cultivationResolvedActionGroup)).BlendCutscene1;
							goto IL_02ef;
						case 1:
							num2 = 13;
							break;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008b;
						case 12:
							((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((Evt_CultivationPlayBlendCutscene)(evt_CultivationPlayBlendCutscene));
							goto case 1;
						case 3:
							if (eCultivationAnimVariant != (ECultivationAnimVariant)2)
							{
								goto end_IL_0030;
							}
							goto IL_0119;
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0030;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							if (CultivationAnimPlaybackTracker.TryGetLastVariant((characterID), out *(ECultivationAnimVariant*)((UIntPtr)(&eCultivationAnimVariant))))
							{
								num2 = 11;
								break;
							}
							goto end_IL_0030;
						default:
							if (characterID > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 7;
								break;
							}
							goto end_IL_0030;
						case 14:
							text = (string)obj2;
							if (string.IsNullOrEmpty(text))
							{
								goto end_IL_0030;
							}
							num2 = 2;
							break;
						case 11:
							if (eCultivationAnimVariant != (ECultivationAnimVariant)(1))
							{
								num2 = 3;
								break;
							}
							goto IL_0119;
						case 15:
							obj = ((CultivationResolvedActionGroup)(cultivationResolvedActionGroup)).BlendCutscene3;
							goto IL_02ef;
						case 2:
						{
							evt_CultivationPlayBlendCutscene = new Evt_CultivationPlayBlendCutscene
							{
								CharacterPosition = characterPosition,
								BlendCutscenePath = text
							};
							EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
							if (eventDispatcherComponent2 == null)
							{
								eventDispatcherComponent = eventDispatcherComponent2;
								num2 = 1;
							}
							else
							{
								eventDispatcherComponent = eventDispatcherComponent2;
								num2 = 12;
							}
							break;
						}
						case 0:
							s_pendingStoryReturn[characterID] = eCultivationAnimVariant;
							cultivationResolvedActionGroup = CultivationBlendCutsceneUtil.GetActionGroup((characterPosition));
							if (eCultivationAnimVariant == (ECultivationAnimVariant)(1))
							{
								if (cultivationResolvedActionGroup != null)
								{
									num2 = 10;
									break;
								}
								obj = null;
							}
							else
							{
								if (cultivationResolvedActionGroup != null)
								{
									num2 = 15;
									break;
								}
								obj = null;
							}
							goto IL_02ef;
						case 8:
							{
								eTTask = ((ETTask)(evt_CultivationPlayBlendCutscene.Playback)).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 5;
									break;
								}
								goto IL_008b;
							}
							IL_0119:
							num2 = 0;
							break;
							IL_008b:
							num2 = 4;
							break;
							IL_02ef:
							obj2 = obj;
							num2 = 14;
							break;
						}
						continue;
						end_IL_0030:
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

		private static readonly Dictionary<int, ECultivationAnimVariant> s_pendingStoryReturn = new Dictionary<int, ECultivationAnimVariant>();

		public static void Clear()
		{
			s_pendingStoryReturn.Clear();
		}

		[AsyncStateMachine(typeof(<PlayEnterBlend>d__2))]
		public unsafe static ETTask PlayEnterBlend(int characterPosition, int characterID)
		{
			<PlayEnterBlend>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.characterPosition = characterPosition;
			obj.characterID = characterID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationBlendCutsceneUtil.<PlayEnterBlend>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static bool TryConsumeStoryReturn(int characterID, out ECultivationAnimVariant fromVariant)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					s_pendingStoryReturn.Remove(characterID);
					return (byte)(1) != 0;
				default:
					num = (s_pendingStoryReturn.TryGetValue(characterID, out fromVariant) ? 2 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				}
			}
		}

		private static CultivationResolvedActionGroup GetActionGroup(int characterPosition)
		{
			CCultivationStandby cCultivationStandby = default;
			IStoryDataProvider storyDataProvider = default;
			IPCharacterEnum iPCharacterEnum = default;
						goto __obf_state_152_default;
			__obf_state_152_1:
				cCultivationStandby = CultivationDisplayUtility.GetStandbyCfg();
				if (cCultivationStandby != null)
				{
					goto __obf_state_152_3;
				}
				return null;
			__obf_state_152_default:
				storyDataProvider = StoryComponentSystem.GetStoryDataProvider();
				if (storyDataProvider == null)
				{
					return null;
				}
				goto __obf_state_152_0;
			__obf_state_152_0:
				iPCharacterEnum = ((IStoryDataProvider)(storyDataProvider)).GetCharacterIpIdByPosition((characterPosition));
				if (((IStoryDataProvider)(storyDataProvider)).GetCharacterInTeamById((IPCharacterEnum)((int)iPCharacterEnum)))
				{
					goto __obf_state_152_1;
				}
				return null;
			__obf_state_152_3:
				return CultivationDisplayUtility.GetActionCfgByIp((IPCharacterEnum)((int)iPCharacterEnum), (((CCultivationStandby)(cCultivationStandby)).TemplateID), (characterPosition + (1)));


		}
	}
}
