using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;

namespace IQIGame.Onigao.GamePlay;

public class UIFormationEditName : UIBaseWindow
{
	protected class UIB_UIFormationEditName
	{
		public ExButton btnCancel { get; protected set; }

		public ExButton btnConfirm { get; protected set; }

		public ExInputField inputName { get; protected set; }

		public ExText textTip { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnCancel", out var value);
			btnCancel = value;
			__binding.TryGetVariableValue<ExButton>("btnConfirm", out var value2);
			btnConfirm = value2;
			__binding.TryGetVariableValue<ExInputField>("inputName", out var value3);
			inputName = value3;
			__binding.TryGetVariableValue<ExText>("textTip", out var value4);
			textTip = value4;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIFormationEditName",
		layer = EUILayer.Pop
	};

	private FormationData formationData;

	private int _tabIndex;

	private string oldName;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIFormationEditName ui { get; set; }

	public static UD_FormationEditName CreateUIData(int tabIndex)
	{
		UD_FormationEditName uD_FormationEditName = ClassPool<UD_FormationEditName>.Get();
		uD_FormationEditName.tabIndex = tabIndex;
		return uD_FormationEditName;
	}

	protected override void BeforeInit()
	{
		ui = new UIB_UIFormationEditName();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_FormationEditName uD_FormationEditName = (UD_FormationEditName)data;
		_tabIndex = uD_FormationEditName.tabIndex;
		formationData = Singleton<FormationModule>.Instance.GetFormationByIndex(_tabIndex);
		oldName = APIUIFormation.GetFormNameText(formationData.formName, formationData.formId);
		ui.inputName.text = oldName;
		ui.textTip.text = string.Empty;
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnCancel.onClick.AddListener(OnClickBtnCancel);
		ui.btnConfirm.onClick.AddListener(OnClickBtnConfirm);
		ui.inputName.onValueChanged.AddListener(OnInputValueChanged);
	}

	protected override void OnDispose()
	{
	}

	private void OnInputValueChanged(string text)
	{
		if (text.GetUnicodeWith(zero2one: true) > FormationConst.MaxLengthOfName)
		{
			ui.textTip.text = APIUIFormation.GetNameLenOutOfLimitError();
		}
		else
		{
			ui.textTip.text = string.Empty;
		}
	}

	private void OnClickBtnCancel()
	{
		Close();
	}

	private void OnClickBtnConfirm()
	{
		string text = ui.inputName.text;
		if (string.Equals(oldName, text))
		{
			Close();
			return;
		}
		if (string.IsNullOrEmpty(text))
		{
			NoticeModule.ShowNoticeNoCall(20155);
			return;
		}
		int unicodeWith = text.GetUnicodeWith(zero2one: true);
		int maxLengthOfName = FormationConst.MaxLengthOfName;
		if (unicodeWith > maxLengthOfName)
		{
			NoticeModule.ShowNoticeNoCall(20154);
		}
		else
		{
			SendSetFormName(text).Forget();
		}
	}

	private async UniTaskVoid SendSetFormName(string name)
	{
		CNetFormation.SetFormNameResultData setFormNameResultData = await FormationModule.NetCore.CS_setFormName(formationData.formId, name);
		if (setFormNameResultData.IsSuccess)
		{
			Close();
		}
		else if (setFormNameResultData.code == 10009)
		{
			NoticeModule.ShowNoticeNoCall(20190);
		}
		else
		{
			NoticeModule.ShowErrorNotice(setFormNameResultData.code);
		}
	}
}
