namespace GUA.MSDK
{
	public class DataConverter
	{
		public static GUABaseResult ConvertToGUA(MSDKBaseRet ret, GUABaseResult baseResult = null)
		{
			if (ret == null)
			{
				return null;
			}
			if (baseResult == null)
			{
				baseResult = new GUABaseResult();
			}
			baseResult.MethodId = (int)ConvertToGUA((MSDKMethodNameID)ret.MethodNameId);
			baseResult.ExtraJson = ret.ExtraJson;
			baseResult.RetCode = ret.RetCode;
			baseResult.RetMsg = ret.RetMsg;
			baseResult.ThirdCode = ret.ThirdCode;
			baseResult.ThirdMsg = ret.ThirdMsg;
			return baseResult;
		}

		public static GUAMethodID ConvertToGUA(MSDKMethodNameID msdkMethodNameID)
		{
			return msdkMethodNameID switch
			{
				MSDKMethodNameID.MSDK_LOGIN_AUTOLOGIN => GUAMethodID.GUA_ACCOUNT_AUTOLOGIN, 
				MSDKMethodNameID.MSDK_LOGIN_LOGIN => GUAMethodID.GUA_ACCOUNT_LOGIN, 
				MSDKMethodNameID.MSDK_LOGIN_BIND => GUAMethodID.GUA_ACCOUNT_BIND, 
				MSDKMethodNameID.MSDK_LOGIN_GETLOGINRESULT => GUAMethodID.GUA_ACCOUNT_GET_LOGIN_RESULT, 
				MSDKMethodNameID.MSDK_LOGIN_SWITCHUSER => GUAMethodID.GUA_ACCOUNT_SWITCH_USER, 
				MSDKMethodNameID.MSDK_LOGIN_QUERYUSERINFO => GUAMethodID.GUA_ACCOUNT_QUERY_USER_INFO, 
				MSDKMethodNameID.MSDK_LOGIN_LOGOUT => GUAMethodID.GUA_ACCOUNT_LOGOUT, 
				MSDKMethodNameID.MSDK_LOGIN_LOGINWITHCONFIRMCODE => GUAMethodID.GUA_ACCOUNT_LOGIN_WITH_CONFIRM_CODE, 
				MSDKMethodNameID.MSDK_LOGIN_WAKEUP => GUAMethodID.GUA_ACCOUNT_WAKEUP, 
				MSDKMethodNameID.MSDK_LOGIN_SCHEME => GUAMethodID.GUA_ACCOUNT_SCHEME, 
				MSDKMethodNameID.MSDK_LOGIN_RESETGUEST => GUAMethodID.GUA_ACCOUNT_RESET_GUEST, 
				MSDKMethodNameID.MSDK_LOGIN_CANBIND => GUAMethodID.GUA_ACCOUNT_CAN_BIND, 
				MSDKMethodNameID.MSDK_ACCOUNT_VERIFY_CODE => GUAMethodID.GUA_ACCOUNT_REQUEST_VERIFY_CODE, 
				MSDKMethodNameID.MSDK_ACCOUNT_RESET_PASSWORD => GUAMethodID.GUA_ACCOUNT_RESET_PASSWORD, 
				MSDKMethodNameID.MSDK_ACCOUNT_MODIFY => GUAMethodID.GUA_ACCOUNT_MODIFY_ACCOUNT, 
				MSDKMethodNameID.MSDK_ACCOUNT_LOGIN_WITH_CODE => GUAMethodID.GUA_ACCOUNT_LOGIN_WITH_CODE, 
				MSDKMethodNameID.MSDK_ACCOUNT_REGISTER_STATUS => GUAMethodID.GUA_ACCOUNT_QUERY_REGISTER_STATUS, 
				MSDKMethodNameID.MSDK_ACCOUNT_VERIFY_CODE_STATUS => GUAMethodID.GUA_ACCOUNT_QUERY_VERIFY_CODE_STATUS, 
				MSDKMethodNameID.MSDK_ACCOUNT_GET_RECEIVE_EMAIL => GUAMethodID.GUA_ACCOUNT_QUERY_IS_RECEIVE_EMAIL, 
				MSDKMethodNameID.MSDK_LOGIN_LOGINUI => GUAMethodID.GUA_ACCOUNT_LAUNCH_ACCOUNT_UI, 
				MSDKMethodNameID.MSDK_LOGIN_CONNECT => GUAMethodID.GUA_ACCOUNT_CONNECT, 
				MSDKMethodNameID.MSDK_LOGIN_UNCONNECT => GUAMethodID.GUA_ACCOUNT_UNCONNECT, 
				MSDKMethodNameID.MSDK_LOGIN_GETCONNECTRESULT => GUAMethodID.GUA_ACCOUNT_GETCONNECTRESULT, 
				MSDKMethodNameID.MSDK_LOGIN_BINDUI => GUAMethodID.GUA_ACCOUNT_BINDUI, 
				MSDKMethodNameID.MSDK_LOGIN_QRCODE => GUAMethodID.GUA_ACCOUNT_QRCODE, 
				MSDKMethodNameID.MSDK_LOGIN_CHECK_UL => GUAMethodID.GUA_ACCOUNT_CHECK_UL, 
				MSDKMethodNameID.MSDK_LOGIN_CHECK_AND_LOGIN => GUAMethodID.GUA_ACCOUNT_CHECK_AND_LOGIN, 
				MSDKMethodNameID.MSDK_LOGIN_CHECK => GUAMethodID.GUA_ACCOUNT_CHECK, 
				MSDKMethodNameID.MSDK_LOGIN_BIND_WITH_CONFIRMCODE => GUAMethodID.GUA_ACCOUNT_BIND_WITH_CONFIRMCODE, 
				MSDKMethodNameID.MSDK_PERMISSION_AUTH => GUAMethodID.GUA_ACCOUNT_PERMISSION_AUTH, 
				MSDKMethodNameID.MSDK_CHANNEL_PERMISSION_AUTH => GUAMethodID.GUA_ACCOUNT_CHANNEL_PERMISSION_AUTH, 
				MSDKMethodNameID.MSDK_REAL_NAME => GUAMethodID.GUA_ACCOUNT_REAL_NAME, 
				MSDKMethodNameID.MSDK_FRIEND_SHARE => GUAMethodID.GUA_FRIEND_SHARE, 
				MSDKMethodNameID.MSDK_FRIEND_SEND_MESSAGE => GUAMethodID.GUA_FRIEND_SEND_MESSAGE, 
				MSDKMethodNameID.MSDK_FRIEND_QUERY_FRIEND => GUAMethodID.GUA_FRIEND_QUERY_FRIENDS, 
				MSDKMethodNameID.MSDK_FRIEND_ADD_FRIEND => GUAMethodID.GUA_FRIEND_ADD_FRIEND, 
				MSDKMethodNameID.MSDK_WEBVIEW_CLOSE => GUAMethodID.GUA_WEBVIEW_CLOSE_URL, 
				MSDKMethodNameID.MSDK_WEBVIEW_GET_ENCODE_URL => GUAMethodID.GUA_WEBVIEW_GET_ENCRYPT_URL, 
				MSDKMethodNameID.MSDK_WEBVIEW_JS_CALL => GUAMethodID.GUA_WEBVIEW_JS_CALL, 
				MSDKMethodNameID.MSDK_WEBVIEW_JS_SHARE => GUAMethodID.GUA_WEBVIEW_JS_SHARE, 
				MSDKMethodNameID.MSDK_WEBVIEW_JS_SEND_MESSAGE => GUAMethodID.GUA_WEBVIEW_JS_SEND_MESSAGE, 
				MSDKMethodNameID.MSDK_EMBEDDED_WEBVIEW_PROGRESS => GUAMethodID.GUA_WEBVIEW_EMBEDDED_PROGRESS, 
				MSDKMethodNameID.MSDK_PUSH_REGISTER_PUSH => GUAMethodID.GUA_PUSH_REGISTER, 
				MSDKMethodNameID.MSDK_PUSH_UNREGISTER_PUSH => GUAMethodID.GUA_PUSH_UNREGISTER, 
				MSDKMethodNameID.MSDK_PUSH_SET_TAG => GUAMethodID.GUA_PUSH_SET_TAG, 
				MSDKMethodNameID.MSDK_PUSH_DELETE_TAG => GUAMethodID.GUA_PUSH_DELETE_TAG, 
				MSDKMethodNameID.MSDK_PUSH_ADD_LOCAL_NOTIFICATION => GUAMethodID.GUA_PUSH_ADD_LOCAL_NOTIFICATION, 
				MSDKMethodNameID.MSDK_PUSH_CLEAR_LOCAL_NOTIFICATION => GUAMethodID.GUA_PUSH_CLEAR_LOCAL_NOTIFICATIONS, 
				MSDKMethodNameID.MSDK_PUSH_NOTIFICAITON_CALLBACK => GUAMethodID.GUA_PUSH_NOTIFICATION_CALLBACK, 
				MSDKMethodNameID.MSDK_PUSH_NOTIFICATION_SHOW => GUAMethodID.GUA_PUSH_NOTIFICATION_SHOW, 
				MSDKMethodNameID.MSDK_PUSH_NOTIFICATION_CLICK => GUAMethodID.GUA_PUSH_NOTIFICATION_CLICK, 
				MSDKMethodNameID.MSDK_PUSH_SET_ACCOUNT => GUAMethodID.GUA_PUSH_SET_ACCOUNT, 
				MSDKMethodNameID.MSDK_PUSH_DELETE_ACCOUNT => GUAMethodID.GUA_PUSH_DELETE_ACCOUNT, 
				MSDKMethodNameID.MSDK_NOTICE_LOAD_DATA => GUAMethodID.GUA_NOTICE_REQUEST_DATA, 
				MSDKMethodNameID.MSDK_TOOLS_OPEN_DEEPLINK => GUAMethodID.GUA_TOOLS_OPEN_DEEP_LINK, 
				MSDKMethodNameID.MSDK_TOOLS_CONVERT_SHORT_URL => GUAMethodID.GUA_TOOLS_CONVERT_SHORT_URL, 
				MSDKMethodNameID.MSDK_TOOLS_FREE_FLOW => GUAMethodID.GUA_TOOLS_FREE_FLOW, 
				MSDKMethodNameID.MSDK_TOOLS_RECOVER_GUEST => GUAMethodID.GUA_TOOLS_RECOVER_GUEST, 
				MSDKMethodNameID.MSDK_CRASH_CALLBACK_EXTRA_MESSAGE => GUAMethodID.GUA_ANALYTICS_CRASH_EXTRA_MESSAGE, 
				MSDKMethodNameID.MSDK_CRASH_CALLBACK_EXTRA_DATA => GUAMethodID.GUA_ANALYTICS_CRASH_EXTRA_DATA, 
				MSDKMethodNameID.MSDK_EXTEND => GUAMethodID.GUA_EXTEND_INVOKE, 
				_ => GUAMethodID.METHODID_UNDEFINE, 
			};
		}

		public static GUALoginResult ConvertToGUA(MSDKLoginRet msdkLoginRet)
		{
			if (msdkLoginRet == null)
			{
				return null;
			}
			GUALoginResult gUALoginResult = new GUALoginResult();
			gUALoginResult.OpenId = msdkLoginRet.OpenId;
			gUALoginResult.Token = msdkLoginRet.Token;
			gUALoginResult.TokenExpire = msdkLoginRet.TokenExpire;
			gUALoginResult.FirstLogin = msdkLoginRet.FirstLogin;
			gUALoginResult.RegChannelDis = msdkLoginRet.RegChannelDis;
			gUALoginResult.UserName = msdkLoginRet.UserName;
			gUALoginResult.Gender = msdkLoginRet.Gender;
			gUALoginResult.Birthdate = msdkLoginRet.Birthdate;
			gUALoginResult.PictureUrl = msdkLoginRet.PictureUrl;
			gUALoginResult.Pf = msdkLoginRet.Pf;
			gUALoginResult.PfKey = msdkLoginRet.PfKey;
			gUALoginResult.NeedRealNameAuth = msdkLoginRet.RealNameAuth;
			gUALoginResult.ChannelID = msdkLoginRet.ChannelId;
			gUALoginResult.Channel = msdkLoginRet.Channel;
			gUALoginResult.ChannelInfo = msdkLoginRet.ChannelInfo;
			gUALoginResult.ConfirmCode = msdkLoginRet.ConfirmCode;
			gUALoginResult.ConfirmCodeExpireTime = msdkLoginRet.ConfirmCodeExpireTime;
			gUALoginResult.BindList = msdkLoginRet.BindList;
			gUALoginResult.LegalDocumentsAcceptedVersion = "";
			gUALoginResult.DeleteAccountStatus = -1;
			gUALoginResult.TransferCode = "";
			gUALoginResult.TransferCodeExpire = -1L;
			gUALoginResult.Email = "";
			gUALoginResult.DeleteAccountInfo = "";
			ConvertToGUA(msdkLoginRet, gUALoginResult);
			return gUALoginResult;
		}

		public static GUAAccountResult ConvertToGUA(MSDKAccountRet ret)
		{
			if (ret == null)
			{
				return null;
			}
			GUAAccountResult gUAAccountResult = new GUAAccountResult();
			gUAAccountResult.ChannelID = ret.ChannelID;
			gUAAccountResult.Channel = ret.Channel;
			gUAAccountResult.SeqID = ret.SeqID;
			gUAAccountResult.Username = ret.Username;
			gUAAccountResult.Uid = ret.Uid;
			gUAAccountResult.Token = ret.Token;
			if (!string.IsNullOrEmpty(ret.Expiretime))
			{
				gUAAccountResult.Expiretime = long.Parse(ret.Expiretime);
			}
			else
			{
				gUAAccountResult.Expiretime = 0L;
			}
			gUAAccountResult.IsRegister = ret.IsRegister;
			gUAAccountResult.IsSetPassword = ret.IsSetPassword;
			gUAAccountResult.IsReceiveEmail = ret.IsReceiveEmail;
			gUAAccountResult.VerifyCodeExpireTime = ret.VerifyCodeExpireTime;
			gUAAccountResult.CanBind = 0;
			gUAAccountResult.LoginDays = -1;
			gUAAccountResult.IsUserNameAvailable = 0;
			GUAAccountProfile profile = new GUAAccountProfile();
			gUAAccountResult.Profile = profile;
			gUAAccountResult.TosAcceptanceVersion = "";
			gUAAccountResult.PpAcceptanceVersion = "";
			gUAAccountResult.TosAcceptanceTime = 0L;
			gUAAccountResult.PpAcceptanceTime = 0L;
			ConvertToGUA(ret, gUAAccountResult);
			return gUAAccountResult;
		}

		public static GUAExtendResult ConvertToGUA(MSDKExtendRet ret)
		{
			if (ret == null)
			{
				return null;
			}
			GUAExtendResult gUAExtendResult = new GUAExtendResult();
			gUAExtendResult.Channel = ret.Channel;
			gUAExtendResult.ExtendMethodName = ret.ExtendMethodName;
			ConvertToGUA(ret, gUAExtendResult);
			return gUAExtendResult;
		}

		public static GUAFriendResult ConvertToGUA(MSDKFriendRet ret)
		{
			if (ret == null)
			{
				return null;
			}
			GUAFriendResult gUAFriendResult = new GUAFriendResult();
			gUAFriendResult.FriendInfoList = new List<GUAPersonInfo>(ret.FriendInfoList.Count);
			int i = 0;
			for (int count = ret.FriendInfoList.Count; i < count; i++)
			{
				MSDKPersonInfo mSDKPersonInfo = ret.FriendInfoList[i];
				GUAPersonInfo gUAPersonInfo = new GUAPersonInfo();
				gUAPersonInfo.Openid = mSDKPersonInfo.Openid;
				gUAPersonInfo.UserName = mSDKPersonInfo.UserName;
				gUAPersonInfo.Gender = mSDKPersonInfo.Gender;
				gUAPersonInfo.PictureUrl = mSDKPersonInfo.PictureUrl;
				gUAPersonInfo.Country = mSDKPersonInfo.Country;
				gUAPersonInfo.Province = mSDKPersonInfo.Province;
				gUAPersonInfo.City = mSDKPersonInfo.City;
				gUAPersonInfo.Language = mSDKPersonInfo.Language;
				gUAPersonInfo.ExtraJson = "{}";
				gUAFriendResult.FriendInfoList.Add(gUAPersonInfo);
			}
			ConvertToGUA(ret, gUAFriendResult);
			return gUAFriendResult;
		}

		public static MSDKFriendReqInfo ConvertToMSDK(GUAFriendReqInfo info)
		{
			if (info == null)
			{
				return null;
			}
			return new MSDKFriendReqInfo
			{
				Type = info.Type,
				User = info.User,
				Title = info.Title,
				Desc = info.Description,
				ImagePath = info.ImagePath,
				ThumbPath = info.ThumbPath,
				MediaPath = info.MediaPath,
				Link = info.Link,
				ExtraJson = info.ExtraJson
			};
		}

		public static GUAFriendReqInfo ConvertToGUA(MSDKFriendReqInfo info)
		{
			if (info == null)
			{
				return null;
			}
			return new GUAFriendReqInfo
			{
				Type = info.Type,
				User = info.User,
				Title = info.Title,
				Description = info.Desc,
				ImagePath = info.ImagePath,
				ThumbPath = info.ThumbPath,
				MediaPath = info.MediaPath,
				Link = info.Link,
				ExtraJson = info.ExtraJson
			};
		}

		public static GUANoticeRet ConvertToGUA(MSDKNoticeRet ret)
		{
			if (ret == null)
			{
				return null;
			}
			GUANoticeRet gUANoticeRet = new GUANoticeRet();
			gUANoticeRet.ReqID = ret.ReqID;
			gUANoticeRet.NoticeInfoList = new List<GUANoticeInfo>(ret.NoticeInfoList.Count);
			int i = 0;
			for (int count = ret.NoticeInfoList.Count; i < count; i++)
			{
				gUANoticeRet.NoticeInfoList.Add(ConvertToGUA(ret.NoticeInfoList[i]));
			}
			ConvertToGUA(ret, gUANoticeRet);
			return gUANoticeRet;
		}

		public static GUANoticeInfo ConvertToGUA(MSDKNoticeInfo info)
		{
			if (info == null)
			{
				return null;
			}
			GUANoticeInfo gUANoticeInfo = new GUANoticeInfo();
			gUANoticeInfo.NoticeId = info.NoticeId;
			gUANoticeInfo.NoticeType = info.NoticeType;
			gUANoticeInfo.NoticeGroup = info.NoticeGroup;
			gUANoticeInfo.AppId = "";
			gUANoticeInfo.AppNoticeId = "";
			gUANoticeInfo.Status = 0;
			gUANoticeInfo.BeginTime = info.BeginTime;
			gUANoticeInfo.EndTime = info.EndTime;
			gUANoticeInfo.UpdateTime = info.UpdateTime;
			gUANoticeInfo.AreaList = "";
			gUANoticeInfo.Order = info.Order;
			gUANoticeInfo.ContentType = info.ContentType;
			gUANoticeInfo.Language = info.Language;
			gUANoticeInfo.TextInfo = ConvertToGUA(info.TextInfo);
			gUANoticeInfo.WebUrl = info.WebUrl;
			gUANoticeInfo.ExtraJson = info.ExtraJson;
			gUANoticeInfo.PicUrlList = new List<GUANoticePictureInfo>(info.PicUrlList.Count);
			int i = 0;
			for (int count = info.PicUrlList.Count; i < count; i++)
			{
				gUANoticeInfo.PicUrlList.Add(ConvertToGUA(info.PicUrlList[i]));
			}
			List<GUANoticeTextInfo> contentList = new List<GUANoticeTextInfo>();
			gUANoticeInfo.ContentList = contentList;
			return gUANoticeInfo;
		}

		public static GUANoticePictureInfo ConvertToGUA(MSDKNoticePictureInfo pic)
		{
			if (pic == null)
			{
				return null;
			}
			return new GUANoticePictureInfo
			{
				NoticePicUrl = pic.NoticePicUrl,
				NoticePicRedirectUrl = "",
				NoticePicHashcode = pic.NoticePicHashcode,
				ExtraData = "",
				NoticePicTitle = pic.NoticePicTitle,
				NoticePicSize = pic.NoticePicSize,
				ScreenDir = pic.ScreenDir
			};
		}

		public static GUANoticeTextInfo ConvertToGUA(MSDKNoticeTextInfo textInfo)
		{
			if (textInfo == null)
			{
				return null;
			}
			GUANoticeTextInfo gUANoticeTextInfo = new GUANoticeTextInfo
			{
				ContentId = 0,
				AppContentId = "",
				NoticeTitle = textInfo.NoticeTitle,
				NoticeContent = textInfo.NoticeContent,
				NoticeRedirectUrl = textInfo.NoticeRedirectUrl,
				Language = "",
				UpdateTime = 0,
				ExtraData = ""
			};
			List<GUANoticePictureInfo> pictureList = new List<GUANoticePictureInfo>();
			gUANoticeTextInfo.PictureList = pictureList;
			return gUANoticeTextInfo;
		}

		public static GUAPushResult ConvertToGUA(MSDKPushRet ret)
		{
			if (ret == null)
			{
				return null;
			}
			GUAPushResult gUAPushResult = new GUAPushResult();
			gUAPushResult.Type = ret.Type;
			gUAPushResult.Notification = ret.Notification;
			ConvertToGUA(ret, gUAPushResult);
			return gUAPushResult;
		}

		public static MSDKLocalNotification ConvertToMSDK(GUALocalNotification localNotification)
		{
			MSDKLocalNotification mSDKLocalNotification = new MSDKLocalNotification();
			mSDKLocalNotification.Type = localNotification.Type;
			mSDKLocalNotification.ActionType = localNotification.ActionType;
			mSDKLocalNotification.IconType = localNotification.IconType;
			mSDKLocalNotification.Lights = localNotification.Lights;
			mSDKLocalNotification.Ring = localNotification.Ring;
			mSDKLocalNotification.Vibrate = localNotification.Vibrate;
			mSDKLocalNotification.StyleId = localNotification.StyleId;
			mSDKLocalNotification.BuilderId = localNotification.BuilderId;
			mSDKLocalNotification.Content = localNotification.Content;
			mSDKLocalNotification.CustomContent = localNotification.CustomContent;
			mSDKLocalNotification.Activity = "";
			mSDKLocalNotification.PackageName = "";
			mSDKLocalNotification.Intent = "";
			mSDKLocalNotification.Url = "";
			switch (localNotification.ActionType)
			{
			case 1:
				mSDKLocalNotification.Activity = localNotification.ActionParameter;
				break;
			case 2:
				mSDKLocalNotification.PackageName = localNotification.ActionParameter;
				break;
			case 3:
				mSDKLocalNotification.Intent = localNotification.ActionParameter;
				break;
			case 4:
				mSDKLocalNotification.Url = localNotification.ActionParameter;
				break;
			}
			mSDKLocalNotification.PackageDownloadUrl = localNotification.PackageDownloadUrl;
			mSDKLocalNotification.IconRes = localNotification.IconRes;
			mSDKLocalNotification.Date = localNotification.Date;
			mSDKLocalNotification.Hour = localNotification.Hour;
			mSDKLocalNotification.Min = localNotification.Min;
			mSDKLocalNotification.Title = localNotification.Title;
			mSDKLocalNotification.RingRaw = localNotification.RingRaw;
			mSDKLocalNotification.SmallIcon = localNotification.SmallIcon;
			mSDKLocalNotification.Category = localNotification.Category;
			mSDKLocalNotification.Importance = localNotification.Importance;
			return mSDKLocalNotification;
		}

		public static GUALocalNotification ConvertToGUA(MSDKLocalNotification localNotification)
		{
			GUALocalNotification gUALocalNotification = new GUALocalNotification();
			gUALocalNotification.Type = localNotification.Type;
			gUALocalNotification.ActionType = localNotification.ActionType;
			gUALocalNotification.IconType = localNotification.IconType;
			gUALocalNotification.Lights = localNotification.Lights;
			gUALocalNotification.Ring = localNotification.Ring;
			gUALocalNotification.Vibrate = localNotification.Vibrate;
			gUALocalNotification.StyleId = localNotification.StyleId;
			gUALocalNotification.BuilderId = localNotification.BuilderId;
			gUALocalNotification.Content = gUALocalNotification.Content;
			gUALocalNotification.CustomContent = localNotification.CustomContent;
			switch (localNotification.ActionType)
			{
			case 1:
				gUALocalNotification.ActionParameter = localNotification.Activity;
				break;
			case 2:
				gUALocalNotification.ActionParameter = localNotification.PackageName;
				break;
			case 3:
				gUALocalNotification.ActionParameter = localNotification.Intent;
				break;
			case 4:
				gUALocalNotification.ActionParameter = localNotification.Url;
				break;
			}
			gUALocalNotification.PackageDownloadUrl = localNotification.PackageDownloadUrl;
			gUALocalNotification.IconRes = localNotification.IconRes;
			gUALocalNotification.Date = localNotification.Date;
			gUALocalNotification.Hour = localNotification.Hour;
			gUALocalNotification.Min = localNotification.Min;
			gUALocalNotification.Title = localNotification.Title;
			gUALocalNotification.RingRaw = localNotification.RingRaw;
			gUALocalNotification.SmallIcon = localNotification.SmallIcon;
			gUALocalNotification.Category = localNotification.Category;
			gUALocalNotification.Importance = localNotification.Importance;
			return gUALocalNotification;
		}

		public static GUAToolsResult ConvertToGUA(MSDKToolsRet ret)
		{
			if (ret == null)
			{
				return null;
			}
			GUAToolsResult gUAToolsResult = new GUAToolsResult();
			gUAToolsResult.Link = ret.Link;
			gUAToolsResult.Url = "";
			ConvertToGUA(ret, gUAToolsResult);
			return gUAToolsResult;
		}

		public static GUAToolsFreeFlowInfo ConvertToGUA(MSDKToolsFreeFlowInfo info)
		{
			if (info == null)
			{
				return null;
			}
			return new GUAToolsFreeFlowInfo
			{
				IPAll = info.IPAll,
				IPConnect = info.IPConnect,
				ISFree = info.ISFree,
				CCType = info.CCType
			};
		}

		public static GUAToolsFreeFlowResult ConvertToGUA(MSDKToolsFreeFlowRet ret)
		{
			if (ret == null)
			{
				return null;
			}
			GUAToolsFreeFlowResult gUAToolsFreeFlowResult = new GUAToolsFreeFlowResult();
			gUAToolsFreeFlowResult.FreeFlowInfo = ConvertToGUA(ret.FreeFlowInfo);
			ConvertToGUA(ret, gUAToolsFreeFlowResult);
			return gUAToolsFreeFlowResult;
		}

		public static MSDKCrashLevel getLevel(int level)
		{
			return level switch
			{
				0 => MSDKCrashLevel.BuglyLogLevelSilent, 
				1 => MSDKCrashLevel.BuglyLogLevelError, 
				2 => MSDKCrashLevel.BuglyLogLevelWarn, 
				3 => MSDKCrashLevel.BuglyLogLevelInfo, 
				4 => MSDKCrashLevel.BuglyLogLevelDebug, 
				5 => MSDKCrashLevel.BuglyLogLevelVerbose, 
				_ => MSDKCrashLevel.BuglyLogLevelSilent, 
			};
		}

		public static MSDKWebViewOrientation ConvertToMSDK(int type)
		{
			return type switch
			{
				1 => MSDKWebViewOrientation.Auto, 
				2 => MSDKWebViewOrientation.Portrait, 
				3 => MSDKWebViewOrientation.Landscape, 
				_ => MSDKWebViewOrientation.Auto, 
			};
		}

		public static GUAWebViewRet ConvertToGUA(MSDKWebViewRet ret)
		{
			if (ret == null)
			{
				return null;
			}
			GUAWebViewRet gUAWebViewRet = new GUAWebViewRet();
			gUAWebViewRet.MsgType = ret.MsgType;
			gUAWebViewRet.MsgJsonData = ret.MsgJsonData;
			gUAWebViewRet.EmbedProgress = ret.EmbedProgress;
			gUAWebViewRet.EmbedUrl = ret.EmbedUrl;
			ConvertToGUA(ret, gUAWebViewRet);
			return gUAWebViewRet;
		}
	}
}
