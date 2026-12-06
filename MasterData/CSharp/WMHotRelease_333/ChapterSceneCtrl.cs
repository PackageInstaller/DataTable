using System;
using System.Collections.Generic;
using UnityEngine;

public class ChapterSceneCtrl : WMBaseScene
{
	public GameObject PanelParent;

	public GameObject LeftListGroup;

	private ChapterSceneTypeBtn _lastSelectBtn = ChapterSceneTypeBtn.None;

	private ChapterSceneTypeBtn JumpType = ChapterSceneTypeBtn.None;

	private int JumpChapter = -1;

	private Dictionary<ChapterSceneTypeBtn, FeatureType> _fratureDic = new Dictionary<ChapterSceneTypeBtn, FeatureType>
	{
		{
			ChapterSceneTypeBtn.Trunk,
			FeatureType.None
		},
		{
			ChapterSceneTypeBtn.Extra,
			FeatureType.ActivityChapter
		},
		{
			ChapterSceneTypeBtn.Resources,
			FeatureType.GoodsChapter
		},
		{
			ChapterSceneTypeBtn.Challenge,
			FeatureType.BossChallengeChapter
		},
		{
			ChapterSceneTypeBtn.Raid,
			FeatureType.Raid
		}
	};

	private Dictionary<ChapterSceneTypeBtn, string> _nameDic = new Dictionary<ChapterSceneTypeBtn, string>
	{
		{
			ChapterSceneTypeBtn.Trunk,
			"553"
		},
		{
			ChapterSceneTypeBtn.Extra,
			"60"
		},
		{
			ChapterSceneTypeBtn.Resources,
			"1059"
		},
		{
			ChapterSceneTypeBtn.Challenge,
			"933"
		},
		{
			ChapterSceneTypeBtn.Raid,
			"1687"
		}
	};

	private Dictionary<ChapterSceneTypeBtn, ChapterTypeItemCtrl> _typeBtnDic = new Dictionary<ChapterSceneTypeBtn, ChapterTypeItemCtrl>();

	private TrunkPanelCtrl _trunkPanel;

	private ExtendPanelCtrl _extendPanel;

	private ResourcesPanelCtrl _resourcesPanel;

	private ChallengePanelCtrl _challengePanelCtrl;

	private MultiRaidPanelCtrl _multiRaidPanel;

	private GeneralChapterPageCtrl _multiRaidFirstPage;

	private GameObject _showPanel;

	private bool _showSecond;

	public override void OnSceneForwarded()
	{
		base.OnSceneForwarded();
		if (FeatureUnlockManager.ShouldGuideFeature(FeatureType.ChaperStarAward))
		{
			GuideScriptManager.Init();
			if (!GuideScriptManager.Inst.IsInGuide)
			{
				sceneData.objParam = "1_1";
			}
		}
		if (sceneData.objParam != null)
		{
			string[] array = sceneData.objParam.ToString().Split('_');
			int num = int.Parse(array[0]);
			if (array.Length > 1)
			{
				JumpChapter = int.Parse(array[1]);
			}
			switch (num)
			{
			case 1:
			case 6:
				JumpType = ChapterSceneTypeBtn.Trunk;
				break;
			case 4:
			case 9:
				JumpType = ChapterSceneTypeBtn.Extra;
				break;
			case 5:
				JumpType = ChapterSceneTypeBtn.Resources;
				break;
			case 11:
				JumpType = ChapterSceneTypeBtn.Challenge;
				break;
			case 12:
				JumpType = ChapterSceneTypeBtn.Raid;
				_showSecond = true;
				break;
			}
		}
	}

	private void Start()
	{
		if (!WMUtilPlatform.IsEditor)
		{
			_nameDic.Remove(ChapterSceneTypeBtn.Raid);
			_fratureDic.Remove(ChapterSceneTypeBtn.Raid);
		}
		if (GameCtrl.IsTestModel())
		{
			Define.EntryTestMap = false;
		}
		_typeBtnDic.Clear();
		foreach (KeyValuePair<ChapterSceneTypeBtn, string> item2 in _nameDic)
		{
			ChapterSceneTypeBtn key = item2.Key;
			ChapterTypeItemCtrl item = ChapterTypeItemCtrl.GetItem(LeftListGroup.transform);
			item.Init((int)key, HotBehaviour.LANG(_nameDic.get_Item(key)), _fratureDic.get_Item(key), OnTypeSelected);
			switch (key)
			{
			case ChapterSceneTypeBtn.Extra:
			{
				item.ChangeNew("GossipNewUnLock");
				Dictionary<int, long> activation_activity_ids = LocalPlayer.inst.model.activation_activity_ids;
				bool flag = false;
				foreach (KeyValuePair<int, long> item3 in activation_activity_ids)
				{
					if (ActivitySceneCtrl.CheckActivityIsOpen(item3.Key))
					{
						IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicActivityOpenTimeConfig.get_Item(item3.Key);
						if (readOnlyDictionary.get_Item("activity_type") == "2")
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					item.gameObject.SetActive(value: false);
					continue;
				}
				break;
			}
			case ChapterSceneTypeBtn.Resources:
				item.ChangeNew("CollectNewUnLock");
				break;
			case ChapterSceneTypeBtn.Challenge:
				item.ChangeNew("ChallengeNewUnLock");
				break;
			case ChapterSceneTypeBtn.Raid:
				item.ChangeNew("RaidNewUnLock");
				break;
			}
			_typeBtnDic.Add(key, item);
		}
		if (JumpType == ChapterSceneTypeBtn.None || !_typeBtnDic.ContainsKey(JumpType))
		{
			_typeBtnDic.get_Item(ChapterSceneTypeBtn.Trunk).OnSelect();
		}
		else
		{
			_typeBtnDic.get_Item(JumpType).OnSelect();
		}
		if (FeatureUnlockManager.ShouldGuideFeature(FeatureType.ChaperStarAward))
		{
			GuideScriptManager.Init();
			if (!GuideScriptManager.Inst.IsInGuide)
			{
				ChapterStarAwardGuideScript chapterStarAwardGuideScript = new ChapterStarAwardGuideScript();
				chapterStarAwardGuideScript.Start();
			}
		}
	}

	private void OnTypeSelected(int index)
	{
		ChapterSceneTypeBtn chapterSceneTypeBtn = (ChapterSceneTypeBtn)index;
		if (chapterSceneTypeBtn == ChapterSceneTypeBtn.None)
		{
			return;
		}
		string value = "click_fight_" + ReturnNeteaseLogNumber(index);
		try
		{
			LogPlayerActionType type = (LogPlayerActionType)Enum.Parse(typeof(LogPlayerActionType), value);
			NeteaseLog.SendPlayerActionLog(type);
		}
		catch (Exception)
		{
		}
		if (!_nameDic.ContainsKey(chapterSceneTypeBtn))
		{
			if (WMUtilPlatform.IsEditor)
			{
				Debug.LogError("传入了未处理的类型：" + index);
			}
			return;
		}
		if (_lastSelectBtn != ChapterSceneTypeBtn.None)
		{
			_typeBtnDic.get_Item(_lastSelectBtn).ShowDeselectUI();
		}
		_lastSelectBtn = chapterSceneTypeBtn;
		ShowPanels(chapterSceneTypeBtn);
	}

	private void ShowPanels(ChapterSceneTypeBtn type)
	{
		switch (type)
		{
		case ChapterSceneTypeBtn.Trunk:
			ShowTrunkPanel();
			break;
		case ChapterSceneTypeBtn.Extra:
			ShowExtraPanel();
			break;
		case ChapterSceneTypeBtn.Resources:
			ShowResourcesPanel();
			break;
		case ChapterSceneTypeBtn.Challenge:
			ShowChallengePanel();
			break;
		case ChapterSceneTypeBtn.Raid:
			ShowRaidPanel();
			break;
		default:
			Debug.LogError("传入了未处理的类型：" + type);
			break;
		}
	}

	private void ShowTrunkPanel()
	{
		if (_trunkPanel == null)
		{
			_trunkPanel = TrunkPanelCtrl.GetPanel(PanelParent);
			_trunkPanel.Init((int chapterId) =>
			{
				sceneData.objParam = 1 + "_" + chapterId;
			}, JumpChapter);
			JumpChapter = -1;
		}
		if (_showPanel != null)
		{
			_showPanel.SetActive(value: false);
		}
		_showPanel = _trunkPanel.gameObject;
		_trunkPanel.gameObject.SetActive(value: true);
		GameAudioManger.Inst.PlayBGM();
	}

	private void ShowExtraPanel()
	{
		if (_extendPanel == null)
		{
			_extendPanel = ExtendPanelCtrl.GetPanel(PanelParent);
			_extendPanel.Init((int chapterId) =>
			{
				sceneData.objParam = 4 + "_" + chapterId;
			}, JumpChapter);
			JumpChapter = -1;
		}
		if (_showPanel != null)
		{
			_showPanel.SetActive(value: false);
		}
		_showPanel = _extendPanel.gameObject;
		_extendPanel.gameObject.SetActive(value: true);
		_extendPanel.PlayTabAnimator();
	}

	private void ShowResourcesPanel()
	{
		if (_resourcesPanel == null)
		{
			_resourcesPanel = ResourcesPanelCtrl.GetPanel(PanelParent);
			_resourcesPanel.Init((int chapterId) =>
			{
				sceneData.objParam = 5 + "_" + chapterId;
			}, JumpChapter);
			JumpChapter = -1;
		}
		if (_showPanel != null)
		{
			_showPanel.SetActive(value: false);
		}
		_showPanel = _resourcesPanel.gameObject;
		_resourcesPanel.gameObject.SetActive(value: true);
		GameAudioManger.Inst.PlayBGM();
	}

	private void ShowChallengePanel()
	{
		if (_challengePanelCtrl == null)
		{
			_challengePanelCtrl = ChallengePanelCtrl.GetItem(PanelParent);
			_challengePanelCtrl.Init(11, () =>
			{
				sceneData.objParam = 11;
				WMSceneManager.inst.Forward(Scenes.SelectBossChapterScene);
			});
			JumpChapter = -1;
		}
		if (_showPanel != null)
		{
			_showPanel.SetActive(value: false);
		}
		_showPanel = _challengePanelCtrl.gameObject;
		_challengePanelCtrl.gameObject.SetActive(value: true);
		GameAudioManger.Inst.PlayBGM();
	}

	private void ShowRaidPanel()
	{
		if (_multiRaidPanel == null)
		{
			_multiRaidPanel = MultiRaidPanelCtrl.GetItem(PanelParent);
			_multiRaidPanel.Init(() =>
			{
				sceneData.objParam = 12;
			});
			_multiRaidPanel.ChangePanel(isActive: false);
			_multiRaidFirstPage = GeneralChapterPageCtrl.GetItem(_multiRaidPanel.gameObject);
			_multiRaidFirstPage.Init(12, () =>
			{
				_multiRaidFirstPage.gameObject.SetActive(value: false);
				_multiRaidPanel.ChangePanel(isActive: true);
			});
			JumpChapter = -1;
		}
		if (_showPanel != null)
		{
			_showPanel.SetActive(value: false);
		}
		_showPanel = _multiRaidPanel.gameObject;
		_multiRaidPanel.gameObject.SetActive(value: true);
		if (_showSecond)
		{
			_multiRaidFirstPage.gameObject.SetActive(value: false);
			_multiRaidPanel.ChangePanel(isActive: true);
			_showSecond = false;
		}
		GameAudioManger.Inst.PlayBGM();
	}

	public void OnClickReturn()
	{
		if (_multiRaidPanel != null && _multiRaidPanel.gameObject.activeSelf && !_multiRaidFirstPage.gameObject.activeSelf)
		{
			_multiRaidPanel.ChangePanel(isActive: false);
			_multiRaidFirstPage.gameObject.SetActive(value: true);
		}
		else
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.ReturnScene();
		}
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}

	public static bool CheakLock(int typeId, int chapterId, int storyId, bool showTip)
	{
		if (typeId != 1)
		{
			return false;
		}
		if (chapterId == 2 && storyId == 2)
		{
			return FeatureUnlockManager.FeatureLocked(FeatureType.MainChapterNormal, showTip);
		}
		if (chapterId == 2 && storyId == 3)
		{
			return FeatureUnlockManager.FeatureLocked(FeatureType.AirForceLine, showTip);
		}
		if (chapterId == 2 && storyId == 4)
		{
			return FeatureUnlockManager.FeatureLocked(FeatureType.UnionLine, showTip);
		}
		if (chapterId == 3 && storyId == 6)
		{
			return FeatureUnlockManager.FeatureLocked(FeatureType.ChapterTwo, showTip);
		}
		if (chapterId == 3 && storyId == 7)
		{
			return FeatureUnlockManager.FeatureLocked(FeatureType.ChapterTwoSecond, showTip);
		}
		return false;
	}

	private int ReturnNeteaseLogNumber(int index)
	{
		return index switch
		{
			0 => 1, 
			1 => 2, 
			2 => 3, 
			3 => 4, 
			4 => 5, 
			_ => 1, 
		};
	}
}
