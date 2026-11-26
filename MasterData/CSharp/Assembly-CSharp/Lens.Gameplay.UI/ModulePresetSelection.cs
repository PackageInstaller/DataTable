using System;
using System.Collections.Generic;
using System.IO;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModulePresetSelection : UIModule
{
	private const string OnClick_Return = "onClick_return";

	private const string OnClick_Save_As_Preset = "OnClick_Save_As_Preset";

	private const string OnClick_Apply_Preset = "OnClick_Apply_Preset";

	private const string IMG_HEAD1 = "imgHead1";

	private const string IMG_HEAD2 = "imgHead2";

	private const string IMG_HEAD3 = "imgHead3";

	private const string IMG_HEAD4 = "imgHead4";

	private const int PRESET_SLOT_COUNT = 3;

	private static Vector3 MALE_IMG_POS = new Vector3(-22f, 0f, 0f);

	private static Vector3 FEMALE_IMG_POS = new Vector3(16f, 40f, 0f);

	private static Vector2 IMG_PLAYER_SIZE = new Vector2(486.81f, 601.36f);

	private int m_sex = 1;

	private int m_curSelectedIdx;

	private int m_curPuttingOnPresetId;

	private string m_curPlayerCapturePath = "";

	private List<string> m_presetImgPaths = new List<string>();

	private Texture2D m_curPlayerTexture;

	private Dictionary<int, Texture2D> m_textures = new Dictionary<int, Texture2D>();

	private Action<PlayerWardrobeData> m_callback;

	private PlayerWardrobeData m_curPlayerWardrobeData;

	private IReadOnlyDictionary<int, PlayerWardrobeData> m_wardrobeDataList = new Dictionary<int, PlayerWardrobeData>();

	private LImage m_curPlayerImg;

	private List<LImage> m_presetImgList = new List<LImage>();

	private LImageBinderWrap<Sprite> m_curPlayerSprite;

	private List<LImageBinderWrap<Sprite>> m_presetSpriteList = new List<LImageBinderWrap<Sprite>>(4);

	private LButton m_curPlayerSelection;

	private List<LButton> m_presetSelectionList = new List<LButton>();

	private RectTransform m_curPlayerTip;

	private List<RectTransform> m_showingTipList = new List<RectTransform>();

	private List<RectTransform> m_selectBoarderList = new List<RectTransform>();

	private List<RectTransform> m_emptyRectList = new List<RectTransform>();

	private List<RectTransform> m_bgRectList = new List<RectTransform>();

	private Sprite m_curSprite;

	private List<Sprite> m_spriteList = new List<Sprite>(4);

	private RectTransform m_rectModuleCommonTipBase;

	private ModuleCommonTipBase m_moduleCommonTipBase;

	private RectTransform m_putOnTip;

	private RectTransform m_applyBtnTrans;

	private RectTransform m_saveBtnTrans;

	private bool m_eventsRegistered;

	private RectTransform m_saveMask;

	private Action m_endSave;

	public override void BindComponent()
	{
		base.BindComponent();
		m_curPlayerSprite = new LImageBinderWrap<Sprite>("imgHead1", bind);
		m_curPlayerImg = bind.GetComponent<LImage>("PresetImg1");
		m_curPlayerSelection = bind.GetComponent<LButton>("SelectionBtn1");
		m_putOnTip = bind.GetComponent<RectTransform>("putOnTip");
		m_curPlayerTip = bind.GetComponent<RectTransform>("ApplyTrans1");
		BindPresetComponents();
		m_rectModuleCommonTipBase = bind.GetComponent<RectTransform>("ModuleCommonTipBase");
		m_applyBtnTrans = bind.GetComponent<RectTransform>("ApplyBtnTrans");
		m_saveBtnTrans = bind.GetComponent<RectTransform>("SaveBtnTrans");
		m_saveMask = bind.GetComponent<RectTransform>("SaveMask");
		m_saveMask.gameObject.SetActive(value: false);
		m_moduleCommonTipBase = AddModule<ModuleCommonTipBase, GameObject>(this, m_rectModuleCommonTipBase.gameObject);
	}

	private void BindPresetComponents()
	{
		m_presetSpriteList.Clear();
		m_presetImgList.Clear();
		m_presetSelectionList.Clear();
		m_showingTipList.Clear();
		m_selectBoarderList.Clear();
		m_emptyRectList.Clear();
		m_bgRectList.Clear();
		for (int i = 0; i < 3; i++)
		{
			int num = i + 2;
			m_presetSpriteList.Add(new LImageBinderWrap<Sprite>($"imgHead{num}", bind));
			m_presetImgList.Add(bind.GetComponent<LImage>($"PresetImg{num}"));
			m_presetSelectionList.Add(bind.GetComponent<LButton>($"SelectionBtn{num}"));
			m_showingTipList.Add(bind.GetComponent<RectTransform>($"ApplyTrans{num}"));
			m_selectBoarderList.Add(bind.GetComponent<RectTransform>($"PresetSelectBoarder{i + 1}"));
			m_emptyRectList.Add(bind.GetComponent<RectTransform>($"EmptyRect{i + 1}"));
			m_bgRectList.Add(bind.GetComponent<RectTransform>($"presetBg{i + 1}"));
		}
	}

	public override void Created()
	{
		m_curSelectedIdx = 0;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		RegisterEvents();
		SetBottomView(isPuttingOn: true);
		SetSelectedTip(m_curSelectedIdx);
		InitCommonTipModule();
	}

	public void InitCommonTipModule()
	{
		ModuleCommonTipBase.ModuleCommonTipBaseParams moduleCommonTipBaseParams = new ModuleCommonTipBase.ModuleCommonTipBaseParams();
		moduleCommonTipBaseParams.txtTitle = TDWordsTable.GetData("ui_wardrobe_preset_title").words.value;
		moduleCommonTipBaseParams.txtCancel = TDWordsTable.GetData("ui_wardrobe_preset_save_btn").words.value;
		moduleCommonTipBaseParams.txtConfirm = TDWordsTable.GetData("ui_wardrobe_preset_apply_btn").words.value;
		moduleCommonTipBaseParams.hideConfirm = true;
		moduleCommonTipBaseParams.hideCancel = true;
		m_moduleCommonTipBase.SetInitModule(moduleCommonTipBaseParams);
		m_moduleCommonTipBase.SetGeneralCallBack(OnCloseSelection, null, null);
	}

	public void OnCloseSelection()
	{
		m_endSave?.Invoke();
		UIEntityRegistry.RunBevSystem(this, EUIStatus.Hide);
		UIEntityRegistry.RunBevSystem(this, EUIStatus.Closed);
		gameObject.SetActive(value: false);
	}

	private void OnApply()
	{
		ApplyCurSetting();
	}

	private void OnSave()
	{
		SaveAsPreset();
	}

	public async void UpdateData(int sex)
	{
		try
		{
			if (!bOpen)
			{
				UIEntityRegistry.RunBevSystem(this, EUIStatus.PreOpen);
				UIEntityRegistry.RunBevSystem(this, EUIStatus.Opened);
				UIEntityRegistry.RunBevSystem(this, EUIStatus.Showed);
			}
			m_sex = sex;
			m_curSelectedIdx = 0;
			m_curPuttingOnPresetId = AzurWorld.playerMgr.myPlayerData.avatarData.presetId;
			LBlurBackground lBlurBackground = m_rectModuleCommonTipBase?.GetComponent<LBlurBackground>();
			if (lBlurBackground != null)
			{
				BlurBackgroundFeatureStack.ClearRenderTexturByInstanceId(lBlurBackground.gameObject.GetInstanceID());
				if (lBlurBackground.isActiveAndEnabled)
				{
					lBlurBackground.enabled = false;
					lBlurBackground.enabled = true;
				}
			}
			await UniTask.DelayFrame(1);
			if (bOpen)
			{
				RefreshView();
				SetSelectedTip(0);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public void RefreshView()
	{
		InitSprites();
		InitCurPlayerSprite();
		SetCurSelectedIdx(m_curSelectedIdx);
	}

	public override void OnClose()
	{
		m_endSave?.Invoke();
		if (m_textures.Count > 0)
		{
			foreach (KeyValuePair<int, Texture2D> texture in m_textures)
			{
				PhotoManager.ReleaseTexture(texture.Value);
			}
		}
		m_textures.Clear();
		if (m_curPlayerTexture != null)
		{
			PhotoManager.ReleaseTexture(m_curPlayerTexture);
		}
		DeleteTempPreset();
		DeletePresetCaches();
	}

	public void InitCurPlayerSprite()
	{
		IUIEntity iUIEntity = parent;
		PageCustomPlayer pageCustomPlayer = iUIEntity as PageCustomPlayer;
		if (pageCustomPlayer == null)
		{
			return;
		}
		pageCustomPlayer.TakePresetScreenShot(new CaptureConfig(isPreset: true, captureAll: false, uploadCDN: false, uploadPreset: false, uploadPlayerData: false, needClosePage: false, (Texture2D texture, string key) =>
		{
			string headTexFilePath = pageCustomPlayer.GetHeadTexFilePath(key);
			DeleteTempPreset();
			m_curPlayerCapturePath = headTexFilePath;
			PhotoManager.GetTexture2DByPath(headTexFilePath, (Texture2D tex) =>
			{
				if (m_curPlayerTexture != null)
				{
					PhotoManager.ReleaseTexture(m_curPlayerTexture);
				}
				if (tex != null)
				{
					m_curPlayerTexture = tex;
					Sprite spriteByTexture = GetSpriteByTexture(m_curPlayerTexture);
					m_curSprite = spriteByTexture;
					m_curPlayerSprite.Value = m_curSprite;
					m_curPlayerImg.rectTransform.anchoredPosition3D = ((m_sex == 1) ? MALE_IMG_POS : FEMALE_IMG_POS);
					m_curPlayerImg.rectTransform.sizeDelta = IMG_PLAYER_SIZE;
					m_curPlayerImg.gameObject.SetActive(value: true);
				}
			});
		}, null));
	}

	public void RefreshPresetSelection(int curSelectedIdx = 0)
	{
		SetCurSelectedIdx(curSelectedIdx);
		if (curSelectedIdx == 0)
		{
			SetSelectedTip(curSelectedIdx);
		}
		RefreshView();
	}

	private void SetBottomView(bool isPuttingOn)
	{
		m_putOnTip.gameObject.SetActive(isPuttingOn);
		m_applyBtnTrans.gameObject.SetActive(!isPuttingOn);
		m_saveBtnTrans.gameObject.SetActive(!isPuttingOn);
	}

	public void InitSprites()
	{
		m_wardrobeDataList = StoreManager.GetStore<ModStore>().GetPresetWardrobeInfosBySex(m_sex);
		ResetAllPresetImg();
		for (int i = 1; i <= m_presetSpriteList.Count; i++)
		{
			if (m_wardrobeDataList.TryGetValue(i, out var value))
			{
				LoadHeadTex(value.presetUrl, i, (int idx, Texture2D texture) =>
				{
					UpdatePresetSprite(idx, texture);
				});
			}
			else
			{
				SetPresetSlotEmpty(i - 1, isEmpty: true);
			}
		}
	}

	private void ResetAllPresetImg()
	{
		for (int i = 0; i < m_presetSpriteList.Count; i++)
		{
			LImageBinderWrap<Sprite> value = m_presetSpriteList.get_Item(i);
			value.Value = null;
			m_presetSpriteList.set_Item(i, value);
			SetPresetSlotEmpty(i, isEmpty: true);
		}
	}

	private void UpdatePresetSprite(int idx, Texture2D texture)
	{
		if (texture == null)
		{
			return;
		}
		int num = idx - 1;
		if (IsValidPresetIndex(num))
		{
			if (m_textures.TryGetValue(num, out var value))
			{
				PhotoManager.ReleaseTexture(value);
			}
			m_textures.set_Item(num, texture);
			Sprite spriteByTexture = GetSpriteByTexture(texture);
			while (m_spriteList.Count <= num)
			{
				m_spriteList.Add(null);
			}
			m_spriteList.set_Item(num, spriteByTexture);
			LImageBinderWrap<Sprite> value2 = m_presetSpriteList.get_Item(num);
			value2.Value = spriteByTexture;
			m_presetSpriteList.set_Item(num, value2);
			SetPresetSlotEmpty(num, isEmpty: false);
		}
	}

	private bool IsValidPresetIndex(int idx)
	{
		if (idx >= 0)
		{
			return idx < 3;
		}
		return false;
	}

	private void SetPresetSlotEmpty(int idx, bool isEmpty)
	{
		if (IsValidPresetIndex(idx))
		{
			if (m_presetImgList.get_Item(idx) != null)
			{
				m_presetImgList.get_Item(idx).rectTransform.anchoredPosition3D = ((m_sex == 1) ? MALE_IMG_POS : FEMALE_IMG_POS);
				m_presetImgList.get_Item(idx).rectTransform.sizeDelta = IMG_PLAYER_SIZE;
				m_presetImgList.get_Item(idx).gameObject.SetActive(!isEmpty);
			}
			if (m_emptyRectList.get_Item(idx) != null)
			{
				m_emptyRectList.get_Item(idx).gameObject.SetActive(isEmpty);
			}
			if (m_bgRectList.get_Item(idx) != null)
			{
				m_bgRectList.get_Item(idx).gameObject.SetActive(!isEmpty);
			}
		}
	}

	private void SetSelectedTip(int idx)
	{
		m_curPlayerTip.gameObject.SetActive(value: false);
		foreach (RectTransform showingTip in m_showingTipList)
		{
			showingTip.gameObject.SetActive(value: false);
		}
		if (idx == 0)
		{
			m_curPlayerTip.gameObject.SetActive(value: true);
			return;
		}
		int num = idx - 1;
		if (num >= 0 && num < m_showingTipList.Count)
		{
			m_showingTipList.get_Item(num)?.gameObject.SetActive(value: true);
		}
	}

	private Sprite GetSpriteByTexture(Texture2D texture)
	{
		Rect rect = new Rect(0f, 0f, texture.width, texture.height);
		Vector2 pivot = Vector2.one * 0.5f;
		return Sprite.Create(texture, rect, pivot);
	}

	private void LoadHeadTex(string name, int idx, Action<int, Texture2D> callback)
	{
		string path = StoreManager.GetStore<ModStore>().GetHeadTexFilePath(name);
		bool isExists = File.Exists(path);
		Action<bool, Texture2D> getCallback = (bool flag, Texture2D tex) =>
		{
			if (flag && tex != null && !isExists)
			{
				PhotoManager.SaveTexture2DByPath(path, tex);
			}
			callback?.Invoke(idx, tex);
		};
		if (isExists)
		{
			PhotoManager.GetTexture2DByPath(path, (Texture2D tex) =>
			{
				getCallback(arg1: true, tex);
			});
		}
		else
		{
			GetScreenShotHead(name, getCallback);
		}
	}

	private void GetScreenShotHead(string path, Action<bool, Texture2D> callback)
	{
		if (!m_presetImgPaths.Contains(path))
		{
			m_presetImgPaths.Add(path);
		}
		Action<Texture2D> success = (Texture2D tex) =>
		{
			callback?.Invoke(arg1: true, tex);
		};
		Action<string> failed = (string key) =>
		{
			callback?.Invoke(arg1: false, null);
		};
		CDNManager.DownloadToTex(path, success, failed);
	}

	public void RegisterClickPresetEvent(Action<PlayerWardrobeData> cb)
	{
		m_callback = cb;
	}

	public void OnClickSelection(int idx)
	{
		SetCurSelectedIdx(idx);
	}

	private void SetCurSelectedIdx(int idx)
	{
		if (idx != m_curSelectedIdx)
		{
			m_curSelectedIdx = idx;
		}
		foreach (RectTransform selectBoarder in m_selectBoarderList)
		{
			selectBoarder.gameObject.SetActive(value: false);
		}
		if (m_curSelectedIdx > 0 && m_selectBoarderList.Count > m_curSelectedIdx - 1)
		{
			m_selectBoarderList.get_Item(m_curSelectedIdx - 1).gameObject.SetActive(value: true);
		}
		SetBottomView(m_curSelectedIdx == 0);
	}

	public void ApplyCurSetting()
	{
		if (m_curSelectedIdx == 0)
		{
			return;
		}
		PlayerWardrobeData value;
		if (m_curSelectedIdx == m_curPuttingOnPresetId)
		{
			SetBottomView(isPuttingOn: true);
		}
		else if (m_wardrobeDataList.TryGetValue(m_curSelectedIdx, out value))
		{
			WardrobeInfo newWardrobeInfo = StoreManager.GetStore<ModStore>().GetNewWardrobeInfo(value.GetWardrobeInfo());
			if (parent is PageCustomPlayer pageCustomPlayer)
			{
				pageCustomPlayer.UpdateWardrobeInfo(newWardrobeInfo);
				RefreshPresetSelection(m_curSelectedIdx);
				SetSelectedTip(m_curSelectedIdx);
			}
		}
	}

	private void RegisterEvents()
	{
		if (m_eventsRegistered)
		{
			return;
		}
		m_curPlayerSelection.onClick.AddListener(() =>
		{
			OnClickSelection(0);
		});
		for (int num = 0; num < m_presetSelectionList.Count; num++)
		{
			int selectedIdx = num + 1;
			m_presetSelectionList.get_Item(num).onClick.AddListener(() =>
			{
				OnClickSelection(selectedIdx);
			});
		}
		bind.SetAction("onClick_return", OnCloseSelection);
		bind.SetAction("OnClick_Save_As_Preset", SaveAsPreset);
		bind.SetAction("OnClick_Apply_Preset", ApplyCurSetting);
		m_eventsRegistered = true;
	}

	private void SaveAsPreset()
	{
		if (m_endSave != null || !(parent is PageCustomPlayer pageCustomPlayer))
		{
			return;
		}
		bool ended = false;
		Action endSave = () =>
		{
			if (!ended)
			{
				ended = true;
				m_endSave = null;
				m_saveMask.gameObject.SetActive(value: false);
			}
		};
		m_endSave = endSave;
		m_saveMask.SetAsLastSibling();
		m_saveMask.gameObject.SetActive(value: true);
		try
		{
			pageCustomPlayer.TakePresetScreenShot(new CaptureConfig(isPreset: true, captureAll: false, uploadCDN: true, uploadPreset: true, uploadPlayerData: false, needClosePage: false, null, (Texture2D texture, string key) =>
			{
				endSave();
			}, m_curSelectedIdx, (int errCode, string path) =>
			{
				if (!ended)
				{
					endSave();
					if (errCode == 0)
					{
						SetBottomView(isPuttingOn: true);
						SetSelectedTip(m_curSelectedIdx);
						RefreshView();
						if (!m_presetImgPaths.Contains(path))
						{
							m_presetImgPaths.Add(path);
						}
					}
				}
			}));
		}
		catch (Exception exception)
		{
			endSave();
			Debug.LogException(exception);
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_pageStandeePreview"));
		}
	}

	private void DeleteTempPreset()
	{
		if (m_curPlayerCapturePath != "")
		{
			PhotoManager.DeleteFile(m_curPlayerCapturePath);
			m_curPlayerCapturePath = "";
		}
	}

	private void DeletePresetCaches()
	{
		foreach (string presetImgPath in m_presetImgPaths)
		{
			PhotoManager.DeleteFile(StoreManager.GetStore<ModStore>().GetHeadTexFilePath(presetImgPath));
		}
		m_presetImgPaths.Clear();
	}
}
