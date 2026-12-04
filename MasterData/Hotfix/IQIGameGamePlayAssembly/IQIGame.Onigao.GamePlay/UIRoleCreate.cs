using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UIRoleCreate : UIBaseWindow
{
	protected class UIB_UIRoleCreate
	{
		public ExButton btn_Random { get; protected set; }

		public ExButton btn_Next { get; protected set; }

		public ExInputField input_Rolename { get; protected set; }

		public ExToggle toggleMale { get; protected set; }

		public ExToggle toggleFemale { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btn_Random", out var value);
			btn_Random = value;
			__binding.TryGetVariableValue<ExButton>("btn_Next", out var value2);
			btn_Next = value2;
			__binding.TryGetVariableValue<ExInputField>("input_Rolename", out var value3);
			input_Rolename = value3;
			__binding.TryGetVariableValue<ExToggle>("toggleMale", out var value4);
			toggleMale = value4;
			__binding.TryGetVariableValue<ExToggle>("toggleFemale", out var value5);
			toggleFemale = value5;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIRoleCreate",
		layer = EUILayer.Main
	};

	private RoleGender RoleSex;

	private AutoResetUniTaskCompletionSource taskSource;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIRoleCreate ui { get; set; }

	public UD_RoleCreate UD_RoleCreate => _data as UD_RoleCreate;

	protected override void BeforeInit()
	{
		ui = new UIB_UIRoleCreate();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.btn_Next.onClick.AddListener(OnClickNewGameRole);
		ui.btn_Random.onClick.AddListener(OnRandName);
		ui.toggleFemale.onValueChanged.AddListener(OnFemaleValChged);
		ui.toggleMale.onValueChanged.AddListener(OnMaleValChged);
		VwTogInfo(ui.toggleFemale, RoleGender.Female);
		VwTogInfo(ui.toggleMale, RoleGender.Male);
		OnRandName();
	}

	protected override void OnShow(UIBaseData data)
	{
		taskSource = UD_RoleCreate.taskRoleCreateSource;
	}

	protected override void OnHide()
	{
		if (taskSource != null)
		{
			AutoResetUniTaskCompletionSource autoResetUniTaskCompletionSource = taskSource;
			taskSource = null;
			autoResetUniTaskCompletionSource.TrySetResult();
		}
	}

	private void OnRandName()
	{
		ui.input_Rolename.text = Singleton<LoadPlayerModule>.Instance.GetRandRoleName();
	}

	private void OnFemaleValChged(bool isOn)
	{
		if (isOn)
		{
			RoleSex = RoleGender.Female;
		}
	}

	private void OnMaleValChged(bool isOn)
	{
		if (isOn)
		{
			RoleSex = RoleGender.Male;
		}
	}

	private void VwTogInfo(ExToggle tog, RoleGender roleSex)
	{
		CfgRole roleInfo = Singleton<LoadPlayerModule>.Instance.GetRoleInfo(roleSex);
		ExRawImage componentInChildren = tog.GetComponentInChildren<ExRawImage>();
		SetRawImageTexture(componentInChildren, roleInfo.BustImage_fullPath);
	}

	private void OnClickNewGameRole()
	{
		string text = ui.input_Rolename.text;
		if (!string.IsNullOrEmpty(text))
		{
			Singleton<LoadPlayerModule>.Instance.CreateRoleAsync(RoleSex, text).Forget();
		}
	}

	protected override void OnDispose()
	{
	}
}
