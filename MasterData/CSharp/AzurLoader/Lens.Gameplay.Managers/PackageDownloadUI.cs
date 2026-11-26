using System;
using System.Linq;
using System.Reflection;
using AK.Wwise;
using Azur;
using Azur.Gameplay.Log;
using Azur.VersionCheck;
using Cysharp.Threading.Tasks;
using DataSizeUnits;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;
using YooAsset;

namespace Lens.Gameplay.Managers;

public class PackageDownloadUI : MonoBehaviour
{
	private enum PackageDownloadType
	{
		None,
		Prologue,
		Integrity
	}

	private PackageDownloadType m_packageDownloadType;

	private bool isDownloadedPrologue;

	private bool m_CanEnterPrologueDirectly;

	public GameObject m_goPrologueSelect;

	public GameObject m_goIntegritySelect;

	public GameObject m_goPrologue;

	public GameObject m_goIntegrity;

	public GameObject m_goTip;

	public GameObject m_goClose;

	public GameObject m_goPadClose;

	public Image m_imgBackPad;

	public TextMeshProUGUI m_txtBackPad;

	public Button m_btnPrologue;

	public Button m_btnIntegrity;

	public Button m_btnConfirm;

	public Button m_btnClose;

	public TextMeshProUGUI m_txtPrologueSelect;

	public TextMeshProUGUI m_txtIntegritySelect;

	public TextMeshProUGUI m_txtPrologue;

	public TextMeshProUGUI m_txtIntegrity;

	public TextMeshProUGUI m_txtPrologueDescSelect;

	public TextMeshProUGUI m_txtIntegrityDescSelect;

	public TextMeshProUGUI m_txtPrologueDesc;

	public TextMeshProUGUI m_txtIntegrityDesc;

	public TextMeshProUGUI m_txtTip;

	public TextMeshProUGUI m_txtDesc;

	public TextMeshProUGUI m_btnTxt;

	public Animation m_pageAnim;

	private bool m_IsRestartDownload;

	private const string m_animOpen = "anim_packagedownload_mobile_in";

	private bool m_inShowPagePackageDownloader;

	private bool m_isItClickable;

	private long m_prologueBytes;

	private long m_integrityBytes;

	private bool m_stickUpTriggered;

	private bool m_stickDownTriggered;

	private string m_lastSubmitKeyPath;

	private string m_lastBackKeyPath;

	private AssetHandle m_submitKeyIconHandle;

	private AssetHandle m_backKeyIconHandle;

	private bool m_hideCloseCache;

	private bool m_preferGamepadKeyIcon;

	public Action downloadPrologue;

	public Action downloadIntegrity;

	private const string LANG_PROLOGUE_TITLE = "subpackage_dl_ui_1001";

	private const string LANG_INTEGRITY_TITLE = "subpackage_dl_ui_1002";

	private const string LANG_PROLOGUE_DESC = "subpackage_dl_ui_1003";

	private const string LANG_INTEGRITY_DESC = "subpackage_dl_ui_1004";

	private const string LANG_MAIN_DESC = "subpackage_dl_ui_1005";

	private const string LANG_DOWNLOAD = "subpackage_dl_ui_1006";

	private const string LANG_TIP = "subpackage_dl_ui_1007";

	private const string LANG_GET_AHEAD = "subpackage_dl_ui_1009";

	private const string LANG_BTN_TXT = "subpackage_dl_ui_1010";

	private const string LANG_INTEGRITYBYTES_TXT = "subpackage_dl_ui_1011";

	private const string LANG_CALCULATING_TXT = "subpackage_calculating";

	private const string LANG_QUIT = "quit";

	public void InitPackageDownloader(long prologueBytes, long integrityBytes)
	{
		m_inShowPagePackageDownloader = true;
		m_isItClickable = true;
		m_prologueBytes = prologueBytes;
		m_integrityBytes = integrityBytes;
		InitPage();
		OpenPage();
		if (prologueBytes <= 0)
		{
			SetPreemptPrologue();
		}
	}

	public void InitPage()
	{
		isDownloadedPrologue = m_prologueBytes <= 0;
		if (isDownloadedPrologue)
		{
			SetPrologueInfo(isPrologue: false);
		}
	}

	public void OpenPage()
	{
		gameObject.SetActive(value: true);
		if (m_pageAnim != null)
		{
			m_pageAnim.Play("anim_packagedownload_mobile_in");
		}
		OnSelectDownload((!isDownloadedPrologue) ? PackageDownloadType.Prologue : PackageDownloadType.Integrity);
		BindEvents();
		if (m_inShowPagePackageDownloader)
		{
			SetByDownText();
		}
		else
		{
			RefreshDownText().Forget();
		}
		m_lastSubmitKeyPath = null;
		m_lastBackKeyPath = null;
		m_preferGamepadKeyIcon = Gamepad.current != null || Gamepad.all.Count > 0;
		RefreshGamepadKeyIcons();
	}

	private void Awake()
	{
		gameObject.SetActive(value: false);
	}

	private void OnEnable()
	{
		InputSystem.onEvent += new Action<InputEventPtr, InputDevice>(OnInputEvent);
		InputSystem.onDeviceChange += OnDeviceChange;
	}

	private void OnDisable()
	{
		InputSystem.onEvent -= new Action<InputEventPtr, InputDevice>(OnInputEvent);
		InputSystem.onDeviceChange -= OnDeviceChange;
	}

	private void OnDestroy()
	{
		UnbindEvents();
		ReleaseKeyIconHandle(ref m_submitKeyIconHandle);
		ReleaseKeyIconHandle(ref m_backKeyIconHandle);
	}

	private void OnDeviceChange(InputDevice device, InputDeviceChange change)
	{
		if (device is Gamepad && (change == InputDeviceChange.Added || change == InputDeviceChange.Removed || change == InputDeviceChange.Reconnected || change == InputDeviceChange.Disconnected))
		{
			if (Gamepad.current == null && Gamepad.all.Count == 0)
			{
				m_preferGamepadKeyIcon = false;
			}
			m_lastSubmitKeyPath = null;
			m_lastBackKeyPath = null;
			RefreshGamepadKeyIcons();
		}
	}

	private void OnInputEvent(InputEventPtr eventPtr, InputDevice device)
	{
		if ((!(device is Gamepad) && !(device is Keyboard) && !(device is UnityEngine.InputSystem.Pointer)) || (!eventPtr.IsA<StateEvent>() && !eventPtr.IsA<DeltaStateEvent>()))
		{
			return;
		}
		using InputControlExtensions.InputEventControlEnumerator inputEventControlEnumerator = eventPtr.EnumerateChangedControls(device, 0.1f).GetEnumerator();
		if (inputEventControlEnumerator.MoveNext())
		{
			_ = inputEventControlEnumerator.Current;
			SetInputPreferGamepad(device is Gamepad);
		}
	}

	private void SetInputPreferGamepad(bool preferGamepad)
	{
		if (m_preferGamepadKeyIcon != preferGamepad)
		{
			m_preferGamepadKeyIcon = preferGamepad;
			m_lastSubmitKeyPath = null;
			m_lastBackKeyPath = null;
			RefreshGamepadKeyIcons();
		}
	}

	private void Update()
	{
		if (!m_isItClickable)
		{
			return;
		}
		Gamepad current = Gamepad.current;
		if (current != null)
		{
			float num = current.leftStick.y.ReadValue();
			if (current.dpad.up.wasPressedThisFrame || (num > 0.5f && !m_stickUpTriggered))
			{
				m_stickUpTriggered = true;
				SelectByGamepad(PackageDownloadType.Prologue);
			}
			else if (num <= 0.5f)
			{
				m_stickUpTriggered = false;
			}
			if (current.dpad.down.wasPressedThisFrame || (num < -0.5f && !m_stickDownTriggered))
			{
				m_stickDownTriggered = true;
				SelectByGamepad(PackageDownloadType.Integrity);
			}
			else if (num >= -0.5f)
			{
				m_stickDownTriggered = false;
			}
			if (current.buttonSouth.wasPressedThisFrame)
			{
				OnClickConfirm();
			}
			if (m_goPadClose.activeInHierarchy && current.buttonEast.wasPressedThisFrame)
			{
				OnClickClose();
			}
		}
	}

	private void BindEvents()
	{
		m_btnConfirm.onClick.AddListener(OnClickConfirm);
		m_btnPrologue.onClick.AddListener(OnClickPrologue);
		m_btnIntegrity.onClick.AddListener(OnClickIntegrity);
		m_btnClose.onClick.AddListener(OnClickClose);
	}

	private void UnbindEvents()
	{
		m_btnConfirm.onClick.RemoveListener(OnClickConfirm);
		m_btnPrologue.onClick.RemoveListener(OnClickPrologue);
		m_btnIntegrity.onClick.RemoveListener(OnClickIntegrity);
		m_btnClose.onClick.RemoveListener(OnClickClose);
	}

	public void SetPreemptPrologue()
	{
		m_CanEnterPrologueDirectly = true;
		SetTextSafe(m_txtPrologueDescSelect, BuiltInLangStringUtility.Get("subpackage_dl_ui_1009"));
		SetTextSafe(m_txtPrologueDesc, BuiltInLangStringUtility.Get("subpackage_dl_ui_1009"));
		SetPrologueInfo(isPrologue: true);
		ShowBtnTxt(m_packageDownloadType == PackageDownloadType.Prologue);
	}

	private void SetPrologueInfo(bool isPrologue)
	{
		if (m_btnPrologue != null)
		{
			m_btnPrologue.gameObject.SetActive(isPrologue);
		}
	}

	public void SetRestartPrologue()
	{
		gameObject.layer = 15;
		m_IsRestartDownload = true;
		if (m_goTip != null)
		{
			m_goTip.gameObject.SetActive(value: true);
		}
	}

	private void SelectByGamepad(PackageDownloadType type)
	{
		switch (type)
		{
		case PackageDownloadType.Prologue:
			if (!(m_btnPrologue == null) && m_btnPrologue.gameObject.activeSelf)
			{
				OnClickPrologue();
			}
			break;
		case PackageDownloadType.Integrity:
			OnClickIntegrity();
			break;
		}
	}

	private void OnClickPrologue()
	{
		OnSelectDownload(PackageDownloadType.Prologue);
		AudioManager.Play("Play_SFX_System_UI_Package_Select");
	}

	private void OnClickIntegrity()
	{
		OnSelectDownload(PackageDownloadType.Integrity);
		AudioManager.Play("Play_SFX_System_UI_Package_Select");
	}

	private void OnSelectDownload(PackageDownloadType downloadType)
	{
		if (m_packageDownloadType != downloadType)
		{
			m_packageDownloadType = downloadType;
			bool flag = m_packageDownloadType == PackageDownloadType.Prologue;
			ShowBtnTxt(flag);
			SetActiveSafe(m_goPrologueSelect, flag);
			SetActiveSafe(m_goPrologue, !flag);
			SetActiveSafe(m_goIntegritySelect, !flag);
			SetActiveSafe(m_goIntegrity, flag);
		}
	}

	private void ShowBtnTxt(bool isPrologueSelected)
	{
		if (isPrologueSelected)
		{
			SetTextSafe(m_txtDesc, BuiltInLangStringUtility.Get("subpackage_dl_ui_1005"));
			SetTextSafe(m_btnTxt, m_CanEnterPrologueDirectly ? BuiltInLangStringUtility.Get("subpackage_dl_ui_1010") : BuiltInLangStringUtility.Get("subpackage_dl_ui_1006"));
		}
		else
		{
			SetTextSafe(m_txtDesc, BuiltInLangStringUtility.Get("subpackage_dl_ui_1011"));
			SetTextSafe(m_btnTxt, BuiltInLangStringUtility.Get("subpackage_dl_ui_1006"));
		}
	}

	private void SetActiveSafe(GameObject go, bool active)
	{
		if (go != null && go.activeSelf != active)
		{
			go.SetActive(active);
		}
	}

	private void RefreshGamepadKeyIcons()
	{
		Image image = m_btnConfirm?.transform.parent.Find("shortKey/imgTemp")?.GetComponent<Image>();
		if (image == null)
		{
			return;
		}
		Gamepad gamepad = Gamepad.current;
		if (gamepad == null && Gamepad.all.Count > 0)
		{
			gamepad = Gamepad.all.get_Item(0);
		}
		string text = ((m_preferGamepadKeyIcon && gamepad != null) ? (gamepad.layout + "|" + gamepad.description.product + "|" + gamepad.description.manufacturer) : "");
		string text2;
		if (text == "")
		{
			text2 = null;
		}
		else if (text.Contains("DualSense"))
		{
			text2 = "UI/StaticPages/Textures/GamePad/PS5/filled_A.png";
		}
		else if (text.Contains("DualShock"))
		{
			text2 = "UI/StaticPages/Textures/GamePad/PS4/filled_A.png";
		}
		else
		{
			text2 = ((text.Contains("Switch") || text.Contains("Nintendo")) ? "UI/StaticPages/Textures/GamePad/Switch/filled_B.png" : "UI/StaticPages/Textures/GamePad/Xbox/filled_A.png");
		}
		RefreshKeyImg(image, text2, ref m_lastSubmitKeyPath, ref m_submitKeyIconHandle);
		image.transform.parent.gameObject.SetActive(text2 != null && text2 == m_lastSubmitKeyPath);
		if (!m_hideCloseCache)
		{
			string text3;
			if (text == "")
			{
				text3 = null;
			}
			else if (text.Contains("DualSense"))
			{
				text3 = "UI/StaticPages/Textures/GamePad/PS5/filled_B.png";
			}
			else if (text.Contains("DualShock"))
			{
				text3 = "UI/StaticPages/Textures/GamePad/PS4/filled_B.png";
			}
			else
			{
				text3 = ((text.Contains("Switch") || text.Contains("Nintendo")) ? "UI/StaticPages/Textures/GamePad/Switch/filled_A.png" : "UI/StaticPages/Textures/GamePad/Xbox/filled_B.png");
			}
			RefreshKeyImg(m_imgBackPad, text3, ref m_lastBackKeyPath, ref m_backKeyIconHandle);
			bool flag = text3 != null && text3 == m_lastBackKeyPath;
			SetActiveSafe(m_goPadClose, flag);
			SetActiveSafe(m_goClose, !flag);
		}
	}

	private void RefreshKeyImg(Image img, string path, ref string lastPath, ref AssetHandle handle)
	{
		if (!(img == null) && path != null && path != lastPath)
		{
			AssetHandle assetHandle = AzurAssets.LoadAssetSync<Sprite>(path);
			Sprite sprite = ((assetHandle != null && assetHandle.Status == EOperationStatus.Succeed) ? assetHandle.GetAssetObject<Sprite>() : null);
			if (sprite != null)
			{
				img.sprite = sprite;
				ReleaseKeyIconHandle(ref handle);
				m_submitKeyIconHandle = assetHandle;
			}
			else if (assetHandle != null && assetHandle.IsValid)
			{
				assetHandle.Release();
			}
			lastPath = ((sprite != null) ? path : null);
		}
	}

	private void ReleaseKeyIconHandle(ref AssetHandle handle)
	{
		AssetHandle assetHandle = handle;
		if (assetHandle != null && assetHandle.IsValid)
		{
			handle.Release();
		}
		handle = null;
	}

	private void OnClickConfirm()
	{
		if (!m_isItClickable)
		{
			return;
		}
		if (m_packageDownloadType == PackageDownloadType.Integrity)
		{
			InfoManager.SetDownloadIntegrity(isIntegrity: true);
			Singleton<ResCheckManager>.Instance.SetResourceDownloadType(EResourceDownloadType.IntegrityUpdate);
		}
		else
		{
			InfoManager.SetDownloadIntegrity(isIntegrity: false);
			if (!m_CanEnterPrologueDirectly)
			{
				Singleton<ResCheckManager>.Instance.SetResourceDownloadType(EResourceDownloadType.PrologueUpdate);
			}
		}
		AudioManager.Play("Play_SFX_System_UI_Package_Confirm");
		if (m_IsRestartDownload)
		{
			ExecutionPatchManagerMethod("StartPrologueDownloadFSM");
			m_IsRestartDownload = false;
			return;
		}
		switch (m_packageDownloadType)
		{
		case PackageDownloadType.Prologue:
			if (downloadPrologue != null)
			{
				downloadPrologue();
			}
			break;
		case PackageDownloadType.Integrity:
			if (downloadIntegrity != null)
			{
				downloadIntegrity();
			}
			else if (isDownloadedPrologue)
			{
				ExecutionPatchManagerMethod("StartIntegrityDownloadFSM");
			}
			break;
		}
	}

	private void ExecutionPatchManagerMethod(string function)
	{
		Assembly assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly a) => a.GetName().Name == AssemblyHotfixUtil.Assembly.AzurGame);
		if (assembly == null)
		{
			MJLog.LogError("[未找到热更程序集]", ELogModule.Login);
			return;
		}
		Type type = assembly.GetType("Lens.Gameplay.Login.GameUpdatePatchManager");
		if (type == null)
		{
			MJLog.LogError("[未找到GameUpdatePatchManager类型]", ELogModule.Login);
			return;
		}
		object obj = type.GetProperty("Instance")?.GetValue(null);
		if (obj == null)
		{
			MJLog.LogError("[PatchManager实例为空]", ELogModule.Login);
		}
		else
		{
			type.GetMethod(function)?.Invoke(obj, null);
		}
	}

	public void HideBtnClose()
	{
		if (m_goClose != null)
		{
			m_goClose.SetActive(value: false);
		}
		if (m_goTip != null)
		{
			m_goTip.gameObject.SetActive(value: false);
		}
		SetActiveSafe(m_goPadClose, active: false);
		m_hideCloseCache = true;
	}

	private void OnClickClose()
	{
		ExecutionPatchManagerMethod("OnResetPackageDownload");
		AudioManager.Play("Play_SFX_System_UI_Package_Close");
	}

	private async UniTaskVoid RefreshDownText()
	{
		SetCalculatingText();
		m_prologueBytes = await Singleton<ResCheckManager>.GetInstance().GetPrologueDownloadBytes();
		m_integrityBytes = await Singleton<ResCheckManager>.GetInstance().GetAllDownloadBytes();
		m_isItClickable = true;
		SetByDownText();
	}

	private void SetCalculatingText()
	{
		string prologueDesc = string.Format(BuiltInLangStringUtility.Get("subpackage_dl_ui_1003"), BuiltInLangStringUtility.Get("subpackage_calculating"));
		string integrityDesc = string.Format(BuiltInLangStringUtility.Get("subpackage_dl_ui_1004"), BuiltInLangStringUtility.Get("subpackage_calculating"));
		SetByTextSafe(prologueDesc, integrityDesc);
	}

	private void SetByDownText()
	{
		string arg = new DataSize(m_prologueBytes).Normalize().CustomToString();
		string prologueDesc = string.Format(BuiltInLangStringUtility.Get("subpackage_dl_ui_1003"), arg);
		string arg2 = new DataSize(m_integrityBytes).Normalize().CustomToString();
		string integrityDesc = string.Format(BuiltInLangStringUtility.Get("subpackage_dl_ui_1004"), arg2);
		SetByTextSafe(prologueDesc, integrityDesc);
	}

	private void SetByTextSafe(string prologueDesc, string integrityDesc)
	{
		SetTextSafe(m_txtPrologueDescSelect, prologueDesc);
		SetTextSafe(m_txtPrologueDesc, prologueDesc);
		SetTextSafe(m_txtPrologueSelect, BuiltInLangStringUtility.Get("subpackage_dl_ui_1001"));
		SetTextSafe(m_txtPrologue, BuiltInLangStringUtility.Get("subpackage_dl_ui_1001"));
		SetTextSafe(m_txtIntegrityDescSelect, integrityDesc);
		SetTextSafe(m_txtIntegrityDesc, integrityDesc);
		SetTextSafe(m_txtIntegritySelect, BuiltInLangStringUtility.Get("subpackage_dl_ui_1002"));
		SetTextSafe(m_txtIntegrity, BuiltInLangStringUtility.Get("subpackage_dl_ui_1002"));
		SetTextSafe(m_txtTip, BuiltInLangStringUtility.Get("subpackage_dl_ui_1007"));
		SetTextSafe(m_btnTxt, BuiltInLangStringUtility.Get("subpackage_dl_ui_1006"));
		SetTextSafe(m_txtBackPad, BuiltInLangStringUtility.Get("quit"));
	}

	private void SetTextSafe(TextMeshProUGUI txt, string content)
	{
		if (txt != null)
		{
			txt.text = content;
		}
	}
}
