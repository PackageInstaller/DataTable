using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RhineTigerDeclassificationInformationItemCtrl : HotBehaviour
{
	public Text ItemNameOrGetContionTitle;

	public Text DescOrGetContion;

	public RectTransform DescOrGetContionRect;

	public Text ImgDesc;

	public RawImage Bg;

	public Image LeftImage;

	public GameObject ResLoadParent;

	public Image GotoBtn;

	public Image GetBtn;

	public GameObject Panel;

	public Text MoneyText;

	public GameObject CompleteChapter;

	public CanvasGroup LeftBtn;

	public CanvasGroup RightBtn;

	public Text PageNumber;

	public GameObject GetPanel;

	private RhineTigerDeclassificationInfoMissionData _missionData;

	private bool _isOnGetAward;

	private bool _canJump = true;

	private CallBackVoid _onClickAwardCallBack;

	private int _pageNumber = 1;

	private float _skip = 120f;

	public static RhineTigerDeclassificationInformationItemCtrl Show(Transform parentTran)
	{
		return LogicUtils.AddGameObjectChild(parentTran, "ScenePrefabs/ActivityScene/RhineTigerDeclassificationInformation/RhineTigerDeclassificationInformationItem.prefab", -1, string.Empty).GetHotComponent<RhineTigerDeclassificationInformationItemCtrl>();
	}

	public void Init(RhineTigerDeclassificationInfoMissionData missionData, CallBackVoid onClickAwardCallBack)
	{
		_onClickAwardCallBack = onClickAwardCallBack;
		_missionData = missionData;
		WMResourcesHelper.LoadSpriteToImage(GetBtn, "RhineTigerDeclassificationInformation", "ui-lyzh-qbjm-jman");
		WMResourcesHelper.LoadSpriteToImage(GotoBtn, "RhineTigerDeclassificationInformation", "ui-lyzh-qbjm-qwan");
		DescOrGetContion.text = _missionData.FinishDesc;
		ItemNameOrGetContionTitle.text = _missionData.Desc;
		string[] array = _missionData.Award.Split(';');
		if (array.Length >= 1)
		{
			string[] array2 = array[0].Split('-');
			CommonResItemCtrl item = CommonResItemCtrl.GetItem(ResLoadParent, null);
			item.CommonShowRes(array2[1], array2[2], showResNum: true, isJump: false);
		}
		if (missionData.IsCompleteChapter)
		{
			CompleteChapter.SetActive(value: true);
		}
		else
		{
			CompleteChapter.SetActive(value: false);
		}
		ImgDesc.text = _missionData.FinishName;
		if (_missionData.RhineMoney > _missionData.MaxRhineMoney)
		{
			MoneyText.text = "<color=#dd7010>" + _missionData.MaxRhineMoney + "</color>/" + _missionData.MaxRhineMoney;
		}
		else
		{
			MoneyText.text = "<color=#dd7010>" + _missionData.RhineMoney + "</color>/" + _missionData.MaxRhineMoney;
		}
		GotoBtn.GetComponent<WmCommonButton>().onClick.AddListener(OnClickGoTo);
		GetBtn.GetComponent<WmCommonButton>().onClick.AddListener(OnClickGetAward);
		PageNumber.text = _pageNumber.ToString();
		LeftBtn.alpha = 0.5f;
		DescOrGetContionRect.sizeDelta = new Vector2(DescOrGetContionRect.sizeDelta.x, DescOrGetContion.preferredHeight + 1f);
		if (DescOrGetContionRect.rect.height < 128f)
		{
			RightBtn.alpha = 0.5f;
		}
		else
		{
			RightBtn.alpha = 1f;
		}
		ShowBtnActive();
	}

	private void ShowBtnActive()
	{
		if (_missionData.HasGotAward)
		{
			Panel.SetActive(value: false);
			GetPanel.SetActive(value: true);
			WMResourcesHelper.LoadTextureToRawImage(Bg, "Textures/RhineTigerDeclassificationInformation/ui-lyzh-qbjm-rwnrdb.png");
			WMResourcesHelper.LoadSpriteToImage(LeftImage, "RhineTigerDeclassificationInformation", LogicCache.DicRhineTigerDeclassificationInfoConfig.get_Item(_missionData.Id).get_Item("finish_img"));
		}
		else
		{
			Panel.SetActive(value: true);
			GetPanel.SetActive(value: false);
			GotoBtn.gameObject.SetActive(!_missionData.Complete);
			GetBtn.gameObject.SetActive(_missionData.Complete);
			WMResourcesHelper.LoadTextureToRawImage(Bg, "Textures/RhineTigerDeclassificationInformation/ui-lyzh-qbjm-wpdb.png");
			WMResourcesHelper.LoadSpriteToImage(LeftImage, "RhineTigerDeclassificationInformation", "ui-lyzh-qbjm-wpzp");
		}
	}

	private void OnClickGetAward()
	{
		if (_missionData.HasGotAward || _isOnGetAward)
		{
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("missionId", (object)_missionData.Id);
		_isOnGetAward = true;
		RpcClient.inst.RpcWait("main.logic_mission.on_getRhineTigerDeclassificationMissionAward", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (string.IsNullOrEmpty(dictionary2.get_Item("missionIdArr").ToString()))
			{
				AlertManager.ShowMini(HotBehaviour.LANG("431"));
			}
			else
			{
				if (!string.IsNullOrEmpty(dictionary2.get_Item("missionAwards").ToString()))
				{
					CommonResSceneCtrl.inst.ShowItems(dictionary2.get_Item("missionAwards").ToString(), null, isDrawCard: false);
				}
				_missionData.HasGotAward = true;
				ShowBtnActive();
				if (_onClickAwardCallBack != null)
				{
					_onClickAwardCallBack();
				}
				_isOnGetAward = false;
			}
		}, (string err) =>
		{
			AlertManager.ShowMini(err.ToString());
			_isOnGetAward = false;
		});
	}

	private void OnClickGoTo()
	{
		if (_canJump)
		{
			GotoManager.CheckGotoCondition(_missionData.GotoType, _missionData.GotoParam, (bool back) =>
			{
				_canJump = back;
				AlertManager.ShowMini(HotBehaviour.LANG("432"));
			});
		}
		else
		{
			AlertManager.ShowMini(HotBehaviour.LANG("432"));
		}
	}

	public void NextPage()
	{
		if (DescOrGetContionRect.rect.height > 128f && DescOrGetContionRect.anchoredPosition.y + 128f < DescOrGetContionRect.rect.height)
		{
			DescOrGetContionRect.anchoredPosition = new Vector2(DescOrGetContionRect.anchoredPosition.x, DescOrGetContionRect.anchoredPosition.y + _skip);
			if (DescOrGetContionRect.anchoredPosition.y + 128f > DescOrGetContionRect.rect.height)
			{
				RightBtn.alpha = 0.5f;
			}
			else
			{
				RightBtn.alpha = 1f;
			}
			LeftBtn.alpha = 1f;
			_pageNumber++;
			PageNumber.text = _pageNumber.ToString();
		}
	}

	public void LastPage()
	{
		if (DescOrGetContionRect.anchoredPosition.y < DescOrGetContionRect.rect.height && DescOrGetContionRect.anchoredPosition.y - _skip > 0f)
		{
			DescOrGetContionRect.anchoredPosition = new Vector2(DescOrGetContionRect.anchoredPosition.x, DescOrGetContionRect.anchoredPosition.y - _skip);
			if (DescOrGetContionRect.anchoredPosition.y - 128f < 0f)
			{
				LeftBtn.alpha = 0.5f;
			}
			else
			{
				LeftBtn.alpha = 1f;
			}
			RightBtn.alpha = 1f;
			_pageNumber--;
			PageNumber.text = _pageNumber.ToString();
		}
	}
}
