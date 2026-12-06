using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ReshaDeciousFoodItemCtrl : HotBehaviour
{
	public Text ItemNameOrGetContionTitle;

	public Text FoodDescOrGetContion;

	public TextMeshProUGUI FoodDescOrGetContionMeshpro;

	public GameObject FinishBase;

	public RawImage FinishFoodImg;

	public GameObject ResLoadParent;

	public GameObject GotoBtn;

	public GameObject GetBtn;

	public CanvasGroup NextBtn;

	public CanvasGroup LastBtn;

	public Text PageNum;

	private ReShaFoodMissionData _missionData;

	private bool _isOnGetAward;

	private bool _canJump = true;

	private CallBackVoid _onClickAwardCallBack;

	private int _maxPage;

	public static ReshaDeciousFoodItemCtrl Show(Transform parentTran)
	{
		return LogicUtils.AddGameObjectChild(parentTran, "ScenePrefabs/Mission/ExtraChapterMission/ReshaDeciousFoodItem", -1, string.Empty).GetHotComponent<ReshaDeciousFoodItemCtrl>();
	}

	public void Init(ReShaFoodMissionData missionData, CallBackVoid onClickAwardCallBack)
	{
		_onClickAwardCallBack = onClickAwardCallBack;
		_missionData = missionData;
		ShowBtnActive();
		string[] array = _missionData.Award.Split(';');
		if (array.Length >= 1)
		{
			string[] array2 = array[0].Split('-');
			CommonResItemCtrl item = CommonResItemCtrl.GetItem(ResLoadParent, null);
			item.CommonShowRes(array2[1], array2[2], showResNum: true, isJump: false);
		}
		GotoBtn.GetComponent<WmCommonButton>().onClick.AddListener(OnClickGoTo);
		GetBtn.GetComponent<WmCommonButton>().onClick.AddListener(OnClickGetAward);
	}

	private void ShowBtnActive()
	{
		FinishBase.SetActive(_missionData.HasGotAward);
		if (_missionData.HasGotAward)
		{
			ResLoadParent.SetActive(value: false);
			FinishBase.SetActive(value: true);
			GotoBtn.SetActive(value: false);
			GetBtn.SetActive(value: false);
			ItemNameOrGetContionTitle.text = _missionData.FinishName;
			FoodDescOrGetContionMeshpro.text = _missionData.FinishDesc;
			FoodDescOrGetContionMeshpro.ForceMeshUpdate();
			WMTimer.Delay(1f, () =>
			{
				_maxPage = FoodDescOrGetContionMeshpro.textInfo.pageCount;
			});
			FoodDescOrGetContionMeshpro.gameObject.SetActive(value: true);
			FoodDescOrGetContion.gameObject.SetActive(value: false);
			if (FinishFoodImg.texture == null)
			{
				WMResourcesHelper.LoadTextureToRawImage(FinishFoodImg, "Textures/ExtraChapterMission/" + LogicCache.DicReShaDiciousFoodConfig.get_Item(_missionData.Id).get_Item("finish_img") + ".png", (Texture tex) =>
				{
					FinishFoodImg.SetNativeSize();
				});
			}
		}
		else
		{
			ResLoadParent.SetActive(value: true);
			FinishBase.SetActive(value: false);
			GotoBtn.SetActive(!_missionData.Complete);
			GetBtn.SetActive(_missionData.Complete);
			ItemNameOrGetContionTitle.text = HotBehaviour.LANG("1953");
			FoodDescOrGetContion.text = _missionData.Desc;
			FoodDescOrGetContionMeshpro.gameObject.SetActive(value: false);
			FoodDescOrGetContion.gameObject.SetActive(value: true);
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
		RpcClient.inst.RpcWait("main.logic_mission.on_getReShaFoodMissionAward", dictionary, (object rst) =>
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
		if (FoodDescOrGetContionMeshpro.pageToDisplay < _maxPage)
		{
			FoodDescOrGetContionMeshpro.pageToDisplay++;
			PageNum.text = FoodDescOrGetContionMeshpro.pageToDisplay.ToString();
			if (FoodDescOrGetContionMeshpro.pageToDisplay == _maxPage)
			{
				NextBtn.alpha = 0.5f;
			}
			else
			{
				NextBtn.alpha = 1f;
			}
			LastBtn.alpha = 1f;
		}
	}

	public void LastPage()
	{
		if (FoodDescOrGetContionMeshpro.pageToDisplay > 1)
		{
			FoodDescOrGetContionMeshpro.pageToDisplay--;
			PageNum.text = FoodDescOrGetContionMeshpro.pageToDisplay.ToString();
			if (FoodDescOrGetContionMeshpro.pageToDisplay == 1)
			{
				LastBtn.alpha = 0.5f;
			}
			else
			{
				LastBtn.alpha = 1f;
			}
			NextBtn.alpha = 1f;
		}
	}
}
