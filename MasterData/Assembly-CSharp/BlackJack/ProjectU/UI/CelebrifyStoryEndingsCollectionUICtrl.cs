using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CelebrifyStoryEndingsCollectionUICtrl : UIControllerBase
{
	private const string ItemPoolName = "Ending";

	private Dictionary<int, int> m_endingTimesDic;

	private Dictionary<int, ConfigDataCelebrifyStoryEndInfo> m_allEndingConfig;

	private List<int> m_endingIdList;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_quitBtn;

	[AutoBind("./Root/NumGroup/ValueText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_completedEndingText;

	[AutoBind("./Root/NumGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_allEndingText;

	[AutoBind("./Root/Prefab/PartRoot1 ", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_endingItemObj;

	[AutoBind("./Root/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollView;

	[AutoBind("./Root/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	public event Action EventOnQuitBtnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_endingItemObj.SetActiveSafely(p2: false);
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_endingItemObj);
		GameObjectUtility.AddControllerToGameObject<CelebrifyStoryEndingsItemUICtrl>(m_endingItemObj);
		m_easyObjectPool.GetPoolInfoByName("Ending").prefab = m_endingItemObj;
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
		m_allEndingConfig = ConfigDataLoader.Instance.GetAllConfigDataCelebrifyStoryEndInfo();
		m_endingIdList = m_allEndingConfig.Keys.ToList();
		m_endingIdList.Sort((int p1, int p2) =>
		{
			ConfigDataCelebrifyStoryEndInfo configDataCelebrifyStoryEndInfo = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEndInfo(p1);
			ConfigDataCelebrifyStoryEndInfo configDataCelebrifyStoryEndInfo2 = ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEndInfo(p2);
			if (configDataCelebrifyStoryEndInfo2 == null || configDataCelebrifyStoryEndInfo == null)
			{
				return 0;
			}
			int num = configDataCelebrifyStoryEndInfo.SortId.CompareTo(configDataCelebrifyStoryEndInfo2.SortId);
			return (num != 0) ? num : configDataCelebrifyStoryEndInfo.ID.CompareTo(configDataCelebrifyStoryEndInfo2.ID);
		});
		m_quitBtn.onClick.AddListener(OnQuitBtnClick);
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (!("Ending" != p1))
		{
			CelebrifyStoryEndingsItemUICtrl component = p2.GetComponent<CelebrifyStoryEndingsItemUICtrl>();
			component.Init();
			component.RegisterItemNeedFillEvent(OnItemNeedFill);
		}
	}

	protected virtual void OnItemNeedFill(UIControllerBase p1)
	{
		CelebrifyStoryEndingsItemUICtrl celebrifyStoryEndingsItemUICtrl = p1 as CelebrifyStoryEndingsItemUICtrl;
		if (!(celebrifyStoryEndingsItemUICtrl == null))
		{
			int itemIndex = celebrifyStoryEndingsItemUICtrl.ItemIndex;
			int key = m_endingIdList.get_Item(itemIndex);
			if (m_endingTimesDic != null && m_endingTimesDic.ContainsKey(key))
			{
				celebrifyStoryEndingsItemUICtrl.UpdateItem(m_allEndingConfig.get_Item(key).ID, m_endingTimesDic.get_Item(key));
			}
			else
			{
				celebrifyStoryEndingsItemUICtrl.UpdateItem(m_allEndingConfig.get_Item(key).ID, 0);
			}
		}
	}

	public UIProcess CreateShowUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(Dictionary<int, int> p1)
	{
		m_endingTimesDic = p1;
		int num = ((m_endingTimesDic != null) ? m_endingTimesDic.Count : 0);
		if (m_endingTimesDic != null)
		{
			foreach (KeyValuePair<int, int> item in m_endingTimesDic)
			{
				if (ConfigDataLoader.Instance.GetConfigDataCelebrifyStoryEndInfo(item.Key) == null)
				{
					num--;
				}
			}
		}
		m_completedEndingText.SetTextSafely(num);
		m_allEndingText.SetTextSafely($"/{m_allEndingConfig.Count}");
		m_scrollView.totalCount = m_allEndingConfig.Count;
		m_scrollView.RefillCells();
	}

	private void OnQuitBtnClick()
	{
		if (EventOnQuitBtnClick != null)
		{
			EventOnQuitBtnClick();
		}
	}
}
