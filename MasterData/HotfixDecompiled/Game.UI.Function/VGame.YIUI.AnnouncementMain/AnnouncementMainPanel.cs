namespace VGame.YIUI.AnnouncementMain
{
	[PanelEvent]
	public sealed class AnnouncementMainPanel : AnnouncementMainPanelBase
	{
		private enum NoticeCategoryFilter
		{
			Activity = 1,
			Game
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public AnnouncementMainPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AnnouncementMainPanel announcementMainPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					NoticeSDKModule noticeSDKModule = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((ETTask)(eTTask)).GetResult();
							noticeSDKModule = ((AnnouncementMainPanel)(announcementMainPanel)).EnsureNoticeModule();
							if (noticeSDKModule != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_0148;
						case 4:
							((NoticeSDKModule)(noticeSDKModule)).LoadCommonNotice();
							goto IL_0148;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d8;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00d8;
						case 5:
							{
								announcementMainPanel._currentFilter = (NoticeCategoryFilter)(1);
								((AnnouncementMainPanel)(announcementMainPanel)).UpdateTabState();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0148:
							num2 = 5;
							continue;
							IL_00d8:
							num2 = 0;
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
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <ShowPictureNoticeListAsync>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public List<string> picUrls;

			public AnnouncementMainPanel <>4__this;

			public string fallbackContent;

			public int renderVersion;

			private List<(string url, Image image)>.Enumerator <>7__wrap1;

			private string <picUrl>5__3;

			private Image <targetImage>5__4;

			private UnityWebRequest <request>5__5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				AnnouncementMainPanel announcementMainPanel = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_026c;
					}
					int num2 = 2;
					GameObject gameObject = default;
					Image image = default;
					string current = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (picUrls != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_004d;
						case 0:
							((AnnouncementMainPanel)(announcementMainPanel)).ShowNoticeTextDetail((string)(fallbackContent));
							goto end_IL_0034;
						case 3:
							if (picUrls.Count != 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_004d;
						case 1:
							{
								List<(string, Image)> list = new List<(string, Image)>(picUrls.Count);
								List<string>.Enumerator enumerator = picUrls.GetEnumerator();
								try
								{
									while (true)
									{
										IL_011b:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											case 3:
												gameObject = ((AnnouncementMainPanel)(announcementMainPanel)).CreatePictureItem();
												if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
												{
													num2 = 0;
													continue;
												}
												break;
											case 0:
												image = AnnouncementMainPanel.FindDetailImage((GameObject)(gameObject));
												if ((UnityEngine.Object)(image) != (UnityEngine.Object)(null))
												{
													num2 = 2;
													continue;
												}
												break;
											default:
												current = enumerator.Current;
												if (!string.IsNullOrWhiteSpace(current))
												{
													num2 = 3;
													continue;
												}
												break;
											case 2:
												((Image)(image)).sprite = (Sprite)(null);
												((Behaviour)(image)).enabled = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
												list.Add((current, image));
												break;
											case 1:
												if (enumerator.MoveNext())
												{
													num2 = 4;
													continue;
												}
												goto end_IL_00ce;
											}
											goto IL_011b;
											continue;
											end_IL_00ce:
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
												goto IL_01fc;
											}
											break;
										case 1:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_01fc:
										num2 = 1;
									}
								}
								num2 = 1;
								while (true)
								{
									switch (num2)
									{
									default:
										num2 = ((list.Count == 0) ? 0 : 2);
										continue;
									case 0:
										((AnnouncementMainPanel)(announcementMainPanel)).ShowNoticeTextDetail((string)(fallbackContent));
										goto end_IL_020d;
									case 2:
										<>7__wrap1 = list.GetEnumerator();
										break;
									}
									goto end_IL_0036;
									continue;
									end_IL_020d:
									break;
								}
								goto end_IL_0034;
							}
							IL_004d:
							num2 = 0;
							continue;
							end_IL_0036:
							break;
						}
						goto IL_026c;
						continue;
						end_IL_0034:
						break;
					}
					goto end_IL_002b;
					IL_026c:
					try
					{
						if (num == 0)
						{
							goto IL_036f;
						}
						goto IL_0727;
						IL_0727:
						num2 = 1;
						goto IL_06ed;
						IL_06ed:
						switch (num2)
						{
						case 1:
							goto IL_0715;
						}
						<request>5__5 = null;
						<picUrl>5__3 = null;
						<targetImage>5__4 = null;
						goto IL_0727;
						IL_0715:
						Sprite value = default;
						if (<>7__wrap1.MoveNext())
						{
							num2 = 3;
							while (true)
							{
								switch (num2)
								{
								case 1:
									break;
								case 0:
									goto IL_02be;
								case 2:
									goto IL_02f4;
								case 4:
									goto IL_0317;
								default:
									(<picUrl>5__3, <targetImage>5__4) = <>7__wrap1.Current;
									if (renderVersion == announcementMainPanel._noticeDetailVersion)
									{
										num2 = 2;
										continue;
									}
									goto end_IL_002b;
								}
								break;
								IL_0317:
								if ((UnityEngine.Object)(value) != (UnityEngine.Object)(null))
								{
									num2 = 0;
									continue;
								}
								goto IL_030b;
								IL_030b:
								num2 = 1;
								continue;
								IL_02f4:
								if (announcementMainPanel._noticeSpriteCache.TryGetValue(<picUrl>5__3, out value))
								{
									num2 = 4;
									continue;
								}
								goto IL_030b;
							}
							<request>5__5 = UnityWebRequestTexture.GetTexture((string)(<picUrl>5__3));
							goto IL_036f;
						}
						goto end_IL_026c;
						IL_036f:
						try
						{
							switch (0)
							{
							default:
								{
									try
									{
										num2 = ((num != 0) ? 3 : 0);
										ETTask eTTask = default;
										while (true)
										{
											switch (num2)
											{
											case 0:
												eTTask = (ETTask)<>u__1;
												<>u__1 = null;
												num = (<>1__state = -1);
												goto IL_040c;
											default:
												eTTask = ((AsyncOperation)(((UnityWebRequest)(<request>5__5)).SendWebRequest())).GetAwaiter();
												if (!((ETTask)(eTTask)).IsCompleted)
												{
													num2 = 2;
													continue;
												}
												goto IL_040c;
											case 2:
												num = (<>1__state = 0);
												<>u__1 = eTTask;
												((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
												return;
											case 1:
												{
													((ETTask)(eTTask)).GetResult();
													break;
												}
												IL_040c:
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
										default:
										{
											Exception arg = ex;
											UnityEngine.Debug.LogWarning(($"[AnnouncementMainPanel] Failed to download notice picture: {<picUrl>5__3}, exception: {arg}"));
											break;
										}
										}
										break;
									}
									num2 = 0;
									Texture2D texture2D = default;
									Sprite sprite = default;
									while (true)
									{
										switch (num2)
										{
										case 3:
											((UnityEngine.Texture)(texture2D)).wrapMode = (TextureWrapMode)(1);
											sprite = Sprite.Create((Texture2D)(texture2D), (new Rect(1913848805, 1913848805, ((UnityEngine.Texture)(texture2D)).width, ((UnityEngine.Texture)(texture2D)).height)), (new Vector2(1671585825, 1671585825)));
											((UnityEngine.Object)(sprite)).name = (string)($"NoticeSprite_{announcementMainPanel._noticeSpriteCache.Count}");
											announcementMainPanel._noticeSpriteCache[<picUrl>5__3] = sprite;
											if (renderVersion == announcementMainPanel._noticeDetailVersion)
											{
												num2 = 1;
												continue;
											}
											goto end_IL_002b;
										default:
											if (renderVersion == announcementMainPanel._noticeDetailVersion)
											{
												num2 = 5;
												continue;
											}
											goto end_IL_002b;
										case 4:
											texture2D = DownloadHandlerTexture.GetContent((UnityWebRequest)(<request>5__5));
											if (!(UnityEngine.Object)(texture2D) == (UnityEngine.Object)(null))
											{
												num2 = 3;
												continue;
											}
											goto end_IL_0378;
										case 5:
											num2 = ((((UnityWebRequest)(<request>5__5)).result == (UnityWebRequest.Result)(1)) ? 4 : 2);
											continue;
										case 2:
											UnityEngine.Debug.LogWarning(("[AnnouncementMainPanel] Failed to download notice picture: " + <picUrl>5__3 + ", error: " + ((UnityWebRequest)(<request>5__5)).error));
											goto end_IL_0378;
										case 1:
											AnnouncementMainPanel.ApplyNoticeSprite((Image)(<targetImage>5__4), (Sprite)(sprite));
											break;
										}
										break;
									}
									goto IL_0730;
								}
								end_IL_0378:
								break;
							}
						}
						finally
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 2;
										continue;
									}
									break;
								case 0:
									((IDisposable)<request>5__5).Dispose();
									break;
								case 2:
									if (<request>5__5 != null)
									{
										num2 = 0;
										continue;
									}
									break;
								}
								break;
							}
						}
						goto IL_0727;
						IL_0730:
						num2 = 0;
						goto IL_06ed;
						IL_02be:
						AnnouncementMainPanel.ApplyNoticeSprite((Image)(<targetImage>5__4), (Sprite)(value));
						goto IL_0727;
						end_IL_026c:;
					}
					finally
					{
						num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_077f;
								}
								break;
							case 0:
								((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_077f:
							num2 = 0;
						}
					}
					switch (0)
					{
					default:
						<>7__wrap1 = default;
						break;
					}
					end_IL_002b:;
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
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

		private const int ActivityNoticeType = 1;

		private const int GameNoticeType = 2;

		private NoticeSDKModule _noticeModule;

		private YIUILoopScroll<NoticeData, AnnouncementListItem> _noticeItemScroll;

		private readonly List<NoticeData> _activityNoticeData = new List<NoticeData>();

		private readonly List<NoticeData> _gameNoticeData = new List<NoticeData>();

		private readonly List<NoticeData> _filteredNoticeData = new List<NoticeData>();

		private NoticeCategoryFilter _currentFilter = (NoticeCategoryFilter)(1);

		private int _selectedIndex = -1;

		private readonly Dictionary<string, Sprite> _noticeSpriteCache = new Dictionary<string, Sprite>(StringComparer.OrdinalIgnoreCase);

		private int _noticeDetailVersion;

		private GameObject _pictureItemTemplate;

		private readonly List<GameObject> _pictureItemInstances = new List<GameObject>();

		private Transform _scrollContent;

		protected override void Initialize()
		{
			((AnnouncementMainPanel)(this)).InitNoticeItemScroll();
			((AnnouncementMainPanel)(this)).InitPictureItemTemplate();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent<Evt_LoadNoticeFinish>((System.Action)(new System.Action(OnLoadNoticeData)), (((byte)(0))) != 0);
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
			AnnouncementRedPointHelper.RefreshRedPoint();
		}

		protected override void OnDestroy()
		{
			((AnnouncementMainPanel)(this)).DisposeNoticeSpriteCache();
			((AnnouncementMainPanel)(this)).DestroyPictureItemInstances();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent<Evt_LoadNoticeFinish>((System.Action)(new System.Action(OnLoadNoticeData)));
			((UIBase)(this)).OnDestroy();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__20))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).EnterSystem((ESystemType)(13));
		}

		protected override void OnCloseTweenStart()
		{
			((BasePanel)(this)).OnCloseTweenStart();
			((SystemBGMDomainManager)(StandardSingleton<SystemBGMDomainManager>.Instance)).LeaveSystem((ESystemType)(13));
		}

		protected override void OnEventActivityNoticeItemClickAction()
		{
			((AnnouncementMainPanel)(this)).SetNoticeCategory((AnnouncementMainPanel.NoticeCategoryFilter)(1), (((byte)(0))) != 0);
		}

		protected override void OnEventGameNoticeItemClickAction()
		{
			((AnnouncementMainPanel)(this)).SetNoticeCategory((AnnouncementMainPanel.NoticeCategoryFilter)(2), (((byte)(0))) != 0);
		}

		private void OnLoadNoticeData()
		{
			((AnnouncementMainPanel)(this)).RefreshNoticeData();
		}

		private void InitNoticeItemScroll()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((AnnouncementMainPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					_noticeItemScroll = new YIUILoopScroll<NoticeData, AnnouncementListItem>(((AnnouncementMainPanelBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, NoticeItemRenderer);
					((YIUILoopScroll<NoticeData, AnnouncementListItem>)(_noticeItemScroll)).SetOnClickInfo((string)("u_EventNoticeMainListItemClick"), (YIUILoopScroll<NoticeData, AnnouncementListItem>.OnClickItemEvent)(new YIUILoopScroll<NoticeData, AnnouncementListItem>.OnClickItemEvent(NoticeItemClick)));
					((YIUILoopScroll<NoticeData, AnnouncementListItem>)(_noticeItemScroll)).ChangeMaxClickCount((1), (((byte)(1))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void RefreshNoticeData()
		{
			NoticeSDKModule noticeSDKModule = default;
			List<NoticeData> list = default;
			NoticeData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					noticeSDKModule = ((AnnouncementMainPanel)(this)).EnsureNoticeModule();
					_activityNoticeData.Clear();
					_gameNoticeData.Clear();
					if (noticeSDKModule != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					if (list.Count > 0)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					list = ((NoticeSDKModule)(noticeSDKModule)).GetPostLoginNotices();
					if (list != null)
					{
						num = 3;
						continue;
					}
					break;
				case 0:
				{
					List<NoticeData>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00ce:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 5:
									_activityNoticeData.Add(current);
									break;
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_00ad;
									}
									num = 0;
									continue;
								case 3:
									_gameNoticeData.Add(current);
									break;
								case 4:
									if (((NoticeData)(current)).NoticeType == 2)
									{
										num = 3;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									num = ((((NoticeData)(current)).NoticeType == (1)) ? 5 : 4);
									continue;
								}
								goto IL_00ce;
								continue;
								end_IL_00ad:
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
			}
			num = 3;
						goto __obf_state_1089_2;
			__obf_state_1089_4:
				if (_activityNoticeData.Count == 0)
				{
					goto __obf_state_1089_1;
				}
				goto IL_0216;
			__obf_state_1089_1:
				if (_gameNoticeData.Count > 0)
				{
					goto __obf_state_1089_0;
				}
				goto IL_0216;
			__obf_state_1089_0:
				((AnnouncementMainPanel)(this)).SetNoticeCategory((AnnouncementMainPanel.NoticeCategoryFilter)(2), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				return;
			__obf_state_1089_default:
				if (_currentFilter == (NoticeCategoryFilter)(1))
				{
					goto __obf_state_1089_4;
				}
				goto IL_0216;
			__obf_state_1089_2:
				{
					((AnnouncementMainPanel)(this)).ApplyFilter((AnnouncementMainPanel.NoticeCategoryFilter)((int)_currentFilter));
					return;
				}
			IL_0216:
				goto __obf_state_1089_2;


		}

		private void SetNoticeCategory(NoticeCategoryFilter filter, bool force = false)
		{
			int num;
			if (!force)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_006c;
			IL_0076:
			if (_currentFilter == filter)
			{
				return;
			}
			goto IL_006c;
			IL_0008:
			switch (num)
			{
			case 1:
				break;
			default:
				goto IL_0076;
			case 2:
				_currentFilter = filter;
				((AnnouncementMainPanel)(this)).UpdateTabState();
				((AnnouncementMainPanel)(this)).ApplyFilter((AnnouncementMainPanel.NoticeCategoryFilter)((int)filter));
				return;
			}
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Xor((-440005752), (-439997305))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
			goto IL_001c;
			IL_001c:
			num = 2;
			goto IL_0008;
			IL_006c:
			if (!force)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_001c;
		}

		private void UpdateTabState()
		{
			int num = 4;
			bool flag = default;
			TextMeshProUGUI textMeshProUGUI2 = default;
			UIStateBinder uIStateBinder6 = default;
			UIStateBinder uIStateBinder2 = default;
			TextMeshProUGUI textMeshProUGUI4 = default;
			object obj = default;
			UIStateBinder uIStateBinder8 = default;
			int num5 = default;
			UIStateBinder uIStateBinder4 = default;
			int num3 = default;
			while (true)
			{
				UIStateBinder uIStateBinder;
				int num2;
				UIStateBinder uIStateBinder7;
				int num4;
				TextMeshProUGUI textMeshProUGUI;
				string text;
				switch (num)
				{
				case 15:
				{
					TextMeshProUGUI textMeshProUGUI3 = ((AnnouncementMainPanelBase)(this)).u_ComTxt_TipsTextMeshProUGUI;
					if (!flag)
					{
						textMeshProUGUI2 = textMeshProUGUI3;
						num = 16;
					}
					else
					{
						textMeshProUGUI2 = textMeshProUGUI3;
						num = 18;
					}
					break;
				}
				case 7:
					((Selectable)(((AnnouncementMainPanelBase)(this)).u_ComGameAncButton)).interactable = ((flag ? ((byte)1) : ((byte)0))) != 0;
					goto IL_0196;
				case 14:
				{
					UIStateBinder uIStateBinder5 = ((AnnouncementMainPanelBase)(this)).u_ComSelectstateswitch;
					if (!flag)
					{
						uIStateBinder6 = uIStateBinder5;
						num = 8;
					}
					else
					{
						uIStateBinder6 = uIStateBinder5;
						num = 0;
					}
					break;
				}
				case 6:
					uIStateBinder = uIStateBinder2;
					num2 = 1;
					goto IL_02d4;
				case 1:
					((Selectable)(((AnnouncementMainPanelBase)(this)).u_ComActivityAncButton)).interactable = ((((flag ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
					goto IL_0073;
				case 10:
					if ((UnityEngine.Object)(((AnnouncementMainPanelBase)(this)).u_ComGameAncButton) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_0196;
				case 8:
					uIStateBinder7 = uIStateBinder6;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02ac;
				case 17:
					uIStateBinder = uIStateBinder2;
					num2 = 0;
					goto IL_02d4;
				case 18:
					textMeshProUGUI = textMeshProUGUI2;
					text = "暂时还没有游戏公告";
					goto IL_02fd;
				case 5:
					((TMP_Text)(textMeshProUGUI4)).text = (string)(obj);
					return;
				case 13:
					((UIStateBinder)(uIStateBinder8)).ApplyState((num5));
					goto IL_027e;
				case 3:
					if ((UnityEngine.Object)(((AnnouncementMainPanelBase)(this)).u_ComSelectstateswitch) != (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					goto IL_027e;
				case 0:
					uIStateBinder7 = uIStateBinder6;
					num4 = 1;
					goto IL_02ac;
				case 16:
					textMeshProUGUI = textMeshProUGUI2;
					text = "暂时还没有新手备忘录";
					goto IL_02fd;
				case 12:
					((UIStateBinder)(uIStateBinder4)).ApplyState((num3));
					goto IL_0160;
				case 2:
					if ((UnityEngine.Object)(((AnnouncementMainPanelBase)(this)).u_ComTxt_TipsTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 15;
						break;
					}
					return;
				case 11:
				{
					UIStateBinder uIStateBinder3 = ((AnnouncementMainPanelBase)(this)).u_ComSelectstateswitch_1;
					if (!flag)
					{
						uIStateBinder2 = uIStateBinder3;
						num = 6;
					}
					else
					{
						uIStateBinder2 = uIStateBinder3;
						num = 17;
					}
					break;
				}
				case 9:
					if ((UnityEngine.Object)(((AnnouncementMainPanelBase)(this)).u_ComSelectstateswitch_1) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0160;
				default:
					{
						flag = _currentFilter == (NoticeCategoryFilter)(1);
						if ((UnityEngine.Object)(((AnnouncementMainPanelBase)(this)).u_ComActivityAncButton) != (UnityEngine.Object)(null))
						{
							num = 1;
							break;
						}
						goto IL_0073;
					}
					IL_0073:
					num = 10;
					break;
					IL_02d4:
					num3 = num2;
					uIStateBinder4 = uIStateBinder;
					num = 12;
					break;
					IL_0196:
					num = 3;
					break;
					IL_0160:
					num = 2;
					break;
					IL_027e:
					num = 9;
					break;
					IL_02fd:
					obj = text;
					textMeshProUGUI4 = textMeshProUGUI;
					num = 5;
					break;
					IL_02ac:
					num5 = num4;
					uIStateBinder8 = uIStateBinder7;
					num = 13;
					break;
				}
			}
		}

		private void ApplyFilter(NoticeCategoryFilter filter)
		{
			int num = 9;
			List<NoticeData> list = default;
			List<NoticeData> list3 = default;
			while (true)
			{
				List<NoticeData> list2;
				switch (num)
				{
				case 7:
					_selectedIndex = Mathf.Clamp((_selectedIndex), (ExprUtility.Multiply((-1691519837), (0))), (_filteredNoticeData.Count - (1)));
					if (_noticeItemScroll != null)
					{
						num = 5;
						continue;
					}
					return;
				case 1:
					((YIUILoopScroll<NoticeData, AnnouncementListItem>)(_noticeItemScroll)).SetDataRefresh((IList<NoticeData>)(_filteredNoticeData));
					goto IL_01e2;
				case 6:
					list2 = _gameNoticeData;
					break;
				case 8:
					_selectedIndex = -1;
					((AnnouncementMainPanel)(this)).ShowNoticeDetail((NoticeData)(null));
					return;
				case 0:
					list = list3;
					_filteredNoticeData.Clear();
					if (list != null)
					{
						num = 4;
						continue;
					}
					goto IL_0115;
				case 4:
					if (list.Count > 0)
					{
						num = 10;
						continue;
					}
					goto IL_0115;
				case 5:
					((YIUILoopScroll<NoticeData, AnnouncementListItem>)(_noticeItemScroll)).OnClickItem((_selectedIndex));
					((YIUILoopScroll<NoticeData, AnnouncementListItem>)(_noticeItemScroll)).ScrollToCellImmediately((_selectedIndex));
					return;
				default:
					if (filter == (NoticeCategoryFilter)(1))
					{
						list2 = _activityNoticeData;
						break;
					}
					num = 6;
					continue;
				case 3:
					if (_noticeItemScroll != null)
					{
						num = 1;
						continue;
					}
					goto IL_01e2;
				case 2:
					((AnnouncementMainPanel)(this)).UpdateEmptyState((((_filteredNoticeData.Count > 0) ? ((byte)1) : ((byte)0))) != 0);
					num = ((_filteredNoticeData.Count != 0) ? 7 : 8);
					continue;
				case 10:
					{
						_filteredNoticeData.AddRange(list);
						goto IL_0115;
					}
					IL_0115:
					num = 3;
					continue;
					IL_01e2:
					num = 2;
					continue;
				}
				list3 = list2;
				num = 0;
			}
		}

		private void NoticeItemRenderer(int index, NoticeData data, AnnouncementListItem item, bool select)
		{
			if (item != null)
			{
				switch (0)
				{
				}
				((AnnouncementListItem)(item)).UpdateItem((NoticeData)(data), ((select ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		private void NoticeItemClick(int index, NoticeData data, AnnouncementListItem item, bool select)
		{
			int num;
			if (item != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002e;
			IL_002e:
			if (!select || data == null)
			{
				return;
			}
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				_selectedIndex = index;
				((AnnouncementMainPanel)(this)).ShowNoticeDetail((NoticeData)(data));
				return;
			}
			((AnnouncementListItem)(item)).UpdateSelectState(((select ? ((byte)1) : ((byte)0))) != 0);
			goto IL_002e;
		}

		private void ShowNoticeDetail(NoticeData data)
		{
			int num;
			if (data != null)
			{
				num = 14;
				goto IL_000c;
			}
			object obj = null;
			goto IL_01b2;
			IL_000c:
			int num2 = default;
			List<string> list = default;
			string text2 = default;
			string text = default;
			object obj5 = default;
			object obj10 = default;
			object obj7 = default;
			object obj6 = default;
			object obj4 = default;
			while (true)
			{
				object obj8;
				object obj9;
				object obj3;
				object obj2;
				switch (num)
				{
				case 1:
					obj8 = ((NoticeData)(data)).Content;
					goto IL_01dc;
				case 13:
					num2 = (_noticeDetailVersion += ExprUtility.Xor((-2097817526), (-2097817525)));
					if (list != null)
					{
						num = 2;
						continue;
					}
					goto IL_00e7;
				case 0:
					obj9 = string.Empty;
					goto IL_01ce;
				case 11:
					obj3 = string.Empty;
					goto IL_01f8;
				case 2:
					if (list.Count == 0)
					{
						goto IL_00e7;
					}
					num = 8;
					continue;
				case 10:
					((TMP_Text)(((AnnouncementMainPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI)).text = (string)(text2);
					goto IL_0124;
				case 3:
					text = (string)obj5;
					if (data == null)
					{
						obj2 = null;
						goto IL_0206;
					}
					num = 9;
					continue;
				case 5:
					obj9 = obj10;
					if (obj9 == null)
					{
						obj7 = obj9;
						num = 0;
						continue;
					}
					goto IL_01ce;
				case 12:
					((AnnouncementMainPanel)(this)).ShowNoticeTextDetail((string)(text));
					return;
				case 4:
					text2 = (string)obj7;
					if (data == null)
					{
						obj8 = null;
						goto IL_01dc;
					}
					num = 1;
					continue;
				case 6:
					list = (List<string>)obj6;
					if ((UnityEngine.Object)(((AnnouncementMainPanelBase)(this)).u_ComTxt_TitleTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 10;
						continue;
					}
					goto IL_0124;
				case 7:
					obj3 = obj4;
					if (obj3 == null)
					{
						obj5 = obj3;
						num = 11;
						continue;
					}
					goto IL_01f8;
				case 9:
					obj2 = ((NoticeData)(data)).NoticePicUrls;
					goto IL_0206;
				case 8:
					{
						((AnnouncementMainPanel)(this)).ShowPictureLayout();
						((ETTask)(((AnnouncementMainPanel)(this)).ShowPictureNoticeListAsync((List<string>)(list), (num2), (string)(text)))).Coroutine();
						return;
					}
					IL_01f8:
					obj5 = obj3;
					num = 3;
					continue;
					IL_01ce:
					obj7 = obj9;
					num = 4;
					continue;
					IL_01dc:
					obj4 = obj8;
					num = 7;
					continue;
					IL_0206:
					obj6 = obj2;
					num = 6;
					continue;
					IL_00e7:
					num = 12;
					continue;
					IL_0124:
					num = 13;
					continue;
				}
				break;
			}
			obj = ((NoticeData)(data)).Title;
			goto IL_01b2;
			IL_01b2:
			obj10 = obj;
			num = 5;
			goto IL_000c;
		}

		private void UpdateEmptyState(bool hasNotice)
		{
						goto __obf_state_1090_default;
			__obf_state_1090_2:
				if ((UnityEngine.Object)(((AnnouncementMainPanelBase)(this)).u_ComPanel_EmptyRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1090_1;
				}
				return;
			__obf_state_1090_default:
				if ((UnityEngine.Object)(((AnnouncementMainPanelBase)(this)).u_ComPanel_AnnouncementRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1090_0;
				}
				goto IL_003b;
			__obf_state_1090_0:
				((GameObject)(((UnityEngine.Component)(((AnnouncementMainPanelBase)(this)).u_ComPanel_AnnouncementRectTransform)).gameObject)).Active(((hasNotice ? ((byte)1) : ((byte)0))) != 0);
				goto IL_003b;
			__obf_state_1090_1:
				{
					((GameObject)(((UnityEngine.Component)(((AnnouncementMainPanelBase)(this)).u_ComPanel_EmptyRectTransform)).gameObject)).Active(((((hasNotice ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_003b:
				goto __obf_state_1090_2;


		}

		private NoticeSDKModule EnsureNoticeModule()
		{
						goto __obf_state_1091_default;
			__obf_state_1091_2:
				_noticeModule = ((SDKManager)(SDKManager.Instance)).GetModule<NoticeSDKModule>();
				goto IL_0048;
			__obf_state_1091_default:
				if (_noticeModule == null)
				{
					goto __obf_state_1091_2;
				}
				goto IL_0048;
			__obf_state_1091_1:
				{
					return _noticeModule;
				}
			IL_0048:
				goto __obf_state_1091_1;


		}

		private void ShowNoticeTextDetail(string content)
		{
			int num = 3;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 2:
					((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
					goto IL_0022;
				case 1:
					textMeshProUGUI2 = textMeshProUGUI;
					text = string.Empty;
					goto IL_00a9;
				case 4:
					textMeshProUGUI2 = ((AnnouncementMainPanelBase)(this)).u_ComTxt_InfoTextMeshProUGUI;
					text = content;
					if (text == null)
					{
						obj = text;
						textMeshProUGUI = textMeshProUGUI2;
						num = 1;
						break;
					}
					goto IL_00a9;
				default:
					((AnnouncementMainPanel)(this)).ToggleNoticeDetailContainers((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if ((UnityEngine.Object)(((AnnouncementMainPanelBase)(this)).u_ComTxt_InfoTextMeshProUGUI) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0022;
				case 0:
					{
						((AnnouncementMainPanel)(this)).ClearPictureContent();
						return;
					}
					IL_0022:
					num = 0;
					break;
					IL_00a9:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 2;
					break;
				}
			}
		}

		private void ShowPictureLayout()
		{
			((AnnouncementMainPanel)(this)).ToggleNoticeDetailContainers((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((AnnouncementMainPanel)(this)).ClearPictureContent();
		}

		private void ToggleNoticeDetailContainers(bool showTextMode)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameObject)(((UnityEngine.Component)(((AnnouncementMainPanelBase)(this)).u_ComAnnouncemenTxtViewRectTransform)).gameObject)).Active(((showTextMode ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				if ((UnityEngine.Object)(((AnnouncementMainPanelBase)(this)).u_ComAnnouncemenTxtViewRectTransform) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void InitPictureItemTemplate()
		{
						goto __obf_state_1092_default;
			__obf_state_1092_0:
				_scrollContent = ((ScrollRect)(((AnnouncementMainPanelBase)(this)).u_ComTxtListScrollRect)).content;
				return;
			__obf_state_1092_2:
				if ((UnityEngine.Object)(((ScrollRect)(((AnnouncementMainPanelBase)(this)).u_ComTxtListScrollRect)).content) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1092_0;
				}
				return;
			__obf_state_1092_3:
				_pictureItemTemplate = ((UnityEngine.Component)(((AnnouncementMainPanelBase)(this)).u_ComAnnouncementPictureViewRectTransform)).gameObject;
				((GameObject)(_pictureItemTemplate)).SetActive((((byte)(0))) != 0);
				if ((UnityEngine.Object)(((AnnouncementMainPanelBase)(this)).u_ComTxtListScrollRect) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1092_2;
				}
				return;
			__obf_state_1092_default:
				if ((UnityEngine.Object)(((AnnouncementMainPanelBase)(this)).u_ComAnnouncementPictureViewRectTransform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_1092_3;


		}

		private void ClearPictureContent()
		{
			switch (0)
			{
			}
			List<GameObject>.Enumerator enumerator = _pictureItemInstances.GetEnumerator();
			try
			{
				GameObject current = default;
				while (true)
				{
					IL_0084:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_002e;
							}
							num = 2;
							continue;
						default:
							current = enumerator.Current;
							if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
							{
								num = 1;
								continue;
							}
							break;
						case 1:
							UnityEngine.Object.Destroy((UnityEngine.Object)(current));
							break;
						}
						goto IL_0084;
						continue;
						end_IL_002e:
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
			_pictureItemInstances.Clear();
		}

		private void DestroyPictureItemInstances()
		{
			switch (0)
			{
			}
			List<GameObject>.Enumerator enumerator = _pictureItemInstances.GetEnumerator();
			try
			{
				GameObject current = default;
				while (true)
				{
					IL_006c:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								goto end_IL_002e;
							}
							num = 1;
							continue;
						case 2:
							UnityEngine.Object.Destroy((UnityEngine.Object)(current));
							break;
						default:
							current = enumerator.Current;
							if ((UnityEngine.Object)(current) != (UnityEngine.Object)(null))
							{
								num = 2;
								continue;
							}
							break;
						}
						goto IL_006c;
						continue;
						end_IL_002e:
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
			_pictureItemInstances.Clear();
		}

		private GameObject CreatePictureItem()
		{
						goto __obf_state_1093_default;
			__obf_state_1093_1:
				if ((UnityEngine.Object)(_scrollContent) == (UnityEngine.Object)(null))
				{
					goto IL_005c;
				}
				goto __obf_state_1093_2;
			__obf_state_1093_default:
				if (!(UnityEngine.Object)(_pictureItemTemplate) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1093_1;
				}
				goto IL_005c;
			__obf_state_1093_2:
				{
					GameObject gameObject = UnityEngine.Object.Instantiate((GameObject)(_pictureItemTemplate), (Transform)(_scrollContent));
					((GameObject)(gameObject)).SetActive((((byte)(1))) != 0);
					_pictureItemInstances.Add(gameObject);
					return gameObject;
				}
			IL_005c:
				return null;


		}

		private static Image FindDetailImage(GameObject pictureItem)
		{
			Image[] array = default;
			int num2 = default;
			Transform transform2 = default;
			Transform transform = default;
						goto __obf_state_1094_default;
			__obf_state_1094_3:
				array = ((GameObject)(pictureItem)).GetComponentsInChildren<Image>((((byte)(1))) != 0);
				num2 = 0;
				goto IL_00d5;
			__obf_state_1094_default:
				if (!(UnityEngine.Object)(pictureItem) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1094_1;
				}
				return null;
			__obf_state_1094_1:
				transform2 = ((GameObject)(pictureItem)).transform;
				if (((Transform)(transform2)).childCount > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1094_5;
				}
				goto IL_00c9;
			__obf_state_1094_5:
				transform = ((Transform)(transform2)).GetChild((0));
				if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1094_0;
				}
				goto IL_00c9;
			__obf_state_1094_0:
				if (((Transform)(transform)).childCount > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_1094_8;
				}
				goto IL_00c9;
			__obf_state_1094_7:
				num2 += 1;
				goto IL_00d5;
			__obf_state_1094_6:
				if (num2 < array.Length)
				{
					goto __obf_state_1094_2;
				}
				return null;
			__obf_state_1094_2:
				{
					Image image2 = array[num2];
					if (!(UnityEngine.Object)(((UnityEngine.Component)(image2)).gameObject) != (UnityEngine.Object)(pictureItem))
					{
						goto __obf_state_1094_7;
					}
					return image2;
				}
			__obf_state_1094_8:
				{
					Image image = ((UnityEngine.Component)(((Transform)(transform)).GetChild((0)))).GetComponent<Image>();
					if ((UnityEngine.Object)(image) != (UnityEngine.Object)(null))
					{
						return image;
					}
					goto IL_00c9;
				}
			IL_00d5:
				goto __obf_state_1094_6;
			IL_00c9:
				goto __obf_state_1094_3;


		}

		private static void ApplyNoticeSprite(Image targetImage, Sprite sprite)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(targetImage) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((Image)(targetImage)).sprite = (Sprite)(sprite);
					((Behaviour)(targetImage)).enabled = (((UnityEngine.Object)(sprite) != (UnityEngine.Object)(null) ? ((byte)1) : ((byte)0))) != 0;
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<ShowPictureNoticeListAsync>d__45))]
		private unsafe ETTask ShowPictureNoticeListAsync(List<string> picUrls, int renderVersion, string fallbackContent)
		{
			<ShowPictureNoticeListAsync>d__45 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.picUrls = picUrls;
			obj.renderVersion = renderVersion;
			obj.fallbackContent = fallbackContent;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void DisposeNoticeSpriteCache()
		{
			switch (0)
			{
			}
			Dictionary<string, Sprite>.ValueCollection.Enumerator enumerator = _noticeSpriteCache.Values.GetEnumerator();
			try
			{
				Texture2D texture2D = default;
				Sprite current = default;
				while (true)
				{
					IL_00cd:
					int num = 3;
					while (true)
					{
						switch (num)
						{
						case 1:
							texture2D = ((Sprite)(current)).texture;
							if ((UnityEngine.Object)(texture2D) != (UnityEngine.Object)(null))
							{
								num = 2;
								continue;
							}
							goto IL_0073;
						case 2:
							UnityEngine.Object.Destroy((UnityEngine.Object)(texture2D));
							goto IL_0073;
						case 3:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0033;
							}
							num = 4;
							continue;
						default:
							current = enumerator.Current;
							if (!(UnityEngine.Object)(current) == (UnityEngine.Object)(null))
							{
								num = 1;
								continue;
							}
							break;
						case 0:
							{
								UnityEngine.Object.Destroy((UnityEngine.Object)(current));
								break;
							}
							IL_0073:
							num = 0;
							continue;
						}
						goto IL_00cd;
						continue;
						end_IL_0033:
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
			_noticeSpriteCache.Clear();
			((AnnouncementMainPanel)(this)).ClearPictureContent();
		}
	}
}
