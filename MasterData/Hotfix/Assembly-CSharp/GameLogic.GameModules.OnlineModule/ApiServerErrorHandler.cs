using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Helper;
using GameLogic.GameStates;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.GameModules.OnlineModule;

public static class ApiServerErrorHandler
{
	public static IEnumerator HandleNetworkError(string txtKey)
	{
		if (!MonoSingleton<UIMgr>.Valid())
		{
			yield break;
		}
		if (MonoSingleton<DCombatFramePlayer>.Valid())
		{
			MonoSingleton<DCombatFramePlayer>.Get().Pause(pause: true);
		}
		bool halt = true;
		CommonUI.ShowCommonTips(Localization.Get(txtKey), string.Empty, () =>
		{
			if (MonoSingleton<DCombatFramePlayer>.Valid())
			{
				MonoSingleton<DCombatFramePlayer>.Get().Pause(pause: false);
			}
			halt = false;
		}, () =>
		{
			if (MonoSingleton<DCombatFramePlayer>.Valid())
			{
				MonoSingleton<DCombatFramePlayer>.Get().Pause(pause: false);
			}
			MonoSingleton<VGMain>.Get().Restart();
		}, clickSpace: false, Localization.Get("Code_UI_NetFail_retry"), Localization.Get("Code_UI_NetFail_restart"));
		while (halt)
		{
			yield return null;
		}
	}

	public static IEnumerator HandleApiRuntimeError(string txtKey)
	{
		if (MonoSingleton<UIMgr>.Valid())
		{
			bool halt = true;
			CommonUI.ShowConfirmTips(Localization.Get(txtKey), string.Empty, () =>
			{
				halt = false;
				GLMisc.QuitGame();
			});
			while (halt)
			{
				yield return null;
			}
		}
	}

	public static void HandleResultError(Proto_Base proto)
	{
		if (!MonoSingleton<UIMgr>.Valid() || proto == null || (!proto.Param_Url.IsNullOrEmpty() && proto.Param_Url.Contains("/shop/currency/result")))
		{
			return;
		}
		if (VGMain.SCI != null)
		{
			if (VGMain.SCI.ingoreNetError != null && VGMain.SCI.ingoreNetError.ArrayContains(proto.RESULT))
			{
				return;
			}
			Dictionary<int, string> dictApiError = VGMain.SCI.DictApiError;
			if (dictApiError.ContainsKey(proto.RESULT))
			{
				CommonUI.ShowConfirmTips(Localization.Get(dictApiError.get_Item(proto.RESULT)), Localization.Get("FloatText__serverCommonError"), () =>
				{
				});
				return;
			}
			Dictionary<int, string> dictApiErrorRelogin = VGMain.SCI.DictApiErrorRelogin;
			if (dictApiErrorRelogin.ContainsKey(proto.RESULT))
			{
				CommonUI.ShowConfirmTips(Localization.Get(dictApiErrorRelogin.get_Item(proto.RESULT)), Localization.Get("FloatText__serverCommonError"), () =>
				{
					MonoSingleton<VGMain>.Get().Restart();
				});
				return;
			}
		}
		if (proto.RESULT == -9999 || proto.RESULT == -9998)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUIWithOption>(new object[2]
			{
				Name_UI.UI_ServerErrorTip,
				new string[3]
				{
					Localization.Get("FloatText__serverCommonError"),
					proto.TRACE,
					Localization.Get("FloatText__serverCommonError")
				}
			});
		}
		else if (proto.RESULT == 10101)
		{
			CommonUI.ShowFloatText(Localization.Get("ServerHandler_Error10101_SensitiveWord"));
		}
		else
		{
			if (proto.RESULT == 10003)
			{
				return;
			}
			if (proto.RESULT == -9012)
			{
				CommonUI.ShowConfirmTips(Localization.Get("FloatText__server9012"), Localization.Get("FloatText__serverCommonError"), () =>
				{
					MonoSingleton<VGMain>.Get().Restart();
				});
			}
			else if (proto.RESULT == -9991)
			{
				CommonUI.ShowConfirmTips(Localization.Get("FloatText__server9991"), Localization.Get("FloatText__server9991Title"), () =>
				{
					MonoSingleton<VGMain>.Get().Restart();
				});
			}
			else if (proto.RESULT == -1008)
			{
				CommonUI.ShowConfirmTips(Localization.Get("FloatText__server1008"), Localization.Get("FloatText__serverCommonError"), () =>
				{
					MonoSingleton<VGMain>.Get().Restart();
				});
			}
			else if (proto.RESULT == -1009)
			{
				CommonUI.ShowConfirmTips(Localization.Get("FloatText__server1009"), Localization.Get("FloatText__serverCommonError"), () =>
				{
					MonoSingleton<VGMain>.Get().Restart();
				});
			}
			else if (proto.RESULT == -9002)
			{
				CommonUI.ShowConfirmTips(Localization.Get("FloatText__server9002"), Localization.Get("FloatText__serverCommonError"), () =>
				{
					MonoSingleton<VGMain>.Get().Restart();
				});
			}
			else if (proto.RESULT == -1005)
			{
				CommonUI.ShowConfirmTips(Localization.Get("FloatText__server1005"), Localization.Get("Code_UI_PopConfirm__title"), () =>
				{
					MonoSingleton<VGMain>.Get().Restart();
				});
			}
			else if (proto.RESULT == 10401)
			{
				if (!proto.ERROR_MESSAGE.IsNullOrEmpty())
				{
					CommonUI.ShowConfirmTips(string.Format(Localization.Get("FloatText__server10401"), GLMisc.GetTimeDateType1(proto.ERROR_MESSAGE.ToLong() * 1000)), Localization.Get("Code_UI_PopConfirm__title"), () =>
					{
						MonoSingleton<VGMain>.Get().Restart();
					});
				}
				else
				{
					CommonUI.ShowConfirmTips(Localization.Get("FloatText__server10402"), Localization.Get("Code_UI_PopConfirm__title"), () =>
					{
						MonoSingleton<VGMain>.Get().Restart();
					});
				}
			}
			else if (proto.RESULT == 10402)
			{
				CommonUI.ShowConfirmTips(Localization.Get("FloatText__server10402"), Localization.Get("Code_UI_PopConfirm__title"), () =>
				{
					MonoSingleton<VGMain>.Get().Restart();
				});
			}
			else
			{
				if (proto.RESULT == 10002)
				{
					return;
				}
				if (proto.RESULT == 10301)
				{
					CommonUI.ShowFloatText(Localization.Get("ServerHandler_Error10301_FriendMax"));
				}
				else if (proto.RESULT == 10302)
				{
					CommonUI.ShowFloatText(Localization.Get("ServerHandler_Error10302_TargetFriendMax"));
				}
				else if (proto.RESULT == -15700)
				{
					CommonUI.ShowFloatText(Localization.Get("ServerHandler_Error15700_CDKUseError"));
				}
				else if (proto.RESULT == -15701)
				{
					CommonUI.ShowFloatText(Localization.Get("ServerHandler_Error15701_CDKUseError"));
				}
				else if (proto.RESULT == -15702)
				{
					CommonUI.ShowFloatText(Localization.Get("ServerHandler_Error15702_CDKUseError"));
				}
				else if (proto.RESULT == -15703)
				{
					CommonUI.ShowFloatText(Localization.Get("ServerHandler_Error15703_CDKUseError"));
				}
				else if (proto.RESULT == -15704)
				{
					CommonUI.ShowFloatText(Localization.Get("ServerHandler_Error15704_CDKUseError"));
				}
				else if (proto.RESULT == -15705)
				{
					CommonUI.ShowFloatText(Localization.Get("ServerHandler_Error15705_CDKUseError"));
				}
				else if (proto.RESULT == -15706)
				{
					CommonUI.ShowFloatText(Localization.Get("ServerHandler_Error15706_CDKUseError"));
				}
				else if (proto.RESULT == -15707)
				{
					CommonUI.ShowFloatText(Localization.Get("ServerHandler_Error15707_CDKUseError"));
				}
				else if (proto.RESULT == -15708)
				{
					CommonUI.ShowFloatText(Localization.Get("ServerHandler_Error15708_CDKUseError"));
				}
				else if (proto.RESULT == 10501)
				{
					CommonUI.ShowConfirmTips(Localization.Get("ServerHandler_Error10501"), Localization.Get("FloatText__serverCommonError"), () =>
					{
					});
				}
				else if (proto.RESULT == 10502)
				{
					CommonUI.ShowFloatText(Localization.Get("UI_SevenDay_Gift_Remind"));
				}
				else if (proto.RESULT == 10601)
				{
					CommonUI.ShowConfirmTips(Localization.Get("UI_Activity_End"), Localization.Get("FloatText__serverCommonError"), () =>
					{
						if (MonoSingleton<UIMgr>.Valid() && GLMisc.InCity())
						{
							MonoSingleton<UIMgr>.Get().CmdUI<UICmd_BackHome>(Array.Empty<object>());
						}
					});
				}
				else if (proto.RESULT == -1006)
				{
					long.TryParse(proto.ERROR_MESSAGE, out var result);
					string arg = Misc.Timestamp2FormattedString(result, "yyyy/MM/dd HH:mm");
					CommonUI.ShowCommonTips(string.Format(Localization.Get("UI_Account_Freezing"), arg), Localization.Get("Code_UI_PopConfirm__title"), () =>
					{
						LoginProcess.RecoverFlag = 1;
						MonoSingleton<VGMain>.Get().Restart();
					}, () =>
					{
						GLMisc.QuitGame();
					}, clickSpace: false);
				}
				else if (proto.RESULT == -1007)
				{
					CommonUI.ShowConfirmTips(Localization.Get("UI_Account_Frozen"), Localization.Get("Code_UI_PopConfirm__title"), () =>
					{
						MonoSingleton<VGMain>.Get().Restart();
					}, clickSpace: false);
				}
				else
				{
					string text = proto.RESULT + "|";
					if (!proto.Param_Url.IsNullOrEmpty())
					{
						text = (SessionVarify.Get().IsNullOrEmpty() ? (text + proto.Param_Url) : (text + proto.Param_Url.Replace(SessionVarify.Get(), "")));
					}
					CommonUI.ShowFloatText(string.Format(Localization.Get("Code_ApiServerErrorHandler__serverError"), text));
				}
			}
		}
	}
}
