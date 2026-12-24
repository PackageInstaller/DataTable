namespace VGame.YIUI.MonoUI.Phone
{
	public class FriendHeadIcon_Mono : VGameMonoUIBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <ShowHeadIconListAsync>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public FriendHeadIcon_Mono <>4__this;

			public List<PhoneDirectory> listDirectory;

			private int <version>5__2;

			private List<PhoneDirectory> <dataList>5__3;

			private int <count>5__4;

			private int <i>5__5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				FriendHeadIcon_Mono friendHeadIcon_Mono = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 7 : 10);
					int num4 = default;
					FriendHeadIconItem_Mono friendHeadIconItem_Mono2 = default;
					int num5 = default;
					int num3 = default;
					ETTask<FriendHeadIconItem_Mono> eTTask = default;
					ref <ShowHeadIconListAsync>d__10 reference2 = default;
					ref <ShowHeadIconListAsync>d__10 reference3 = default;
					List<PhoneDirectory> list2 = default;
					while (true)
					{
						ref <ShowHeadIconListAsync>d__10 reference;
						List<PhoneDirectory> list;
						switch (num2)
						{
						case 2:
							num4 = <count>5__4;
							goto IL_031c;
						case 6:
						{
							friendHeadIcon_Mono.friendHeadIconList.Add(friendHeadIconItem_Mono2);
							int num6 = <i>5__5;
							<i>5__5 = num6 + (1);
							goto IL_0359;
						}
						case 14:
							num2 = ((<i>5__5 < <count>5__4) ? 15 : 2);
							continue;
						case 8:
							if (<version>5__2 != friendHeadIcon_Mono.headIconVersion)
							{
								goto IL_00cc;
							}
							num2 = 3;
							continue;
						case 16:
							num5 = Mathf.Min((<count>5__4), (friendHeadIcon_Mono.friendHeadIconList.Count));
							num3 = 0;
							goto IL_0165;
						case 4:
							friendHeadIconItem_Mono2 = ((ETTask<FriendHeadIconItem_Mono>)(eTTask)).GetResult();
							if (!(UnityEngine.Object)(friendHeadIcon_Mono) == (UnityEngine.Object)(null))
							{
								num2 = 8;
								continue;
							}
							goto IL_00cc;
						case 11:
							((VGameMonoUIBase)(friendHeadIcon_Mono.friendHeadIconList[num4])).SetActive((((byte)(0))) != 0);
							num4 += 1;
							goto IL_031c;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							if (num3 >= num5)
							{
								goto end_IL_0037;
							}
							num2 = 18;
							continue;
						default:
							<version>5__2 = (friendHeadIcon_Mono.headIconVersion += 1);
							if (listDirectory != null)
							{
								reference2 = ref this;
								num2 = 0;
							}
							else
							{
								reference2 = ref this;
								num2 = 12;
							}
							continue;
						case 12:
							reference = ref reference2;
							list = new List<PhoneDirectory>();
							break;
						case 13:
							if ((UnityEngine.Object)(friendHeadIconItem_Mono2) != (UnityEngine.Object)(null))
							{
								num2 = 17;
								continue;
							}
							goto end_IL_0037;
						case 15:
							eTTask = ((ETTask<FriendHeadIconItem_Mono>)(VGameMonoUIBase.InstantiateAsync<FriendHeadIconItem_Mono>((string)(Phone_Mono.FriendHeadIconItem), (Transform)(friendHeadIcon_Mono.u_ComImageHeadIconGroupBgRectTransform)))).GetAwaiter();
							if (!((ETTask<FriendHeadIconItem_Mono>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0365;
						case 3:
							if ((UnityEngine.Object)(friendHeadIconItem_Mono2) == (UnityEngine.Object)(null))
							{
								goto end_IL_0037;
							}
							num2 = 6;
							continue;
						case 19:
							reference3.<dataList>5__3 = list2;
							<count>5__4 = <dataList>5__3.Count;
							<i>5__5 = friendHeadIcon_Mono.friendHeadIconList.Count;
							goto IL_0359;
						case 1:
							num2 = ((num4 >= friendHeadIcon_Mono.friendHeadIconList.Count) ? 16 : 11);
							continue;
						case 17:
							VGameMonoUIBase.DestroyUI((VGameMonoUIBase)(friendHeadIconItem_Mono2));
							goto end_IL_0037;
						case 0:
							reference = ref reference2;
							list = new List<PhoneDirectory>(listDirectory);
							break;
						case 7:
							eTTask = (ETTask<FriendHeadIconItem_Mono>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0365;
						case 18:
							{
								FriendHeadIconItem_Mono friendHeadIconItem_Mono = friendHeadIcon_Mono.friendHeadIconList[num3];
								((Transform)(((VGameMonoUIBase)(friendHeadIconItem_Mono)).OwnerRectTransform)).SetSiblingIndex((num3));
								((VGameMonoUIBase)(friendHeadIconItem_Mono)).SetActive((((byte)(1))) != 0);
								FriendHeadIcon_Mono.SetItemData((PhoneDirectory)(<dataList>5__3[num3]), (FriendHeadIconItem_Mono)(friendHeadIconItem_Mono), (num3));
								num3 += 1;
								goto IL_0165;
							}
							IL_0165:
							num2 = 9;
							continue;
							IL_00cc:
							num2 = 13;
							continue;
							IL_0365:
							num2 = 4;
							continue;
							IL_0359:
							num2 = 14;
							continue;
							IL_031c:
							num2 = 1;
							continue;
						}
						list2 = list;
						reference3 = ref reference;
						num2 = 19;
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
					<dataList>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<dataList>5__3 = null;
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

		public const string ResPath = "VGameUI/Phone_New/Prefabs/FriendHeadIcon_Mono.prefab";

		public const string PkgName = "Phone";

		public const string ResName = "FriendHeadIcon";

		public RectTransform u_ComHeadBgRectTransform;

		public RectTransform u_ComImageHeadIconGroupBgRectTransform;

		public RawImage u_ComImgHeadRawImage;

		private readonly List<FriendHeadIconItem_Mono> friendHeadIconList = new List<FriendHeadIconItem_Mono>();

		private int headIconVersion;

		public override void GetDependentRes(List<string> lstRes)
		{
			lstRes.Add(Phone_Mono.FriendHeadIconItem);
		}

		public unsafe void ShowHeadIcon(PhoneDirectory tbPhoneDirectory)
		{
			int num = 5;
			GameObject gameObject2 = default;
			DirectoryType directoryType = default;
			GameObject gameObject3 = default;
			int num3 = default;
			List<PhoneDirectory> list = default;
			int current = default;
			PhoneDirectory phoneDirectory = default;
			while (true)
			{
				GameObject gameObject;
				int num2;
				switch (num)
				{
				case 4:
					VGame.YIUI.TextureLoader.SetTextureSync((RawImage)(u_ComImgHeadRawImage), (string)(((PhoneDirectory)(tbPhoneDirectory)).Icon), (string)("FriendHeadIcon_Mono"), (((byte)(0))) != 0);
					return;
				case 0:
					gameObject = gameObject2;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0163;
				default:
				{
					((GameObject)(((UnityEngine.Component)(u_ComHeadBgRectTransform)).gameObject)).SetActive((((((PhoneDirectory)(tbPhoneDirectory)).Type == (DirectoryType)(0)) ? ((byte)1) : ((byte)0))) != 0);
					GameObject gameObject4 = ((UnityEngine.Component)(u_ComImageHeadIconGroupBgRectTransform)).gameObject;
					directoryType = ((PhoneDirectory)(tbPhoneDirectory)).Type;
					if (directoryType != (DirectoryType)(1))
					{
						gameObject2 = gameObject4;
						num = 1;
					}
					else
					{
						gameObject2 = gameObject4;
						num = 0;
					}
					break;
				}
				case 3:
					((GameObject)(gameObject3)).SetActive((((num3 == 0) ? ((byte)1) : ((byte)0))) != 0);
					directoryType = ((PhoneDirectory)(tbPhoneDirectory)).Type;
					switch (directoryType)
					{
					default:
						return;
					case DirectoryType.INDIVIDUAL:
						num = 4;
						break;
					case DirectoryType.GROUP:
						num = 2;
						break;
					case DirectoryType.TEAMGROUP:
					{
						switch (0)
						{
						}
						int num4 = ((PhoneDirectory)(tbPhoneDirectory)).ID;
						List<PhoneDirectory> list2 = ((FriendHeadIcon_Mono)(this)).BuildTeamGroupHeadIconList((PhoneDirectory)(tbPhoneDirectory), (num4));
						((ETTask)(((FriendHeadIcon_Mono)(this)).ShowHeadIconListAsync((List<PhoneDirectory>)(list2)))).Coroutine();
						return;
					}
					}
					break;
				case 1:
					gameObject = gameObject2;
					num2 = ((((directoryType == (DirectoryType)2) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0163;
				case 2:
					{
						VGame.Core.Pool.PooledObject<List<PhoneDirectory>> pooledObject = VGame.Core.Pool.ListPool<PhoneDirectory>.Get(out list);
						try
						{
							switch (0)
							{
							}
							List<int>.Enumerator enumerator = ((PhoneDirectory)(tbPhoneDirectory)).Parameter.GetEnumerator();
							try
							{
								while (true)
								{
									IL_020d:
									num = 2;
									while (true)
									{
										switch (num)
										{
										default:
											current = enumerator.Current;
											if (list.Count >= ExprUtility.Add((2018297415), (-2018297411)))
											{
												goto end_IL_01b7;
											}
											num = 0;
											continue;
										case 2:
											if (!enumerator.MoveNext())
											{
												goto end_IL_01b7;
											}
											num = 1;
											continue;
										case 0:
											phoneDirectory = ((FriendHeadIcon_Mono)(this)).GetPhoneDirectoryById((current));
											if (phoneDirectory != null)
											{
												num = 3;
												continue;
											}
											break;
										case 3:
											list.Add(phoneDirectory);
											break;
										}
										goto IL_020d;
										continue;
										end_IL_01b7:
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
							switch (0)
							{
							}
							((ETTask)(((FriendHeadIcon_Mono)(this)).ShowHeadIconListAsync((List<PhoneDirectory>)(list)))).Coroutine();
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_0163:
					num3 = num2;
					gameObject3 = gameObject;
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<ShowHeadIconListAsync>d__10))]
		private unsafe ETTask ShowHeadIconListAsync(List<PhoneDirectory> listDirectory)
		{
			<ShowHeadIconListAsync>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.listDirectory = listDirectory;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void SetItemData(PhoneDirectory data, FriendHeadIconItem_Mono item, int idx)
		{
			((FriendHeadIconItem_Mono)(item)).SetData((PhoneDirectory)(data), (idx));
		}

		private PhoneDirectory GetPhoneDirectoryById(int dirId)
		{
			return ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((dirId));
		}

		private List<PhoneDirectory> BuildTeamGroupHeadIconList(PhoneDirectory tbPhoneDirectory, int directoryId)
		{
			int num = 4;
			List<int> list = default;
			List<int> value = default;
			List<PhoneDirectory> list2 = default;
			YIUIComponent yIUIComponent = default;
			YIUI_PhoneComponent yIUI_PhoneComponent = default;
			object obj2 = default;
			PhoneDirectory phoneDirectory = default;
			int current = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					list = YIUI_PhoneComponentSystem.BuildTeamGroupDefaultStaticList((PhoneDirectory)(tbPhoneDirectory));
					goto IL_00a5;
				case 6:
					obj = null;
					goto IL_00f3;
				case 7:
					list = value;
					goto IL_00a5;
				default:
				{
					list2 = new List<PhoneDirectory>(ExprUtility.Add((2018297415), (-2018297411)));
					YIUIComponent instance = YIUIComponent.Instance;
					if (instance == null)
					{
						yIUIComponent = instance;
						num = 6;
					}
					else
					{
						yIUIComponent = instance;
						num = 0;
					}
					continue;
				}
				case 0:
					obj = ((YIUIComponent)(yIUIComponent)).GetUIComponent<YIUI_PhoneComponent>();
					goto IL_00f3;
				case 2:
					yIUI_PhoneComponent = (YIUI_PhoneComponent)obj2;
					list = null;
					if (yIUI_PhoneComponent != null)
					{
						num = 1;
						continue;
					}
					goto IL_00cb;
				case 1:
					if (yIUI_PhoneComponent.RuntimeGroupStaticMembers.TryGetValue(directoryId, out value))
					{
						num = 7;
						continue;
					}
					goto IL_00cb;
				case 3:
					{
						List<int>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0149:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 0:
										list2.Add(phoneDirectory);
										break;
									default:
										current = enumerator.Current;
										if (list2.Count < 4)
										{
											num = 1;
											continue;
										}
										goto end_IL_0112;
									case 3:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_0112;
									case 1:
										phoneDirectory = ((FriendHeadIcon_Mono)(this)).GetPhoneDirectoryById((current));
										if (phoneDirectory != null)
										{
											num = 0;
											continue;
										}
										break;
									}
									goto IL_0149;
									continue;
									end_IL_0112:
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
					IL_00f3:
					obj2 = obj;
					num = 2;
					continue;
					IL_00cb:
					num = 5;
					continue;
					IL_00a5:
					if (list != null)
					{
						num = 3;
						continue;
					}
					break;
				}
				break;
			}
			num = 3;
			List<int> list3 = default;
			List<int> value2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (list2.Count >= 4)
					{
						return list2;
					}
					num = 2;
					continue;
				case 2:
					list3 = null;
					if (yIUI_PhoneComponent != null)
					{
						num = 1;
						continue;
					}
					goto IL_0236;
				case 1:
					if (yIUI_PhoneComponent.RuntimeGroupDynamicMembers.TryGetValue(directoryId, out value2))
					{
						num = 5;
						continue;
					}
					goto IL_0236;
				case 5:
					list3 = value2;
					break;
				case 4:
					if (((PhoneDirectory)(tbPhoneDirectory)).DynamicParameter != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					{
						list3 = new List<int>(((PhoneDirectory)(tbPhoneDirectory)).DynamicParameter.Count);
						List<SpeakerPosition>.Enumerator enumerator2 = ((PhoneDirectory)(tbPhoneDirectory)).DynamicParameter.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02cb:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator2.MoveNext())
										{
											goto end_IL_02ad;
										}
										num = 0;
										continue;
									}
									SpeakerPosition current2 = enumerator2.Current;
									list3.Add((int)current2);
									goto IL_02cb;
									continue;
									end_IL_02ad:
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
					IL_0236:
					num = 4;
					continue;
				}
				break;
			}
			if (list3 != null)
			{
				switch (0)
				{
				}
				List<int>.Enumerator enumerator = list3.GetEnumerator();
				try
				{
					PhoneDirectory phoneDirectory2 = default;
					int current3 = default;
					while (true)
					{
						IL_03a8:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								phoneDirectory2 = ((FriendHeadIcon_Mono)(this)).GetPhoneDirectoryByCultivationPosition((directoryId), (current3));
								if (phoneDirectory2 != null)
								{
									num = 2;
									continue;
								}
								break;
							default:
								current3 = enumerator.Current;
								if (list2.Count >= 4)
								{
									goto end_IL_035b;
								}
								num = 0;
								continue;
							case 2:
								list2.Add(phoneDirectory2);
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								goto end_IL_035b;
							}
							goto IL_03a8;
							continue;
							end_IL_035b:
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
			return list2;
		}

		private PhoneDirectory GetPhoneDirectoryByCultivationPosition(int directoryId, int cfgPos)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			YIUI_PhoneComponent yIUI_PhoneComponent = default;
			object obj2 = default;
			YIUIComponent yIUIComponent = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					num2 = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetPhoneId((num3));
					if (num2 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 5;
						continue;
					}
					return null;
				case 6:
				{
					int num4 = cfgPos - (1);
					num3 = (int)((IStoryDataProvider)(StoryComponentSystem.GetStoryDataProvider())).GetCharacterIpIdByPosition((num4));
					goto IL_0030;
				}
				case 4:
					obj = null;
					goto IL_0128;
				case 1:
					num3 = ((YIUI_PhoneComponent)(yIUI_PhoneComponent)).GetTeamGroupMemberIpId((directoryId), (cfgPos));
					goto IL_0030;
				case 0:
					yIUI_PhoneComponent = (YIUI_PhoneComponent)obj2;
					num = ((yIUI_PhoneComponent == null) ? 6 : 1);
					continue;
				case 7:
					obj = ((YIUIComponent)(yIUIComponent)).GetUIComponent<YIUI_PhoneComponent>();
					goto IL_0128;
				case 5:
					{
						return ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((num2));
					}
					IL_0128:
					obj2 = obj;
					num = 0;
					continue;
					IL_0030:
					num = 3;
					continue;
				}
				YIUIComponent instance = YIUIComponent.Instance;
				if (instance == null)
				{
					yIUIComponent = instance;
					num = 4;
				}
				else
				{
					yIUIComponent = instance;
					num = 7;
				}
			}
		}

		protected override void Initialize()
		{
		}

		protected override void OnDestroy()
		{
			switch (0)
			{
			}
			headIconVersion += 1;
			List<FriendHeadIconItem_Mono>.Enumerator enumerator = friendHeadIconList.GetEnumerator();
			try
			{
				while (true)
				{
					IL_006b:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							goto end_IL_0046;
						}
						VGameMonoUIBase.DestroyUI((VGameMonoUIBase)(enumerator.Current));
						goto IL_006b;
						continue;
						end_IL_0046:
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
			switch (0)
			{
			}
			friendHeadIconList.Clear();
			((VGameMonoUIBase)(this)).OnDestroy();
		}
	}
}
