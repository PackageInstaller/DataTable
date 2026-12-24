namespace VGame.YIUI.Phone
{
	public sealed class FriendHeadIcon : FriendHeadIconBase
	{
		private PooledUIElementCollection<FriendHeadIconItem> friendHeadIconList;

		public void ShowHeadIcon(PhoneDirectory tbPhoneDirectory)
		{
			int num = 2;
			DirectoryType directoryType = default;
			GameObject gameObject3 = default;
			GameObject gameObject = default;
			int num3 = default;
			while (true)
			{
				GameObject gameObject2;
				int num4;
				switch (num)
				{
				default:
				{
					((GameObject)(((UnityEngine.Component)(((FriendHeadIconBase)(this)).u_ComHeadBgRectTransform)).gameObject)).SetActive((((((PhoneDirectory)(tbPhoneDirectory)).Type == (DirectoryType)ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					GameObject gameObject4 = ((UnityEngine.Component)(((FriendHeadIconBase)(this)).u_ComImageHeadIconGroupBgRectTransform)).gameObject;
					directoryType = ((PhoneDirectory)(tbPhoneDirectory)).Type;
					if (directoryType != (DirectoryType)(1))
					{
						gameObject3 = gameObject4;
						num = 0;
					}
					else
					{
						gameObject3 = gameObject4;
						num = 3;
					}
					break;
				}
				case 3:
					gameObject2 = gameObject3;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0213;
				case 0:
					gameObject2 = gameObject3;
					num4 = ((((directoryType == (DirectoryType)2) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0213;
				case 1:
					VGame.YIUI.TextureLoader.SetTextureSync((RawImage)(((FriendHeadIconBase)(this)).u_ComImgHeadRawImage), (string)(((PhoneDirectory)(tbPhoneDirectory)).Icon), (string)("FriendHeadIcon"), (((byte)(0))) != 0);
					return;
				case 6:
					((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<PhoneDirectory>)(((IEnumerable<PhoneDirectory>)(((IEnumerable<PhoneDirectory>)(((IEnumerable<int>)(((PhoneDirectory)(tbPhoneDirectory)).Parameter)).Select((Func<int, PhoneDirectory>)(new Func<int, PhoneDirectory>(GetPhoneDirectoryById))))).Take((ExprUtility.Add((2018297415), (-2018297411)))))).ToList()), (PooledUIElementCollection<FriendHeadIconItem>)(friendHeadIconList), (Action<PhoneDirectory, FriendHeadIconItem, int>)(new Action<PhoneDirectory, FriendHeadIconItem, int>(SetItemData)), (RectTransform)(((FriendHeadIconBase)(this)).u_ComImageHeadIconGroupBgRectTransform), (default)))).Coroutine();
					return;
				case 5:
					((GameObject)(gameObject)).SetActive((((num3 == 0) ? ((byte)1) : ((byte)0))) != 0);
					directoryType = ((PhoneDirectory)(tbPhoneDirectory)).Type;
					switch (directoryType)
					{
					case DirectoryType.TEAMGROUP:
						num = 4;
						break;
					case DirectoryType.INDIVIDUAL:
						num = 1;
						break;
					case DirectoryType.GROUP:
						num = 6;
						break;
					default:
						return;
					}
					break;
				case 4:
					{
						int num2 = ((PhoneDirectory)(tbPhoneDirectory)).ID;
						((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<PhoneDirectory>)(((FriendHeadIcon)(this)).BuildTeamGroupHeadIconList((PhoneDirectory)(tbPhoneDirectory), (num2))), (PooledUIElementCollection<FriendHeadIconItem>)(friendHeadIconList), (Action<PhoneDirectory, FriendHeadIconItem, int>)(new Action<PhoneDirectory, FriendHeadIconItem, int>(SetItemData)), (RectTransform)(((FriendHeadIconBase)(this)).u_ComImageHeadIconGroupBgRectTransform), (default)))).Coroutine();
						return;
					}
					IL_0213:
					num3 = num4;
					gameObject = gameObject2;
					num = 5;
					break;
				}
			}
		}

		private static void SetItemData(PhoneDirectory data, FriendHeadIconItem item, int idx)
		{
			((FriendHeadIconItem)(item)).SetData((PhoneDirectory)(data), (idx));
		}

		private PhoneDirectory GetPhoneDirectoryById(int dirId)
		{
			return ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((dirId));
		}

		private List<PhoneDirectory> BuildTeamGroupHeadIconList(PhoneDirectory tbPhoneDirectory, int directoryId)
		{
			int num = 6;
			YIUI_PhoneComponent yIUI_PhoneComponent = default;
			object obj = default;
			List<int> list = default;
			List<int> value = default;
			YIUIComponent yIUIComponent = default;
			List<PhoneDirectory> list2 = default;
			int current = default;
			PhoneDirectory phoneDirectory = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					yIUI_PhoneComponent = (YIUI_PhoneComponent)obj;
					list = null;
					if (yIUI_PhoneComponent != null)
					{
						num = 7;
						continue;
					}
					goto IL_0030;
				case 7:
					if (yIUI_PhoneComponent.RuntimeGroupStaticMembers.TryGetValue(directoryId, out value))
					{
						num = 4;
						continue;
					}
					goto IL_0030;
				case 1:
					obj2 = null;
					goto IL_00e1;
				case 0:
					obj2 = ((YIUIComponent)(yIUIComponent)).GetUIComponent<YIUI_PhoneComponent>();
					goto IL_00e1;
				case 4:
					list = value;
					goto IL_0039;
				default:
				{
					list2 = new List<PhoneDirectory>(4);
					YIUIComponent instance = YIUIComponent.Instance;
					if (instance == null)
					{
						yIUIComponent = instance;
						num = 1;
					}
					else
					{
						yIUIComponent = instance;
						num = 0;
					}
					continue;
				}
				case 3:
					list = YIUI_PhoneComponentSystem.BuildTeamGroupDefaultStaticList((PhoneDirectory)(tbPhoneDirectory));
					goto IL_0039;
				case 5:
					{
						List<int>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0176:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0103;
										}
										num = 2;
										continue;
									default:
										current = enumerator.Current;
										if (list2.Count < 4)
										{
											num = 0;
											continue;
										}
										goto end_IL_0103;
									case 3:
										list2.Add(phoneDirectory);
										break;
									case 0:
										phoneDirectory = ((FriendHeadIcon)(this)).GetPhoneDirectoryById((current));
										if (phoneDirectory != null)
										{
											num = 3;
											continue;
										}
										break;
									}
									goto IL_0176;
									continue;
									end_IL_0103:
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
					IL_0030:
					num = 3;
					continue;
					IL_0039:
					if (list != null)
					{
						num = 5;
						continue;
					}
					break;
					IL_00e1:
					obj = obj2;
					num = 2;
					continue;
				}
				break;
			}
			num = 5;
			List<int> value2 = default;
			List<int> list3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (yIUI_PhoneComponent.RuntimeGroupDynamicMembers.TryGetValue(directoryId, out value2))
					{
						num = 4;
						continue;
					}
					goto IL_0251;
				case 4:
					list3 = value2;
					break;
				case 0:
					if (((PhoneDirectory)(tbPhoneDirectory)).DynamicParameter != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					list3 = null;
					if (yIUI_PhoneComponent != null)
					{
						num = 2;
						continue;
					}
					goto IL_0251;
				default:
					if (list2.Count < 4)
					{
						num = 3;
						continue;
					}
					return list2;
				case 1:
					{
						list3 = new List<int>(((PhoneDirectory)(tbPhoneDirectory)).DynamicParameter.Count);
						List<SpeakerPosition>.Enumerator enumerator2 = ((PhoneDirectory)(tbPhoneDirectory)).DynamicParameter.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02cb:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator2.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_02a4;
									}
									SpeakerPosition current2 = enumerator2.Current;
									list3.Add((int)current2);
									goto IL_02cb;
									continue;
									end_IL_02a4:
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
					IL_0251:
					num = 0;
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
						IL_0373:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 3:
								phoneDirectory2 = ((FriendHeadIcon)(this)).GetPhoneDirectoryByCultivationPosition((directoryId), (current3));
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
									goto end_IL_034f;
								}
								num = 3;
								continue;
							case 2:
								list2.Add(phoneDirectory2);
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_034f;
							}
							goto IL_0373;
							continue;
							end_IL_034f:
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
			int num = 1;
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
				case 0:
					num2 = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetPhoneId((num3));
					if (num2 > 0)
					{
						num = 5;
						continue;
					}
					return null;
				case 2:
					yIUI_PhoneComponent = (YIUI_PhoneComponent)obj2;
					num = ((yIUI_PhoneComponent == null) ? 7 : 3);
					continue;
				case 6:
					obj = ((YIUIComponent)(yIUIComponent)).GetUIComponent<YIUI_PhoneComponent>();
					goto IL_0128;
				case 7:
				{
					int num4 = cfgPos - ExprUtility.Xor((-2097817526), (-2097817525));
					num3 = (int)((IStoryDataProvider)(StoryComponentSystem.GetStoryDataProvider())).GetCharacterIpIdByPosition((num4));
					goto IL_0030;
				}
				case 4:
					obj = null;
					goto IL_0128;
				case 3:
					num3 = ((YIUI_PhoneComponent)(yIUI_PhoneComponent)).GetTeamGroupMemberIpId((directoryId), (cfgPos));
					goto IL_0030;
				case 5:
					{
						return ((TbPhoneDirectory)(((Tables)(CfgManager.tables)).TbPhoneDirectory)).GetOrDefault((num2));
					}
					IL_0030:
					num = 0;
					continue;
					IL_0128:
					obj2 = obj;
					num = 2;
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
					num = 6;
				}
			}
		}

		protected override void Initialize()
		{
			friendHeadIconList = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(m_PanelMgr)).AsyncPoolMgr)).CreateCollection<FriendHeadIconItem>((UIBase)(this));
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
			int num = 0;
			PooledUIElementCollection<FriendHeadIconItem> pooledUIElementCollection = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((PooledUIElementCollection<FriendHeadIconItem>)(pooledUIElementCollection)).Dispose();
					goto case 3;
				case 3:
					num = 1;
					continue;
				case 1:
					friendHeadIconList = null;
					return;
				}
				PooledUIElementCollection<FriendHeadIconItem> pooledUIElementCollection2 = friendHeadIconList;
				if (pooledUIElementCollection2 == null)
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 3;
				}
				else
				{
					pooledUIElementCollection = pooledUIElementCollection2;
					num = 2;
				}
			}
		}
	}
}
