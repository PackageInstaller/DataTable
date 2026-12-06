using System;
using CommonFrameWork;
using LogEngine;
using Steamworks;

namespace GF2.Logic.Oversea;

public class PlatformReviewUtils : Singleton<PlatformReviewUtils>
{
	private const string INJAKOGIIPC = "com.google.android.play.core.gfreview.ReviewManager";

	private bool MKKPHHHKNHG;

	public bool BMBEFIALDAC()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (Singleton<AccountNetCmdHandler>.Instance.IHIIGOEECNN())
			{
				LoggerHelper.Info("[GoogleReview] 调用了评分弹窗，Is Steam");
				SteamFriends.ActivateGameOverlayToStore(AppId_t.Invalid, (EOverlayToStoreFlag)0);
				return true;
			}
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[GoogleReview] Error {arg}");
			return false;
		}
		return false;
	}

	private bool JJLDIBNAFDK()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	protected override void AJDJGIBPJBJ()
	{
		MKKPHHHKNHG = JJLDIBNAFDK();
	}
}
