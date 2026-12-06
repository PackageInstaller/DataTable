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

public class UI_ExploreDialog : UIBase
{
	public UIWidget uiWidget_dialog;

	public Transform uiTrans_effect;

	public UILabel uiLabel_name;

	public UILabel uiLabel_dialog;

	public UIWidget uiWidget_selects;

	public UIGrid uiGrid_selects;

	public GameObject[] arrObj_selects = new GameObject[3];

	public UILabel[] arrLabel_selects = new UILabel[3];

	public UIPanel uiPanel_record;

	public UINode_exploreRecord uiNode_inst;

	public UILayoutTable uiLayout_record;

	public GameObject uiObj_autoActive;

	public GameObject uiObj_autoInactive;

	private Ctrl_ExploreDialog _ctrl;

	private List<UINode_exploreRecord> _listRecord = new List<UINode_exploreRecord>();

	private static uint _playingVoiceId;

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ExploreDialog_RefreshDialog>(CallBack_RefreshDialog);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ExploreDialog_RefreshSelects>(CallBack_RefreshSelects);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ExploreDialog_CheckRecord>(CallBack_CheckRecord);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ExploreDialog_RefreshAuto>(CallBack_EnableAuto);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ExploreDialog>();
		uiWidget_dialog.alpha = 0f;
		uiWidget_selects.alpha = 0f;
		uiPanel_record.alpha = 0f;
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ExploreDialog_RefreshDialog>(CallBack_RefreshDialog);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ExploreDialog_RefreshSelects>(CallBack_RefreshSelects);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ExploreDialog_CheckRecord>(CallBack_CheckRecord);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ExploreDialog_RefreshAuto>(CallBack_EnableAuto);
		for (int i = 0; i < _listRecord.Count; i++)
		{
			Object.Destroy(_listRecord.get_Item(i).gameObject);
		}
		_listRecord.Clear();
		if (_playingVoiceId != 0)
		{
			if (MonoSingleton<WwiseAudioMgr>.Valid())
			{
				MonoSingleton<WwiseAudioMgr>.Get().CommonWwise_stop(_playingVoiceId);
			}
			_playingVoiceId = 0u;
		}
	}

	public void CB_AutoPlay()
	{
		_ctrl.RP_Auto();
	}

	public void CB_CheckRecord()
	{
		_ctrl.RP_CheckRecord();
	}

	public void CB_Skip()
	{
		_ctrl.RP_Skip();
	}

	public void CB_CloseRecord()
	{
		uiPanel_record.alpha = 0f;
	}

	public void CB_Select1()
	{
		uiWidget_selects.alpha = 0f;
		_ctrl.RP_Select(0);
	}

	public void CB_Select2()
	{
		uiWidget_selects.alpha = 0f;
		_ctrl.RP_Select(1);
	}

	public void CB_Select3()
	{
		uiWidget_selects.alpha = 0f;
		_ctrl.RP_Select(2);
	}

	public void CB_Next()
	{
		_ctrl.RP_Next();
	}

	private void CallBack_RefreshDialog(GameData_ExploreDialog data)
	{
		if (data == null)
		{
			return;
		}
		GameData_ExploreDialogEx data2 = Singleton<DataHub>.Get().GetData<GameData_ExploreDialogEx>(data.ID);
		if (data2 == null)
		{
			return;
		}
		uiWidget_dialog.alpha = 1f;
		if (data.self == 1)
		{
			uiLabel_name.text = Singleton<PlayerManager>.Get().Master.Name;
		}
		else
		{
			uiLabel_name.text = data.name;
		}
		uiLabel_dialog.text = data.content;
		if (_playingVoiceId != 0)
		{
			if (MonoSingleton<WwiseAudioMgr>.Valid())
			{
				MonoSingleton<WwiseAudioMgr>.Get().CommonWwise_stop(_playingVoiceId);
			}
			_playingVoiceId = 0u;
		}
		string voice = data2.voice;
		if (!voice.IsNullOrEmpty())
		{
			_playingVoiceId = MonoSingleton<WwiseAudioMgr>.Get().CommonWwise_play(voice, callBackPlaySuccess);
		}
	}

	private void callBackPlaySuccess(uint in_idNoUse, float length)
	{
		if (_playingVoiceId != 0)
		{
			Singleton<ExploreDialogManager>.Get().VoiceResetNowWait(length);
		}
	}

	private void CallBack_RefreshSelects(List<VecStrInt> selects)
	{
		if (selects == null || selects.Count == 0)
		{
			return;
		}
		uiWidget_selects.alpha = 1f;
		for (int i = 0; i < arrObj_selects.Length; i++)
		{
			if (i < selects.Count)
			{
				GLMisc.SetActive(arrObj_selects[i], in_enable: true);
				arrLabel_selects[i].text = selects.get_Item(i).x;
			}
			else
			{
				GLMisc.SetActive(arrObj_selects[i], in_enable: false);
				arrLabel_selects[i].text = string.Empty;
			}
		}
		uiGrid_selects.Reposition();
	}

	private void CallBack_CheckRecord(List<GameData_ExploreDialog> listRecord)
	{
		if (listRecord == null)
		{
			return;
		}
		for (int i = 0; i < _listRecord.Count; i++)
		{
			GLMisc.SetActive(_listRecord.get_Item(i).gameObject, in_enable: false);
		}
		uiPanel_record.alpha = 1f;
		for (int j = 0; j < listRecord.Count; j++)
		{
			if (j < _listRecord.Count)
			{
				_listRecord.get_Item(j).RefreshData(listRecord.get_Item(j));
				GLMisc.SetActive(_listRecord.get_Item(j).gameObject, in_enable: true);
				continue;
			}
			UINode_exploreRecord uINode_exploreRecord = Object.Instantiate(uiNode_inst, uiLayout_record.transform);
			if (uINode_exploreRecord != null)
			{
				GLMisc.SetActive(uINode_exploreRecord.gameObject, in_enable: true);
				uINode_exploreRecord.RefreshData(listRecord.get_Item(j));
				_listRecord.Add(uINode_exploreRecord);
			}
		}
		uiLayout_record.Reposition();
	}

	private void CallBack_EnableAuto(bool auto)
	{
		GLMisc.SetActive(uiObj_autoActive, auto);
		GLMisc.SetActive(uiObj_autoInactive, !auto);
	}
}
