using CSnap.UIFramework;
using Model;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class DialoguePartScreenPanelController : APanelController
{
	private enum EPanelPos
	{
		ReadCfg = -1,
		LeftUp,
		LeftMid,
		LeftDown,
		MidUp,
		ScreenMid,
		MidDown,
		RightUp,
		RightMid,
		RightDown
	}

	private enum EImagePos
	{
		ReadCfg = -1,
		None,
		Left,
		Right
	}

	private MonoDialoguePartScreenPanelController monoData;

	[SerializeField]
	private DialogueTextItem _textItem;

	[SerializeField]
	private DialogueBGItem _bgItem;

	[SerializeField]
	private DialogueHeadItem _headItem;

	[SerializeField]
	private DialogueCountdownItemController _countDownItem;

	private ModelDialogue _modelDialogue;

	private DialogueInfoData _curDialogueData;

	private RectTransform _bgRectTransform;

	private RectTransform _headRectTransform;

	protected override void OnOpen()
	{
		if (_modelDialogue == null)
		{
			_modelDialogue = ModelFacade4All.GetModel<ModelDialogue>();
		}
		Signals.Get<DialogueRefreshPanelUI>().AddListener(RefreshUI);
		RefreshUI();
	}

	protected override void OnClose()
	{
		Signals.Get<DialogueRefreshPanelUI>().RemoveListener(RefreshUI);
		RecycleDialogItems();
	}

	private void RefreshUI()
	{
		GetComponent<Canvas>().sortingOrder = 8000;
		_curDialogueData = _modelDialogue.GetCurDialogueData();
		if (_curDialogueData != null && !_curDialogueData.isEmpty())
		{
			bool flag = _modelDialogue.CanSkipGroup(_curDialogueData.m_groupId, _curDialogueData.m_stepId);
			bool flag2 = _modelDialogue.CanSkipStep(_curDialogueData.m_groupId, _curDialogueData.m_stepId);
			bool flag3 = _modelDialogue.CanClickScreen(_curDialogueData.m_groupId, _curDialogueData.m_stepId);
			UIUtils.SetActive(monoData.btnNext.gameObject, flag3);
			UIUtils.SetActive(monoData.btnSkip.gameObject, flag);
			UIUtils.SetActive(monoData.btnBlocker.gameObject, !flag2 && !flag);
			AudioManager.Instance.PostVFXEvent("play_ui_toggleonaudiotype_normal");
			RecycleDialogItems();
			LoadDialogueAssets();
		}
	}

	private void LoadDialogueAssets()
	{
		AddBg();
		AddHead();
		AddText();
		AddCountDown();
	}

	private void RecycleDialogItems()
	{
		if (_bgItem != null)
		{
			_bgRectTransform = null;
			UIButton component = _bgItem.gameObject.GetComponent<UIButton>();
			if (component != null)
			{
				component.onClick.RemoveAllListeners();
			}
			AssetFacadeAdapter.DestroyGameObject(_bgItem.gameObject);
			_bgItem = null;
		}
		if (_headItem != null)
		{
			_headRectTransform = null;
			AssetFacadeAdapter.DestroyGameObject(_headItem.gameObject);
			_headItem = null;
		}
		if (_textItem != null)
		{
			AssetFacadeAdapter.DestroyGameObject(_textItem.gameObject);
			_textItem = null;
		}
		if (_countDownItem != null)
		{
			AssetFacadeAdapter.DestroyGameObject(_countDownItem.gameObject);
			_countDownItem = null;
		}
	}

	private void AddBg()
	{
		string bgPrefab = _curDialogueData.m_dialogCfg.BgPrefab;
		bgPrefab = (bgPrefab.Equals("") ? "DialogueBG1Item" : bgPrefab);
		GameObject gameObject = AssetFacadeAdapter.InstantiateGameObject(bgPrefab ?? "", transform);
		_bgItem = gameObject.GetComponent<DialogueBGItem>();
		bool flag = _modelDialogue.CanSkipStep(_curDialogueData.m_groupId, _curDialogueData.m_stepId);
		UIButton component = gameObject.GetComponent<UIButton>();
		if (component != null)
		{
			component.enabled = flag;
			component.onClick.AddListener(OnBtnNextClick);
		}
		RefreshBgTranform((EPanelPos)_curDialogueData.m_dialogCfg.DialoguePlace);
	}

	private void RefreshBgTranform(EPanelPos posType)
	{
		new Vector2(Screen.width, Screen.height);
		Vector2 vector = new Vector2(0f, 0f);
		Vector2 vector2;
		Vector2 vector3;
		switch (posType)
		{
		case EPanelPos.ReadCfg:
			vector2 = new Vector2(0.5f, 0.5f);
			vector3 = new Vector3(_curDialogueData.m_dialogCfg.DialoguePos.get_Item(0), _curDialogueData.m_dialogCfg.DialoguePos.get_Item(1));
			break;
		case EPanelPos.LeftUp:
			vector2 = new Vector2(0f, 1f);
			vector3 = new Vector3(vector.x, 0f - vector.y);
			break;
		case EPanelPos.MidUp:
			vector2 = new Vector2(0f, 1f);
			vector3 = new Vector3(0f, 0f - vector.y);
			break;
		case EPanelPos.RightUp:
			vector2 = new Vector2(1f, 1f);
			vector3 = new Vector3(0f - vector.x, 0f - vector.y);
			break;
		case EPanelPos.LeftMid:
			vector2 = new Vector2(0f, 0.5f);
			vector3 = new Vector3(vector.x, 0f);
			break;
		case EPanelPos.ScreenMid:
			vector2 = new Vector2(0.5f, 0.5f);
			vector3 = new Vector3(0f, 0f);
			break;
		case EPanelPos.RightMid:
			vector2 = new Vector2(1f, 0.5f);
			vector3 = new Vector3(0f - vector.x, 0f);
			break;
		case EPanelPos.LeftDown:
			vector2 = new Vector2(0f, 0f);
			vector3 = new Vector3(vector.x, vector.y);
			break;
		case EPanelPos.MidDown:
			vector2 = new Vector2(0.5f, 0f);
			vector3 = new Vector3(0f, vector.y);
			break;
		case EPanelPos.RightDown:
			vector2 = new Vector2(1f, 0f);
			vector3 = new Vector3(0f - vector.x, vector.y);
			break;
		default:
			vector2 = new Vector2(0.5f, 0.5f);
			vector3 = new Vector3(0f, 0f);
			break;
		}
		float x = 656f;
		float y = 178f;
		if (_curDialogueData.m_dialogCfg.DialogueSize.Count == 2)
		{
			x = _curDialogueData.m_dialogCfg.DialogueSize.get_Item(0);
			y = _curDialogueData.m_dialogCfg.DialogueSize.get_Item(1);
		}
		_bgRectTransform = _bgItem.GetComponent<RectTransform>();
		_bgRectTransform.pivot = vector2;
		RectTransform bgRectTransform = _bgRectTransform;
		Vector2 anchorMin = (_bgRectTransform.anchorMax = vector2);
		bgRectTransform.anchorMin = anchorMin;
		_bgRectTransform.sizeDelta = new Vector2(x, y);
		if (_curDialogueData.m_dialogCfg.DialoguePlaceCfg.Count > 0)
		{
			_bgRectTransform.anchoredPosition = new Vector3(vector3.x + _curDialogueData.m_dialogCfg.DialoguePlaceCfg.get_Item(0), vector3.y + _curDialogueData.m_dialogCfg.DialoguePlaceCfg.get_Item(1), 0f);
		}
		else
		{
			_bgRectTransform.anchoredPosition = new Vector3(vector3.x, vector3.y, 0f);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(_bgRectTransform);
	}

	private void AutoFixPosition(RectTransform targetTrans, Vector2 pos)
	{
		int num = 50;
		Vector2 vector = new Vector2(Screen.width, Screen.height);
		pos.x = Mathf.Clamp(min: (0f - vector.x) / 2f + targetTrans.rect.width / 2f + (float)num, max: vector.x / 2f - targetTrans.rect.width / 2f - (float)num, value: pos.x);
		float min = (0f - vector.y) / 2f + targetTrans.rect.height / 2f + (float)num;
		float max = vector.y / 2f - targetTrans.rect.height / 2f - (float)num;
		pos.y = Mathf.Clamp(pos.y, min, max);
		targetTrans.localPosition = new Vector3(pos.x, pos.y, 0f);
	}

	private void AddHead()
	{
		string iconPrefab = _curDialogueData.m_dialogCfg.IconPrefab;
		iconPrefab = (iconPrefab.Equals("") ? "DialogueHead1Item" : iconPrefab);
		if (!iconPrefab.Equals("") && _curDialogueData.m_dialogCfg.IconPlace != 0)
		{
			GameObject gameObject = AssetFacadeAdapter.InstantiateGameObject(iconPrefab ?? "", _bgItem.transform.GetChild(1).transform);
			_headItem = gameObject.GetComponent<DialogueHeadItem>();
			RefreshHeadTransform();
			RefreshHeadIcon();
		}
	}

	private void RefreshHeadTransform()
	{
		EImagePos iconPlace = (EImagePos)_curDialogueData.m_dialogCfg.IconPlace;
		_headRectTransform = _headItem.GetComponent<RectTransform>();
		float x = 182f;
		float y = 182f;
		if (_curDialogueData.m_dialogCfg.IconSize.Count == 2)
		{
			x = _curDialogueData.m_dialogCfg.IconSize.get_Item(0);
			y = _curDialogueData.m_dialogCfg.IconSize.get_Item(1);
		}
		_headRectTransform.sizeDelta = new Vector2(x, y);
		int num = 10;
		Vector2 vector = iconPlace switch
		{
			EImagePos.ReadCfg => new Vector2(_curDialogueData.m_dialogCfg.IconPlaceCfg.get_Item(0), _curDialogueData.m_dialogCfg.IconPlaceCfg.get_Item(1)), 
			EImagePos.Left => new Vector2((0f - _bgRectTransform.rect.width) / 2f + _headRectTransform.rect.width / 2f + (float)num, 0f), 
			EImagePos.Right => new Vector2(_bgRectTransform.rect.width / 2f - _headRectTransform.rect.width / 2f - (float)num, 0f), 
			EImagePos.None => new Vector2(0f, 0f), 
			_ => new Vector2(0f, 0f), 
		};
		_headRectTransform.anchoredPosition = new Vector3(vector.x, vector.y, 0f);
	}

	private void RefreshHeadIcon()
	{
		MonoDialogueHeadItem component = _headItem.GetComponent<MonoDialogueHeadItem>();
		UIUtils.SetImageAsync(_curDialogueData.m_dialogCfg.Icon, component.imgTx);
	}

	private void AddText()
	{
		string txtPrefab = _curDialogueData.m_dialogCfg.TxtPrefab;
		txtPrefab = (txtPrefab.Equals("") ? "DialogueText1Item" : txtPrefab);
		GameObject gameObject = AssetFacadeAdapter.InstantiateGameObject(txtPrefab ?? "", _bgItem.transform.GetChild(1).transform);
		_textItem = gameObject.GetComponent<DialogueTextItem>();
		RefreshTextTransform();
		RefreshTextContent();
	}

	private void AddCountDown()
	{
		if (_countDownItem == null)
		{
			GameObject gameObject = AssetFacadeAdapter.InstantiateGameObject("DialogueCountdownItem", _bgItem.transform.GetChild(1).transform);
			_countDownItem = gameObject.GetComponent<DialogueCountdownItemController>();
		}
		UIUtils.SetActive(_countDownItem.gameObject, _curDialogueData.m_dialogCfg.Time > 0f);
		if (_curDialogueData.m_dialogCfg.Time > 0f)
		{
			_countDownItem.SetData(_curDialogueData.m_dialogCfg.Time);
		}
	}

	private void RefreshTextTransform()
	{
		EImagePos iconPlace = (EImagePos)_curDialogueData.m_dialogCfg.IconPlace;
		RectTransform component = _textItem.GetComponent<RectTransform>();
		int num = 10;
		float num2 = ((_headRectTransform == null) ? 0f : _headRectTransform.rect.width);
		float x = _bgRectTransform.rect.width - num2 - (float)(num * 3);
		component.sizeDelta = new Vector2(x, _bgRectTransform.rect.height);
		Vector2 vector = iconPlace switch
		{
			EImagePos.ReadCfg => new Vector2(0f, 0f), 
			EImagePos.Left => new Vector2(_bgRectTransform.rect.width / 2f - component.rect.width / 2f - (float)num, 0f), 
			EImagePos.Right => new Vector2((0f - _bgRectTransform.rect.width) / 2f + component.rect.width / 2f + (float)num, 0f), 
			EImagePos.None => new Vector2(0f, 0f), 
			_ => new Vector2(0f, 0f), 
		};
		component.anchoredPosition = new Vector3(vector.x, vector.y, 0f);
	}

	private void RefreshTextContent()
	{
		MonoDialogueTextItem component = _textItem.GetComponent<MonoDialogueTextItem>();
		component.txtName.SetTBText(_curDialogueData.m_dialogCfg.Sender);
		component.txtDes.SetTBText(_curDialogueData.m_dialogCfg.Content);
	}

	private void OnBtnNextClick()
	{
		DialogueInfoData curDialogueData = _modelDialogue.GetCurDialogueData();
		if (curDialogueData == null)
		{
			Signals.Get<DialogueCloseUI>().Dispatch();
		}
		else
		{
			_modelDialogue.SkipDialogueStep(curDialogueData.m_groupId, curDialogueData.m_stepId);
		}
	}

	private void OnBtnSkipClick()
	{
		DialogueInfoData curDialogueData = _modelDialogue.GetCurDialogueData();
		if (curDialogueData == null)
		{
			Signals.Get<DialogueCloseUI>().Dispatch();
		}
		else
		{
			_modelDialogue.SkipDialogueGroup(curDialogueData.m_groupId, curDialogueData.m_stepId);
		}
	}

	private void OnBtnBlockerClick()
	{
		Debug.Log("OnBtnBlockerClick");
		DialogueInfoData curDialogueData = _modelDialogue.GetCurDialogueData();
		if (curDialogueData == null)
		{
			Signals.Get<DialogueCloseUI>().Dispatch();
		}
		else
		{
			_modelDialogue.SkipDialogueStep(curDialogueData.m_groupId, curDialogueData.m_stepId);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoDialoguePartScreenPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnNext.onClick.AddListener(OnBtnNextClick);
		monoData.btnSkip.onClick.AddListener(OnBtnSkipClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnNext.onClick.RemoveListener(OnBtnNextClick);
		monoData.btnSkip.onClick.RemoveListener(OnBtnSkipClick);
	}
}
