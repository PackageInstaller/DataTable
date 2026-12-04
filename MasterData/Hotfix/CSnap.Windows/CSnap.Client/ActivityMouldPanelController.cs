using System.Collections.Generic;
using System.Linq;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ActivityMouldPanelController : ActivityPanelBase
{
	private enum ActivityMouldType
	{
		Bg,
		Title,
		Mascot,
		Play
	}

	private enum ActivityMouldBgType
	{
		U2D = 1,
		U3D,
		Prefab
	}

	private enum ActivityMouldMascotType
	{
		None,
		U2D,
		U3D,
		Prefab,
		LeftShow
	}

	private enum ActivityMouldTitlePosType
	{
		LeftTop = 1,
		RightTop,
		FuncLeftTop,
		FuncRightTop
	}

	private class ActivityMouldItem
	{
		public GameObject go;

		public ActivityMouldBase item;

		public ActivityMouldType type;

		public void SetActId(int actId, int funcIndex = 0)
		{
			if (item != null)
			{
				item.SetActId(actId, funcIndex);
			}
		}
	}

	private ActivityMouldItem _BgItem;

	private ActivityMouldItem _titleItem;

	private ActivityMouldItem _mascotItem;

	private List<ActivityMouldItem> _PlayItem = new List<ActivityMouldItem>();

	private MonoActivityMouldPanelController monoData;

	private ActivityMould _tbActivityMould;

	private const string ActivityMouldLeftImageItem = "ActivityMouldLeftImageItem";

	private readonly Vector2 Mascotoffset = new Vector3(-163f, 688f);

	private Dictionary<ActivityMouldTitlePosType, Transform> _activityMouldTitlePos = new Dictionary<ActivityMouldTitlePosType, Transform>();

	private ActivityShowItem _activityShowItem;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (Data != null)
		{
			ActivityParamData activityParamData = (ActivityParamData)Data;
			_actId = activityParamData.actId;
		}
		if (_activityMouldTitlePos.Count == 0)
		{
			_activityMouldTitlePos.Add(ActivityMouldTitlePosType.LeftTop, monoData.transTitlePos1);
			_activityMouldTitlePos.Add(ActivityMouldTitlePosType.RightTop, monoData.transTitlePos2);
			_activityMouldTitlePos.Add(ActivityMouldTitlePosType.FuncLeftTop, monoData.transTitlePos3);
			_activityMouldTitlePos.Add(ActivityMouldTitlePosType.FuncRightTop, monoData.transTitlePos4);
		}
	}

	protected override void OnReset()
	{
		RefreshUI();
	}

	protected override void OnClose()
	{
		base.OnClose();
		ClearMouldItem();
	}

	protected override void __RefreshId(int id)
	{
		_actId = id;
		RefreshUI();
	}

	private void RefreshUI()
	{
		_tbActivityMould = PbConfigManager.GetTables().TbActivityMould.Get(_actId);
		ClearMouldItem();
		RefreshBg();
		RefreshMascot();
		RefreshTitle();
		RefreshPlay();
	}

	private void RefreshBg()
	{
		UIUtils.SetActive(monoData.rawImgBg.gameObject, flag: false);
		UIUtils.SetActive(monoData.transBg.gameObject, flag: false);
		switch (_tbActivityMould.BackgroundType)
		{
		case 1:
			UIUtils.SetActive(monoData.rawImgBg.gameObject, flag: true);
			UIUtils.SetImage(_tbActivityMould.BackgroundParam, monoData.rawImgBg);
			monoData.rawImgBg.GetComponent<BgCanvasScaler>().ResetBgCanvasScaler();
			break;
		case 2:
			ModelFacade4Lobby.GetModel<ModelLobby>().SetAllScenePrefabRenderVisible(enable: false);
			ModelFacade4Lobby.GetModel<ModelLobby>().SetScenePrefabRendererVisible(E_LobbyScene_Type.TotalRecharge, enable: true);
			break;
		case 3:
		{
			UIUtils.SetActive(monoData.transBg.gameObject, flag: true);
			ActivityMouldItem item = GetItem(ActivityMouldType.Bg, _tbActivityMould.BackgroundParam, monoData.transBg);
			if (item != null)
			{
				item.SetActId(_actId);
				_BgItem = item;
			}
			break;
		}
		}
	}

	private void RefreshMascot()
	{
		UIUtils.SetActive(monoData.rawImgMascot.gameObject, flag: false);
		if (_activityShowItem != null)
		{
			UIUtils.SetActive(_activityShowItem.gameObject, flag: false);
		}
		switch (_tbActivityMould.PictureType)
		{
		case 1:
			UIUtils.SetActive(monoData.rawImgMascot.gameObject, flag: true);
			UIUtils.SetImageAsync(_tbActivityMould.PictureParam, monoData.rawImgMascot, setNativeSize: true);
			monoData.rawImgMascot.GetComponent<RectTransform>().anchoredPosition = new Vector2(_tbActivityMould.PicturePos, 0f) + Mascotoffset;
			break;
		case 2:
			if (_activityShowItem == null)
			{
				GameObject gameObject = AssetFacade4Lobby.InstantiateGameObject("ActivityShowItem", monoData.transPlayGrp);
				_activityShowItem = gameObject.GetComponent<ActivityShowItem>();
			}
			if (!(_activityShowItem == null))
			{
				UIUtils.SetActive(_activityShowItem.gameObject, flag: true);
				List<int> list = new List<int>();
				if (int.TryParse(_tbActivityMould.PictureParam, out var result))
				{
					list.Add(result);
				}
				_activityShowItem.RefreshShow(list);
			}
			break;
		case 4:
		{
			UIUtils.SetActive(monoData.transBg.gameObject, flag: true);
			ActivityMouldItem item = GetItem(ActivityMouldType.Mascot, "ActivityMouldLeftImageItem", monoData.transBg);
			if (item != null)
			{
				item.SetActId(_actId);
				_mascotItem = item;
			}
			break;
		}
		case 3:
			break;
		}
	}

	private void RefreshTitle()
	{
		if (_tbActivityMould.TitleType == 1)
		{
			ActivityMouldItem item = GetItem(ActivityMouldType.Title, _tbActivityMould.TitleParam, GetTitlePos());
			if (item != null)
			{
				item.SetActId(_actId);
				_titleItem = item;
			}
		}
	}

	private Transform GetTitlePos()
	{
		if (!_activityMouldTitlePos.ContainsKey((ActivityMouldTitlePosType)_tbActivityMould.TitlieLocation))
		{
			return _activityMouldTitlePos.First().Value;
		}
		return _activityMouldTitlePos.get_Item((ActivityMouldTitlePosType)_tbActivityMould.TitlieLocation);
	}

	private void RefreshPlay()
	{
		if (_tbActivityMould.Function > 0)
		{
			ActivityMouldItem item = GetItem(ActivityMouldType.Play, _tbActivityMould.FunctionParam, monoData.transPlayGrp);
			if (item != null)
			{
				item.SetActId(_actId);
				_PlayItem.Add(item);
				PositionAtTargetTopLeft(_activityMouldTitlePos.get_Item(ActivityMouldTitlePosType.FuncLeftTop).gameObject, item.go);
			}
		}
		if (_tbActivityMould.Function2 > 0)
		{
			ActivityMouldItem item2 = GetItem(ActivityMouldType.Play, _tbActivityMould.Function2Param, monoData.transPlayGrp);
			if (item2 != null)
			{
				item2.SetActId(_actId, 1);
				_PlayItem.Add(item2);
				PositionAtTargetTopLeft(_activityMouldTitlePos.get_Item(ActivityMouldTitlePosType.FuncRightTop).gameObject, item2.go);
			}
		}
	}

	private void ClearMouldItem()
	{
		if (_BgItem != null)
		{
			ClearItem(_BgItem);
		}
		if (_titleItem != null)
		{
			ClearItem(_titleItem);
		}
		if (_mascotItem != null)
		{
			ClearItem(_mascotItem);
		}
		if (_PlayItem.Count <= 0)
		{
			return;
		}
		foreach (ActivityMouldItem item in _PlayItem)
		{
			ClearItem(item);
		}
		_PlayItem.Clear();
	}

	private void PositionAtTargetTopLeft(GameObject childUI, GameObject parentUI)
	{
		if (!(childUI == null) && !(parentUI == null))
		{
			childUI.transform.SetParent(parentUI.transform);
			RectTransform component = childUI.GetComponent<RectTransform>();
			RectTransform component2 = parentUI.GetComponent<RectTransform>();
			component.anchorMin = new Vector2(0f, 1f);
			component.anchorMax = new Vector2(0f, 1f);
			component.pivot = new Vector2(0f, 1f);
			component.anchoredPosition = Vector2.zero;
			component.sizeDelta = new Vector2(component2.rect.width, component.sizeDelta.y);
			childUI.transform.SetParent(monoData.transPlayGrp);
		}
	}

	private ActivityMouldItem GetItem(ActivityMouldType type, string path, Transform father)
	{
		ActivityMouldItem activityMouldItem = new ActivityMouldItem();
		activityMouldItem.type = type;
		activityMouldItem.go = AssetFacade4Lobby.InstantiateGameObject(path, father);
		if (activityMouldItem.go != null)
		{
			activityMouldItem.item = activityMouldItem.go.GetComponent<ActivityMouldBase>();
			activityMouldItem.item?.MouldInit();
		}
		return activityMouldItem;
	}

	private void ClearItem(ActivityMouldItem item)
	{
		item.item?.MouldDispose();
		AssetFacade4Lobby.DestroyGameObject(item.go);
		item = null;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoActivityMouldPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
