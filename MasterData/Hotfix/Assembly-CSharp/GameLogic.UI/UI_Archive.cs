using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_Archive : UIBase
{
	private static readonly Vector3 MODEL_CAMERA_OFFSET = new Vector3(0.34f, 0f, 0f);

	private static readonly string ARCHIVE_USAGE_LABEL = "Archive";

	private static readonly string ARCHIVE_TITLE_PATH = "Archive/Title";

	private static readonly string GROWUP_TRAIT_BG_PATH = "GrowupTraitBg";

	private static readonly string TRAIT_BG_PREFIX = "board_";

	[Header("切页节点")]
	public GameObject uiObj_pageBase;

	public GameObject uiObj_pageFile;

	public GameObject uiObj_pageVoice;

	public GameObject uiObj_pageEvaluate;

	[Header("角色特质背景")]
	public UITexture uiTexture_traitBg;

	[Header("角色模型")]
	public GameObject uiObj_characterModel;

	public UITexture uiTexture_character;

	[Header("角色抬头")]
	public GameObject uiObj_characterTitle;

	public UITexture uiTexture_characterTitle;

	public UI2DSprite uiSprite_element;

	public UILabel uiLabel_titleName;

	public UILabel uiLabel_titleNameSub;

	public UILabel uiLabel_trait;

	public UI2DSprite uiSprite_trait;

	[Header("背景")]
	public GameObject uiObj_bg1;

	public GameObject uiObj_bg2;

	[Header("切页按钮")]
	public DEffect_Toggle de_togglePage;

	[Header("基础信息")]
	public UILabel uiLabel_name;

	public UILabel uiLabel_nameSub;

	public DEffect_Toggle de_toggleInfo;

	public UILabel uiLabel_sign;

	public UILabel uiLabel_subjection;

	public UILabel uiLabel_birthDay;

	public UILabel uiLabel_size;

	public UILabel uiLabel_first;

	public UILabel uiLabel_favorite;

	public UILabel uiLabel_skill;

	public UILabel uiLabel_story;

	public GameObject uiObj_switchBase;

	public GameObject uiObj_switchDetail;

	public UILayoutTable uiLayout_base;

	public UILayoutTable uiLayout_detail;

	[Header("机要档案")]
	public UICtrl_FileList uiCtrl_fileList;

	[Header("语音")]
	public DEffect_Toggle de_toggleVoice;

	public DList_Voice dList_voice;

	public UIWidget uiWidget_words;

	public UILabel uiLabel_words;

	[Header("实名评价")]
	public UICtrl_EvaluationList uiCtrl_evaluationList;

	[Header("红点")]
	public Transform trans_btnFile;

	public Transform trans_btnVoice;

	private Ctrl_Archive _ctrl;

	private ModelImageMgr.ModelRoot _mr;

	private bool _pageInit_base;

	private bool _pageInit_file;

	private bool _pageInit_evaluate;

	private int _page;

	private Buddy _current;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Archive_RefreshCommonInfo>(CallBack_RefreshCommonInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Archive_RefreshPage>(CallBack_RefreshPage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Archive_RefreshBaseInfo>(CallBack_RefreshBaseInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Archive_RefreshFile>(CallBack_RefreshFile);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Archive_RefreshVoiceList>(CallBack_RefreshVoiceList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Archive_StartVoiceWords>(CallBack_StartVoiceWords);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Archive_EndVoiceWords>(CallBack_EndVoiceWords);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Archive_RefreshEvaluation>(CallBack_RefreshEvaluation);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Character_ArchiveRed>(CallBack_RefreshArchiveRed);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Archive>();
		_pageInit_base = false;
		_pageInit_file = false;
		_pageInit_evaluate = false;
		_page = 0;
		uiWidget_words.alpha = 0f;
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestData();
		dList_voice.InitList();
	}

	protected override void showBeginProcess(bool withAnim, bool invisible, Action finish)
	{
		base.showBeginProcess(withAnim, invisible, finish);
		MonoSingleton<ModelImageMgr>.Get().MoveCamera(MODEL_CAMERA_OFFSET, 0f);
	}

	protected override void showEndProcess(bool withAnim, Action finish)
	{
		base.showEndProcess(withAnim, finish);
		MonoSingleton<ModelImageMgr>.Get().MoveCamera(Vector3.zero, 0f);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Archive_RefreshCommonInfo>(CallBack_RefreshCommonInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Archive_RefreshPage>(CallBack_RefreshPage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Archive_RefreshBaseInfo>(CallBack_RefreshBaseInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Archive_RefreshFile>(CallBack_RefreshFile);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Archive_RefreshVoiceList>(CallBack_RefreshVoiceList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Archive_StartVoiceWords>(CallBack_StartVoiceWords);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Archive_EndVoiceWords>(CallBack_EndVoiceWords);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Archive_RefreshEvaluation>(CallBack_RefreshEvaluation);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Character_ArchiveRed>(CallBack_RefreshArchiveRed);
		MonoSingleton<ModelImageMgr>.Get()?.Release(_mr);
		SSReport.ArchiveCheckClose(_current);
		SSReport.EvaluateCheckClose(_current);
		_current = null;
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_Archive_Title", PrefabName);
	}

	public void CB_Base()
	{
		if (_page != 1)
		{
			_page = 1;
			if (MonoSingleton<WwiseAudioMgr>.Valid())
			{
				MonoSingleton<WwiseAudioMgr>.Get().StopVoice();
				uiWidget_words.alpha = 0f;
			}
			de_togglePage.SwitchTo(0);
			_ctrl.RP_RefreshBase();
		}
	}

	public void CB_File()
	{
		if (_page != 2)
		{
			_page = 2;
			if (MonoSingleton<WwiseAudioMgr>.Valid())
			{
				MonoSingleton<WwiseAudioMgr>.Get().StopVoice();
				uiWidget_words.alpha = 0f;
			}
			de_togglePage.SwitchTo(1);
			_ctrl.RP_RefreshFile();
		}
	}

	public void CB_Voice()
	{
		if (_page != 3)
		{
			_page = 3;
			if (MonoSingleton<WwiseAudioMgr>.Valid())
			{
				MonoSingleton<WwiseAudioMgr>.Get().StopVoice();
				uiWidget_words.alpha = 0f;
			}
			de_togglePage.SwitchTo(2);
			_ctrl.RP_RefreshVoice();
		}
	}

	public void CB_Evaluate()
	{
		if (_page != 4)
		{
			_page = 4;
			if (MonoSingleton<WwiseAudioMgr>.Valid())
			{
				MonoSingleton<WwiseAudioMgr>.Get().StopVoice();
				uiWidget_words.alpha = 0f;
			}
			de_togglePage.SwitchTo(3);
			_ctrl.RP_RefreshEvaluate();
		}
	}

	public void CB_SwitchBrief()
	{
		de_toggleInfo.SwitchTo(0);
		GLMisc.SetActive(uiObj_switchBase, in_enable: true);
		GLMisc.SetActive(uiObj_switchDetail, in_enable: false);
	}

	public void CB_SwitchDetail()
	{
		de_toggleInfo.SwitchTo(1);
		GLMisc.SetActive(uiObj_switchBase, in_enable: false);
		GLMisc.SetActive(uiObj_switchDetail, in_enable: true);
	}

	public void CB_SwitchCommonVoice()
	{
		if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().StopVoice();
			uiWidget_words.alpha = 0f;
		}
		de_toggleVoice.SwitchTo(0);
		_ctrl.RP_RefreshVoice(0);
		dList_voice.ResetDList();
	}

	public void CB_SwitchCombatVoice()
	{
		if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().StopVoice();
			uiWidget_words.alpha = 0f;
		}
		de_toggleVoice.SwitchTo(1);
		_ctrl.RP_RefreshVoice(1);
		dList_voice.ResetDList();
	}

	public override void CB_BottomBack()
	{
		base.CB_BottomBack();
		if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().StopVoice();
		}
	}

	public void CB_Home()
	{
		if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().StopVoice();
		}
		base.CB_BottomHome();
	}

	private void CallBack_RefreshCommonInfo(Buddy buddy)
	{
		if (buddy != null)
		{
			_current = buddy;
			RefreshModel(buddy.Avatar.ModelData);
			RefreshTitle(buddy);
		}
	}

	private void CallBack_RefreshPage(int page)
	{
		switch (page)
		{
		case 1:
			CB_Base();
			break;
		case 2:
			CB_File();
			break;
		case 3:
			CB_Voice();
			break;
		case 4:
			CB_Evaluate();
			break;
		}
		RefreshArchiveRed();
	}

	private void CallBack_RefreshBaseInfo(Buddy buddy)
	{
		if (buddy != null)
		{
			GLMisc.SetActive(uiObj_pageBase, in_enable: true);
			GLMisc.SetActive(uiObj_pageFile, in_enable: false);
			GLMisc.SetActive(uiObj_pageVoice, in_enable: false);
			GLMisc.SetActive(uiObj_pageEvaluate, in_enable: false);
			GLMisc.SetActive(uiObj_characterModel, in_enable: true);
			GLMisc.SetActive(uiObj_characterTitle, in_enable: false);
			GLMisc.SetActive(uiObj_bg1, in_enable: true);
			GLMisc.SetActive(uiObj_bg2, in_enable: false);
			if (_current != buddy || !_pageInit_base)
			{
				_current = buddy;
				_pageInit_base = true;
				uiLabel_name.text = buddy.Archive.Name;
				uiLabel_nameSub.text = buddy.Archive.NameSub;
				int.TryParse(buddy.ElementType, out var result);
				uiLabel_nameSub.color = CommonColor.GetElementColor(result);
				uiLabel_sign.text = buddy.Archive.Sign;
				uiLabel_subjection.text = buddy.Archive.Subjection;
				uiLabel_birthDay.text = buddy.Archive.BirthDay;
				uiLabel_size.text = string.Format(Localization.Get("UI_Archive_Height"), buddy.Archive.Height);
				uiLabel_first.text = Misc.Timestamp2FormattedString(buddy.Archive.First / 1000, "yyyy年MM月dd日");
				uiLabel_favorite.text = buddy.Archive.Interests;
				uiLabel_skill.text = buddy.Archive.Special;
				uiLabel_story.text = buddy.Archive.Story;
				uiLayout_base.Reposition();
				uiLayout_detail.Reposition();
			}
			CB_SwitchBrief();
			SSReport.ArchiveCheckClose(_current);
			SSReport.EvaluateCheckClose(_current);
		}
	}

	private void CallBack_RefreshFile(Buddy buddy, List<CompArchiveReward> listReward)
	{
		GLMisc.SetActive(uiObj_pageBase, in_enable: false);
		GLMisc.SetActive(uiObj_pageFile, in_enable: true);
		GLMisc.SetActive(uiObj_pageVoice, in_enable: false);
		GLMisc.SetActive(uiObj_pageEvaluate, in_enable: false);
		GLMisc.SetActive(uiObj_characterModel, in_enable: false);
		GLMisc.SetActive(uiObj_characterTitle, in_enable: true);
		GLMisc.SetActive(uiObj_bg1, in_enable: false);
		GLMisc.SetActive(uiObj_bg2, in_enable: true);
		if (_current != buddy || !_pageInit_file)
		{
			_current = buddy;
			_pageInit_file = true;
			uiCtrl_fileList.RefreshData(buddy, listReward);
		}
		uiCtrl_fileList.ResetPanelPosition();
		uiCtrl_fileList.PlayShowAnim();
		SSReport.ArchiveCheckOpen(_current);
		SSReport.EvaluateCheckClose(_current);
	}

	private void CallBack_RefreshVoiceList()
	{
		GLMisc.SetActive(uiObj_pageBase, in_enable: false);
		GLMisc.SetActive(uiObj_pageFile, in_enable: false);
		GLMisc.SetActive(uiObj_pageVoice, in_enable: true);
		GLMisc.SetActive(uiObj_pageEvaluate, in_enable: false);
		GLMisc.SetActive(uiObj_characterModel, in_enable: true);
		GLMisc.SetActive(uiObj_characterTitle, in_enable: false);
		GLMisc.SetActive(uiObj_bg1, in_enable: true);
		GLMisc.SetActive(uiObj_bg2, in_enable: false);
		CB_SwitchCommonVoice();
		SSReport.ArchiveCheckClose(_current);
		SSReport.EvaluateCheckClose(_current);
	}

	private void CallBack_StartVoiceWords(GameData_CharacterVoice voice)
	{
		if (voice != null)
		{
			uiLabel_words.text = voice.words;
			TweenAlpha.Begin(uiWidget_words.gameObject, 0.1f, 1f);
		}
	}

	private void CallBack_EndVoiceWords(GameData_CharacterVoice voice)
	{
		if (voice != null)
		{
			TweenAlpha.Begin(uiWidget_words.gameObject, 0.1f, 0f);
		}
	}

	private void CallBack_RefreshEvaluation(Buddy buddy)
	{
		GLMisc.SetActive(uiObj_pageBase, in_enable: false);
		GLMisc.SetActive(uiObj_pageFile, in_enable: false);
		GLMisc.SetActive(uiObj_pageVoice, in_enable: false);
		GLMisc.SetActive(uiObj_pageEvaluate, in_enable: true);
		GLMisc.SetActive(uiObj_characterModel, in_enable: false);
		GLMisc.SetActive(uiObj_characterTitle, in_enable: true);
		GLMisc.SetActive(uiObj_bg1, in_enable: false);
		GLMisc.SetActive(uiObj_bg2, in_enable: true);
		if (_current != buddy || !_pageInit_evaluate)
		{
			_current = buddy;
			_pageInit_evaluate = true;
			uiCtrl_evaluationList.RefreshData(buddy);
		}
		uiCtrl_evaluationList.ResetPanelPosition();
		uiCtrl_evaluationList.PlayShowAnim();
		SSReport.ArchiveCheckClose(_current);
		SSReport.EvaluateCheckOpen(_current);
	}

	private void CallBack_RefreshArchiveRed()
	{
		RefreshArchiveRed();
	}

	private void RefreshTitle(Buddy buddy)
	{
		if (buddy != null)
		{
			uiTexture_characterTitle.mainTexture = GLMisc.LoadUITexture(buddy.Archive.Pic, ARCHIVE_TITLE_PATH);
			uiSprite_element.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite("element" + buddy.ElementType);
			uiLabel_titleName.text = buddy.Archive.Name;
			uiLabel_titleNameSub.text = buddy.Archive.NameSub;
			uiLabel_trait.text = GLMisc.GetCareerName(buddy.Trait);
			uiSprite_trait.sprite2D = GLMisc.GetTraitSprite(buddy.Trait);
			uiTexture_traitBg.mainTexture = GLMisc.LoadUITexture(TRAIT_BG_PREFIX + buddy.ElementType, GROWUP_TRAIT_BG_PATH);
		}
	}

	private void RefreshModel(GameData_Model modelData)
	{
		if (modelData != null)
		{
			(int, int) pixelDimension = MonoSingleton<GUIRoot>.Get().GetPixelDimension(uiTexture_character.width, uiTexture_character.height);
			int item = pixelDimension.Item1;
			int item2 = pixelDimension.Item2;
			int modelImageGrowup = modelData.modelImageGrowup;
			GameData_ModelImage data = Singleton<DataHub>.Get().GetData<GameData_ModelImage>(modelImageGrowup);
			_mr = MonoSingleton<ModelImageMgr>.Get().RefreshMI(data, modelData.ID, PrefabName, ARCHIVE_USAGE_LABEL, ModelType.Show, item, item2, (bool stage) =>
			{
				if (!stage)
				{
					MonoSingleton<ModelImageMgr>.Get().SetModelImageConvert2SRGB(active: true);
				}
			});
		}
		if (_mr != null && _mr.mi != null)
		{
			uiTexture_character.mainTexture = _mr.mi.tex;
		}
		else
		{
			uiTexture_character.mainTexture = null;
		}
	}

	private void RefreshArchiveRed()
	{
		_ctrl.RP_RefreshRedPoint((int buddyId) =>
		{
			GLMisc.SetRedPoint(trans_btnFile, Singleton<RedManager>.Get().CheckCharacterCanGetBreakReward(buddyId));
			GLMisc.SetRedPoint(trans_btnVoice, Singleton<RedManager>.Get().CheckCharacterArchiveVoiceRed(buddyId), 175, 60);
		});
	}
}
