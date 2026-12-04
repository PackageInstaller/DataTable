using System.Collections.Generic;
using System.Text;
using CSnap.Core;
using CSnap.Setting;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class ChangeNamePanelController : APanelController
{
	private ModelPlayer _modelPlayer;

	private int _constNum;

	private int _constId;

	private bool _isRandomName;

	private int[] _randomIds;

	private string _randomName;

	private MonoChangeNamePanelController monoData;

	protected override void OnInit()
	{
		base.OnInit();
		GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(10007);
		if (gameConst != null && gameConst.IntArray != null && gameConst.IntArray.Count > 1)
		{
			monoData.inputSignature.SetCharacterLimit(gameConst.IntArray.get_Item(1));
		}
		else
		{
			monoData.inputSignature.SetCharacterLimit(20);
		}
		_randomIds = null;
	}

	protected override void OnOpen()
	{
		_randomIds = null;
		_isRandomName = false;
		Tables tables = PbConfigManager.GetTables();
		_modelPlayer = ModelFacade4All.GetModel<ModelPlayer>();
		string roleName = _modelPlayer.RoleName;
		bool flag = string.IsNullOrEmpty(roleName);
		monoData.inputSignature.text = roleName;
		if (flag)
		{
			monoData.btnCancel.gameObject.SetActive(value: false);
			monoData.goConfirmBtn.gameObject.SetActive(value: false);
			monoData.ComResourceGroupItem.gameObject.SetActive(value: false);
			monoData.btnBuy.gameObject.SetActive(value: false);
		}
		else
		{
			monoData.btnForceConfirm.gameObject.SetActive(value: false);
			monoData.goConfirmBtn.gameObject.SetActive(value: true);
			monoData.ComResourceGroupItem.gameObject.SetActive(value: true);
			monoData.btnCancel.gameObject.SetActive(value: true);
			GameConst gameConst = tables.TbGameConst.Get(10005);
			_constId = gameConst.IntArray.get_Item(0);
			_constNum = gameConst.IntArray.get_Item(1);
			ComBtnV2ItemConsume component = monoData.transItemConsume.GetComponent<ComBtnV2ItemConsume>();
			if (component != null)
			{
				component.ItemClear();
				component.AddConsumeData(_constId, _constNum, showCur: true);
				component.Apply();
				bool flag2 = component.IsItemEnough();
				monoData.btnConfirm.gameObject.SetActive(flag2);
				monoData.btnBuy.gameObject.SetActive(!flag2);
			}
			else
			{
				monoData.btnConfirm.gameObject.SetActive(value: true);
				monoData.btnBuy.gameObject.SetActive(value: false);
			}
		}
		Signals.Get<ChangeNameSignal>().AddListener(OnChangeNameSuccess);
		monoData.inputSignature.onValueChanged.AddListener(OnInputNameChange);
	}

	protected override void OnClose()
	{
		Signals.Get<ChangeNameSignal>().RemoveListener(OnChangeNameSuccess);
		monoData.inputSignature.onValueChanged.RemoveListener(OnInputNameChange);
		_randomIds = null;
		_randomName = null;
	}

	private bool CheckName()
	{
		if (string.IsNullOrEmpty(monoData.inputSignature.text))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(127uL);
			return false;
		}
		return true;
	}

	private void OnClickConfirmBtn()
	{
		if (CheckName())
		{
			if (ModelFacade4All.GetModel<ModelItem>().GetItemCount(_constId) < _constNum)
			{
				ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(_constId);
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7200uL, (ulong)itemsBase.Name);
			}
			else if (monoData.inputSignature.text == _modelPlayer.UserData.UserName)
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(986uL);
			}
			else if (_isRandomName)
			{
				_modelPlayer.CS_ChangeNickname(_randomIds);
			}
			else
			{
				_modelPlayer.CS_ChangeNickname(monoData.inputSignature.text);
			}
		}
	}

	private void OnClickForceConfirmBtn()
	{
		if (CheckName())
		{
			if (_isRandomName)
			{
				_modelPlayer.CS_ChangeNickname(_randomIds);
			}
			else
			{
				_modelPlayer.CS_ChangeNickname(monoData.inputSignature.text);
			}
		}
	}

	private void OnButtonBgClick()
	{
		if (!string.IsNullOrEmpty(_modelPlayer.RoleName))
		{
			CloseUI();
		}
	}

	private void OnButtonBuyClick()
	{
		MonoSingleton<UIViewManager>.Instance.CloseAllFunctionPanels();
		NavigateController.Instance.DoActivityNavigateByNavId(58);
	}

	private void OnButtonRandomClick()
	{
		List<NicknameConfig> dataList = PbConfigManager.GetTables().TbNickname.DataList;
		int index = Random.Range(0, dataList.Count);
		int index2 = Random.Range(0, dataList.Count);
		GetLocalizationName(dataList.get_Item(index), dataList.get_Item(index2), out var firstName, out var lastName);
		StringBuilder stringBuilder = new StringBuilder(firstName.Length + lastName.Length);
		stringBuilder.Append(firstName);
		stringBuilder.Append(lastName);
		if (_randomIds == null)
		{
			_randomIds = new int[2];
		}
		_randomIds[0] = dataList.get_Item(index).Id;
		_randomIds[1] = dataList.get_Item(index2).Id;
		_isRandomName = true;
		_randomName = stringBuilder.ToString();
		monoData.inputSignature.text = _randomName;
	}

	private void GetLocalizationName(NicknameConfig f_Cfg, NicknameConfig l_Cfg, out string firstName, out string lastName)
	{
		switch (RuntimeSetting<LocalizationSetting>.inst.languageSelectType)
		{
		case "zh_cn":
			firstName = f_Cfg.FirstNameZhCn;
			lastName = l_Cfg.LastNameZhCn;
			break;
		case "ru":
			firstName = f_Cfg.FirstNameRu;
			lastName = l_Cfg.LastNameRu;
			break;
		case "thai":
			firstName = f_Cfg.FirstNameTh;
			lastName = l_Cfg.LastNameTh;
			break;
		case "indonesian":
			firstName = f_Cfg.FirstNameId;
			lastName = l_Cfg.LastNameId;
			break;
		default:
			firstName = f_Cfg.FirstNameEn;
			lastName = l_Cfg.LastNameEn;
			break;
		}
	}

	private void OnInputNameChange(string value)
	{
		if (!string.IsNullOrEmpty(_randomName) && _randomName.Equals(value))
		{
			_isRandomName = true;
		}
		else
		{
			_isRandomName = false;
		}
	}

	private void OnChangeNameSuccess()
	{
		MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9234uL);
		OnButtonBgClick();
	}

	protected override void AddMonoData()
	{
		monoData = GetComponent<MonoChangeNamePanelController>();
	}

	protected override void AddListeners()
	{
		monoData.btnCancel.onClick.AddListener(OnButtonBgClick);
		monoData.btnBg.onClick.AddListener(OnButtonBgClick);
		monoData.btnConfirm.onClick.AddListener(OnClickConfirmBtn);
		monoData.btnForceConfirm.onClick.AddListener(OnClickForceConfirmBtn);
		monoData.btnRandom.onClick.AddListener(OnButtonRandomClick);
		monoData.btnBuy.onClick.AddListener(OnButtonBuyClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnCancel.onClick.RemoveListener(OnButtonBgClick);
		monoData.btnBg.onClick.RemoveListener(OnButtonBgClick);
		monoData.btnConfirm.onClick.RemoveListener(OnClickConfirmBtn);
		monoData.btnForceConfirm.onClick.RemoveListener(OnClickForceConfirmBtn);
		monoData.btnRandom.onClick.RemoveListener(OnButtonRandomClick);
		monoData.btnBuy.onClick.RemoveListener(OnButtonBuyClick);
	}
}
