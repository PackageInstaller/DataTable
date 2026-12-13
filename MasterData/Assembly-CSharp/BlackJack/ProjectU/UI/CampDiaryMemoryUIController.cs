using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CampDiaryMemoryUIController : UIControllerBase
{
	private ConfigDataCampDiaryMemory m_diaryMemory;

	private Dictionary<MemoryBtnType, List<ConfigDataOperationInCamp>> m_otherOperationLst = new Dictionary<MemoryBtnType, List<ConfigDataOperationInCamp>>();

	[AutoBind("./CharButton1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mainRole1Btn;

	[AutoBind("./CharButton2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mainRole2Btn;

	[AutoBind("./CharButton3", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_mainRole3Btn;

	[AutoBind("./CharButton4", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_heroRole1Btn;

	[AutoBind("./CharButton5", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_heroRole2Btn;

	[AutoBind("./CharButton6", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_heroRole3Btn;

	[AutoBind("./CharButton7", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_heroRole4Btn;

	[AutoBind("./CharButton8", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_heroRole5Btn;

	[AutoBind("./CharButton9", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_heroRole6Btn;

	[AutoBind("./HeroButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_heroBtn;

	[AutoBind("./PassagerButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_passagerBtn;

	[AutoBind("./MemeryButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_memoryBtn;

	private ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action<List<ConfigDataOperationInCamp>, MemoryBtnType> EventOnShowList;

	public void UpdateView()
	{
		int num = m_playerContext.GamePlayer._0024LDD();
		int num2 = 0;
		foreach (KeyValuePair<int, ConfigDataCampDiaryMemory> item in ConfigDataLoader.Instance.GetAllConfigDataCampDiaryMemory())
		{
			if (m_playerContext.GamePlayer._0024CLD(item.Value.ID) && item.Value.ID > num2)
			{
				num2 = item.Value.ID;
			}
		}
		num = ((num > num2) ? num2 : num);
		num = ((num == 0) ? num2 : num);
		m_diaryMemory = ConfigDataLoader.Instance.GetConfigDataCampDiaryMemory(num);
		if (m_diaryMemory == null)
		{
			Debug.LogError("in CampDiaryMemoryUIController, ShowView error !");
			return;
		}
		UpdateMainRoleIdsBtn();
		UpdateHeroIdsBtn();
		UpdateOtherBtn();
	}

	private void UpdateMainRoleIdsBtn()
	{
		RepeatedField<int> mainRoleIds = m_diaryMemory.MainRoleIds;
		Button[] array = new Button[3] { m_mainRole1Btn, m_mainRole2Btn, m_mainRole3Btn };
		UpdateBtnLst(mainRoleIds, array, MemoryBtnType.MainRole);
	}

	private void UpdateHeroIdsBtn()
	{
		RepeatedField<int> scenarioIds = m_diaryMemory.ScenarioIds;
		Button[] array = new Button[6] { m_heroRole1Btn, m_heroRole2Btn, m_heroRole3Btn, m_heroRole4Btn, m_heroRole5Btn, m_heroRole6Btn };
		UpdateBtnLst(scenarioIds, array, MemoryBtnType.ScenarioId);
	}

	private void UpdateOtherBtn()
	{
		new List<ConfigDataOperationInCamp>();
		new List<ConfigDataOperationInCamp>();
		UpdateOtherItemBtn(m_diaryMemory.HeroIds, m_heroBtn, MemoryBtnType.HeroId);
		UpdateOtherItemBtn(m_diaryMemory.PassengerIds, m_passagerBtn, MemoryBtnType.PassengerId);
		UpdateOtherItemBtn(m_diaryMemory.memoryIds, m_memoryBtn, MemoryBtnType.MemoryId);
	}

	private void UpdateOtherItemBtn(List<int> _1, Button _1, MemoryBtnType _1)
	{
		List<ConfigDataOperationInCamp> list = new List<ConfigDataOperationInCamp>();
		List<ConfigDataOperationInCamp> _2 = new List<ConfigDataOperationInCamp>();
		list.Clear();
		foreach (int item in _1)
		{
			CampDiaryUtils.GetOperationsByCharId(ref _2, item);
			foreach (ConfigDataOperationInCamp item2 in _2)
			{
				if (list.Count == 0 || !list.Contains(item2))
				{
					list.Add(item2);
				}
			}
		}
		list.Sort(CampDiaryUtils.SortOperationInCamp);
		ShowOtherItemBtn(_1, list, _1);
		if (m_otherOperationLst.ContainsKey(_1))
		{
			m_otherOperationLst.set_Item(_1, list);
		}
		else
		{
			m_otherOperationLst.Add(_1, list);
		}
	}

	private void UpdateBtnLst(List<int> _1, Button[] _1, MemoryBtnType _1)
	{
		for (int i = 0; i < _1.Length; i++)
		{
			if (i < _1.Count)
			{
				UpdateItemBtn(_1[i], _1.get_Item(i), _1);
			}
			else
			{
				UpdateItemBtn(_1[i], 0, _1);
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void ShowOtherList(MemoryBtnType _1)
	{
		if (m_otherOperationLst.ContainsKey(_1) && EventOnShowList != null)
		{
			EventOnShowList(m_otherOperationLst.get_Item(_1), _1);
		}
	}

	private void ShowOtherItemBtn(Button _1, List<ConfigDataOperationInCamp> _1, MemoryBtnType _1)
	{
		CommonUIStateController component = _1.GetComponent<CommonUIStateController>();
		CommonUIStateController component2 = GameObjectUtility.FindChildGameObject_R(_1.gameObject, "LabelRoot").GetComponent<CommonUIStateController>();
		Text component3 = GameObjectUtility.FindChildGameObject_R(GameObjectUtility.FindChildGameObject_R(_1.gameObject, "NumBGImage").gameObject, "Text").GetComponent<Text>();
		GameObject gameObject = GameObjectUtility.FindChildGameObject_R(_1.gameObject, "CharImage");
		GameObject gameObject2 = GameObjectUtility.FindChildGameObject_R(_1.gameObject, "CharBgImage");
		Image image = ((gameObject != null) ? gameObject.GetComponent<Image>() : null);
		Image image2 = ((gameObject2 != null) ? gameObject2.GetComponent<Image>() : null);
		_1.onClick.RemoveAllListeners();
		if (_1.Count > 0)
		{
			_1.SetActiveSafely(_1: true);
			_1.onClick.AddListener(() =>
			{
				ShowOtherList(_1);
			});
			component.SetToUIStateExtra("Hero");
			if ((bool)component3)
			{
				component3.text = _1.FindAll((ConfigDataOperationInCamp configDataOperationInCamp) => m_playerContext.GamePlayer._0024ALD(configDataOperationInCamp.ID)).Count + "/" + _1.Count;
			}
			int charInCampId = _1.get_Item(0).CharInCampId;
			ConfigDataCharacterInCamp configDataCharacterInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(charInCampId);
			UIUtility.SetSmallHeadIcon(image, image2, configDataCharacterInCamp.CharacterID);
			if (_1 == MemoryBtnType.HeroId)
			{
				component2.SetToUIStateExtra("Hero");
			}
			else if (_1 == MemoryBtnType.MemoryId)
			{
				component2.SetToUIStateExtra("Memery");
			}
			else if (_1 == MemoryBtnType.PassengerId)
			{
				component2.SetToUIStateExtra("Passersby");
			}
			else
			{
				component2.SetToUIStateExtra("None");
			}
		}
		else
		{
			component.SetToUIStateExtra("Empty", true);
			_1.SetActiveSafely(_1: false);
		}
	}

	public void UpdateItemBtn(Button _1, int _1, MemoryBtnType _1)
	{
		List<ConfigDataOperationInCamp> mList = new List<ConfigDataOperationInCamp>();
		CampDiaryUtils.GetOperationsByCharId(ref mList, _1);
		CommonUIStateController component = _1.GetComponent<CommonUIStateController>();
		GameObject gameObject = GameObjectUtility.FindChildGameObject_R(_1.gameObject, "CharImage");
		GameObject gameObject2 = GameObjectUtility.FindChildGameObject_R(_1.gameObject, "CharBgImage");
		GameObject gameObject3 = GameObjectUtility.FindChildGameObject_R(_1.gameObject, "LabelRoot");
		Text component2 = GameObjectUtility.FindChildGameObject_R(_1.gameObject, "Text1").GetComponent<Text>();
		Text component3 = GameObjectUtility.FindChildGameObject_R(GameObjectUtility.FindChildGameObject_R(_1.gameObject, "NumBGImage").gameObject, "Text").GetComponent<Text>();
		Image image = ((gameObject != null) ? gameObject.GetComponent<Image>() : null);
		Image image2 = ((gameObject2 != null) ? gameObject2.GetComponent<Image>() : null);
		CommonUIStateController commonUIStateController = ((gameObject != null) ? gameObject.GetComponent<CommonUIStateController>() : null);
		if (_1 == 0)
		{
			if ((bool)gameObject)
			{
				gameObject.GetComponent<Image>().sprite = AssetUtility.GetSprite("Assets/GameProject/RuntimeAssets/UI/UIImage/WorldImage_ABS/Pattern_EmptyHero.png@Pattern_EmptyHero");
			}
			component.SetToUIStateExtra("Empty");
		}
		if (component2 != null)
		{
			component2.text = "";
		}
		_1.onClick.RemoveAllListeners();
		if (mList.Count > 0)
		{
			_1.SetActiveSafely(_1: true);
			component.SetToUIStateExtra("Hero");
			gameObject3.SetActiveSafely(_1: false);
			if (_1 <= 0)
			{
				return;
			}
			if ((bool)component3)
			{
				component3.text = mList.FindAll((ConfigDataOperationInCamp configDataOperationInCamp) => m_playerContext.GamePlayer._0024ALD(configDataOperationInCamp.ID)).Count + "/" + mList.Count;
			}
			UIUtility.SetSmallHeadIcon(image, image2, _1);
			if ((bool)commonUIStateController)
			{
				commonUIStateController.SetToUIStateExtra("Normal");
			}
			_1.onClick.AddListener(() =>
			{
				ShowList(mList, _1);
			});
		}
		else if (_1 > 0)
		{
			if ((bool)gameObject)
			{
				gameObject.GetComponent<Image>().sprite = AssetUtility.GetSprite("Assets/GameProject/RuntimeAssets/UI/UIImage/WorldImage_ABS/Pattern_EmptyHero.png@Pattern_EmptyHero");
			}
			component.SetToUIStateExtra("Empty");
		}
	}

	private void ShowList(List<ConfigDataOperationInCamp> _1, MemoryBtnType _1)
	{
		if (EventOnShowList != null)
		{
			EventOnShowList(_1, _1);
		}
	}
}
