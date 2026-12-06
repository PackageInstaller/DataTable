using System.Collections.Generic;
using UnityEngine;

public static class GotoManager
{
	private static Dictionary<GotoType, CallBackStringInt> _gotoDic = new Dictionary<GotoType, CallBackStringInt>
	{
		{
			GotoType.MainScene,
			GotoMainScene
		},
		{
			GotoType.CardBook,
			GotoCardBook
		},
		{
			GotoType.CardAttribute,
			GotoCardAttribute
		},
		{
			GotoType.Chapter,
			GotoChapter
		},
		{
			GotoType.File,
			GotoFile
		},
		{
			GotoType.Painting,
			GotoPainting
		},
		{
			GotoType.Storage,
			GotoStorage
		},
		{
			GotoType.DrawCard,
			GotoDrawCard
		},
		{
			GotoType.FreeDrawCard,
			GotoFreeDrawCard
		},
		{
			GotoType.Mail,
			GotoMail
		},
		{
			GotoType.Notice,
			GotoNotice
		},
		{
			GotoType.Shop,
			GotoShop
		},
		{
			GotoType.Mission,
			GotoMission
		},
		{
			GotoType.Elite,
			GotoElite
		},
		{
			GotoType.Resources,
			GotoRes
		},
		{
			GotoType.Train,
			GotoTrain
		},
		{
			GotoType.FriendScene,
			GotoFriendScene
		},
		{
			GotoType.ExChangeScene,
			GotoExChangeScene
		},
		{
			GotoType.SelectChapterType,
			GotoSelectChapter
		},
		{
			GotoType.InfrastructureScence,
			GotoInfrastructureScence
		},
		{
			GotoType.PlayerInfoScene,
			GotoPlayerInfoScene
		},
		{
			GotoType.OpenOptionalPack,
			OpenOptionalPack
		},
		{
			GotoType.ExtraScene,
			ExtraScene
		},
		{
			GotoType.MonthCard,
			MonthCard
		},
		{
			GotoType.Summer,
			SummerScene
		},
		{
			GotoType.Expedition,
			Expedition
		},
		{
			GotoType.MidAutumnFestival,
			MidAutumnFestival
		},
		{
			GotoType.SkyRider,
			SkyRider
		},
		{
			GotoType.Activity,
			GotoActivity
		}
	};

	public static void GotoUI(GotoType type, string param, int curResId = -1)
	{
		if (type == GotoType.None)
		{
			return;
		}
		if (!_gotoDic.ContainsKey(type))
		{
			if (WMUtilPlatform.IsEditor)
			{
				Debug.LogError("传入了未处理的类型：" + type);
			}
		}
		else
		{
			_gotoDic.get_Item(type)(param, curResId);
		}
	}

	public static void CheckGotoCondition(GotoType type, string param, CallBackBool callBack, bool realJump = true, CallBackBoolobject callbackWithStars = null)
	{
		bool canJump = false;
		if (type != GotoType.Chapter && type != GotoType.Elite && type != GotoType.Resources && type != GotoType.Train)
		{
			if (realJump)
			{
				GotoUI(type, param);
			}
			else if (type == GotoType.DrawCard && int.Parse(param) == 3)
			{
				callBack?.Invoke(MainSceneNoticeUICtrl.CheckDrawCardPool(3));
				callbackWithStars?.Invoke(MainSceneNoticeUICtrl.CheckDrawCardPool(3), 0);
			}
			else
			{
				callBack?.Invoke(value: true);
				callbackWithStars?.Invoke(value: true, 0);
			}
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("param", (object)param);
		RpcClient.inst.Rpc("main.logic_res.on_check_unlockChapter", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			canJump = bool.Parse(dictionary2.get_Item("canJump").ToString());
			int num = (dictionary2.ContainsKey("stars") ? int.Parse(dictionary2.get_Item("stars").ToString()) : 0);
			if (canJump)
			{
				Cookie.SetPrivate("JumpChapter", "true");
				if (realJump)
				{
					GotoUI(type, param);
				}
				else
				{
					callBack?.Invoke(value: true);
					callbackWithStars?.Invoke(value: true, num);
				}
			}
			else
			{
				callBack?.Invoke(value: false);
				callbackWithStars?.Invoke(value: false, num);
			}
			if (dictionary2.ContainsKey("notOpen"))
			{
				AlertManager.ShowMini(dictionary2.get_Item("notOpen").ToString());
			}
		}, (string err) =>
		{
			Debug.LogError("GotoManager.CheckGotoCondition error: " + err);
		});
	}

	private static void GotoMainScene(string param, int curResId)
	{
		if (param.Length != 1)
		{
			Debug.LogError("主界面跳转参数错误：" + param);
			return;
		}
		Cookie.SetPrivate("Layer", param);
		WMSceneManager.inst.Forward(Scenes.MainScene);
	}

	private static void GotoCardBook(string param, int curResId)
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.CardBook, showTips: true))
		{
			WMSceneManager.inst.Forward(Scenes.CardBookScene);
		}
	}

	private static void GotoCardAttribute(string param, int curResId)
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.CardAttribute, showTips: true))
		{
			List<int> list = new List<int>();
			list.Add(int.Parse(param));
			List<int> value = list;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("cardIdList", (object)value);
			dictionary.set_Item("selectIndex", (object)0);
			WMSceneManager.inst.Forward(Scenes.CardDevelopScene, dictionary);
		}
	}

	private static void GotoChapter(string param, int curResId)
	{
		WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, param);
	}

	private static void GotoFile(string param, int curResId)
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.CardFile, showTips: true))
		{
			CardFileDialogCtrl.Show(int.Parse(param), null, 0, null);
		}
	}

	private static void GotoPainting(string param, int curResId)
	{
		Cookie.SetPrivate("Layer", "1");
		WMSceneManager.inst.Forward(Scenes.MainScene, 6);
	}

	private static void GotoStorage(string param, int curResId)
	{
		if (WMSceneManager.inst.CurScene.sceneData.cmd == Scenes.StorageScene)
		{
			if (!string.IsNullOrEmpty(param) && int.Parse(param.ToString()) == 100)
			{
				StorageScene storageScene = (StorageScene)WMSceneManager.inst.CurScene;
				storageScene.GotoCraftRes(curResId);
			}
		}
		else if (string.IsNullOrEmpty(param))
		{
			WMSceneManager.inst.Forward(Scenes.StorageScene);
		}
		else if (int.Parse(param.ToString()) == 100)
		{
			if (FeatureUnlockManager.FeatureLocked(FeatureType.Craft, showTips: true))
			{
				return;
			}
			if (curResId != -1)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.set_Item("resType", (object)LogicCache.DicResInfo.get_Item(curResId).get_Item("r_type"));
				dictionary.set_Item("resId", (object)curResId);
				RpcClient.inst.RpcWait("main.logic_res.on_checkResDataExist", dictionary, (object rst) =>
				{
					Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
					string text = dictionary2.get_Item("result").ToString();
					if (text == "0")
					{
						param = param + "_" + curResId;
						WMSceneManager.inst.Forward(Scenes.StorageScene, param);
					}
					else
					{
						AlertManager.ShowMini(WMClientLanguage.GetString("Key2151"));
					}
				}, (string err) =>
				{
					Debug.LogError("GotoManager.GotoStorage error: " + err);
					AlertManager.ShowMini(err);
				});
			}
			else
			{
				WMSceneManager.inst.Forward(Scenes.StorageScene, param);
			}
		}
		else
		{
			WMSceneManager.inst.Forward(Scenes.StorageScene, param);
		}
	}

	private static void GotoDrawCard(string param, int curResId)
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.DrawCard, showTips: true))
		{
			int num = ((!string.IsNullOrEmpty(param)) ? int.Parse(param) : DrawCardHelper.GetDefaultScene());
			if (num != 2 && num != 1 && !MainSceneNoticeUICtrl.CheckDrawCardPool(num))
			{
				AlertManager.ShowMini(WMClientLanguage.GetString("Key125"));
			}
			else
			{
				WMSceneManager.inst.Forward(Scenes.DrawCardScene, num);
			}
		}
	}

	private static void GotoFreeDrawCard(string param, int curResId)
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.DrawCard, showTips: true))
		{
			WMSceneManager.inst.Forward(Scenes.DrawCardScene, 2);
		}
	}

	private static void GotoMail(string param, int curResId)
	{
		MailSceneCtrl.Show(null);
	}

	private static void GotoNotice(string param, int curResId)
	{
		NoticeMainSceneCtrl.GetDialog().Init(null);
	}

	private static void GotoShop(string param, int curResId)
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.Shop, showTips: true))
		{
			WMSceneManager.inst.Forward(Scenes.ShopMainScene, param);
		}
	}

	private static void GotoMission(string param, int curResId)
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.Mission, showTips: true))
		{
			WMSceneManager.inst.Forward(Scenes.MissionScene, param);
		}
	}

	private static void GotoElite(string param, int curResId)
	{
		WMSceneManager.inst.Forward(Scenes.ChapterStoryLineScene, param);
	}

	private static void GotoRes(string param, int curResId)
	{
	}

	private static void GotoTrain(string param, int curResId)
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.NewSoldierTraining, showTips: true))
		{
			WMSceneManager.inst.Forward(Scenes.NewSoldierTrainScene, param);
		}
	}

	private static void GotoFriendScene(string param, int curResId)
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.Friends, showTips: true))
		{
			FriendsDialogCtrl.ShowFriendsDialog();
		}
	}

	private static void GotoExChangeScene(string param, int curResId)
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.Shop, showTips: true))
		{
			WMSceneManager.inst.Forward(Scenes.ShopMainScene, 4);
		}
	}

	private static void GotoSelectChapter(string param, int curResId)
	{
		string[] array = param.Split('_');
		MapType mapType = (MapType)int.Parse(array[0]);
		if (mapType == MapType.Resource && FeatureUnlockManager.FeatureLocked(FeatureType.GoodsChapter, showTips: true))
		{
			return;
		}
		if (mapType == MapType.Activity)
		{
			if (WMUtilPlatform.IsEditor)
			{
				Debug.LogError("已弃用，请配置跳转类型为29,参数为activityId");
			}
		}
		else if (!FeatureUnlockManager.FeatureLocked(FeatureType.MainChapterNormal, showTips: true))
		{
			WMSceneManager.inst.Forward(Scenes.ChapterScene, param);
		}
	}

	private static void GotoInfrastructureScence(string param, int curResId)
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.BasicBuilding, showTips: true))
		{
			WMSceneManager.inst.Forward(Scenes.InfrastructureScence);
		}
	}

	private static void GotoPlayerInfoScene(string param, int curResId)
	{
		if (!FeatureUnlockManager.FeatureLocked(FeatureType.PersonalInfo, showTips: true))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			PersonalInfoSceneCtrl.Show(isShowOther: false, string.Empty, string.Empty);
		}
	}

	private static void OpenOptionalPack(string param, int curResId)
	{
		int optionalPackResId = int.Parse(param);
		long r_num = ClientCache.GetResourceContainer().GetResById(optionalPackResId).r_num;
		if (r_num <= 0)
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key161"));
			return;
		}
		StorageResInfoType2DialogCtrl dialog = StorageResInfoType2DialogCtrl.GetDialog();
		dialog.Show(optionalPackResId, (int useNum) =>
		{
			OptionalPackSelectPanelCtrl.Show(optionalPackResId, useNum, () =>
			{
				dialog.OnClickMask();
			}, curResId);
		});
	}

	private static void ExtraScene(string param, int curResId)
	{
		if (int.Parse(param) == 1)
		{
			WMSceneManager.inst.Forward(Scenes.ReShaActivityScene);
		}
	}

	private static void MonthCard(string param, int curResId)
	{
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		WMSceneManager.inst.Forward(Scenes.AdvancedMonthlyCardScene);
		NeteaseLog.SendPlayerActionLog(LogPlayerActionType.click_bp);
	}

	private static void SummerScene(string param, int curResId)
	{
		WMSceneManager.inst.Forward(Scenes.RainyTrainingCamp);
	}

	private static void Expedition(string param, int curResId)
	{
		WMSceneManager.inst.Forward(Scenes.ActivityScene, "17");
	}

	private static void MidAutumnFestival(string param, int curResId)
	{
		WMSceneManager.inst.Forward(Scenes.ActivityScene, "18");
	}

	private static void SkyRider(string param, int curResId)
	{
		WMSceneManager.inst.Forward(Scenes.ActivityScene, "19");
	}

	private static void GotoActivity(string param, int curResId)
	{
		WMSceneManager.inst.Forward(Scenes.ActivityScene, param);
	}
}
