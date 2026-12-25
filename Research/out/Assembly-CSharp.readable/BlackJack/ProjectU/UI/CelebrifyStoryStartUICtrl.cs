using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CelebrifyStoryStartUICtrl : UIControllerBase
{
	private const string ItemPoolName = "OriginItem";

	public List<int> m_originsIdList;

	public GameObjectPool<CelebrifyStoryOriginItemUICtrl> m_originsItemPool = new GameObjectPool<CelebrifyStoryOriginItemUICtrl>();

	public List<CelebrifyStoryPropItemUICtrl> m_propsItemList = new List<CelebrifyStoryPropItemUICtrl>();

	public Dictionary<int, CelebrifyStoryOriginItemUICtrl> m_originItemDict = new Dictionary<int, CelebrifyStoryOriginItemUICtrl>();

	public HashSet<int> m_originList;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_stateCtrl;

	[AutoBind("./Root", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_gameStageCtrl;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_quitBtn;

	[AutoBind("./Root/SpineGroup/SpineDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_spineImage;

	[AutoBind("./Root/SpineGroup/BG/Img", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bgImage;

	[AutoBind("./Root/GameStartButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_gameStartBtn;

	[AutoBind("./Root/1/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_originNumText;

	[AutoBind("./Root/RandomButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_randomBtn;

	[AutoBind("./Root/PointText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_pointText;

	[AutoBind("./Root/Prefab/ShenShiButton", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_originItemObj;

	[AutoBind("./Root/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_originsContent;

	[AutoBind("./Root/PropertyGroup/Property1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_property1;

	[AutoBind("./Root/PropertyGroup/Property2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_property2;

	[AutoBind("./Root/PropertyGroup/Property3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_property3;

	[AutoBind("./Root/PropertyGroup/Property4", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_property4;

	[AutoBind("./Root/PropertyGroup/Property5", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_property5;

	public event Action EventOnQuitBtnClick;

	public event Action EventOnGameStartBtnClick;

	public event Action EventOnRandomBtnClick;

	public event Action<UIControllerBase> EventOnOriginSelectBtnClick;

	public event Action<CelebrifyStoryOriginPropType> EventOnAddOneBtnClick;

	public event Action<CelebrifyStoryOriginPropType> EventOnAddTenBtnClick;

	public event Action<CelebrifyStoryOriginPropType> EventOnSubOneBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_originItemObj.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<CelebrifyStoryOriginItemUICtrl>(m_originItemObj);
		m_originsItemPool.Setup(m_originItemObj, m_originsContent);
		m_propsItemList.Add(GameObjectUtility.AddControllerToGameObject<CelebrifyStoryPropItemUICtrl>(m_property1));
		m_propsItemList.Add(GameObjectUtility.AddControllerToGameObject<CelebrifyStoryPropItemUICtrl>(m_property2));
		m_propsItemList.Add(GameObjectUtility.AddControllerToGameObject<CelebrifyStoryPropItemUICtrl>(m_property3));
		m_propsItemList.Add(GameObjectUtility.AddControllerToGameObject<CelebrifyStoryPropItemUICtrl>(m_property4));
		m_propsItemList.Add(GameObjectUtility.AddControllerToGameObject<CelebrifyStoryPropItemUICtrl>(m_property5));
		for (int i = 1; i <= m_propsItemList.Count; i++)
		{
			CelebrifyStoryPropItemUICtrl celebrifyStoryPropItemUICtrl = m_propsItemList.get_Item(i - 1);
			if (!(celebrifyStoryPropItemUICtrl == null))
			{
				celebrifyStoryPropItemUICtrl.EventOnAddOneBtnClick += OnAddOneBtnClick;
				celebrifyStoryPropItemUICtrl.EventOnAddTenBtnClick += OnAddTenBtnClick;
				celebrifyStoryPropItemUICtrl.EventOnSubOneBtnClick += OnSubOneBtnClick;
				celebrifyStoryPropItemUICtrl.Init(i);
			}
		}
		m_quitBtn.onClick.AddListener(OnQuitBtnClick);
		m_gameStartBtn.onClick.AddListener(OnGameStartBtnClick);
		m_randomBtn.onClick.AddListener(OnRandomBtnClick);
	}

	public UIProcess CreateShowUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess CreateGameStageUIProcess(CelebrifyStoryGameStage p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_gameStageCtrl, p1 switch
		{
			CelebrifyStoryGameStage.Start => "1", 
			CelebrifyStoryGameStage.Playing => "1to2", 
			CelebrifyStoryGameStage.GameOver => "2to3", 
			_ => "", 
		});
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(HashSet<int> p1, Dictionary<int, int> p2, int p3)
	{
		m_originList = p1;
		m_originsItemPool.Deactive();
		foreach (int origin in m_originList)
		{
			CelebrifyStoryOriginItemUICtrl celebrifyStoryOriginItemUICtrl = m_originsItemPool.Allocate();
			celebrifyStoryOriginItemUICtrl.EventOnOriginSelectBtnClick += OnOriginSelectOneBtnClick;
			celebrifyStoryOriginItemUICtrl.Init();
			celebrifyStoryOriginItemUICtrl.UpdateItem(origin, m_originsIdList.Contains(origin));
			m_originItemDict.set_Item(origin, celebrifyStoryOriginItemUICtrl);
		}
		UpdatePropsItem(p2, p3);
		ConfigDataCelebrifyStoryEntryInfo configDataCelebrifyStoryEntryInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEntryInfo(GameStaticVar.gamePlayer._0024MMD());
		ConfigDataCelebrifyStoryBackGroupPicInfo configDataCelebrifyStoryBackGroupPicInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryBackGroupPicInfo(configDataCelebrifyStoryEntryInfo.BackGroupPicId);
		if (configDataCelebrifyStoryBackGroupPicInfo != null && configDataCelebrifyStoryBackGroupPicInfo.PicturePath.Length > 0)
		{
			m_bgImage.sprite = AssetUtility.GetSprite(configDataCelebrifyStoryBackGroupPicInfo.PicturePath);
		}
		ConfigDataCelebrifyStorySpineGroupInfo configDataCelebrifyStorySpineGroupInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStorySpineGroupInfo(configDataCelebrifyStoryEntryInfo.SpineGroupId);
		int index = new System.Random().Next(configDataCelebrifyStorySpineGroupInfo.SpineIds.Count);
		ConfigDataCelebrifyStorySpineInfo configDataCelebrifyStorySpineInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStorySpineInfo(configDataCelebrifyStorySpineGroupInfo.SpineIds.get_Item(index));
		if (configDataCelebrifyStorySpineInfo != null && configDataCelebrifyStorySpineInfo.SpinePath.Length > 0)
		{
			m_spineImage.sprite = AssetUtility.GetSprite(configDataCelebrifyStorySpineInfo.SpinePath);
		}
	}

	public void UpdatePropsItem(Dictionary<int, int> p1, int p2)
	{
		ConfigDataCelebrifyStoryEntryInfo configDataCelebrifyStoryEntryInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEntryInfo(GameStaticVar.gamePlayer._0024MMD());
		foreach (KeyValuePair<int, int> prop in p1)
		{
			CelebrifyStoryPropItemUICtrl celebrifyStoryPropItemUICtrl = m_propsItemList.get_Item(prop.Key - 1);
			celebrifyStoryPropItemUICtrl.UpdatePropVal(prop.Value);
			int num = int.MaxValue;
			OriginPropMaxInfo originPropMaxInfo = configDataCelebrifyStoryEntryInfo.InitOriginPropMax.Find((OriginPropMaxInfo originPropMaxInfo2) => originPropMaxInfo2.Prop == (CelebrifyStoryOriginPropType)prop.Key);
			if (originPropMaxInfo != null)
			{
				num = originPropMaxInfo.MaxVal;
			}
			if (p2 < 1 || prop.Value + 1 > num)
			{
				celebrifyStoryPropItemUICtrl.SetAddOneBtnState(p1: false);
				celebrifyStoryPropItemUICtrl.SetAddTenBtnState(p1: false);
			}
			else
			{
				celebrifyStoryPropItemUICtrl.SetAddOneBtnState(p1: true);
				celebrifyStoryPropItemUICtrl.SetAddTenBtnState(p1: true);
			}
			if (prop.Value == 0)
			{
				celebrifyStoryPropItemUICtrl.SetSubOneBtnState(p1: false);
			}
			else
			{
				celebrifyStoryPropItemUICtrl.SetSubOneBtnState(p1: true);
			}
		}
		m_pointText.SetTextSafely(p2);
	}

	private void OnQuitBtnClick()
	{
		if (EventOnQuitBtnClick != null)
		{
			EventOnQuitBtnClick();
		}
	}

	private void OnGameStartBtnClick()
	{
		if (EventOnGameStartBtnClick != null)
		{
			EventOnGameStartBtnClick();
		}
	}

	private void OnRandomBtnClick()
	{
		if (EventOnRandomBtnClick != null)
		{
			EventOnRandomBtnClick();
		}
	}

	private void OnAddOneBtnClick(CelebrifyStoryOriginPropType p1)
	{
		if (EventOnAddOneBtnClick != null)
		{
			EventOnAddOneBtnClick(p1);
		}
	}

	private void OnAddTenBtnClick(CelebrifyStoryOriginPropType p1)
	{
		if (EventOnAddTenBtnClick != null)
		{
			EventOnAddTenBtnClick(p1);
		}
	}

	private void OnSubOneBtnClick(CelebrifyStoryOriginPropType p1)
	{
		if (EventOnSubOneBtnClick != null)
		{
			EventOnSubOneBtnClick(p1);
		}
	}

	private void OnOriginSelectOneBtnClick(UIControllerBase p1)
	{
		if (EventOnOriginSelectBtnClick != null)
		{
			EventOnOriginSelectBtnClick(p1);
		}
	}

	public void SetOriginLockState(CelebrifyStoryOriginItemUICtrl p1)
	{
		if (p1 == null || !p1.m_lockState)
		{
			return;
		}
		bool lockState = !p1.m_selectState;
		ConfigDataCelebrifyStoryOriginInfo configDataCelebrifyStoryOriginInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryOriginInfo(p1.m_Id);
		if (configDataCelebrifyStoryOriginInfo == null || configDataCelebrifyStoryOriginInfo.ConflictIds == null || configDataCelebrifyStoryOriginInfo.ConflictIds.Count == 0)
		{
			return;
		}
		foreach (int conflictId in configDataCelebrifyStoryOriginInfo.ConflictIds)
		{
			foreach (KeyValuePair<int, CelebrifyStoryOriginItemUICtrl> item in m_originItemDict)
			{
				if (item.Key != configDataCelebrifyStoryOriginInfo.ID)
				{
					ConfigDataCelebrifyStoryOriginInfo configDataCelebrifyStoryOriginInfo2 = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryOriginInfo(item.Key);
					if (configDataCelebrifyStoryOriginInfo2 != null && configDataCelebrifyStoryOriginInfo2.ConflictIds != null && configDataCelebrifyStoryOriginInfo2.ConflictIds.Count != 0 && configDataCelebrifyStoryOriginInfo2.ConflictIds.Contains(conflictId))
					{
						item.Value.SetLockState(lockState);
					}
				}
			}
		}
	}

	public void SetSelectOriginNum(List<int> p1, int p2)
	{
		m_originNumText.SetTextSafely(string.Format(StringTableId.StringTableId_CelebrifyStoryOriginCount.GetString(), p1.Count, p2));
		foreach (KeyValuePair<int, CelebrifyStoryOriginItemUICtrl> item in m_originItemDict)
		{
			if (!p1.Contains(item.Key) && item.Value.m_selectState)
			{
				item.Value.SetSelectState(p1: false);
			}
		}
	}

	public void SetOriginCtrlOnClick(List<int> p1)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (KeyValuePair<int, CelebrifyStoryOriginItemUICtrl> item in m_originItemDict)
		{
			item.Value.ResetOriginItem();
		}
		foreach (int item2 in p1)
		{
			if (!m_originItemDict.ContainsKey(item2))
			{
				Debug.LogError("SetOriginCtrlOnClick Error OriginId" + item2);
				break;
			}
			m_originItemDict.get_Item(item2).m_selectBtn.onClick.Invoke();
		}
	}
}
