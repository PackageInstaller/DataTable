using System;
using App.Framework.Source.Resource;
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

public class UI_Like : UIBase
{
	private static readonly Vector3 MODEL_CAMERA_OFFSET = new Vector3(0.14f, 0f, 0f);

	private static readonly Vector3 INFO_HIDE_GIFT_POS = Vector3.zero;

	private static readonly Vector3 INFO_SHOW_GIFT_POS = new Vector3(0f, 242f, 0f);

	private static readonly string ARCHIVE_USAGE_LABEL = "Archive";

	private static readonly string LIKE_SHOWGIRL_VOICE = "LikeVoice";

	private static readonly string GROWUP_TRAIT_BG_PATH = "GrowupTraitBg";

	private static readonly string TRAIT_BG_PREFIX = "board_";

	[Header("角色特质背景")]
	public UITexture uiTexture_traitBg;

	[Header("角色模型")]
	public UITexture uiTexture_character;

	[Header("状态节点")]
	public GameObject uiObj_gift;

	public GameObject uiObj_full;

	public GameObject uiObj_empty;

	public GameObject uiObj_list;

	public Transform uiTrans_info;

	[Header("基础信息")]
	public UILabel uiLabel_name;

	public UI2DSprite uiSprite_rarity;

	public UI2DSprite uiSprite_element;

	public UI2DSprite uiSprite_elementRing;

	public UI2DSprite uiSprite_portrait;

	[Header("好感度")]
	public UILabel uiLabel_like;

	public UILabel uiLabel_likeAdd;

	public UILabel uiLabel_exp;

	public UILabel uiLabel_expAdd;

	public UI2DSprite uiSprite_exp;

	public UI2DSprite uiSprite_expAdd;

	[Header("对话框")]
	public UIWidget uiWidget_dialog;

	public UILabel uiLabel_dialog;

	[Header("奖励红点")]
	public Transform btn_reward;

	[Header("礼物")]
	public DList_Gift dList_gift;

	private Ctrl_Like _ctrl;

	private ModelImageMgr.ModelRoot _mr;

	private int _voiceIdx;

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
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Like_RefreshBaseInfo>(CallBack_RefreshBaseInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Like_RefreshState>(CallBack_RefreshState);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Like_RefreshLike>(CallBack_RefreshLike);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Like_RefreshPerformance>(CallBack_RefreshPerformance);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Character_LikeRed>(CallBack_RefreshLikeRed);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_LikeUpgrade_RefreshSelect>(CallBack_RefreshSelect);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Like>();
		uiWidget_dialog.alpha = 0f;
		uiLabel_dialog.text = string.Empty;
		_voiceIdx = 0;
		CallBack_RefreshLikeRed();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestLikeData();
		dList_gift.InitList();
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
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Like_RefreshBaseInfo>(CallBack_RefreshBaseInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Like_RefreshState>(CallBack_RefreshState);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Like_RefreshLike>(CallBack_RefreshLike);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Like_RefreshPerformance>(CallBack_RefreshPerformance);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Character_LikeRed>(CallBack_RefreshLikeRed);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_LikeUpgrade_RefreshSelect>(CallBack_RefreshSelect);
		MonoSingleton<ModelImageMgr>.Get()?.Release(_mr);
		GameTimer.ClearOnce(LIKE_SHOWGIRL_VOICE, ignoreAction: true);
		if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().StopVoice();
		}
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("Prefab_AutoExportText261", PrefabName);
	}

	public void CB_Reset()
	{
		_ctrl.RP_Reset();
	}

	public void CB_Send()
	{
		_ctrl.RP_Send();
	}

	public override void CB_BottomBack()
	{
		base.CB_BottomBack();
		_ctrl.RP_QuitSend();
	}

	public void CB_Home()
	{
		_ctrl.RP_QuitSend();
		CB_BottomHome();
	}

	public void CB_CheckGainDetail()
	{
		_ctrl.RP_GainDetail();
	}

	public void CB_CheckReward()
	{
		_ctrl.RP_CheckReward();
	}

	private void CallBack_RefreshBaseInfo(Buddy buddy)
	{
		if (buddy != null)
		{
			RefreshModel(buddy.Avatar.ModelData);
			int type = GLMisc.ParseStringToInt(buddy.ElementType);
			uiLabel_name.text = buddy.BindChar.Data.name;
			uiSprite_rarity.color = CommonColor.GetRarity(buddy.Stars);
			uiSprite_element.sprite2D = MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite("element" + buddy.ElementType);
			uiSprite_element.color = CommonColor.GetElementColor(type);
			uiSprite_elementRing.color = CommonColor.GetElementColor(type);
			uiSprite_portrait.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Wear.GetSprite(buddy.BindChar.Data.icon);
			uiTexture_traitBg.mainTexture = GLMisc.LoadUITexture(TRAIT_BG_PREFIX + buddy.ElementType, GROWUP_TRAIT_BG_PATH);
		}
	}

	private void CallBack_RefreshState(bool full, bool gift)
	{
		if (full)
		{
			GLMisc.SetActive(uiObj_gift, in_enable: false);
			GLMisc.SetActive(uiObj_full, in_enable: true);
			uiTrans_info.localPosition = INFO_HIDE_GIFT_POS;
			return;
		}
		GLMisc.SetActive(uiObj_gift, in_enable: true);
		GLMisc.SetActive(uiObj_full, in_enable: false);
		if (gift)
		{
			GLMisc.SetActive(uiObj_list, in_enable: true);
			GLMisc.SetActive(uiObj_empty, in_enable: false);
			uiTrans_info.localPosition = INFO_SHOW_GIFT_POS;
		}
		else
		{
			GLMisc.SetActive(uiObj_list, in_enable: false);
			GLMisc.SetActive(uiObj_empty, in_enable: true);
			uiTrans_info.localPosition = INFO_HIDE_GIFT_POS;
		}
	}

	private void CallBack_RefreshLike(int like, int addLike, int currentExp, int maxExp, int addExp, bool full)
	{
		uiLabel_like.text = like.ToString();
		uiLabel_likeAdd.text = ((addLike > 0) ? ("+" + addLike) : string.Empty);
		uiLabel_expAdd.text = ((addExp > 0) ? ("+" + addExp) : string.Empty);
		if (full)
		{
			uiLabel_exp.text = Localization.Get("UI__Max");
		}
		else
		{
			uiLabel_exp.text = currentExp + "/" + maxExp;
		}
		if (maxExp > 0)
		{
			uiSprite_exp.fillAmount = (float)currentExp / (float)maxExp;
			uiSprite_expAdd.fillAmount = (float)(currentExp + addExp) / (float)maxExp;
		}
		else
		{
			uiSprite_exp.fillAmount = 1f;
			uiSprite_expAdd.fillAmount = 0f;
		}
	}

	private void CallBack_RefreshLikeRed()
	{
		bool active = Singleton<RedManager>.Get().CheckCharacterCanGetLikeReward(_ctrl.CurrentBuddy.ID);
		GLMisc.SetRedPoint(btn_reward, active);
	}

	private void CallBack_RefreshPerformance(Buddy buddy, GameData_CharacterLikeMake makeData)
	{
		if (buddy == null || makeData == null)
		{
			return;
		}
		CommonModel model = _mr.mi.model;
		if (model == null)
		{
			return;
		}
		model.PlayAnimation(makeData.action, loop: false, 0.3f);
		model.PlayAnimationQueue(model.defaultActionName, loop: true, 0.3f);
		GameTimer.ClearOnce(LIKE_SHOWGIRL_VOICE, ignoreAction: true);
		GameTimer.CreateOnce(LIKE_SHOWGIRL_VOICE, (float)makeData.delay / 60f, null, () =>
		{
			if (MonoSingleton<WwiseAudioMgr>.Valid())
			{
				GameData_CharacterVoice data = Singleton<DataHub>.Get().GetData<GameData_CharacterVoice>(makeData.voiceId);
				if (data != null)
				{
					int voiceIdx = ++_voiceIdx;
					uiWidget_dialog.alpha = 1f;
					uiLabel_dialog.text = makeData.word;
					MonoSingleton<WwiseAudioMgr>.Get().PlayVoice(data.voice, () =>
					{
						if (voiceIdx == _voiceIdx)
						{
							if (uiWidget_dialog != null)
							{
								uiWidget_dialog.alpha = 0f;
								uiLabel_dialog.text = string.Empty;
							}
							Singleton<SignalManager>.Get().Find<Signal_Scenario__stopTalk>()?.Invoke(PrefabName);
						}
					}, (float duration) =>
					{
						Singleton<SignalManager>.Get().Find<Signal_Scenario__talkEmotion>()?.Invoke(PrefabName, makeData.word, duration);
					});
					MonoSingleton<WwiseAudioMgr>.Get().PlaySFX(makeData.sound);
				}
			}
		});
	}

	private void CallBack_RefreshSelect()
	{
		dList_gift.ResetDList();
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
		CommonModel model = _mr.mi.model;
		if (model != null)
		{
			Transform transform = model.appearance.Find("face");
			if (transform != null)
			{
				transform.gameObject.SafeAddComponent<BlinkModel>().InitActor(PrefabName);
			}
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
}
