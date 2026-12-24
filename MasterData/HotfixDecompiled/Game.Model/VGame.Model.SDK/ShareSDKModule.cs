namespace VGame.Model.SDK
{
	public class ShareSDKModule : SDKModuleBase
	{
		public const int WeChatTextMaxBytes = 10240;

		public const int ThumbRecommendMaxBytes = 131072;

		[CompilerGenerated]
		private Action<MSDKBaseRet> m_OnShareResult;

		[CompilerGenerated]
		private Action<MSDKFriendRet> m_OnFriendListResult;

		public override string ModuleName => "Share";

		public event Action<MSDKBaseRet> OnShareResult
		{
			[CompilerGenerated]
			add
			{
				int num = 1;
				Action<MSDKBaseRet> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_OnShareResult;
						break;
					case 0:
					{
						Action<MSDKBaseRet> action = action2;
						Action<MSDKBaseRet> value2 = (Action<MSDKBaseRet>)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_OnShareResult, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 0;
				Action<MSDKBaseRet> action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						Action<MSDKBaseRet> action2 = action;
						Action<MSDKBaseRet> value2 = (Action<MSDKBaseRet>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange(ref this.m_OnShareResult, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_OnShareResult;
						break;
					}
					num = 1;
				}
			}
		}

		public event Action<MSDKFriendRet> OnFriendListResult
		{
			[CompilerGenerated]
			add
			{
				int num = 1;
				Action<MSDKFriendRet> action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						Action<MSDKFriendRet> action2 = action;
						Action<MSDKFriendRet> value2 = (Action<MSDKFriendRet>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange(ref this.m_OnFriendListResult, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_OnFriendListResult;
						break;
					}
					num = 0;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 0;
				Action<MSDKFriendRet> action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						Action<MSDKFriendRet> action2 = action;
						Action<MSDKFriendRet> value2 = (Action<MSDKFriendRet>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange(ref this.m_OnFriendListResult, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_OnFriendListResult;
						break;
					}
					num = 1;
				}
			}
		}

		public override void Initialize(Scene scene)
		{
			((SDKModuleBase)(this)).Initialize((Scene)(scene));
			MSDKFriend.FriendRetEvent += (OnMSDKRetEventHandler<MSDKBaseRet>)(new OnMSDKRetEventHandler<MSDKBaseRet>(OnFriendRetEvent));
			MSDKFriend.QuereyFriendEvent += (OnMSDKRetEventHandler<MSDKFriendRet>)(new OnMSDKRetEventHandler<MSDKFriendRet>(OnQueryFriendRetEvent));
		}

		public override void Dispose()
		{
			MSDKFriend.FriendRetEvent -= (OnMSDKRetEventHandler<MSDKBaseRet>)(new OnMSDKRetEventHandler<MSDKBaseRet>(OnFriendRetEvent));
			MSDKFriend.QuereyFriendEvent -= (OnMSDKRetEventHandler<MSDKFriendRet>)(new OnMSDKRetEventHandler<MSDKFriendRet>(OnQueryFriendRetEvent));
			this.m_OnShareResult = null;
			this.m_OnFriendListResult = null;
			((SDKModuleBase)(this)).Dispose();
		}

		public unsafe void ShareTextToFriend(string text, ChannelType channel = ChannelType.None, string openid = null)
		{
			int num = 5;
			ChannelType channelType = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = (string.IsNullOrEmpty(text) ? 1 : 3);
					break;
				case 1:
					Log.LogError((string)("[SDK] Share ShareTextToFriend 失败：text 为空"));
					return;
				case 2:
					Log.LogError((string)(ZString.Format((string)("[SDK] Share ShareTextToFriend 失败：纯文字发好友仅微信支持，当前渠道={0}。发手Q请改用 ShareTextToTimeline(QQ空间)"), (ChannelType)((int)channelType))));
					return;
				default:
					if (!((ShareSDKModule)(this)).TryResolveChannel((ChannelType)((int)channel), out *(ChannelType*)((UIntPtr)(&channelType)), out *(string*)((UIntPtr)(&text2)), (string)("ShareTextToFriend")))
					{
						return;
					}
					num = 4;
					break;
				case 3:
					num = ((channelType == (ChannelType)(1)) ? 0 : 2);
					break;
				case 0:
				{
					ShareSDKModule.WarnIfTextTooLong((string)(text), (string)("ShareTextToFriend"));
					MSDKFriendReqInfo mSDKFriendReqInfo = new MSDKFriendReqInfo();
					((MSDKFriendReqInfo)(mSDKFriendReqInfo)).Type = (10000);
					((MSDKFriendReqInfo)(mSDKFriendReqInfo)).Desc = (string)(text);
					((MSDKFriendReqInfo)(mSDKFriendReqInfo)).User = (string)(ShareSDKModule.NormalizeOpenId((ChannelType)((int)channelType), (string)(openid), (string)("ShareTextToFriend")));
					((MSDKFriendReqInfo)(mSDKFriendReqInfo)).ExtraJson = (string)(ShareSDKModule.BuildExtraJson((ChannelType)((int)channelType), (string)(openid), (string)(null)));
					MSDKFriendReqInfo mSDKFriendReqInfo2 = mSDKFriendReqInfo;
					((ShareSDKModule)(this)).SendMessage((MSDKFriendReqInfo)(mSDKFriendReqInfo2), (string)(text2), (string)("ShareTextToFriend"));
					return;
				}
				}
			}
		}

		public unsafe void ShareLinkToFriend(string title, string desc, string link, string thumbUrl = null, ChannelType channel = ChannelType.None, string openid = null, string gameData = null)
		{
			int num = 3;
			ChannelType channelType = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (string.IsNullOrEmpty(link) ? 1 : 0);
					break;
				default:
					if (((ShareSDKModule)(this)).TryResolveChannel((ChannelType)((int)channel), out *(ChannelType*)((UIntPtr)(&channelType)), out *(string*)((UIntPtr)(&text)), (string)("ShareLinkToFriend")))
					{
						num = 2;
						break;
					}
					return;
				case 1:
					Log.LogError((string)("[SDK] Share ShareLinkToFriend 失败：link 为空"));
					return;
				case 0:
					if (!ShareSDKModule.CheckLinkTitleAndDesc((ChannelType)((int)channelType), (string)(title), (string)(desc), (string)("ShareLinkToFriend")))
					{
						return;
					}
					num = 4;
					break;
				case 4:
				{
					MSDKFriendReqInfo mSDKFriendReqInfo = new MSDKFriendReqInfo();
					((MSDKFriendReqInfo)(mSDKFriendReqInfo)).Type = (10001);
					((MSDKFriendReqInfo)(mSDKFriendReqInfo)).Title = (string)(title);
					((MSDKFriendReqInfo)(mSDKFriendReqInfo)).Desc = (string)(desc);
					((MSDKFriendReqInfo)(mSDKFriendReqInfo)).Link = (string)(link);
					((MSDKFriendReqInfo)(mSDKFriendReqInfo)).ThumbPath = (string)(thumbUrl);
					((MSDKFriendReqInfo)(mSDKFriendReqInfo)).User = (string)(ShareSDKModule.NormalizeOpenId((ChannelType)((int)channelType), (string)(openid), (string)("ShareLinkToFriend")));
					((MSDKFriendReqInfo)(mSDKFriendReqInfo)).ExtraJson = (string)(ShareSDKModule.BuildExtraJson((ChannelType)((int)channelType), (string)(openid), (string)(gameData)));
					MSDKFriendReqInfo mSDKFriendReqInfo2 = mSDKFriendReqInfo;
					((ShareSDKModule)(this)).SendMessage((MSDKFriendReqInfo)(mSDKFriendReqInfo2), (string)(text), (string)("ShareLinkToFriend"));
					return;
				}
				}
			}
		}

		public unsafe void ShareImageToFriend(string imagePath, string thumbPath = null, ChannelType channel = ChannelType.None, string openid = null)
		{
			int num = 2;
			ChannelType channelType = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((ShareSDKModule)(this)).TryResolveChannel((ChannelType)((int)channel), out *(ChannelType*)((UIntPtr)(&channelType)), out *(string*)((UIntPtr)(&text)), (string)("ShareImageToFriend")))
					{
						num = 3;
						break;
					}
					return;
				case 0:
					Log.LogError((string)("[SDK] Share ShareImageToFriend 失败：imagePath 为空"));
					return;
				case 3:
					num = (string.IsNullOrEmpty(imagePath) ? 0 : 1);
					break;
				case 1:
				{
					ShareSDKModule.WarnIfThumbMissingOnIOS((string)(thumbPath), (string)("ShareImageToFriend"));
					MSDKFriendReqInfo mSDKFriendReqInfo = new MSDKFriendReqInfo();
					((MSDKFriendReqInfo)(mSDKFriendReqInfo)).Type = (10002);
					((MSDKFriendReqInfo)(mSDKFriendReqInfo)).ImagePath = (string)(imagePath);
					((MSDKFriendReqInfo)(mSDKFriendReqInfo)).ThumbPath = (string)(thumbPath);
					((MSDKFriendReqInfo)(mSDKFriendReqInfo)).User = (string)(ShareSDKModule.NormalizeOpenId((ChannelType)((int)channelType), (string)(openid), (string)("ShareImageToFriend")));
					((MSDKFriendReqInfo)(mSDKFriendReqInfo)).ExtraJson = (string)(ShareSDKModule.BuildExtraJson((ChannelType)((int)channelType), (string)(openid), (string)(null)));
					MSDKFriendReqInfo mSDKFriendReqInfo2 = mSDKFriendReqInfo;
					((ShareSDKModule)(this)).SendMessage((MSDKFriendReqInfo)(mSDKFriendReqInfo2), (string)(text), (string)("ShareImageToFriend"));
					return;
				}
				}
			}
		}

		public unsafe void ShareTextToTimeline(string text, ChannelType channel = ChannelType.None)
		{
			int num = 0;
			ChannelType channelType = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (channelType == (ChannelType)(1))
					{
						num = 1;
						break;
					}
					goto IL_0026;
				case 5:
					Log.LogError((string)("[SDK] Share ShareTextToTimeline 失败：text 为空"));
					return;
				case 1:
					ShareSDKModule.WarnIfTextTooLong((string)(text), (string)("ShareTextToTimeline"));
					goto IL_0026;
				case 3:
					num = ((!string.IsNullOrEmpty(text)) ? 2 : 5);
					break;
				default:
					if (((ShareSDKModule)(this)).TryResolveChannel((ChannelType)((int)channel), out *(ChannelType*)((UIntPtr)(&channelType)), out *(string*)((UIntPtr)(&text2)), (string)("ShareTextToTimeline")))
					{
						num = 3;
						break;
					}
					return;
				case 4:
					{
						MSDKFriendReqInfo mSDKFriendReqInfo = new MSDKFriendReqInfo();
						((MSDKFriendReqInfo)(mSDKFriendReqInfo)).Type = (10000);
						((MSDKFriendReqInfo)(mSDKFriendReqInfo)).Desc = (string)(text);
						MSDKFriendReqInfo mSDKFriendReqInfo2 = mSDKFriendReqInfo;
						((ShareSDKModule)(this)).Share((MSDKFriendReqInfo)(mSDKFriendReqInfo2), (string)(text2), (string)("ShareTextToTimeline"));
						return;
					}
					IL_0026:
					num = 4;
					break;
				}
			}
		}

		public unsafe void ShareLinkToTimeline(string title, string link, string desc = null, string thumbUrl = null, ChannelType channel = ChannelType.None)
		{
			int num = 3;
			ChannelType channelType = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.LogError((string)("[SDK] Share ShareLinkToTimeline 失败：link 为空"));
					return;
				case 8:
					Log.LogError((string)("[SDK] Share ShareLinkToTimeline 失败：分享链接到 QQ 空间时 title 为必填字段"));
					return;
				case 9:
					num = ((!string.IsNullOrEmpty(link)) ? 4 : 1);
					break;
				case 7:
					Log.LogWarning((string)("[SDK] Share ShareLinkToTimeline：分享到 QQ 空间建议填 desc，部分机型不填会报参数错误"));
					goto IL_00c9;
				case 0:
					if (channelType == (ChannelType)2)
					{
						num = 6;
						break;
					}
					goto IL_00c9;
				default:
					if (!((ShareSDKModule)(this)).TryResolveChannel((ChannelType)((int)channel), out *(ChannelType*)((UIntPtr)(&channelType)), out *(string*)((UIntPtr)(&text)), (string)("ShareLinkToTimeline")))
					{
						return;
					}
					num = 9;
					break;
				case 5:
					if (string.IsNullOrEmpty(title))
					{
						num = 8;
						break;
					}
					goto IL_00df;
				case 6:
					if (string.IsNullOrEmpty(desc))
					{
						num = 7;
						break;
					}
					goto IL_00c9;
				case 4:
					if (channelType == (ChannelType)2)
					{
						num = 5;
						break;
					}
					goto IL_00df;
				case 2:
					{
						MSDKFriendReqInfo mSDKFriendReqInfo = new MSDKFriendReqInfo();
						((MSDKFriendReqInfo)(mSDKFriendReqInfo)).Type = (ExprUtility.Multiply((-1269738757), (781856867)));
						((MSDKFriendReqInfo)(mSDKFriendReqInfo)).Title = (string)(title);
						((MSDKFriendReqInfo)(mSDKFriendReqInfo)).Desc = (string)(desc);
						((MSDKFriendReqInfo)(mSDKFriendReqInfo)).Link = (string)(link);
						((MSDKFriendReqInfo)(mSDKFriendReqInfo)).ThumbPath = (string)(thumbUrl);
						MSDKFriendReqInfo mSDKFriendReqInfo2 = mSDKFriendReqInfo;
						((ShareSDKModule)(this)).Share((MSDKFriendReqInfo)(mSDKFriendReqInfo2), (string)(text), (string)("ShareLinkToTimeline"));
						return;
					}
					IL_00c9:
					num = 2;
					break;
					IL_00df:
					num = 0;
					break;
				}
			}
		}

		public unsafe void ShareImageToTimeline(string imagePath, ChannelType channel = ChannelType.None)
		{
			int num = 0;
			ChannelType channelType = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((ShareSDKModule)(this)).TryResolveChannel((ChannelType)((int)channel), out *(ChannelType*)((UIntPtr)(&channelType)), out *(string*)((UIntPtr)(&text)), (string)("ShareImageToTimeline")))
					{
						return;
					}
					num = 2;
					break;
				case 2:
					num = (string.IsNullOrEmpty(imagePath) ? 1 : 3);
					break;
				case 1:
					Log.LogError((string)("[SDK] Share ShareImageToTimeline 失败：imagePath 为空"));
					return;
				case 3:
				{
					MSDKFriendReqInfo mSDKFriendReqInfo = new MSDKFriendReqInfo();
					((MSDKFriendReqInfo)(mSDKFriendReqInfo)).Type = (10002);
					((MSDKFriendReqInfo)(mSDKFriendReqInfo)).ImagePath = (string)(imagePath);
					MSDKFriendReqInfo mSDKFriendReqInfo2 = mSDKFriendReqInfo;
					((ShareSDKModule)(this)).Share((MSDKFriendReqInfo)(mSDKFriendReqInfo2), (string)(text), (string)("ShareImageToTimeline"));
					return;
				}
				}
			}
		}

		public void QueryWeChatFriends(int page = 0, int count = 0)
		{
			switch (0)
			{
			}
			Log.LogInfo((string)(ZString.Format((string)("[SDK] Share QueryWeChatFriends page={0} count={1} isInGame=true"), (page), (count))));
			try
			{
				switch (0)
				{
				}
				MSDKFriend.QueryFriends((page), (count), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (string)("WeChat"), (string)(""), (string)(""));
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				Log.LogError((string)(ZString.Format((string)("[SDK] Share QueryWeChatFriends 异常：{0}\n{1}"), (string)(ex2.Message), (string)(ex2.StackTrace))));
			}
		}

		private void SendMessage(MSDKFriendReqInfo info, string msdkChannel, string apiTag)
		{
			int num = 3;
			object obj6 = default;
			object obj8 = default;
			object obj10 = default;
			int num4 = default;
			object obj = default;
			object obj2 = default;
			object obj3 = default;
			int num2 = default;
			object obj4 = default;
			while (true)
			{
				object obj5;
				object obj7;
				object obj9;
				int num3;
				string text;
				switch (num)
				{
				case 1:
					obj5 = obj6;
					obj7 = obj8;
					obj9 = obj10;
					num3 = num4;
					text = "false";
					goto IL_0082;
				case 2:
					obj5 = obj6;
					obj7 = obj8;
					obj9 = obj10;
					num3 = num4;
					text = "true";
					goto IL_0082;
				case 0:
					{
						Log.LogInfo((string)(ZString.Format((string)(obj), (string)(obj2), (string)(obj3), (num2), (string)(obj4))));
						try
						{
							switch (0)
							{
							}
							MSDKFriend.SendMessage((MSDKFriendReqInfo)(info), (string)(msdkChannel));
							return;
						}
						catch (Exception ex)
						{
							switch (0)
							{
							}
							Exception ex2 = ex;
							Log.LogError((string)(ZString.Format((string)("[SDK] Share {0} 异常：{1}\n{2}"), (string)(apiTag), (string)(ex2.Message), (string)(ex2.StackTrace))));
							return;
						}
					}
					IL_0082:
					obj4 = text;
					num2 = num3;
					obj3 = obj9;
					obj2 = obj7;
					obj = obj5;
					num = 0;
					continue;
				}
				int num5 = ((MSDKFriendReqInfo)(info)).Type;
				if (!string.IsNullOrEmpty(((MSDKFriendReqInfo)(info)).User))
				{
					num4 = num5;
					obj10 = msdkChannel;
					obj8 = apiTag;
					obj6 = "[SDK] Share {0} -> SendMessage channel={1} type={2} targeted={3}";
					num = 2;
				}
				else
				{
					num4 = num5;
					obj10 = msdkChannel;
					obj8 = apiTag;
					obj6 = "[SDK] Share {0} -> SendMessage channel={1} type={2} targeted={3}";
					num = 1;
				}
			}
		}

		private void Share(MSDKFriendReqInfo info, string msdkChannel, string apiTag)
		{
			switch (0)
			{
			}
			Log.LogInfo((string)(ZString.Format((string)("[SDK] Share {0} -> Share channel={1} type={2}"), (string)(apiTag), (string)(msdkChannel), (((MSDKFriendReqInfo)(info)).Type))));
			try
			{
				switch (0)
				{
				}
				MSDKFriend.Share((MSDKFriendReqInfo)(info), (string)(msdkChannel));
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				Log.LogError((string)(ZString.Format((string)("[SDK] Share {0} 异常：{1}\n{2}"), (string)(apiTag), (string)(ex2.Message), (string)(ex2.StackTrace))));
			}
		}

		private bool TryResolveChannel(ChannelType channel, out ChannelType target, out string msdkChannel, string apiTag)
		{
			int num = 1;
			ref ChannelType reference3 = default;
			int num3 = default;
			ref ChannelType reference = default;
			int num2 = default;
			while (true)
			{
				bool flag;
				ref ChannelType reference2;
				ChannelType channelType;
				switch (num)
				{
				case 4:
					flag = SDKUtil.IsQQInstalled();
					goto IL_01a6;
				case 6:
					reference3 = (ChannelType)num3;
					msdkChannel = null;
					num = ((target == (ChannelType)(1)) ? 7 : 0);
					break;
				case 5:
					if (target != (ChannelType)(1))
					{
						num = 4;
						break;
					}
					flag = SDKUtil.IsWeChatInstalled();
					goto IL_01a6;
				case 9:
					msdkChannel = "QQ";
					goto IL_004d;
				case 0:
					num = ((target == (ChannelType)2) ? 9 : 3);
					break;
				case 3:
					Log.LogError((string)(ZString.Format((string)("[SDK] Share {0} 失败，解析到的渠道={1}（传入={2}）。"), (string)(apiTag), (ChannelType)((int)target), (ChannelType)((int)channel))));
					return (byte)(0) != 0;
				case 8:
					reference2 = ref reference;
					channelType = ShareSDKModule.GetCurrentLoginChannel();
					goto IL_0199;
				case 7:
					msdkChannel = "WeChat";
					goto IL_004d;
				case 11:
					reference2 = ref reference;
					channelType = channel;
					goto IL_0199;
				default:
					if (channel == ChannelType.None)
					{
						reference = ref target;
						num = 8;
					}
					else
					{
						reference = ref target;
						num = 11;
					}
					break;
				case 2:
					num = ((num2 != 0) ? 12 : 10);
					break;
				case 10:
					Log.LogError((string)(ZString.Format((string)("[SDK] Share {0} 失败：目标 App 未安装，channel={1}"), (string)(apiTag), (ChannelType)((int)target))));
					return (byte)(0) != 0;
				case 12:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_004d:
					num = 5;
					break;
					IL_0199:
					num3 = (int)channelType;
					reference3 = ref reference2;
					num = 6;
					break;
					IL_01a6:
					num2 = (flag ? 1 : 0);
					num = 2;
					break;
				}
			}
		}

		private static ChannelType GetCurrentLoginChannel()
		{
			try
			{
				int num = 0;
				EndpointConfig endpointConfig = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return endpointConfig.Platform;
					default:
						endpointConfig = NetworkComponent.EPConfig;
						if (endpointConfig != null)
						{
							num = 1;
							continue;
						}
						break;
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
					Exception ex2 = ex;
					Log.LogWarning((string)(ZString.Format((string)("[SDK] Share 读取当前登录渠道失败：{0}"), (string)(ex2.Message))));
					break;
				}
				}
			}
			return 0 switch
			{
				_ => (ChannelType)(0), 
			};
		}

		private static bool CheckLinkTitleAndDesc(ChannelType target, string title, string desc, string apiTag)
		{
						goto __obf_state_1228_default;
			__obf_state_1228_0:
				Log.LogError((string)(ZString.Format((string)("[SDK] Share {0} 失败：发链接给微信好友时 title 与 desc 不可同时为空"), (string)(apiTag))));
				return (byte)(0) != 0;
			__obf_state_1228_default:
				if (target == (ChannelType)2)
				{
					goto __obf_state_1228_3;
				}
				goto IL_0036;
			__obf_state_1228_1:
				Log.LogError((string)(ZString.Format((string)("[SDK] Share {0} 失败：发链接给 QQ 好友时 title 为必填字段"), (string)(apiTag))));
				return (byte)(0) != 0;
			__obf_state_1228_2:
				if (string.IsNullOrEmpty(desc))
				{
					goto __obf_state_1228_0;
				}
				goto IL_0076;
			__obf_state_1228_6:
				if (target == (ChannelType)(1))
				{
					goto __obf_state_1228_7;
				}
				goto IL_0076;
			__obf_state_1228_3:
				if (string.IsNullOrEmpty(title))
				{
					goto __obf_state_1228_1;
				}
				goto IL_0036;
			__obf_state_1228_7:
				if (string.IsNullOrEmpty(title))
				{
					goto __obf_state_1228_2;
				}
				goto IL_0076;
			__obf_state_1228_4:
				{
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_0036:
				goto __obf_state_1228_6;
			IL_0076:
				goto __obf_state_1228_4;


		}

		private static void WarnIfTextTooLong(string text, string apiTag)
		{
			int num = 1;
			int byteCount = default;
			while (true)
			{
				switch (num)
				{
				default:
					byteCount = Encoding.UTF8.GetByteCount(text);
					if (byteCount > 10240)
					{
						break;
					}
					return;
				case 0:
					Log.LogWarning((string)(ZString.Format((string)("[SDK] Share {0}：文本 {1} 字节已超过微信 {2} 字节上限，可能分享失败"), (string)(apiTag), (byteCount), (10240))));
					return;
				}
				num = 0;
			}
		}

		private static void WarnIfThumbMissingOnIOS(string thumbPath, string apiTag)
		{
		}

		private static string NormalizeOpenId(ChannelType target, string openid, string apiTag)
		{
						goto __obf_state_1229_default;
			__obf_state_1229_2:
				if (target != (ChannelType)(1))
				{
					goto __obf_state_1229_0;
				}
				return openid;
			__obf_state_1229_default:
				if (string.IsNullOrEmpty(openid))
				{
					return null;
				}
				goto __obf_state_1229_2;
			__obf_state_1229_0:
				Log.LogWarning((string)(ZString.Format((string)("[SDK] Share {0}：定向分享只支持微信，当前渠道={1}，已忽略传入的 openid"), (string)(apiTag), (ChannelType)((int)target))));
				return null;


		}

		private unsafe static string BuildExtraJson(ChannelType target, string openid, string gameData = null)
		{
			bool flag = default;
			int num4 = default;
			bool flag2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				int num5;
				switch (num)
				{
				case 3:
					num3 = 0;
					goto IL_00fc;
				case 2:
					flag = (byte)num4 != 0;
					num = ((target == (ChannelType)2) ? 5 : 3);
					break;
				default:
					num = ((target != (ChannelType)(1)) ? 0 : 4);
					break;
				case 5:
					num3 = (((string.IsNullOrEmpty(gameData) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_00fc;
				case 0:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ee;
				case 4:
					num5 = (((string.IsNullOrEmpty(openid) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_00ee;
				case 6:
					flag2 = (byte)num2 != 0;
					if (!flag && !flag2)
					{
						return null;
					}
					num = 1;
					break;
				case 1:
					{
						Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
						try
						{
							num = 0;
														goto __obf_state_1230_default;
							__obf_state_1230_3:
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("\"isFriendInGame\":true"));
								goto IL_0155;
							__obf_state_1230_default:
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)(123))));
								if (flag)
								{
									goto __obf_state_1230_3;
								}
								goto IL_0155;
							__obf_state_1230_4:
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)ExprUtility.Xor((-1719841873), (-1719841917)))));
								goto IL_01f3;
							__obf_state_1230_2:
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("\"game_data\":\""));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(ShareSDKModule.EscapeJsonString((string)(gameData))));
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)34)));
								goto IL_0188;
							__obf_state_1230_1:
								{
									((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)(((ushort)(125))));
									return utf16ValueStringBuilder.ToString();
								}
							IL_0188:
								goto __obf_state_1230_1;
							IL_0155:
								if (!flag2)
								{
									goto IL_0188;
								}
								if (flag)
								{
									goto __obf_state_1230_4;
								}
								goto IL_01f3;
							IL_01f3:
								goto __obf_state_1230_2;


						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)utf16ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_00fc:
					num2 = num3;
					num = 6;
					break;
					IL_00ee:
					num4 = num5;
					num = 2;
					break;
				}
			}
		}

		private unsafe static string EscapeJsonString(string raw)
		{
			int num = 0;
			char c = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(raw))
					{
						return string.Empty;
					}
					break;
				case 1:
				{
					Utf16ValueStringBuilder utf16ValueStringBuilder = ZString.CreateStringBuilder();
					try
					{
						num = 7;
						while (true)
						{
							switch (num)
							{
							case 14:
								num = ((c == 34) ? 12 : 11);
								break;
							default:
								num3 = 0;
								goto IL_00e5;
							case 1:
							{
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("\\u"));
								int num2 = c;
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)(num2.ToString("x4")));
								goto IL_016d;
							}
							case 2:
								num3 += 1;
								goto IL_00e5;
							case 9:
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((char)((c)));
								goto IL_016d;
							case 13:
								num = ((num3 >= raw.Length) ? 5 : 6);
								break;
							case 11:
								if (c != 92)
								{
									goto IL_0110;
								}
								num = 4;
								break;
							case 10:
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("\\r"));
								goto IL_016d;
							case 6:
								c = raw[num3];
								switch (c - 9)
								{
								case 2:
								case 3:
									break;
								case 4:
									num = 10;
									goto end_IL_004e;
								case 1:
									num = 0;
									goto end_IL_004e;
								case 0:
									num = 8;
									goto end_IL_004e;
								default:
									num = 14;
									goto end_IL_004e;
								}
								goto IL_0110;
							case 4:
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("\\\\"));
								goto IL_016d;
							case 12:
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("\\\""));
								goto IL_016d;
							case 3:
								num = ((c >= 32) ? 9 : 1);
								break;
							case 0:
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("\\n"));
								goto IL_016d;
							case 8:
								((Utf16ValueStringBuilder*)((nint)(&utf16ValueStringBuilder)))->Append((string)("\\t"));
								goto IL_016d;
							case 5:
								{
									return utf16ValueStringBuilder.ToString();
								}
								IL_016d:
								num = 2;
								break;
								IL_0110:
								num = 3;
								break;
								IL_00e5:
								num = 13;
								break;
								end_IL_004e:
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)utf16ValueStringBuilder/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 1;
			}
		}

		private void OnFriendRetEvent(MSDKBaseRet baseRet)
		{
			int num = ((baseRet == null) ? 4 : 3);
			object obj4 = default;
			object obj2 = default;
			int num4 = default;
			int num2 = default;
			object obj = default;
			object obj12 = default;
			object obj11 = default;
			int num11 = default;
			int num10 = default;
			object obj10 = default;
			int num9 = default;
			object obj9 = default;
			while (true)
			{
				object obj5;
				object obj3;
				int num5;
				int num3;
				string text;
				object obj6;
				object obj7;
				int num6;
				int num7;
				object obj8;
				int num8;
				string text2;
				switch (num)
				{
				case 5:
					obj5 = obj4;
					obj3 = obj2;
					num5 = num4;
					num3 = num2;
					text = "null";
					goto IL_01c8;
				case 2:
					if (((MSDKBaseRet)(baseRet)).MethodNameId != (212))
					{
						return;
					}
					break;
				case 3:
					obj5 = "[SDK] Share Callback - MethodTag:{0}, MethodNameId:{1}, RetCode:{2}, RetMsg:{3}, ThirdCode:{4}, ThirdMsg:{5}";
					obj3 = ShareSDKModule.ResolveMethodTag((((MSDKBaseRet)(baseRet)).MethodNameId));
					num5 = ((MSDKBaseRet)(baseRet)).MethodNameId;
					num3 = ((MSDKBaseRet)(baseRet)).RetCode;
					text = ((MSDKBaseRet)(baseRet)).RetMsg;
					if (text == null)
					{
						obj = text;
						num2 = num3;
						num4 = num5;
						obj2 = obj3;
						obj4 = obj5;
						num = 5;
						continue;
					}
					goto IL_01c8;
				case 0:
					Log.LogInfo((string)(ZString.Format((string)("[SDK] Share Callback ExtraJson:{0}"), (string)(((MSDKBaseRet)(baseRet)).ExtraJson))));
					goto IL_0110;
				case 1:
					obj6 = obj12;
					obj7 = obj11;
					num6 = num11;
					num7 = num10;
					obj8 = obj10;
					num8 = num9;
					text2 = "null";
					goto IL_01f4;
				default:
					Log.LogError((string)("[SDK] Share callback ret is null"));
					return;
				case 8:
					Log.LogInfo((string)(ZString.Format((string)(obj12), (string)(obj11), (num11), (num10), (string)(obj10), (num9), (string)(obj9))));
					if (!string.IsNullOrEmpty(((MSDKBaseRet)(baseRet)).ExtraJson))
					{
						num = 0;
						continue;
					}
					goto IL_0110;
				case 6:
					obj6 = obj4;
					obj7 = obj2;
					num6 = num4;
					num7 = num2;
					obj8 = obj;
					num8 = ((MSDKBaseRet)(baseRet)).ThirdCode;
					text2 = ((MSDKBaseRet)(baseRet)).ThirdMsg;
					if (text2 == null)
					{
						obj9 = text2;
						num9 = num8;
						obj10 = obj8;
						num10 = num7;
						num11 = num6;
						obj11 = obj7;
						obj12 = obj6;
						num = 1;
						continue;
					}
					goto IL_01f4;
				case 7:
					{
						if (((MSDKBaseRet)(baseRet)).MethodNameId != ExprUtility.Multiply((-1229335059), (1889687999)))
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_01c8:
					obj = text;
					num2 = num3;
					num4 = num5;
					obj2 = obj3;
					obj4 = obj5;
					num = 6;
					continue;
					IL_01f4:
					obj9 = text2;
					num9 = num8;
					obj10 = obj8;
					num10 = num7;
					num11 = num6;
					obj11 = obj7;
					obj12 = obj6;
					num = 8;
					continue;
					IL_0110:
					num = 7;
					continue;
				}
				break;
			}
			try
			{
				num = 0;
				Action<MSDKBaseRet> action = default;
				while (true)
				{
					switch (num)
					{
					case 2:
						action(baseRet);
						return;
					case 1:
						return;
					}
					Action<MSDKBaseRet> action2 = this.m_OnShareResult;
					if (action2 == null)
					{
						action = action2;
						num = 1;
					}
					else
					{
						action = action2;
						num = 2;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				Log.LogError((string)(ZString.Format((string)("[SDK] Share OnShareResult handler error:{0}\n{1}"), (string)(ex2.Message), (string)(ex2.StackTrace))));
			}
		}

		private void OnQueryFriendRetEvent(MSDKFriendRet friendRet)
		{
			int num = ((friendRet == null) ? 4 : 0);
			int num4 = default;
			int num7 = default;
			object obj2 = default;
			int num3 = default;
			int num2 = default;
			object obj = default;
			Action<MSDKFriendRet> action = default;
			while (true)
			{
				int num8;
				object obj3;
				int num5;
				int num6;
				string text;
				switch (num)
				{
				case 1:
					num8 = ((MSDKFriendRet)(friendRet)).FriendInfoList.Count;
					goto IL_00d5;
				case 2:
					num8 = 0;
					goto IL_00d5;
				default:
					Log.LogError((string)("[SDK] Share QueryFriend ret is null"));
					return;
				case 0:
					num = ((((MSDKFriendRet)(friendRet)).FriendInfoList == null) ? 2 : 1);
					break;
				case 3:
					num4 = num7;
					obj3 = "[SDK] Share QueryFriend Callback - MethodNameId:{0}, RetCode:{1}, RetMsg:{2}, FriendCount:{3}";
					num5 = ((MSDKBaseRet)(friendRet)).MethodNameId;
					num6 = ((MSDKBaseRet)(friendRet)).RetCode;
					text = ((MSDKBaseRet)(friendRet)).RetMsg;
					if (text == null)
					{
						obj2 = text;
						num3 = num6;
						num2 = num5;
						obj = obj3;
						num = 6;
						break;
					}
					goto IL_00f4;
				case 6:
					obj3 = obj;
					num5 = num2;
					num6 = num3;
					text = "null";
					goto IL_00f4;
				case 5:
					{
						Log.LogInfo((string)(ZString.Format((string)(obj), (num2), (num3), (string)(obj2), (num4))));
						try
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 1:
									action(friendRet);
									return;
								case 0:
									return;
								}
								Action<MSDKFriendRet> action2 = this.m_OnFriendListResult;
								if (action2 == null)
								{
									action = action2;
									num = 0;
								}
								else
								{
									action = action2;
									num = 1;
								}
							}
						}
						catch (Exception ex)
						{
							switch (0)
							{
							}
							Exception ex2 = ex;
							Log.LogError((string)(ZString.Format((string)("[SDK] Share OnFriendListResult handler error:{0}\n{1}"), (string)(ex2.Message), (string)(ex2.StackTrace))));
							return;
						}
					}
					IL_00f4:
					obj2 = text;
					num3 = num6;
					num2 = num5;
					obj = obj3;
					num = 5;
					break;
					IL_00d5:
					num7 = num8;
					num = 3;
					break;
				}
			}
		}

		private static string ResolveMethodTag(int methodNameId)
		{
			return 0 switch
			{
				_ => ExprUtility.Subtract((methodNameId), (211)) switch
				{
					0 => "Share", 
					3 => "AddFriend", 
					2 => "QueryFriend", 
					1 => "SendMessage", 
					_ => "Unknown", 
				}, 
			};
		}
	}
}
