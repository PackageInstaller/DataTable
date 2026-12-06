using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardFileDialogCtrl : HotBehaviour
{
	public Text PainterName;

	public Text VoiceName;

	public GameObject FileReportObj;

	public GameObject InternalFileObj;

	public GameObject VoiceReportObj;

	public GameObject VoiceScroll;

	public Toggle FileReportBtn;

	public Toggle InternalFileBtn;

	public Toggle VoiceReportBtn;

	public GameObject File;

	public GameObject Internal;

	public GameObject Voice;

	private FileReportPanel _fileReportCtrl;

	private InternalFilePanel _internalFileCtrl;

	private VoiceReportPanel _voiceReportCtrl;

	private int _count;

	private static int _index;

	private static List<int> _cardIdList;

	private CardBaseModel _model;

	private CallBackInt _callBack;

	private Transform _spineHero;

	private float _startX;

	public static CardFileDialogCtrl Show(int cardId, List<int> cardIdList, int selectIndex, CallBackInt callBack)
	{
		CardFileDialogCtrl cardFileDialogCtrl = LogicUtils.AddChild<CardFileDialogCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/CardFile/CardFileDialog", -1, string.Empty);
		_cardIdList = cardIdList;
		_index = selectIndex;
		cardFileDialogCtrl.Init(cardId, callBack);
		return cardFileDialogCtrl;
	}

	public static CardFileDialogCtrl GetDialog(Transform parent, int cardId, List<int> cardIdList, int selectIndex, CallBackInt callBack)
	{
		CardFileDialogCtrl cardFileDialogCtrl = LogicUtils.AddChild<CardFileDialogCtrl>(parent, "ScenePrefabs/CardFile/CardFileDialog", -1, string.Empty);
		_cardIdList = cardIdList;
		_index = selectIndex;
		cardFileDialogCtrl.Init(cardId, callBack);
		return cardFileDialogCtrl;
	}

	private void Init(int cardId, CallBackInt callBack)
	{
		_callBack = callBack;
		_model = CardManager.Inst.DicCardIdCards.get_Item(cardId);
		if (_spineHero != null)
		{
			HotBehaviour.Destroy(_spineHero.gameObject);
		}
		PainterName.text = _model.SkinInfo.SkinAuthor;
		VoiceName.text = LogicCache.DicCardFileConfig.get_Item(cardId).get_Item("voice");
		_fileReportCtrl = null;
		_internalFileCtrl = null;
		_voiceReportCtrl = null;
		FileReportBtn.onValueChanged.AddListener(OnClickFileReportToggle);
		InternalFileBtn.onValueChanged.AddListener(OnClickInternalFileToggle);
		VoiceReportBtn.onValueChanged.AddListener(OnClickVoiceReportToggle);
		File.SetActive(value: false);
		Internal.SetActive(value: false);
		Voice.SetActive(value: false);
		if (InternalFileBtn.isOn)
		{
			InternalFileBtn.isOn = false;
		}
		if (VoiceReportBtn.isOn)
		{
			VoiceReportBtn.isOn = false;
		}
		FileReportBtn.isOn = true;
		OnClickFileReportToggle(isOn: true);
		RpcClient.inst.RpcWithoutBack("main.logic_card.on_enterCardFile", null);
	}

	private void OnClickFileReportToggle(bool isOn)
	{
		FileReportBtn.transform.Find("select").gameObject.SetActive(isOn);
		FileReportBtn.transform.Find("unselect").gameObject.SetActive(!isOn);
		File.SetActive(isOn);
		FileReportObj.SetActive(isOn);
		if (isOn && _fileReportCtrl == null)
		{
			_fileReportCtrl = new FileReportPanel(FileReportObj, LogicCache.DicCardFileConfig.get_Item(_model.CardId));
		}
	}

	private void OnClickInternalFileToggle(bool isOn)
	{
		InternalFileBtn.transform.Find("select").gameObject.SetActive(isOn);
		InternalFileBtn.transform.Find("unselect").gameObject.SetActive(!isOn);
		Internal.SetActive(isOn);
		InternalFileObj.SetActive(isOn);
		if (isOn && _internalFileCtrl == null)
		{
			_internalFileCtrl = new InternalFilePanel(InternalFileObj, LogicCache.DicCardFileConfig.get_Item(_model.CardId));
		}
	}

	private void OnClickVoiceReportToggle(bool isOn)
	{
		VoiceReportBtn.transform.Find("select").gameObject.SetActive(isOn);
		VoiceReportBtn.transform.Find("unselect").gameObject.SetActive(!isOn);
		Voice.SetActive(isOn);
		VoiceReportObj.SetActive(isOn);
		if (isOn && _voiceReportCtrl == null)
		{
			_voiceReportCtrl = new VoiceReportPanel(VoiceReportObj, _model.CardId, _model.ArmySoldier, VoiceScroll);
		}
	}

	public void OnClickReturn()
	{
		if (_callBack != null)
		{
			_callBack(_model.CardId);
		}
		GameAudioManger.Inst.StopVoice(isCallBack: false);
		HotBehaviour.DestroyImmediate(gameObject);
	}

	public void OnClickReturnMainscene()
	{
		if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
		{
			GameAudioManger.Inst.StopVoice(isCallBack: false);
			WMSceneManager.inst.Forward(Scenes.MainScene);
		}
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public static string CheckUnLock(int cardId, string paras)
	{
		string result = string.Empty;
		if (string.IsNullOrEmpty(paras))
		{
			return "-1";
		}
		CardBaseModel cardBaseModel = CardManager.Inst.DicCardIdCards.get_Item(cardId);
		int exp = cardBaseModel.FitInfo.Exp;
		int num = 600;
		float num2 = (float)exp / (float)num;
		int num3 = Mathf.FloorToInt(num2 * 100f);
		string[] array = paras.Split(',');
		if (num3 < int.Parse(array[0]) || cardBaseModel.Elite < int.Parse(array[1]))
		{
			result = ((int.Parse(array[1]) != 0) ? HotBehaviour.LANG("610").Replace("#1", array[0]).Replace("#2", array[1]) : HotBehaviour.LANG("609").Replace("#1", array[0]));
		}
		return result;
	}

	private void OnBeginDrag(PointerEventData eventData)
	{
		_startX = eventData.position.x;
	}

	public void LockMini()
	{
		AlertManager.ShowMini(HotBehaviour.LANG("148"));
	}

	public void RefreshModel(CardBaseModel model)
	{
		Init(model.CardId, null);
	}
}
