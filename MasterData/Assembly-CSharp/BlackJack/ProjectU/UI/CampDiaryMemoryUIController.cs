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
		int num = m_playerContext.GamePlayer._0024NED();
		int num2 = 0;
		foreach (KeyValuePair<int, ConfigDataCampDiaryMemory> item in ConfigDataLoader.Instance.GetAllConfigDataCampDiaryMemory())
		{
			if (m_playerContext.GamePlayer._0024EMD(item.Value.ID) && item.Value.ID > num2)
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
		Button[] p = new Button[3] { m_mainRole1Btn, m_mainRole2Btn, m_mainRole3Btn };
		UpdateBtnLst(mainRoleIds, p, MemoryBtnType.MainRole);
	}

	private void UpdateHeroIdsBtn()
	{
		RepeatedField<int> scenarioIds = m_diaryMemory.ScenarioIds;
		Button[] p = new Button[6] { m_heroRole1Btn, m_heroRole2Btn, m_heroRole3Btn, m_heroRole4Btn, m_heroRole5Btn, m_heroRole6Btn };
		UpdateBtnLst(scenarioIds, p, MemoryBtnType.ScenarioId);
	}

	private void UpdateOtherBtn()
	{
		new List<ConfigDataOperationInCamp>();
		new List<ConfigDataOperationInCamp>();
		UpdateOtherItemBtn(m_diaryMemory.HeroIds, m_heroBtn, MemoryBtnType.HeroId);
		UpdateOtherItemBtn(m_diaryMemory.PassengerIds, m_passagerBtn, MemoryBtnType.PassengerId);
		UpdateOtherItemBtn(m_diaryMemory.memoryIds, m_memoryBtn, MemoryBtnType.MemoryId);
	}

	private void UpdateOtherItemBtn(List<int> p1, Button p2, MemoryBtnType p3)
	{
		List<ConfigDataOperationInCamp> list = new List<ConfigDataOperationInCamp>();
		List<ConfigDataOperationInCamp> p4 = new List<ConfigDataOperationInCamp>();
		list.Clear();
		foreach (int item in p1)
		{
			CampDiaryUtils.GetOperationsByCharId(ref p4, item);
			foreach (ConfigDataOperationInCamp item2 in p4)
			{
				if (list.Count == 0 || !list.Contains(item2))
				{
					list.Add(item2);
				}
			}
		}
		list.Sort(CampDiaryUtils.SortOperationInCamp);
		ShowOtherItemBtn(p2, list, p3);
		if (m_otherOperationLst.ContainsKey(p3))
		{
			m_otherOperationLst.set_Item(p3, list);
		}
		else
		{
			m_otherOperationLst.Add(p3, list);
		}
	}

	private void UpdateBtnLst(List<int> p1, Button[] p2, MemoryBtnType p3)
	{
		for (int i = 0; i < p2.Length; i++)
		{
			if (i < p1.Count)
			{
				UpdateItemBtn(p2[i], p1.get_Item(i), p3);
			}
			else
			{
				UpdateItemBtn(p2[i], 0, p3);
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void ShowOtherList(MemoryBtnType p1)
	{
		if (m_otherOperationLst.ContainsKey(p1) && EventOnShowList != null)
		{
			EventOnShowList(m_otherOperationLst.get_Item(p1), p1);
		}
	}

	private void ShowOtherItemBtn(Button p1, List<ConfigDataOperationInCamp> p2, MemoryBtnType p3)
	{
		CommonUIStateController component = p1.GetComponent<CommonUIStateController>();
		CommonUIStateController component2 = GameObjectUtility.FindChildGameObject_R(p1.gameObject, "LabelRoot").GetComponent<CommonUIStateController>();
		Text component3 = GameObjectUtility.FindChildGameObject_R(GameObjectUtility.FindChildGameObject_R(p1.gameObject, "NumBGImage").gameObject, "Text").GetComponent<Text>();
		GameObject gameObject = GameObjectUtility.FindChildGameObject_R(p1.gameObject, "CharImage");
		GameObject gameObject2 = GameObjectUtility.FindChildGameObject_R(p1.gameObject, "CharBgImage");
		Image p4 = ((gameObject != null) ? gameObject.GetComponent<Image>() : null);
		Image p5 = ((gameObject2 != null) ? gameObject2.GetComponent<Image>() : null);
		p1.onClick.RemoveAllListeners();
		if (p2.Count > 0)
		{
			p1.SetActiveSafely(p2: true);
			p1.onClick.AddListener(() =>
			{
				ShowOtherList(p3);
			});
			component.SetToUIStateExtra("Hero");
			if ((bool)component3)
			{
				component3.text = p2.FindAll((ConfigDataOperationInCamp configDataOperationInCamp) => m_playerContext.GamePlayer._0024CMD(configDataOperationInCamp.ID)).Count + "/" + p2.Count;
			}
			int charInCampId = p2.get_Item(0).CharInCampId;
			ConfigDataCharacterInCamp configDataCharacterInCamp = ConfigDataLoader.Instance.GetConfigDataCharacterInCamp(charInCampId);
			UIUtility.SetSmallHeadIcon(p4, p5, configDataCharacterInCamp.CharacterID);
			if (p3 == MemoryBtnType.HeroId)
			{
				component2.SetToUIStateExtra("Hero");
			}
			else if (p3 == MemoryBtnType.MemoryId)
			{
				component2.SetToUIStateExtra("Memery");
			}
			else if (p3 == MemoryBtnType.PassengerId)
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
			component.SetToUIStateExtra("Empty", p2: true);
			p1.SetActiveSafely(p2: false);
		}
	}

	public void UpdateItemBtn(Button p1, int p2, MemoryBtnType p3)
	{
		List<ConfigDataOperationInCamp> mList = new List<ConfigDataOperationInCamp>();
		CampDiaryUtils.GetOperationsByCharId(ref mList, p2);
		CommonUIStateController component = p1.GetComponent<CommonUIStateController>();
		GameObject gameObject = GameObjectUtility.FindChildGameObject_R(p1.gameObject, "CharImage");
		GameObject gameObject2 = GameObjectUtility.FindChildGameObject_R(p1.gameObject, "CharBgImage");
		GameObject p4 = GameObjectUtility.FindChildGameObject_R(p1.gameObject, "LabelRoot");
		Text component2 = GameObjectUtility.FindChildGameObject_R(p1.gameObject, "Text1").GetComponent<Text>();
		Text component3 = GameObjectUtility.FindChildGameObject_R(GameObjectUtility.FindChildGameObject_R(p1.gameObject, "NumBGImage").gameObject, "Text").GetComponent<Text>();
		Image p5 = ((gameObject != null) ? gameObject.GetComponent<Image>() : null);
		Image p6 = ((gameObject2 != null) ? gameObject2.GetComponent<Image>() : null);
		CommonUIStateController commonUIStateController = ((gameObject != null) ? gameObject.GetComponent<CommonUIStateController>() : null);
		if (p2 == 0)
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
		p1.onClick.RemoveAllListeners();
		if (mList.Count > 0)
		{
			p1.SetActiveSafely(p2: true);
			component.SetToUIStateExtra("Hero");
			p4.SetActiveSafely(p2: false);
			if (p2 <= 0)
			{
				return;
			}
			if ((bool)component3)
			{
				component3.text = mList.FindAll((ConfigDataOperationInCamp configDataOperationInCamp) => m_playerContext.GamePlayer._0024CMD(configDataOperationInCamp.ID)).Count + "/" + mList.Count;
			}
			UIUtility.SetSmallHeadIcon(p5, p6, p2);
			if ((bool)commonUIStateController)
			{
				commonUIStateController.SetToUIStateExtra("Normal");
			}
			p1.onClick.AddListener(() =>
			{
				ShowList(mList, p3);
			});
		}
		else if (p2 > 0)
		{
			if ((bool)gameObject)
			{
				gameObject.GetComponent<Image>().sprite = AssetUtility.GetSprite("Assets/GameProject/RuntimeAssets/UI/UIImage/WorldImage_ABS/Pattern_EmptyHero.png@Pattern_EmptyHero");
			}
			component.SetToUIStateExtra("Empty");
		}
	}

	private void ShowList(List<ConfigDataOperationInCamp> p1, MemoryBtnType p2)
	{
		if (EventOnShowList != null)
		{
			EventOnShowList(p1, p2);
		}
	}
}
