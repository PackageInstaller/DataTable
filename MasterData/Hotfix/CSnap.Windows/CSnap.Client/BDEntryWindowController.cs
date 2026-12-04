using CSnap.Core;
using CSnap.UIFramework;
using Model;

namespace CSnap.Client;

public class BDEntryWindowController : AWindowController
{
	private MonoBDEntryWindowController monoData;

	protected override void OnOpen()
	{
		monoData.txtRoleCore.SetText(Util.EnumValue(ModelBDComp.LanguageID.RoleBD));
		monoData.txtNmlCore.SetText(Util.EnumValue(ModelBDComp.LanguageID.NormalBD));
	}

	protected override void OnClose()
	{
	}

	protected override void OnReset()
	{
	}

	private void OnBtnRoleCoreClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BuildDeckIndexWindowController", new OpenBDCompData(1, 0));
	}

	private void OnBtnNmlCoreClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BuildDeckIndexWindowController", new OpenBDCompData(0, 0));
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBDEntryWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnRoleCore.onClick.AddListener(OnBtnRoleCoreClick);
		monoData.btnNmlCore.onClick.AddListener(OnBtnNmlCoreClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnRoleCore.onClick.RemoveListener(OnBtnRoleCoreClick);
		monoData.btnNmlCore.onClick.RemoveListener(OnBtnNmlCoreClick);
	}
}
