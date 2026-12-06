using System.Collections.Generic;
using DG.Tweening;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_HoldUpChoose : UIBase
{
	private enum HoldUpChooseState
	{
		Preview,
		Speak,
		Choose,
		Dialog,
		Result,
		End
	}

	private static readonly float _DELAY_EFFECT_MASK = 0.5f;

	private static readonly float _DELAY_EFFECT_QUALITY = 1.5f;

	[Header("选项结果")]
	public UILabel label_Desc;

	public UILabel label_subName;

	public UILabel label_name;

	[Header("选择")]
	public GameObject uiObj_choose;

	public UIGrid grid_choose;

	public UINode_holdUpChoose[] UINode_holdUpChoose = new UINode_holdUpChoose[3];

	[Header("选择结果")]
	public GameObject uiObj_chooseMask;

	public GameObject uiObj_chooseQuality0;

	public GameObject uiObj_chooseQuality1;

	public GameObject uiObj_chooseQuality2;

	public UITexture uiTexture_monster;

	public UITexture uiTexture_bg;

	private GameData_HoldUpEvent _HoldUpEvent;

	private GameData_HoldUpDialog _holdUpDialogData;

	private ProtoData_HoldUp_task _holdUpTaskInfo;

	private GameData_HoldUpTalkGroup _HoldUpTalkGroup;

	private ProtoData_BountyEvent _bountyEvent;

	private HoldUpChooseState _holdUpChooseState;

	private ModelImageMgr.ModelRoot _mr;

	private float _delayTime = 1.5f;

	public override void Init()
	{
		base.Init();
		GLMisc.SetActive(uiObj_chooseMask, in_enable: false);
		GLMisc.SetActive(uiObj_chooseQuality0, in_enable: false);
		GLMisc.SetActive(uiObj_chooseQuality1, in_enable: false);
		GLMisc.SetActive(uiObj_chooseQuality2, in_enable: false);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_HolyUpChoose_RefreshPanel>(CallBack_RefreshPanel);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_HolyUpChoose_BountyEvent>(CallBack_RefreshPanel);
		_delayTime = GlobalConfig.GetFloat(GlobalConfigKey.GLOBAL_CONFIG_HOLD_UP_DIALOG_DELAY);
		EnableCombat(isEnable: false);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_HolyUpChoose_RefreshPanel>(CallBack_RefreshPanel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_HolyUpChoose_BountyEvent>(CallBack_RefreshPanel);
		MonoSingleton<ModelImageMgr>.Get()?.Release(_mr);
	}

	private void CallBack_RefreshPanel(ProtoData_HoldUp_task taskInfo)
	{
		_holdUpTaskInfo = taskInfo;
		if (_holdUpTaskInfo == null)
		{
			return;
		}
		_HoldUpEvent = Singleton<DataHub>.Get().GetData<GameData_HoldUpEvent>(_holdUpTaskInfo.dungeonId);
		if (_HoldUpEvent != null)
		{
			GLMisc.SetUITexture(uiTexture_bg, GLMisc.LoadUITexture_Comic(_HoldUpEvent.PathBg));
			RefreshModel();
			_HoldUpTalkGroup = Singleton<DataHub>.Get().GetData<GameData_HoldUpTalkGroup>(_holdUpTaskInfo.talkGroupId);
			if (_HoldUpTalkGroup != null)
			{
				RefreshName(_HoldUpTalkGroup.TalkGroupId, _holdUpTaskInfo.talkId);
				HoldUpDialogPreview();
			}
		}
	}

	private void CallBack_RefreshPanel(ProtoData_BountyEvent bountyEvent)
	{
		_bountyEvent = bountyEvent;
		if (_bountyEvent == null)
		{
			return;
		}
		GameData_WantedDungeon data = Singleton<DataHub>.Get().GetData<GameData_WantedDungeon>(bountyEvent.wantedId);
		if (data == null)
		{
			return;
		}
		_HoldUpEvent = Singleton<DataHub>.Get().GetData<GameData_HoldUpEvent>(data.Dungeon);
		if (_HoldUpEvent != null)
		{
			GLMisc.SetUITexture(uiTexture_bg, GLMisc.LoadUITexture_Comic(_HoldUpEvent.PathBg));
			RefreshModel();
			_HoldUpTalkGroup = Singleton<DataHub>.Get().GetData<GameData_HoldUpTalkGroup>(data.TaldGroupId);
			if (_HoldUpTalkGroup != null)
			{
				RefreshName(_HoldUpTalkGroup.TalkGroupId, data.TalkId);
				HoldUpDialogPreview();
			}
		}
	}

	private void RefreshName(int talkGroupId, int talkId)
	{
		GameData_HoldUpTalk holdUpTalkByTalkId = DataMisc.GetHoldUpTalkByTalkId(talkGroupId, talkId);
		if (holdUpTalkByTalkId != null)
		{
			if (_HoldUpEvent != null)
			{
				GLMisc.SetText(label_name, _HoldUpEvent.TitleNormal);
			}
			GLMisc.SetText(label_subName, holdUpTalkByTalkId.Desc);
		}
	}

	private void HoldUpDialogPreview()
	{
		_holdUpChooseState = HoldUpChooseState.Speak;
		GLMisc.SetActive(uiObj_choose, in_enable: false);
		GLMisc.SetText(label_Desc, _HoldUpTalkGroup.DialogPreText);
		DelayInvoke(_delayTime, () =>
		{
			_holdUpChooseState = HoldUpChooseState.Preview;
		});
	}

	private void RefreshModel()
	{
		GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(_HoldUpEvent.CharacterId);
		if (data == null)
		{
			return;
		}
		GameData_Model data2 = Singleton<DataHub>.Get().GetData<GameData_Model>(data.model);
		if (data2 == null)
		{
			return;
		}
		GameData_ModelImage data3 = Singleton<DataHub>.Get().GetData<GameData_ModelImage>(data2.modelImageHoldUp);
		if (data3 == null)
		{
			return;
		}
		(int, int) pixelDimension = MonoSingleton<GUIRoot>.Get().GetPixelDimension(uiTexture_monster.width, uiTexture_monster.height);
		int item = pixelDimension.Item1;
		int item2 = pixelDimension.Item2;
		_mr = MonoSingleton<ModelImageMgr>.Get().RefreshMI(data3, data3.modelId, PrefabName, "CharacterView", ModelType.Show, item, item2, (bool stage) =>
		{
			if (!stage)
			{
				MonoSingleton<ModelImageMgr>.Get().SetModelImageConvert2SRGB(active: true);
			}
		});
		if (_mr != null && _mr.mi != null)
		{
			uiTexture_monster.mainTexture = _mr.mi.tex;
		}
		else
		{
			uiTexture_monster.mainTexture = null;
		}
	}

	private void RefreshChoose(List<GameData_HoldUpDialog> holdUpDialogs)
	{
		_holdUpChooseState = HoldUpChooseState.Choose;
		GLMisc.SetActive(uiObj_choose, in_enable: true);
		for (int i = 0; i < UINode_holdUpChoose.Length; i++)
		{
			if (i < holdUpDialogs.Count)
			{
				UINode_holdUpChoose nodeChoose = UINode_holdUpChoose[i];
				GLMisc.SetActive(nodeChoose, in_enable: true);
				GameData_HoldUpDialog data = holdUpDialogs.get_Item(i);
				nodeChoose.RefreshData(data, () =>
				{
					_holdUpDialogData = data;
					RefreshDialogText();
					nodeChoose.RefreshSelect(isSelect: true);
				});
				nodeChoose.RefreshMask(isMask: false);
			}
			else
			{
				GLMisc.SetActive(UINode_holdUpChoose[i], in_enable: false);
			}
		}
		grid_choose.Reposition();
	}

	private void RefreshAllChooseMask()
	{
		for (int i = 0; i < UINode_holdUpChoose.Length; i++)
		{
			UINode_holdUpChoose[i].RefreshMask(isMask: true);
		}
	}

	private void RefreshDialogText()
	{
		_holdUpChooseState = HoldUpChooseState.Speak;
		RefreshAllChooseMask();
		GLMisc.SetText(label_Desc, string.Empty);
		label_Desc.DOText(_holdUpDialogData.DialogTextAfter, 1f);
		DelayInvoke(_delayTime, () =>
		{
			if (_holdUpDialogData.DialogReward != 0)
			{
				_holdUpChooseState = HoldUpChooseState.Result;
			}
			else
			{
				_holdUpChooseState = HoldUpChooseState.Dialog;
			}
		});
	}

	public void CB_ClickResult()
	{
		if (_holdUpChooseState == HoldUpChooseState.Speak || _holdUpChooseState == HoldUpChooseState.Choose)
		{
			return;
		}
		if (_holdUpChooseState == HoldUpChooseState.Preview)
		{
			if (_HoldUpTalkGroup != null)
			{
				List<GameData_HoldUpDialog> holdUpDialogs = DataMisc.GetHoldUpDialogs(_HoldUpTalkGroup.DialogId);
				RefreshChoose(holdUpDialogs);
			}
		}
		else if (_holdUpChooseState == HoldUpChooseState.Dialog)
		{
			List<GameData_HoldUpDialog> holdUpDialogs2 = DataMisc.GetHoldUpDialogs(_holdUpDialogData.OptionDialogId);
			RefreshChoose(holdUpDialogs2);
		}
		else
		{
			if (_holdUpChooseState != HoldUpChooseState.Result)
			{
				return;
			}
			_holdUpChooseState = HoldUpChooseState.End;
			GLMisc.SetText(label_Desc, string.Empty);
			label_Desc.DOText(_holdUpDialogData.DialogTextEnd, 1f);
			DelayInvoke(1.5f, () =>
			{
				Singleton<HoldUpManager>.Get().proto_HoldUp_getReward(_bountyEvent, _holdUpDialogData.DialogChooseQuality, (ProtoData_Item[] rewards) =>
				{
					if (_holdUpDialogData.DialogChooseQuality == 0)
					{
						GLMisc.SetActive(uiObj_chooseMask, in_enable: false);
						GLMisc.SetActive(uiObj_chooseQuality0, in_enable: true);
						GLMisc.SetActive(uiObj_chooseQuality1, in_enable: false);
						GLMisc.SetActive(uiObj_chooseQuality2, in_enable: false);
					}
					else if (_holdUpDialogData.DialogChooseQuality == 1)
					{
						GLMisc.SetActive(uiObj_chooseMask, in_enable: false);
						GLMisc.SetActive(uiObj_chooseQuality0, in_enable: false);
						GLMisc.SetActive(uiObj_chooseQuality1, in_enable: true);
						GLMisc.SetActive(uiObj_chooseQuality2, in_enable: false);
					}
					else if (_holdUpDialogData.DialogChooseQuality == 2)
					{
						GLMisc.SetActive(uiObj_chooseMask, in_enable: false);
						GLMisc.SetActive(uiObj_chooseQuality0, in_enable: false);
						GLMisc.SetActive(uiObj_chooseQuality1, in_enable: false);
						GLMisc.SetActive(uiObj_chooseQuality2, in_enable: true);
					}
					DelayInvoke(_DELAY_EFFECT_MASK, () =>
					{
						GLMisc.SetActive(uiObj_chooseMask, in_enable: true);
					});
					DelayInvoke(_DELAY_EFFECT_QUALITY, () =>
					{
						CommonUI.ShowRewardList(new List<ProtoData_Item>(rewards), null, null, () =>
						{
							EnableCombat(isEnable: true);
							MonoSingleton<DungeonSwitchMgr>.Get().QuitLevel();
						}, isMerge: true, inDungeon: true);
					});
				});
			});
		}
	}

	private void EnableCombat(bool isEnable)
	{
		if (MonoSingleton<DCombatFramePlayer>.Valid())
		{
			MonoSingleton<DCombatFramePlayer>.Get().Pause(!isEnable);
		}
		Singleton<SignalManager>.Get().Find<Signal_UI_EnableCombatUI>()?.Invoke(enable: false);
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
