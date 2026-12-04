using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIPetEditName : UIBaseWindow
{
	protected class UIB_UIPetEditName
	{
		public ExButton btnCancel { get; protected set; }

		public ExButton btnConfirm { get; protected set; }

		public ExInputField inputName { get; protected set; }

		public GameObject emptyTip { get; protected set; }

		public ExText textErrorTip { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnCancel", out var value);
			btnCancel = value;
			__binding.TryGetVariableValue<ExButton>("btnConfirm", out var value2);
			btnConfirm = value2;
			__binding.TryGetVariableValue<ExInputField>("inputName", out var value3);
			inputName = value3;
			__binding.TryGetVariableValue<GameObject>("emptyTip", out var value4);
			emptyTip = value4;
			__binding.TryGetVariableValue<ExText>("textErrorTip", out var value5);
			textErrorTip = value5;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIPetEditName",
		layer = EUILayer.Normal
	};

	private Pet pet;

	private string oldName;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIPetEditName ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIPetEditName();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		SetData(data as UD_PetEditName);
		ShowView();
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.inputName.onEndEdit.AddListener(OnInputEnd);
		ui.btnConfirm.onClick.AddListener(OnClickConfirm);
		ui.btnCancel.onClick.AddListener(OnClickCancel);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void SetData(UD_PetEditName data)
	{
		pet = data.pet;
		oldName = pet.GetName();
	}

	private void ShowView()
	{
		string name = pet.GetName();
		bool activeEmptyTip = IsDefaultName(name);
		ShowName(name);
		ShowErrorTip("");
		SetActiveEmptyTip(activeEmptyTip);
	}

	private bool IsDefaultName(string name)
	{
		if (!string.IsNullOrEmpty(name))
		{
			return string.Equals(name, pet.cfgData.Name);
		}
		return true;
	}

	private void ShowName(string name)
	{
		ui.inputName.text = name;
	}

	private void ShowErrorTip(string tip)
	{
		ui.textErrorTip.text = tip;
	}

	private void SetActiveEmptyTip(bool active)
	{
		ui.emptyTip.SetActive(value: true);
	}

	private void OnInputEnd(string val)
	{
		bool flag = string.IsNullOrEmpty(val);
		SetActiveEmptyTip(flag);
		if (flag)
		{
			ShowErrorTip(APIUIPet.GetPetNameNullError());
		}
	}

	private void OnClickConfirm()
	{
		string text = ui.inputName.text;
		if (string.Equals(oldName, text))
		{
			Close();
		}
		else if (string.IsNullOrEmpty(text))
		{
			ShowErrorTip(APIUIPet.GetPetNameNullError());
		}
		else if (text.GetCharacterCount() > TableCenter.global.PetNameMaxLen)
		{
			ShowErrorTip(APIUIPet.GetPetNameCountOutOfLimitError(text));
		}
		else
		{
			SendChangePetName(text).Forget();
		}
	}

	private async UniTaskVoid SendChangePetName(string petName)
	{
		CNetPet.RenameResultData renameResultData = await PetModule.NetCore.CS_rename(pet.id, petName);
		if (renameResultData.IsSuccess)
		{
			pet.UpdateName(petName);
			MsgDispatcher.Broadcast(MsgEventType.PetRenameSuccess);
			Close();
			return;
		}
		if (renameResultData.code == 11005)
		{
			NoticeModule.ShowNoticeNoCall(20190);
			ShowErrorTip(string.Empty);
			return;
		}
		CfgErrorCode cfgErrorCode = TableCenter.errorCode.Get(renameResultData.code);
		if (cfgErrorCode != null)
		{
			ShowErrorTip(cfgErrorCode.Describe);
		}
	}

	private void OnClickCancel()
	{
		Close();
	}
}
