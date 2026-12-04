#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class BattleMapBtnItemView : AUIItemView, IPoolable
{
	[SerializeField]
	private UITextMeshPro mapTxt;

	[SerializeField]
	private RawImage mapImg;

	[SerializeField]
	private Button itemBtn;

	[SerializeField]
	private Transform lightTrans;

	[SerializeField]
	private RawImage mapRandom;

	[SerializeField]
	private UIButton btnUnDownload;

	[SerializeField]
	private ComDownloadItemView downloadItemView;

	private int _mapId;

	private int _battleId;

	private CreateRoomPanelController parentWin => _window as CreateRoomPanelController;

	public void Reset(int mapId, int battleId)
	{
		Init();
		_mapId = mapId;
		_battleId = battleId;
		OnReset();
		Select(selected: false);
	}

	protected override void OnInit()
	{
		itemBtn.onClick.RemoveAllListeners();
		itemBtn.onClick.AddListener(OnClickItemBtn);
		btnUnDownload.onClick.RemoveAllListeners();
		btnUnDownload.onClick.AddListener(OnButtonUnDownloadClick);
	}

	protected override void OnOpen()
	{
		Signals.Get<SubpackageTagCompletedSignal>().AddListener(OnAssetsTagCompletedSignal);
	}

	protected override void OnClose()
	{
		Signals.Get<SubpackageTagCompletedSignal>().RemoveListener(OnAssetsTagCompletedSignal);
	}

	protected override void OnClear()
	{
		itemBtn.onClick.RemoveListener(OnClickItemBtn);
		btnUnDownload.onClick.RemoveListener(OnButtonUnDownloadClick);
	}

	public void OnReset()
	{
		BaseSceneConfig baseSceneConfig = PbConfigManager.GetTables().TbBaseSceneConfig.Get(_mapId);
		if (baseSceneConfig == null)
		{
			Log.Error("No map in config! id:{0}.", _mapId);
			return;
		}
		mapTxt.SetText((ulong)baseSceneConfig.Name.Value);
		Texture texture = AssetFacade4Lobby.LoadAsset<Texture>(baseSceneConfig.Icon);
		mapImg.texture = texture;
		UIUtils.SetActive(mapImg.gameObject, flag: true);
		UIUtils.SetActive(mapRandom.gameObject, flag: false);
		itemBtn.interactable = true;
		string text = SubpackageDownloadUnitManager.Instance.GetTag(baseSceneConfig);
		downloadItemView.Refresh(text);
		btnUnDownload.gameObject.SetActive(downloadItemView.State != SubpackageDownloadUnitState.Done);
	}

	public void OnClickItemBtn()
	{
		if (_window as CreateRoomPanelControllerGM != null)
		{
			(_window as CreateRoomPanelControllerGM).SetMapSelect(_mapId, _battleId);
		}
		else
		{
			parentWin.SetMapSelect(_mapId, _battleId);
		}
		Select(selected: true);
	}

	private void OnButtonUnDownloadClick()
	{
		MonoSingleton<UIViewManager>.Instance.ShowMessageTips(110161uL);
	}

	public void Select(bool selected)
	{
		lightTrans.gameObject.SetActive(selected);
	}

	public void SetRandomShow()
	{
		itemBtn.interactable = false;
		UIUtils.SetActive(mapImg.gameObject, flag: false);
		UIUtils.SetActive(mapRandom.gameObject, flag: true);
		mapTxt.SetText(118uL);
		Select(selected: true);
	}

	public void OnSpawn()
	{
	}

	public void OnDespawn()
	{
		Clear();
	}

	private void OnAssetsTagCompletedSignal(string tag)
	{
		BaseSceneConfig baseSceneConfig = PbConfigManager.GetTables().TbBaseSceneConfig.Get(_mapId);
		if (baseSceneConfig != null && SubpackageDownloadUnitManager.Instance.GetTag(baseSceneConfig) == tag)
		{
			btnUnDownload.gameObject.SetActive(value: false);
		}
	}
}
