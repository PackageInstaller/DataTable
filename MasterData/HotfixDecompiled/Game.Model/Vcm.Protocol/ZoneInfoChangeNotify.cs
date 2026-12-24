namespace Vcm.Protocol
{
	public sealed class ZoneInfoChangeNotify : IMessage<ZoneInfoChangeNotify>, IMessage, IEquatable<ZoneInfoChangeNotify>, IDeepCloneable<ZoneInfoChangeNotify>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneInfoChangeNotify> _parser = new MessageParser<ZoneInfoChangeNotify>(() => new ZoneInfoChangeNotify());

		private UnknownFieldSet _unknownFields;

		private int _hasBits0;

		public const int SourceFieldNumber = 1;

		private int source_;

		public const int PlayerInfoFieldNumber = 2;

		private PlayerInfoChangeMsg playerInfo_;

		public const int ItemUseRecordFieldNumber = 3;

		private static readonly FieldCodec<IntKV> _repeated_itemUseRecord_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((2138361805), (-2138361779))), (MessageParser<IntKV>)(IntKV.Parser));

		private readonly RepeatedField<IntKV> itemUseRecord_;

		public const int ItemNotifyFieldNumber = 4;

		private static readonly FieldCodec<ItemMsg> _repeated_itemNotify_codec = FieldCodec.ForMessage(((uint)34), (MessageParser<ItemMsg>)(ItemMsg.Parser));

		private readonly RepeatedField<ItemMsg> itemNotify_;

		public const int IpBilibiliStatusListFieldNumber = 5;

		private static readonly FieldCodec<IpChatacterBiliBiliStatusMsg> _repeated_ipBilibiliStatusList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-890109571), (890109613))), (MessageParser<IpChatacterBiliBiliStatusMsg>)(IpChatacterBiliBiliStatusMsg.Parser));

		private readonly RepeatedField<IpChatacterBiliBiliStatusMsg> ipBilibiliStatusList_;

		public const int CanUnlockScriptIdFieldNumber = 6;

		private int canUnlockScriptId_;

		public const int SystemInfoListFieldNumber = 7;

		private static readonly FieldCodec<PlayerSystemStatusInfoMsg> _repeated_systemInfoList_codec = FieldCodec.ForMessage(((uint)(58)), (MessageParser<PlayerSystemStatusInfoMsg>)(PlayerSystemStatusInfoMsg.Parser));

		private readonly RepeatedField<PlayerSystemStatusInfoMsg> systemInfoList_;

		public const int MailInfoFieldNumber = 8;

		private ZoneMailInfoMsg mailInfo_;

		public const int FcmInfoFieldNumber = 9;

		private ZoneFcmInfoMsg fcmInfo_;

		public const int RedPointListFieldNumber = 10;

		private static readonly FieldCodec<ZoneRedPoint> _repeated_redPointList_codec = FieldCodec.ForMessage(((uint)82), (MessageParser<ZoneRedPoint>)(ZoneRedPoint.Parser));

		private readonly RepeatedField<ZoneRedPoint> redPointList_;

		public const int FriendInfoFieldNumber = 11;

		private ZoneFriendInfoMsg friendInfo_;

		public const int ChatInfoListFieldNumber = 12;

		private static readonly FieldCodec<ZoneChatInfoMsg> _repeated_chatInfoList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<ZoneChatInfoMsg>)(ZoneChatInfoMsg.Parser));

		private readonly RepeatedField<ZoneChatInfoMsg> chatInfoList_;

		public const int RoomInfoFieldNumber = 13;

		private ZoneRoomInfoMsg roomInfo_;

		public const int NewbieGuideListFieldNumber = 14;

		private static readonly FieldCodec<NewbieGuideMsg> _repeated_newbieGuideList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((1108619749), (-1108619635))), (MessageParser<NewbieGuideMsg>)(NewbieGuideMsg.Parser));

		private readonly RepeatedField<NewbieGuideMsg> newbieGuideList_;

		public const int TaskDataListFieldNumber = 15;

		private static readonly FieldCodec<ZoneTaskDataItemMsg> _repeated_taskDataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-2075063251), (2075063373))), (MessageParser<ZoneTaskDataItemMsg>)(ZoneTaskDataItemMsg.Parser));

		private readonly RepeatedField<ZoneTaskDataItemMsg> taskDataList_;

		public const int VtuberIpcharacterListFieldNumber = 16;

		private static readonly FieldCodec<PlayerVtuberIpCharacterInfoMsg> _repeated_vtuberIpcharacterList_codec = FieldCodec.ForMessage(((uint)(130)), (MessageParser<PlayerVtuberIpCharacterInfoMsg>)(PlayerVtuberIpCharacterInfoMsg.Parser));

		private readonly RepeatedField<PlayerVtuberIpCharacterInfoMsg> vtuberIpcharacterList_;

		public const int AntiDataFieldNumber = 17;

		private string antiData_;

		public const int ActDataListFieldNumber = 18;

		private static readonly FieldCodec<ZoneActDataItemMsg> _repeated_actDataList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((1493720069), (-1493719923))), (MessageParser<ZoneActDataItemMsg>)(ZoneActDataItemMsg.Parser));

		private readonly RepeatedField<ZoneActDataItemMsg> actDataList_;

		public const int CultivateInfoFieldNumber = 19;

		private ZoneCultivatInfoMsg cultivateInfo_;

		public const int NewSystemStoryListFieldNumber = 20;

		private static readonly FieldCodec<ZoneSystemStoryItem> _repeated_newSystemStoryList_codec = FieldCodec.ForMessage(((uint)162), (MessageParser<ZoneSystemStoryItem>)(ZoneSystemStoryItem.Parser));

		private readonly RepeatedField<ZoneSystemStoryItem> newSystemStoryList_;

		public const int InquiryRewardInfoFieldNumber = 21;

		private ZoneCultivateInquiryRewardInfo inquiryRewardInfo_;

		public const int AchieveListFieldNumber = 22;

		private static readonly FieldCodec<ZoneAchievementInfo> _repeated_achieveList_codec = FieldCodec.ForMessage(((uint)(178)), (MessageParser<ZoneAchievementInfo>)(ZoneAchievementInfo.Parser));

		private readonly RepeatedField<ZoneAchievementInfo> achieveList_;

		public const int VideoKeyInfoFieldNumber = 51;

		private VideoSecretKeyInfoMsg videoKeyInfo_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneInfoChangeNotify> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleBasicReflection.Descriptor)).MessageTypes[21];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneInfoChangeNotify.Descriptor;

		[DebuggerNonUserCode]
		public int Source
		{
			get
			{
				return source_;
			}
			set
			{
				source_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerInfoChangeMsg PlayerInfo
		{
			get
			{
				return playerInfo_;
			}
			set
			{
				playerInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<IntKV> ItemUseRecord => itemUseRecord_;

		[DebuggerNonUserCode]
		public RepeatedField<ItemMsg> ItemNotify => itemNotify_;

		[DebuggerNonUserCode]
		public RepeatedField<IpChatacterBiliBiliStatusMsg> IpBilibiliStatusList => ipBilibiliStatusList_;

		[DebuggerNonUserCode]
		public int CanUnlockScriptId
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return canUnlockScriptId_;
					case 0:
						return 0;
					}
					num = (((_hasBits0 & (1)) != 0) ? 1 : 0);
				}
			}
			set
			{
				_hasBits0 |= 1;
				canUnlockScriptId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasCanUnlockScriptId => (uint)(_hasBits0 & (1)) > (uint)(0);

		[DebuggerNonUserCode]
		public RepeatedField<PlayerSystemStatusInfoMsg> SystemInfoList => systemInfoList_;

		[DebuggerNonUserCode]
		public ZoneMailInfoMsg MailInfo
		{
			get
			{
				return mailInfo_;
			}
			set
			{
				mailInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFcmInfoMsg FcmInfo
		{
			get
			{
				return fcmInfo_;
			}
			set
			{
				fcmInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneRedPoint> RedPointList => redPointList_;

		[DebuggerNonUserCode]
		public ZoneFriendInfoMsg FriendInfo
		{
			get
			{
				return friendInfo_;
			}
			set
			{
				friendInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneChatInfoMsg> ChatInfoList => chatInfoList_;

		[DebuggerNonUserCode]
		public ZoneRoomInfoMsg RoomInfo
		{
			get
			{
				return roomInfo_;
			}
			set
			{
				roomInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<NewbieGuideMsg> NewbieGuideList => newbieGuideList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneTaskDataItemMsg> TaskDataList => taskDataList_;

		[DebuggerNonUserCode]
		public RepeatedField<PlayerVtuberIpCharacterInfoMsg> VtuberIpcharacterList => vtuberIpcharacterList_;

		[DebuggerNonUserCode]
		public string AntiData
		{
			get
			{
				int num = 0;
				object result = default;
				while (true)
				{
					string text;
					switch (num)
					{
					case 2:
						text = "";
						goto IL_003f;
					default:
						text = antiData_;
						if (text == null)
						{
							result = text;
							num = 2;
							break;
						}
						goto IL_003f;
					case 1:
						{
							return (string)result;
						}
						IL_003f:
						result = text;
						num = 1;
						break;
					}
				}
			}
			set
			{
				antiData_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public bool HasAntiData => antiData_ != null;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneActDataItemMsg> ActDataList => actDataList_;

		[DebuggerNonUserCode]
		public ZoneCultivatInfoMsg CultivateInfo
		{
			get
			{
				return cultivateInfo_;
			}
			set
			{
				cultivateInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneSystemStoryItem> NewSystemStoryList => newSystemStoryList_;

		[DebuggerNonUserCode]
		public ZoneCultivateInquiryRewardInfo InquiryRewardInfo
		{
			get
			{
				return inquiryRewardInfo_;
			}
			set
			{
				inquiryRewardInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneAchievementInfo> AchieveList => achieveList_;

		[DebuggerNonUserCode]
		public VideoSecretKeyInfoMsg VideoKeyInfo
		{
			get
			{
				return videoKeyInfo_;
			}
			set
			{
				videoKeyInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneInfoChangeNotify()
		{
			itemUseRecord_ = new RepeatedField<IntKV>();
			itemNotify_ = new RepeatedField<ItemMsg>();
			ipBilibiliStatusList_ = new RepeatedField<IpChatacterBiliBiliStatusMsg>();
			systemInfoList_ = new RepeatedField<PlayerSystemStatusInfoMsg>();
			redPointList_ = new RepeatedField<ZoneRedPoint>();
			chatInfoList_ = new RepeatedField<ZoneChatInfoMsg>();
			newbieGuideList_ = new RepeatedField<NewbieGuideMsg>();
			taskDataList_ = new RepeatedField<ZoneTaskDataItemMsg>();
			vtuberIpcharacterList_ = new RepeatedField<PlayerVtuberIpCharacterInfoMsg>();
			actDataList_ = new RepeatedField<ZoneActDataItemMsg>();
			newSystemStoryList_ = new RepeatedField<ZoneSystemStoryItem>();
			achieveList_ = new RepeatedField<ZoneAchievementInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneInfoChangeNotify(ZoneInfoChangeNotify other)
		{
			int num = 1;
			ZoneInfoChangeNotify zoneInfoChangeNotify24 = default;
			ZoneInfoChangeNotify zoneInfoChangeNotify6 = default;
			ZoneInfoChangeNotify zoneInfoChangeNotify7 = default;
			object obj5 = default;
			ZoneInfoChangeNotify zoneInfoChangeNotify12 = default;
			ZoneInfoChangeNotify zoneInfoChangeNotify23 = default;
			object obj16 = default;
			ZoneInfoChangeNotify zoneInfoChangeNotify19 = default;
			ZoneInfoChangeNotify zoneInfoChangeNotify14 = default;
			ZoneInfoChangeNotify zoneInfoChangeNotify10 = default;
			ZoneInfoChangeNotify zoneInfoChangeNotify3 = default;
			ZoneInfoChangeNotify zoneInfoChangeNotify21 = default;
			ZoneInfoChangeNotify zoneInfoChangeNotify4 = default;
			object obj3 = default;
			ZoneInfoChangeNotify zoneInfoChangeNotify22 = default;
			object obj15 = default;
			ZoneInfoChangeNotify zoneInfoChangeNotify16 = default;
			object obj11 = default;
			ZoneInfoChangeNotify zoneInfoChangeNotify13 = default;
			object obj9 = default;
			ZoneInfoChangeNotify zoneInfoChangeNotify5 = default;
			object obj4 = default;
			ZoneInfoChangeNotify zoneInfoChangeNotify = default;
			object obj = default;
			while (true)
			{
				ZoneInfoChangeNotify zoneInfoChangeNotify8;
				object obj6;
				ZoneInfoChangeNotify zoneInfoChangeNotify15;
				object obj10;
				ZoneInfoChangeNotify zoneInfoChangeNotify17;
				object obj12;
				ZoneInfoChangeNotify zoneInfoChangeNotify9;
				object obj7;
				ZoneInfoChangeNotify zoneInfoChangeNotify20;
				object obj14;
				ZoneInfoChangeNotify zoneInfoChangeNotify18;
				object obj13;
				ZoneInfoChangeNotify zoneInfoChangeNotify11;
				object obj8;
				ZoneInfoChangeNotify zoneInfoChangeNotify2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneInfoChangeNotify8 = zoneInfoChangeNotify24;
					obj6 = ((ZoneMailInfoMsg)(other.mailInfo_)).Clone();
					goto IL_03b2;
				case 14:
					zoneInfoChangeNotify15 = zoneInfoChangeNotify6;
					obj10 = ((ZoneCultivatInfoMsg)(other.cultivateInfo_)).Clone();
					goto IL_0456;
				case 7:
					zoneInfoChangeNotify7.mailInfo_ = (ZoneMailInfoMsg)obj5;
					if (other.fcmInfo_ == null)
					{
						zoneInfoChangeNotify12 = this;
						num = 10;
					}
					else
					{
						zoneInfoChangeNotify12 = this;
						num = 4;
					}
					break;
				case 13:
					zoneInfoChangeNotify23.inquiryRewardInfo_ = (ZoneCultivateInquiryRewardInfo)obj16;
					achieveList_ = ((RepeatedField<ZoneAchievementInfo>)(other.achieveList_)).Clone();
					if (other.videoKeyInfo_ == null)
					{
						zoneInfoChangeNotify19 = this;
						num = 16;
					}
					else
					{
						zoneInfoChangeNotify19 = this;
						num = 12;
					}
					break;
				case 2:
					zoneInfoChangeNotify17 = zoneInfoChangeNotify14;
					obj12 = null;
					goto IL_042d;
				case 9:
					zoneInfoChangeNotify15 = zoneInfoChangeNotify6;
					obj10 = null;
					goto IL_0456;
				case 20:
					zoneInfoChangeNotify9 = zoneInfoChangeNotify10;
					obj7 = null;
					goto IL_0404;
				default:
					this..ctor();
					_hasBits0 = other._hasBits0;
					source_ = other.source_;
					if (other.playerInfo_ == null)
					{
						zoneInfoChangeNotify3 = this;
						num = 17;
					}
					else
					{
						zoneInfoChangeNotify3 = this;
						num = 21;
					}
					break;
				case 19:
					zoneInfoChangeNotify20 = zoneInfoChangeNotify21;
					obj14 = ((ZoneCultivateInquiryRewardInfo)(other.inquiryRewardInfo_)).Clone();
					goto IL_047f;
				case 3:
					zoneInfoChangeNotify4.playerInfo_ = (PlayerInfoChangeMsg)obj3;
					itemUseRecord_ = ((RepeatedField<IntKV>)(other.itemUseRecord_)).Clone();
					itemNotify_ = ((RepeatedField<ItemMsg>)(other.itemNotify_)).Clone();
					ipBilibiliStatusList_ = ((RepeatedField<IpChatacterBiliBiliStatusMsg>)(other.ipBilibiliStatusList_)).Clone();
					canUnlockScriptId_ = other.canUnlockScriptId_;
					systemInfoList_ = ((RepeatedField<PlayerSystemStatusInfoMsg>)(other.systemInfoList_)).Clone();
					if (other.mailInfo_ == null)
					{
						zoneInfoChangeNotify24 = this;
						num = 18;
					}
					else
					{
						zoneInfoChangeNotify24 = this;
						num = 0;
					}
					break;
				case 18:
					zoneInfoChangeNotify8 = zoneInfoChangeNotify24;
					obj6 = null;
					goto IL_03b2;
				case 5:
					zoneInfoChangeNotify22.cultivateInfo_ = (ZoneCultivatInfoMsg)obj15;
					newSystemStoryList_ = ((RepeatedField<ZoneSystemStoryItem>)(other.newSystemStoryList_)).Clone();
					if (other.inquiryRewardInfo_ == null)
					{
						zoneInfoChangeNotify21 = this;
						num = 24;
					}
					else
					{
						zoneInfoChangeNotify21 = this;
						num = 19;
					}
					break;
				case 24:
					zoneInfoChangeNotify20 = zoneInfoChangeNotify21;
					obj14 = null;
					goto IL_047f;
				case 16:
					zoneInfoChangeNotify18 = zoneInfoChangeNotify19;
					obj13 = null;
					goto IL_04a8;
				case 6:
					zoneInfoChangeNotify9 = zoneInfoChangeNotify10;
					obj7 = ((ZoneFriendInfoMsg)(other.friendInfo_)).Clone();
					goto IL_0404;
				case 12:
					zoneInfoChangeNotify18 = zoneInfoChangeNotify19;
					obj13 = ((VideoSecretKeyInfoMsg)(other.videoKeyInfo_)).Clone();
					goto IL_04a8;
				case 10:
					zoneInfoChangeNotify11 = zoneInfoChangeNotify12;
					obj8 = null;
					goto IL_03db;
				case 11:
					zoneInfoChangeNotify17 = zoneInfoChangeNotify14;
					obj12 = ((ZoneRoomInfoMsg)(other.roomInfo_)).Clone();
					goto IL_042d;
				case 22:
					zoneInfoChangeNotify16.fcmInfo_ = (ZoneFcmInfoMsg)obj11;
					redPointList_ = ((RepeatedField<ZoneRedPoint>)(other.redPointList_)).Clone();
					if (other.friendInfo_ == null)
					{
						zoneInfoChangeNotify10 = this;
						num = 20;
					}
					else
					{
						zoneInfoChangeNotify10 = this;
						num = 6;
					}
					break;
				case 8:
					zoneInfoChangeNotify13.friendInfo_ = (ZoneFriendInfoMsg)obj9;
					chatInfoList_ = ((RepeatedField<ZoneChatInfoMsg>)(other.chatInfoList_)).Clone();
					if (other.roomInfo_ == null)
					{
						zoneInfoChangeNotify14 = this;
						num = 2;
					}
					else
					{
						zoneInfoChangeNotify14 = this;
						num = 11;
					}
					break;
				case 4:
					zoneInfoChangeNotify11 = zoneInfoChangeNotify12;
					obj8 = ((ZoneFcmInfoMsg)(other.fcmInfo_)).Clone();
					goto IL_03db;
				case 23:
					zoneInfoChangeNotify5.roomInfo_ = (ZoneRoomInfoMsg)obj4;
					newbieGuideList_ = ((RepeatedField<NewbieGuideMsg>)(other.newbieGuideList_)).Clone();
					taskDataList_ = ((RepeatedField<ZoneTaskDataItemMsg>)(other.taskDataList_)).Clone();
					vtuberIpcharacterList_ = ((RepeatedField<PlayerVtuberIpCharacterInfoMsg>)(other.vtuberIpcharacterList_)).Clone();
					antiData_ = other.antiData_;
					actDataList_ = ((RepeatedField<ZoneActDataItemMsg>)(other.actDataList_)).Clone();
					if (other.cultivateInfo_ == null)
					{
						zoneInfoChangeNotify6 = this;
						num = 9;
					}
					else
					{
						zoneInfoChangeNotify6 = this;
						num = 14;
					}
					break;
				case 21:
					zoneInfoChangeNotify2 = zoneInfoChangeNotify3;
					obj2 = ((PlayerInfoChangeMsg)(other.playerInfo_)).Clone();
					goto IL_038b;
				case 17:
					zoneInfoChangeNotify2 = zoneInfoChangeNotify3;
					obj2 = null;
					goto IL_038b;
				case 15:
					{
						zoneInfoChangeNotify.videoKeyInfo_ = (VideoSecretKeyInfoMsg)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_038b:
					obj3 = obj2;
					zoneInfoChangeNotify4 = zoneInfoChangeNotify2;
					num = 3;
					break;
					IL_03b2:
					obj5 = obj6;
					zoneInfoChangeNotify7 = zoneInfoChangeNotify8;
					num = 7;
					break;
					IL_0404:
					obj9 = obj7;
					zoneInfoChangeNotify13 = zoneInfoChangeNotify9;
					num = 8;
					break;
					IL_042d:
					obj4 = obj12;
					zoneInfoChangeNotify5 = zoneInfoChangeNotify17;
					num = 23;
					break;
					IL_03db:
					obj11 = obj8;
					zoneInfoChangeNotify16 = zoneInfoChangeNotify11;
					num = 22;
					break;
					IL_04a8:
					obj = obj13;
					zoneInfoChangeNotify = zoneInfoChangeNotify18;
					num = 15;
					break;
					IL_0456:
					obj15 = obj10;
					zoneInfoChangeNotify22 = zoneInfoChangeNotify15;
					num = 5;
					break;
					IL_047f:
					obj16 = obj14;
					zoneInfoChangeNotify23 = zoneInfoChangeNotify20;
					num = 13;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneInfoChangeNotify Clone()
		{
			return new ZoneInfoChangeNotify(this);
		}

		[DebuggerNonUserCode]
		public void ClearCanUnlockScriptId()
		{
			_hasBits0 &= -2;
		}

		[DebuggerNonUserCode]
		public void ClearAntiData()
		{
			antiData_ = null;
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneInfoChangeNotify)(this)).Equals((ZoneInfoChangeNotify)(other as ZoneInfoChangeNotify));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneInfoChangeNotify other)
		{
			int num = ((other != null) ? 43 : 3);
			while (true)
			{
				switch (num)
				{
				case 39:
					num = (((RepeatedField<ItemMsg>)(itemNotify_)).Equals((RepeatedField<ItemMsg>)(other.itemNotify_)) ? 13 : 2);
					break;
				case 29:
					num = (object.Equals(((ZoneInfoChangeNotify)(this)).PlayerInfo, ((ZoneInfoChangeNotify)(other)).PlayerInfo) ? 4 : 21);
					break;
				case 37:
					num = (object.Equals(((ZoneInfoChangeNotify)(this)).VideoKeyInfo, ((ZoneInfoChangeNotify)(other)).VideoKeyInfo) ? 11 : 34);
					break;
				case 45:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 36:
					num = (((RepeatedField<NewbieGuideMsg>)(newbieGuideList_)).Equals((RepeatedField<NewbieGuideMsg>)(other.newbieGuideList_)) ? 12 : 32);
					break;
				case 4:
					num = ((!((RepeatedField<IntKV>)(itemUseRecord_)).Equals((RepeatedField<IntKV>)(other.itemUseRecord_))) ? 26 : 39);
					break;
				case 22:
					return (byte)(1) != 0;
				case 42:
					num = (((RepeatedField<ZoneRedPoint>)(redPointList_)).Equals((RepeatedField<ZoneRedPoint>)(other.redPointList_)) ? 15 : 18);
					break;
				case 13:
					num = ((!((RepeatedField<IpChatacterBiliBiliStatusMsg>)(ipBilibiliStatusList_)).Equals((RepeatedField<IpChatacterBiliBiliStatusMsg>)(other.ipBilibiliStatusList_))) ? 7 : 33);
					break;
				case 8:
					return (byte)(0) != 0;
				case 32:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 41:
					num = ((!object.Equals(((ZoneInfoChangeNotify)(this)).CultivateInfo, ((ZoneInfoChangeNotify)(other)).CultivateInfo)) ? 40 : 6);
					break;
				case 2:
					return (byte)(0) != 0;
				case 14:
					num = ((!((RepeatedField<ZoneActDataItemMsg>)(actDataList_)).Equals((RepeatedField<ZoneActDataItemMsg>)(other.actDataList_))) ? 20 : 41);
					break;
				case 27:
					return (byte)(0) != 0;
				case 38:
					return (byte)(0) != 0;
				case 33:
					num = ((((ZoneInfoChangeNotify)(this)).CanUnlockScriptId != ((ZoneInfoChangeNotify)(other)).CanUnlockScriptId) ? 44 : 24);
					break;
				case 5:
					num = ((!((RepeatedField<ZoneChatInfoMsg>)(chatInfoList_)).Equals((RepeatedField<ZoneChatInfoMsg>)(other.chatInfoList_))) ? 17 : 9);
					break;
				case 15:
					num = ((!object.Equals(((ZoneInfoChangeNotify)(this)).FriendInfo, ((ZoneInfoChangeNotify)(other)).FriendInfo)) ? 1 : 5);
					break;
				case 43:
					num = ((other == this) ? 22 : 23);
					break;
				case 9:
					num = (object.Equals(((ZoneInfoChangeNotify)(this)).RoomInfo, ((ZoneInfoChangeNotify)(other)).RoomInfo) ? 36 : 0);
					break;
				case 12:
					num = ((!((RepeatedField<ZoneTaskDataItemMsg>)(taskDataList_)).Equals((RepeatedField<ZoneTaskDataItemMsg>)(other.taskDataList_))) ? 8 : 28);
					break;
				case 35:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 34:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 48:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 17:
					return (byte)(0) != 0;
				case 46:
					num = (object.Equals(((ZoneInfoChangeNotify)(this)).MailInfo, ((ZoneInfoChangeNotify)(other)).MailInfo) ? 16 : 45);
					break;
				case 40:
					return (byte)(0) != 0;
				case 31:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 20:
					return (byte)(0) != 0;
				case 49:
					num = ((((ZoneInfoChangeNotify)(this)).AntiData != ((ZoneInfoChangeNotify)(other)).AntiData) ? 47 : 14);
					break;
				case 19:
					num = ((!((RepeatedField<ZoneAchievementInfo>)(achieveList_)).Equals((RepeatedField<ZoneAchievementInfo>)(other.achieveList_))) ? 35 : 37);
					break;
				case 25:
					num = (object.Equals(((ZoneInfoChangeNotify)(this)).InquiryRewardInfo, ((ZoneInfoChangeNotify)(other)).InquiryRewardInfo) ? 19 : 30);
					break;
				case 47:
					return (byte)(0) != 0;
				case 6:
					num = (((RepeatedField<ZoneSystemStoryItem>)(newSystemStoryList_)).Equals((RepeatedField<ZoneSystemStoryItem>)(other.newSystemStoryList_)) ? 25 : 38);
					break;
				case 16:
					num = (object.Equals(((ZoneInfoChangeNotify)(this)).FcmInfo, ((ZoneInfoChangeNotify)(other)).FcmInfo) ? 42 : 48);
					break;
				case 18:
					return (byte)(0) != 0;
				case 26:
					return (byte)(0) != 0;
				case 23:
					num = ((((ZoneInfoChangeNotify)(this)).Source != ((ZoneInfoChangeNotify)(other)).Source) ? 31 : 29);
					break;
				case 0:
					return (byte)(0) != 0;
				case 30:
					return (byte)(0) != 0;
				case 44:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					return (byte)(0) != 0;
				case 24:
					num = (((RepeatedField<PlayerSystemStatusInfoMsg>)(systemInfoList_)).Equals((RepeatedField<PlayerSystemStatusInfoMsg>)(other.systemInfoList_)) ? 46 : 27);
					break;
				case 28:
					num = ((!((RepeatedField<PlayerVtuberIpCharacterInfoMsg>)(vtuberIpcharacterList_)).Equals((RepeatedField<PlayerVtuberIpCharacterInfoMsg>)(other.vtuberIpcharacterList_))) ? 10 : 49);
					break;
				case 11:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					num2 = ExprUtility.Xor((num2), (((ZoneInfoChangeNotify)(this)).CanUnlockScriptId.GetHashCode()));
					goto IL_042a;
				case 5:
					num2 ^= chatInfoList_.GetHashCode();
					if (roomInfo_ != null)
					{
						num = 13;
						continue;
					}
					goto IL_00ff;
				case 3:
					num2 ^= ((ZoneInfoChangeNotify)(this)).AntiData.GetHashCode();
					goto IL_032d;
				case 10:
					num2 = ExprUtility.Xor((num2), (((ZoneInfoChangeNotify)(this)).VideoKeyInfo.GetHashCode()));
					goto IL_03aa;
				case 11:
					num2 = ExprUtility.Xor((num2), (newbieGuideList_.GetHashCode()));
					num2 ^= taskDataList_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (vtuberIpcharacterList_.GetHashCode()));
					if (((ZoneInfoChangeNotify)(this)).HasAntiData)
					{
						num = 3;
						continue;
					}
					goto IL_032d;
				case 16:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 22:
					num2 = ExprUtility.Xor((num2), (((ZoneInfoChangeNotify)(this)).FcmInfo.GetHashCode()));
					goto IL_00c8;
				case 8:
					num2 ^= ((ZoneInfoChangeNotify)(this)).InquiryRewardInfo.GetHashCode();
					goto IL_02a2;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneInfoChangeNotify)(this)).Source != 0)
					{
						num = 15;
						continue;
					}
					goto IL_01aa;
				case 20:
					num2 ^= redPointList_.GetHashCode();
					if (friendInfo_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_0394;
				case 13:
					num2 ^= ((ZoneInfoChangeNotify)(this)).RoomInfo.GetHashCode();
					goto IL_00ff;
				case 14:
					num2 ^= ((ZoneInfoChangeNotify)(this)).MailInfo.GetHashCode();
					goto IL_0371;
				case 18:
					if (fcmInfo_ != null)
					{
						num = 22;
						continue;
					}
					goto IL_00c8;
				case 12:
					num2 = ExprUtility.Xor((num2), (actDataList_.GetHashCode()));
					if (cultivateInfo_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_0466;
				case 4:
					num2 ^= newSystemStoryList_.GetHashCode();
					if (inquiryRewardInfo_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_02a2;
				case 17:
					num2 = ExprUtility.Xor((num2), (itemUseRecord_.GetHashCode()));
					num2 = ExprUtility.Xor((num2), (itemNotify_.GetHashCode()));
					num2 = ExprUtility.Xor((num2), (ipBilibiliStatusList_.GetHashCode()));
					if (((ZoneInfoChangeNotify)(this)).HasCanUnlockScriptId)
					{
						num = 19;
						continue;
					}
					goto IL_042a;
				case 15:
					num2 ^= ((ZoneInfoChangeNotify)(this)).Source.GetHashCode();
					goto IL_01aa;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneInfoChangeNotify)(this)).FriendInfo.GetHashCode()));
					goto IL_0394;
				case 6:
					num2 ^= ((ZoneInfoChangeNotify)(this)).CultivateInfo.GetHashCode();
					goto IL_0466;
				case 2:
					num2 ^= achieveList_.GetHashCode();
					if (videoKeyInfo_ != null)
					{
						num = 10;
						continue;
					}
					goto IL_03aa;
				case 21:
					num2 ^= systemInfoList_.GetHashCode();
					if (mailInfo_ != null)
					{
						num = 14;
						continue;
					}
					goto IL_0371;
				case 9:
					if (playerInfo_ != null)
					{
						num = 23;
						continue;
					}
					goto IL_00f4;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 23:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneInfoChangeNotify)(this)).PlayerInfo.GetHashCode()));
						goto IL_00f4;
					}
					IL_00ff:
					num = 11;
					continue;
					IL_00f4:
					num = 17;
					continue;
					IL_03aa:
					num = 16;
					continue;
					IL_0466:
					num = 4;
					continue;
					IL_032d:
					num = 12;
					continue;
					IL_0371:
					num = 18;
					continue;
					IL_0394:
					num = 5;
					continue;
					IL_042a:
					num = 21;
					continue;
					IL_01aa:
					num = 9;
					continue;
					IL_02a2:
					num = 2;
					continue;
					IL_00c8:
					num = 20;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public override string ToString()
		{
			return JsonFormatter.ToDiagnosticString((IMessage)(this));
		}

		[DebuggerNonUserCode]
		public void WriteTo(CodedOutputStream output)
		{
			((CodedOutputStream)(output)).WriteRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
						goto __obf_state_519_default;
			__obf_state_519_3:
				((RepeatedField<ZoneActDataItemMsg>)(actDataList_)).WriteTo(ref output, (FieldCodec<ZoneActDataItemMsg>)(_repeated_actDataList_codec));
				if (cultivateInfo_ != null)
				{
					goto __obf_state_519_9;
				}
				goto IL_057b;
			__obf_state_519_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((568831901), (568831959)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneInfoChangeNotify)(this)).FcmInfo));
				goto IL_02dd;
			__obf_state_519_default:
				if (((ZoneInfoChangeNotify)(this)).Source != 0)
				{
					goto __obf_state_519_15;
				}
				goto IL_00b5;
			__obf_state_519_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneInfoChangeNotify)(this)).FriendInfo));
				goto IL_0565;
			__obf_state_519_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(154))), (((byte)3)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneInfoChangeNotify)(this)).VideoKeyInfo));
				goto IL_0537;
			__obf_state_519_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_519_18:
				((RepeatedField<NewbieGuideMsg>)(newbieGuideList_)).WriteTo(ref output, (FieldCodec<NewbieGuideMsg>)(_repeated_newbieGuideList_codec));
				((RepeatedField<ZoneTaskDataItemMsg>)(taskDataList_)).WriteTo(ref output, (FieldCodec<ZoneTaskDataItemMsg>)(_repeated_taskDataList_codec));
				((RepeatedField<PlayerVtuberIpCharacterInfoMsg>)(vtuberIpcharacterList_)).WriteTo(ref output, (FieldCodec<PlayerVtuberIpCharacterInfoMsg>)(_repeated_vtuberIpcharacterList_codec));
				if (((ZoneInfoChangeNotify)(this)).HasAntiData)
				{
					goto __obf_state_519_6;
				}
				goto IL_00aa;
			__obf_state_519_14:
				((RepeatedField<ZoneChatInfoMsg>)(chatInfoList_)).WriteTo(ref output, (FieldCodec<ZoneChatInfoMsg>)(_repeated_chatInfoList_codec));
				if (roomInfo_ != null)
				{
					goto __obf_state_519_2;
				}
				goto IL_0411;
			__obf_state_519_5:
				if (playerInfo_ != null)
				{
					goto __obf_state_519_23;
				}
				goto IL_009f;
			__obf_state_519_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneInfoChangeNotify)(this)).Source));
				goto IL_00b5;
			__obf_state_519_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneInfoChangeNotify)(this)).InquiryRewardInfo));
				goto IL_04bf;
			__obf_state_519_21:
				((RepeatedField<IntKV>)(itemUseRecord_)).WriteTo(ref output, (FieldCodec<IntKV>)(_repeated_itemUseRecord_codec));
				((RepeatedField<ItemMsg>)(itemNotify_)).WriteTo(ref output, (FieldCodec<ItemMsg>)(_repeated_itemNotify_codec));
				((RepeatedField<IpChatacterBiliBiliStatusMsg>)(ipBilibiliStatusList_)).WriteTo(ref output, (FieldCodec<IpChatacterBiliBiliStatusMsg>)(_repeated_ipBilibiliStatusList_codec));
				if (((ZoneInfoChangeNotify)(this)).HasCanUnlockScriptId)
				{
					goto __obf_state_519_12;
				}
				goto IL_0199;
			__obf_state_519_4:
				if (fcmInfo_ != null)
				{
					goto __obf_state_519_19;
				}
				goto IL_02dd;
			__obf_state_519_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)66)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneInfoChangeNotify)(this)).MailInfo));
				goto IL_0117;
			__obf_state_519_1:
				if (_unknownFields != null)
				{
					goto __obf_state_519_0;
				}
				return;
			__obf_state_519_8:
				((RepeatedField<ZoneSystemStoryItem>)(newSystemStoryList_)).WriteTo(ref output, (FieldCodec<ZoneSystemStoryItem>)(_repeated_newSystemStoryList_codec));
				if (inquiryRewardInfo_ != null)
				{
					goto __obf_state_519_13;
				}
				goto IL_04bf;
			__obf_state_519_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)106)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneInfoChangeNotify)(this)).RoomInfo));
				goto IL_0411;
			__obf_state_519_16:
				((RepeatedField<PlayerSystemStatusInfoMsg>)(systemInfoList_)).WriteTo(ref output, (FieldCodec<PlayerSystemStatusInfoMsg>)(_repeated_systemInfoList_codec));
				if (mailInfo_ != null)
				{
					goto __obf_state_519_11;
				}
				goto IL_0117;
			__obf_state_519_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(154))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneInfoChangeNotify)(this)).CultivateInfo));
				goto IL_057b;
			__obf_state_519_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneInfoChangeNotify)(this)).PlayerInfo));
				goto IL_009f;
			__obf_state_519_10:
				((RepeatedField<ZoneRedPoint>)(redPointList_)).WriteTo(ref output, (FieldCodec<ZoneRedPoint>)(_repeated_redPointList_codec));
				if (friendInfo_ != null)
				{
					goto __obf_state_519_7;
				}
				goto IL_0565;
			__obf_state_519_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x17CF41DD ^ 399458647))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneInfoChangeNotify)(this)).AntiData));
				goto IL_00aa;
			__obf_state_519_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneInfoChangeNotify)(this)).CanUnlockScriptId));
				goto IL_0199;
			__obf_state_519_22:
				{
					((RepeatedField<ZoneAchievementInfo>)(achieveList_)).WriteTo(ref output, (FieldCodec<ZoneAchievementInfo>)(_repeated_achieveList_codec));
					if (videoKeyInfo_ != null)
					{
						goto __obf_state_519_17;
					}
					goto IL_0537;
				}
			IL_0537:
				goto __obf_state_519_1;
			IL_0565:
				goto __obf_state_519_14;
			IL_0117:
				goto __obf_state_519_4;
			IL_057b:
				goto __obf_state_519_8;
			IL_00b5:
				goto __obf_state_519_5;
			IL_0199:
				goto __obf_state_519_16;
			IL_04bf:
				goto __obf_state_519_22;
			IL_009f:
				goto __obf_state_519_21;
			IL_02dd:
				goto __obf_state_519_10;
			IL_0411:
				goto __obf_state_519_18;
			IL_00aa:
				goto __obf_state_519_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 += ((RepeatedField<IntKV>)(itemUseRecord_)).CalculateSize((FieldCodec<IntKV>)(_repeated_itemUseRecord_codec));
					num2 += ((RepeatedField<ItemMsg>)(itemNotify_)).CalculateSize((FieldCodec<ItemMsg>)(_repeated_itemNotify_codec));
					num2 += ((RepeatedField<IpChatacterBiliBiliStatusMsg>)(ipBilibiliStatusList_)).CalculateSize((FieldCodec<IpChatacterBiliBiliStatusMsg>)(_repeated_ipBilibiliStatusList_codec));
					if (((ZoneInfoChangeNotify)(this)).HasCanUnlockScriptId)
					{
						num = 16;
						continue;
					}
					goto IL_00fd;
				case 14:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneInfoChangeNotify)(this)).Source))));
					goto IL_0181;
				case 8:
					num2 = ExprUtility.Add((num2), (((RepeatedField<NewbieGuideMsg>)(newbieGuideList_)).CalculateSize((FieldCodec<NewbieGuideMsg>)(_repeated_newbieGuideList_codec))));
					num2 += ((RepeatedField<ZoneTaskDataItemMsg>)(taskDataList_)).CalculateSize((FieldCodec<ZoneTaskDataItemMsg>)(_repeated_taskDataList_codec));
					num2 += ((RepeatedField<PlayerVtuberIpCharacterInfoMsg>)(vtuberIpcharacterList_)).CalculateSize((FieldCodec<PlayerVtuberIpCharacterInfoMsg>)(_repeated_vtuberIpcharacterList_codec));
					if (((ZoneInfoChangeNotify)(this)).HasAntiData)
					{
						num = 23;
						continue;
					}
					goto IL_0108;
				case 15:
					num2 += ((RepeatedField<ZoneActDataItemMsg>)(actDataList_)).CalculateSize((FieldCodec<ZoneActDataItemMsg>)(_repeated_actDataList_codec));
					if (cultivateInfo_ != null)
					{
						num = 19;
						continue;
					}
					goto IL_037b;
				case 9:
					num2 += ((RepeatedField<ZoneChatInfoMsg>)(chatInfoList_)).CalculateSize((FieldCodec<ZoneChatInfoMsg>)(_repeated_chatInfoList_codec));
					if (roomInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_034d;
				case 0:
					num2 = ExprUtility.Add((num2), (((RepeatedField<PlayerSystemStatusInfoMsg>)(systemInfoList_)).CalculateSize((FieldCodec<PlayerSystemStatusInfoMsg>)(_repeated_systemInfoList_codec))));
					if (mailInfo_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_027f;
				case 13:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 17:
					num2 += ((RepeatedField<ZoneRedPoint>)(redPointList_)).CalculateSize((FieldCodec<ZoneRedPoint>)(_repeated_redPointList_codec));
					if (friendInfo_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_05b0;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneInfoChangeNotify)(this)).FcmInfo))))));
					goto IL_031c;
				case 11:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneInfoChangeNotify)(this)).PlayerInfo))))));
					goto IL_0428;
				case 2:
					if (_unknownFields != null)
					{
						num = 13;
						continue;
					}
					break;
				case 23:
					num2 += 2 + CodedOutputStream.ComputeStringSize((string)(((ZoneInfoChangeNotify)(this)).AntiData));
					goto IL_0108;
				default:
					num2 = 0;
					if (((ZoneInfoChangeNotify)(this)).Source != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0181;
				case 18:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneInfoChangeNotify)(this)).VideoKeyInfo))));
					goto IL_0391;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneInfoChangeNotify)(this)).MailInfo))));
					goto IL_027f;
				case 12:
					if (fcmInfo_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_031c;
				case 16:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneInfoChangeNotify)(this)).CanUnlockScriptId))))));
					goto IL_00fd;
				case 21:
					if (playerInfo_ != null)
					{
						num = 11;
						continue;
					}
					goto IL_0428;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneInfoChangeNotify)(this)).RoomInfo));
					goto IL_034d;
				case 19:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneInfoChangeNotify)(this)).CultivateInfo))))));
					goto IL_037b;
				case 10:
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneSystemStoryItem>)(newSystemStoryList_)).CalculateSize((FieldCodec<ZoneSystemStoryItem>)(_repeated_newSystemStoryList_codec))));
					if (inquiryRewardInfo_ != null)
					{
						num = 20;
						continue;
					}
					goto IL_0327;
				case 22:
					num2 += ((RepeatedField<ZoneAchievementInfo>)(achieveList_)).CalculateSize((FieldCodec<ZoneAchievementInfo>)(_repeated_achieveList_codec));
					if (videoKeyInfo_ != null)
					{
						num = 18;
						continue;
					}
					goto IL_0391;
				case 20:
					num2 += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneInfoChangeNotify)(this)).InquiryRewardInfo));
					goto IL_0327;
				case 7:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneInfoChangeNotify)(this)).FriendInfo))));
						goto IL_05b0;
					}
					IL_034d:
					num = 8;
					continue;
					IL_0327:
					num = 22;
					continue;
					IL_037b:
					num = 10;
					continue;
					IL_0391:
					num = 2;
					continue;
					IL_00fd:
					num = 0;
					continue;
					IL_0428:
					num = 5;
					continue;
					IL_031c:
					num = 17;
					continue;
					IL_0108:
					num = 15;
					continue;
					IL_05b0:
					num = 9;
					continue;
					IL_027f:
					num = 12;
					continue;
					IL_0181:
					num = 21;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneInfoChangeNotify other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_520_default;
			__obf_state_520_33:
				if (videoKeyInfo_ == null)
				{
					goto __obf_state_520_36;
				}
				goto IL_047e;
			__obf_state_520_37:
				((ZoneFcmInfoMsg)(((ZoneInfoChangeNotify)(this)).FcmInfo)).MergeFrom((ZoneFcmInfoMsg)(((ZoneInfoChangeNotify)(other)).FcmInfo));
				goto IL_0632;
			__obf_state_520_34:
				((ZoneInfoChangeNotify)(this)).RoomInfo = (ZoneRoomInfoMsg)(new ZoneRoomInfoMsg());
				goto IL_011f;
			__obf_state_520_12:
				if (playerInfo_ == null)
				{
					goto __obf_state_520_6;
				}
				goto IL_0473;
			__obf_state_520_13:
				if (fcmInfo_ == null)
				{
					goto __obf_state_520_24;
				}
				goto IL_0147;
			__obf_state_520_5:
				if (inquiryRewardInfo_ == null)
				{
					goto __obf_state_520_15;
				}
				goto IL_0376;
			__obf_state_520_20:
				((ZoneInfoChangeNotify)(this)).MailInfo = (ZoneMailInfoMsg)(new ZoneMailInfoMsg());
				goto IL_01df;
			__obf_state_520_31:
				((ZoneInfoChangeNotify)(this)).Source = (((ZoneInfoChangeNotify)(other)).Source);
				goto IL_0230;
			__obf_state_520_19:
				((ZoneFriendInfoMsg)(((ZoneInfoChangeNotify)(this)).FriendInfo)).MergeFrom((ZoneFriendInfoMsg)(((ZoneInfoChangeNotify)(other)).FriendInfo));
				goto IL_06aa;
			__obf_state_520_10:
				if (mailInfo_ == null)
				{
					goto __obf_state_520_20;
				}
				goto IL_01df;
			__obf_state_520_11:
				if (other.playerInfo_ != null)
				{
					goto __obf_state_520_12;
				}
				goto IL_015d;
			__obf_state_520_21:
				((ZoneCultivatInfoMsg)(((ZoneInfoChangeNotify)(this)).CultivateInfo)).MergeFrom((ZoneCultivatInfoMsg)(((ZoneInfoChangeNotify)(other)).CultivateInfo));
				goto IL_04f1;
			__obf_state_520_25:
				if (cultivateInfo_ == null)
				{
					goto __obf_state_520_0;
				}
				goto IL_05af;
			__obf_state_520_24:
				((ZoneInfoChangeNotify)(this)).FcmInfo = (ZoneFcmInfoMsg)(new ZoneFcmInfoMsg());
				goto IL_0147;
			__obf_state_520_28:
				if (friendInfo_ == null)
				{
					goto __obf_state_520_16;
				}
				goto IL_04e6;
			__obf_state_520_1:
				((ZoneInfoChangeNotify)(this)).AntiData = (string)(((ZoneInfoChangeNotify)(other)).AntiData);
				goto IL_03a7;
			__obf_state_520_23:
				((PlayerInfoChangeMsg)(((ZoneInfoChangeNotify)(this)).PlayerInfo)).MergeFrom((PlayerInfoChangeMsg)(((ZoneInfoChangeNotify)(other)).PlayerInfo));
				goto IL_015d;
			__obf_state_520_14:
				((RepeatedField<NewbieGuideMsg>)(newbieGuideList_)).Add((IEnumerable<NewbieGuideMsg>)(other.newbieGuideList_));
				((RepeatedField<ZoneTaskDataItemMsg>)(taskDataList_)).Add((IEnumerable<ZoneTaskDataItemMsg>)(other.taskDataList_));
				((RepeatedField<PlayerVtuberIpCharacterInfoMsg>)(vtuberIpcharacterList_)).Add((IEnumerable<PlayerVtuberIpCharacterInfoMsg>)(other.vtuberIpcharacterList_));
				if (((ZoneInfoChangeNotify)(other)).HasAntiData)
				{
					goto __obf_state_520_1;
				}
				goto IL_03a7;
			__obf_state_520_7:
				((ZoneMailInfoMsg)(((ZoneInfoChangeNotify)(this)).MailInfo)).MergeFrom((ZoneMailInfoMsg)(((ZoneInfoChangeNotify)(other)).MailInfo));
				goto IL_020f;
			__obf_state_520_27:
				((RepeatedField<ZoneAchievementInfo>)(achieveList_)).Add((IEnumerable<ZoneAchievementInfo>)(other.achieveList_));
				if (other.videoKeyInfo_ != null)
				{
					goto __obf_state_520_33;
				}
				goto IL_05fa;
			__obf_state_520_38:
				((RepeatedField<PlayerSystemStatusInfoMsg>)(systemInfoList_)).Add((IEnumerable<PlayerSystemStatusInfoMsg>)(other.systemInfoList_));
				if (other.mailInfo_ != null)
				{
					goto __obf_state_520_10;
				}
				goto IL_020f;
			__obf_state_520_8:
				((RepeatedField<ZoneActDataItemMsg>)(actDataList_)).Add((IEnumerable<ZoneActDataItemMsg>)(other.actDataList_));
				if (other.cultivateInfo_ != null)
				{
					goto __obf_state_520_25;
				}
				goto IL_04f1;
			__obf_state_520_16:
				((ZoneInfoChangeNotify)(this)).FriendInfo = (ZoneFriendInfoMsg)(new ZoneFriendInfoMsg());
				goto IL_04e6;
			__obf_state_520_4:
				if (other.fcmInfo_ != null)
				{
					goto __obf_state_520_13;
				}
				goto IL_0632;
			__obf_state_520_6:
				((ZoneInfoChangeNotify)(this)).PlayerInfo = (PlayerInfoChangeMsg)(new PlayerInfoChangeMsg());
				goto IL_0473;
			__obf_state_520_0:
				((ZoneInfoChangeNotify)(this)).CultivateInfo = (ZoneCultivatInfoMsg)(new ZoneCultivatInfoMsg());
				goto IL_05af;
			__obf_state_520_22:
				((RepeatedField<ZoneChatInfoMsg>)(chatInfoList_)).Add((IEnumerable<ZoneChatInfoMsg>)(other.chatInfoList_));
				if (other.roomInfo_ != null)
				{
					goto __obf_state_520_29;
				}
				goto IL_0152;
			__obf_state_520_29:
				if (roomInfo_ == null)
				{
					goto __obf_state_520_34;
				}
				goto IL_011f;
			__obf_state_520_3:
				((RepeatedField<ZoneSystemStoryItem>)(newSystemStoryList_)).Add((IEnumerable<ZoneSystemStoryItem>)(other.newSystemStoryList_));
				if (other.inquiryRewardInfo_ != null)
				{
					goto __obf_state_520_5;
				}
				goto IL_067a;
			__obf_state_520_17:
				((RepeatedField<ZoneRedPoint>)(redPointList_)).Add((IEnumerable<ZoneRedPoint>)(other.redPointList_));
				if (other.friendInfo_ != null)
				{
					goto __obf_state_520_28;
				}
				goto IL_06aa;
			__obf_state_520_default:
				if (((ZoneInfoChangeNotify)(other)).Source != 0)
				{
					goto __obf_state_520_31;
				}
				goto IL_0230;
			__obf_state_520_26:
				((RepeatedField<IntKV>)(itemUseRecord_)).Add((IEnumerable<IntKV>)(other.itemUseRecord_));
				((RepeatedField<ItemMsg>)(itemNotify_)).Add((IEnumerable<ItemMsg>)(other.itemNotify_));
				((RepeatedField<IpChatacterBiliBiliStatusMsg>)(ipBilibiliStatusList_)).Add((IEnumerable<IpChatacterBiliBiliStatusMsg>)(other.ipBilibiliStatusList_));
				if (((ZoneInfoChangeNotify)(other)).HasCanUnlockScriptId)
				{
					goto __obf_state_520_32;
				}
				goto IL_021a;
			__obf_state_520_15:
				((ZoneInfoChangeNotify)(this)).InquiryRewardInfo = (ZoneCultivateInquiryRewardInfo)(new ZoneCultivateInquiryRewardInfo());
				goto IL_0376;
			__obf_state_520_36:
				((ZoneInfoChangeNotify)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
				goto IL_047e;
			__obf_state_520_30:
				((ZoneCultivateInquiryRewardInfo)(((ZoneInfoChangeNotify)(this)).InquiryRewardInfo)).MergeFrom((ZoneCultivateInquiryRewardInfo)(((ZoneInfoChangeNotify)(other)).InquiryRewardInfo));
				goto IL_067a;
			__obf_state_520_35:
				((VideoSecretKeyInfoMsg)(((ZoneInfoChangeNotify)(this)).VideoKeyInfo)).MergeFrom((VideoSecretKeyInfoMsg)(((ZoneInfoChangeNotify)(other)).VideoKeyInfo));
				goto IL_05fa;
			__obf_state_520_32:
				((ZoneInfoChangeNotify)(this)).CanUnlockScriptId = (((ZoneInfoChangeNotify)(other)).CanUnlockScriptId);
				goto IL_021a;
			__obf_state_520_18:
				((ZoneRoomInfoMsg)(((ZoneInfoChangeNotify)(this)).RoomInfo)).MergeFrom((ZoneRoomInfoMsg)(((ZoneInfoChangeNotify)(other)).RoomInfo));
				goto IL_0152;
			__obf_state_520_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0230:
				goto __obf_state_520_11;
			IL_021a:
				goto __obf_state_520_38;
			IL_01df:
				goto __obf_state_520_7;
			IL_067a:
				goto __obf_state_520_27;
			IL_0632:
				goto __obf_state_520_17;
			IL_0376:
				goto __obf_state_520_30;
			IL_0152:
				goto __obf_state_520_14;
			IL_0147:
				goto __obf_state_520_37;
			IL_05fa:
				goto __obf_state_520_2;
			IL_020f:
				goto __obf_state_520_4;
			IL_047e:
				goto __obf_state_520_35;
			IL_03a7:
				goto __obf_state_520_8;
			IL_0473:
				goto __obf_state_520_23;
			IL_04e6:
				goto __obf_state_520_19;
			IL_05af:
				goto __obf_state_520_21;
			IL_04f1:
				goto __obf_state_520_3;
			IL_011f:
				goto __obf_state_520_18;
			IL_015d:
				goto __obf_state_520_26;
			IL_06aa:
				goto __obf_state_520_22;


		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			uint num2 = default;
			while (true)
			{
				int num = 37;
				while (true)
				{
					switch (num)
					{
					case 10:
						if (num2 != (uint)66)
						{
							goto IL_0625;
						}
						num = 70;
						continue;
					case 13:
						num = ((num2 != (uint)106) ? 25 : 50);
						continue;
					case 49:
						num = ((num2 != (uint)(122)) ? 43 : 52);
						continue;
					case 18:
						((RepeatedField<ZoneActDataItemMsg>)(actDataList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneActDataItemMsg>)(_repeated_actDataList_codec));
						break;
					case 65:
						num = ((num2 != (uint)34) ? 29 : 39);
						continue;
					case 48:
						((ZoneInfoChangeNotify)(this)).InquiryRewardInfo = (ZoneCultivateInquiryRewardInfo)(new ZoneCultivateInquiryRewardInfo());
						goto IL_0257;
					case 42:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneInfoChangeNotify)(this)).MailInfo));
						break;
					case 60:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneInfoChangeNotify)(this)).CultivateInfo));
						break;
					case 69:
						((ZoneInfoChangeNotify)(this)).FcmInfo = (ZoneFcmInfoMsg)(new ZoneFcmInfoMsg());
						goto IL_0455;
					case 14:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneInfoChangeNotify)(this)).RoomInfo));
						break;
					case 35:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneInfoChangeNotify)(this)).FriendInfo));
						break;
					case 70:
						if (mailInfo_ == null)
						{
							num = 22;
							continue;
						}
						goto IL_0168;
					case 44:
						num = ((num2 == (uint)(154)) ? 34 : 0);
						continue;
					case 32:
						num = ((num2 != (uint)(178)) ? 46 : 21);
						continue;
					case 66:
						num = ((num2 != (uint)8) ? 16 : 2);
						continue;
					case 38:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneInfoChangeNotify)(this)).VideoKeyInfo));
						break;
					case 15:
						((RepeatedField<NewbieGuideMsg>)(newbieGuideList_)).AddEntriesFrom(ref input, (FieldCodec<NewbieGuideMsg>)(_repeated_newbieGuideList_codec));
						break;
					case 8:
						((RepeatedField<ZoneChatInfoMsg>)(chatInfoList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneChatInfoMsg>)(_repeated_chatInfoList_codec));
						break;
					case 34:
						if (cultivateInfo_ == null)
						{
							num = 23;
							continue;
						}
						goto IL_0553;
					case 25:
						if (num2 != (uint)(114))
						{
							goto IL_0625;
						}
						num = 15;
						continue;
					case 45:
						num = ((num2 <= (uint)(114)) ? 28 : 49);
						continue;
					case 20:
						if (num2 != (uint)90)
						{
							goto IL_0625;
						}
						num = 33;
						continue;
					case 16:
						if (num2 != (uint)18)
						{
							goto IL_0625;
						}
						num = 1;
						continue;
					case 37:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 26;
						continue;
					case 41:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneInfoChangeNotify)(this)).PlayerInfo));
						break;
					case 56:
						((RepeatedField<IntKV>)(itemUseRecord_)).AddEntriesFrom(ref input, (FieldCodec<IntKV>)(_repeated_itemUseRecord_codec));
						break;
					case 53:
						num = ((num2 <= (uint)66) ? 3 : 30);
						continue;
					case 52:
						((RepeatedField<ZoneTaskDataItemMsg>)(taskDataList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneTaskDataItemMsg>)(_repeated_taskDataList_codec));
						break;
					case 51:
						num = ((num2 == (uint)(146)) ? 18 : 44);
						continue;
					case 28:
						num = ((num2 == (uint)98) ? 8 : 13);
						continue;
					case 54:
						num = ((num2 > (uint)(0x17CF41DD ^ 399458647)) ? 47 : 45);
						continue;
					case 5:
						if (videoKeyInfo_ == null)
						{
							num = 24;
							continue;
						}
						goto IL_07c5;
					case 33:
						if (friendInfo_ == null)
						{
							num = 19;
							continue;
						}
						goto IL_07f0;
					case 22:
						((ZoneInfoChangeNotify)(this)).MailInfo = (ZoneMailInfoMsg)(new ZoneMailInfoMsg());
						goto IL_0168;
					case 1:
						if (playerInfo_ == null)
						{
							num = 59;
							continue;
						}
						goto IL_07db;
					case 3:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 17 : 6);
						continue;
					case 7:
						((RepeatedField<ZoneSystemStoryItem>)(newSystemStoryList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneSystemStoryItem>)(_repeated_newSystemStoryList_codec));
						break;
					case 0:
						if (num2 != (uint)162)
						{
							goto IL_0625;
						}
						num = 7;
						continue;
					case 30:
						num = ((num2 != (uint)(0x21E7AF9D ^ 568831959)) ? 4 : 27);
						continue;
					case 29:
						if (num2 == (uint)(42))
						{
							num = 67;
							continue;
						}
						goto IL_0625;
					case 4:
						num = ((num2 != (uint)82) ? 20 : 12);
						continue;
					case 58:
						((ZoneInfoChangeNotify)(this)).AntiData = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 6:
						((ZoneInfoChangeNotify)(this)).CanUnlockScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						((RepeatedField<ZoneRedPoint>)(redPointList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneRedPoint>)(_repeated_redPointList_codec));
						break;
					case 21:
						((RepeatedField<ZoneAchievementInfo>)(achieveList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneAchievementInfo>)(_repeated_achieveList_codec));
						break;
					case 67:
						((RepeatedField<IpChatacterBiliBiliStatusMsg>)(ipBilibiliStatusList_)).AddEntriesFrom(ref input, (FieldCodec<IpChatacterBiliBiliStatusMsg>)(_repeated_ipBilibiliStatusList_codec));
						break;
					case 43:
						num = ((num2 != (uint)(130)) ? 11 : 36);
						continue;
					case 62:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneInfoChangeNotify)(this)).FcmInfo));
						break;
					case 11:
						if (num2 != (uint)ExprUtility.Xor((399458781), (399458647)))
						{
							goto IL_0625;
						}
						num = 58;
						continue;
					case 9:
						((ZoneInfoChangeNotify)(this)).RoomInfo = (ZoneRoomInfoMsg)(new ZoneRoomInfoMsg());
						goto IL_0729;
					case 59:
						((ZoneInfoChangeNotify)(this)).PlayerInfo = (PlayerInfoChangeMsg)(new PlayerInfoChangeMsg());
						goto IL_07db;
					default:
						num = ((num2 <= (uint)90) ? 64 : 54);
						continue;
					case 27:
						if (fcmInfo_ == null)
						{
							num = 69;
							continue;
						}
						goto IL_0455;
					case 23:
						((ZoneInfoChangeNotify)(this)).CultivateInfo = (ZoneCultivatInfoMsg)(new ZoneCultivatInfoMsg());
						goto IL_0553;
					case 39:
						((RepeatedField<ItemMsg>)(itemNotify_)).AddEntriesFrom(ref input, (FieldCodec<ItemMsg>)(_repeated_itemNotify_codec));
						break;
					case 47:
						num = ((num2 > (uint)162) ? 57 : 51);
						continue;
					case 64:
						num = ((num2 > (uint)ExprUtility.Add((-890109571), (890109613))) ? 53 : 31);
						continue;
					case 57:
						num = ((num2 == (uint)170) ? 40 : 32);
						continue;
					case 55:
						num = ((num2 == (uint)(26)) ? 56 : 65);
						continue;
					case 68:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneInfoChangeNotify)(this)).InquiryRewardInfo));
						break;
					case 31:
						num = ((num2 > (uint)18) ? 55 : 66);
						continue;
					case 63:
						((RepeatedField<PlayerSystemStatusInfoMsg>)(systemInfoList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerSystemStatusInfoMsg>)(_repeated_systemInfoList_codec));
						break;
					case 19:
						((ZoneInfoChangeNotify)(this)).FriendInfo = (ZoneFriendInfoMsg)(new ZoneFriendInfoMsg());
						goto IL_07f0;
					case 46:
						if (num2 == (uint)(410))
						{
							num = 5;
							continue;
						}
						goto IL_0625;
					case 36:
						((RepeatedField<PlayerVtuberIpCharacterInfoMsg>)(vtuberIpcharacterList_)).AddEntriesFrom(ref input, (FieldCodec<PlayerVtuberIpCharacterInfoMsg>)(_repeated_vtuberIpcharacterList_codec));
						break;
					case 50:
						if (roomInfo_ == null)
						{
							num = 9;
							continue;
						}
						goto IL_0729;
					case 40:
						if (inquiryRewardInfo_ == null)
						{
							num = 48;
							continue;
						}
						goto IL_0257;
					case 17:
						num = ((num2 != (uint)ExprUtility.Multiply((1449687789), (-2044524574))) ? 10 : 63);
						continue;
					case 2:
						((ZoneInfoChangeNotify)(this)).Source = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 24:
						((ZoneInfoChangeNotify)(this)).VideoKeyInfo = (VideoSecretKeyInfoMsg)(new VideoSecretKeyInfoMsg());
						goto IL_07c5;
					case 61:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_0168:
						num = 42;
						continue;
						IL_0729:
						num = 14;
						continue;
						IL_0455:
						num = 62;
						continue;
						IL_0553:
						num = 60;
						continue;
						IL_0257:
						num = 68;
						continue;
						IL_07db:
						num = 41;
						continue;
						IL_07f0:
						num = 35;
						continue;
						IL_07c5:
						num = 38;
						continue;
						IL_0625:
						num = 61;
						continue;
					}
					break;
				}
			}
		}
	}
}
