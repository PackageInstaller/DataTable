using System.Collections.Generic;
using System.Text;
using CSnap.Core;
using CSnap.Setting;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LoginNameWindowController : AWindowController
{
	private MonoLoginNameWindowController monoData;

	private ModelPlayer _modelPlayer;

	private bool _isRandomName;

	private int[] _randomIds;

	private string _randomName;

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
		Signals.Get<ChangeNameSignal>().AddListener(OnChangeNameSuccess);
		_modelPlayer = ModelFacade4All.GetModel<ModelPlayer>();
		string roleName = _modelPlayer.RoleName;
		monoData.inputSignature.text = roleName;
		monoData.inputSignature.onValueChanged.AddListener(OnInputNameChange);
	}

	protected override void OnClose()
	{
		Signals.Get<ChangeNameSignal>().RemoveListener(OnChangeNameSuccess);
		monoData.inputSignature.onValueChanged.RemoveListener(OnInputNameChange);
		_randomIds = null;
		_randomName = null;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnReset()
	{
	}

	private void OnChangeNameSuccess()
	{
		monoData.btnEnter.interactable = false;
		monoData.btnRandom.interactable = false;
		if (!RuntimeSetting<GameSetting>.inst.enableTuorial || !RuntimeSetting<GameSetting>.inst.enableGuide)
		{
			CloseUI();
		}
	}

	private void OnBtnRandomClick()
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

	private void OnBtnEnterClick()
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

	private bool CheckName()
	{
		if (string.IsNullOrEmpty(monoData.inputSignature.text))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(127uL);
			return false;
		}
		return true;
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

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLoginNameWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnRandom.onClick.AddListener(OnBtnRandomClick);
		monoData.btnEnter.onClick.AddListener(OnBtnEnterClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnRandom.onClick.RemoveListener(OnBtnRandomClick);
		monoData.btnEnter.onClick.RemoveListener(OnBtnEnterClick);
	}
}
