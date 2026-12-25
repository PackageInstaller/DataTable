using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BuddhaUIScoreItem : ScrollItemBaseUIController
{
	private EasyObjectPool m_scrollPool;

	private LayoutElement m_layout;

	private BagItem m_rewardItem;

	private int m_score;

	private int m_dropId;

	public CommonUIStateController m_stateCtrl;

	public CommonUIStateController m_towerStateCtrl;

	public Text m_scoreTxt;

	public Transform m_rewardObj;

	public Image m_rewardIcon;

	public Text m_rewardNumTxt;

	public Transform m_rewardGot;

	public Transform m_lizi;

	public CommonUIStateController m_tweenLizi;

	public static string m_sDecider = "Decider";

	public static string m_spTopOdd = "PartTop1";

	public static string m_spTopEven = "PartTop2";

	public static string m_spPart1 = "Part1";

	public static string m_spPart2 = "Part2";

	public static string m_spPart3 = "Part3";

	public static string m_spPart4 = "Part4";

	public static string m_spPart0 = "Part0";

	public void InitPool(EasyObjectPool p1)
	{
		m_scrollPool = p1;
		Init(this, p2: false);
	}

	public void InitInfo(int p1, BuddhaParameterComp p2)
	{
		int levelMaxScore = p2.m_levelMaxScore;
		string empty = string.Empty;
		m_score = levelMaxScore - ItemIndex;
		if (m_score < 0)
		{
			Debug.Log($"buddha totalcount={levelMaxScore}, ItemIndex={ItemIndex},m_score={m_score}, levelId={p2.m_curLevelInfo.ID}");
		}
		if (m_score != 0)
		{
			if (m_score != levelMaxScore)
			{
				empty = (m_score % 4) switch
				{
					3 => m_spPart2, 
					2 => m_spPart3, 
					1 => m_spPart4, 
					_ => m_spPart1, 
				};
			}
			else
			{
				empty = ((levelMaxScore % 2 == 0) ? m_spTopEven : m_spTopOdd);
			}
		}
		else
		{
			empty = m_spPart0;
		}
		GameObject gameObject = null;
		PoolObject poolObject = ((transform.childCount > 0) ? transform.GetChild(0).GetComponent<PoolObject>() : null);
		if (poolObject != null && poolObject.poolName != empty)
		{
			m_scrollPool.ReturnObjectToPool(transform.GetChild(0).gameObject);
		}
		else if (poolObject != null)
		{
			gameObject = poolObject.gameObject;
		}
		if (null == gameObject)
		{
			gameObject = m_scrollPool.GetObjectFromPool(empty);
			gameObject.transform.SetParent(transform, worldPositionStays: false);
			gameObject.transform.localPosition = Vector3.zero;
			InitChildObject(gameObject);
		}
		LayoutElement component = gameObject.GetComponent<LayoutElement>();
		m_layout = transform.GetComponent<LayoutElement>();
		transform.GetComponent<CanvasGroup>().alpha = 1f;
		LayoutElement layout = m_layout;
		float num = (m_layout.minHeight = BuddhaUIUtil.GetElementHeight(m_scrollPool, empty));
		float num2 = (layout.preferredHeight = num);
		float minHeight = (component.preferredHeight = num2);
		component.minHeight = minHeight;
		if (null != m_scoreTxt)
		{
			m_scoreTxt.text = m_score.ToString();
		}
	}

	public void UpdateState(bool p1, BuddhaParameterComp p2)
	{
		string towerUICommonCtrlState = p2.TowerUICommonCtrlState;
		if (!m_towerStateCtrl.CheckCurrentUIState(towerUICommonCtrlState))
		{
			m_towerStateCtrl.SetToUIStateExtra(towerUICommonCtrlState);
		}
		bool flag = p2.scoreRewardConfig.ContainsKey(m_score);
		int num = (flag ? p2.scoreRewardConfig.get_Item(m_score).Reward : 0);
		if (m_dropId != num)
		{
			m_dropId = num;
			List<BagItem> p3 = null;
			if (m_dropId > 0)
			{
				CommonLogicUtil.ConvertDropIdToBagItemBase(num, out p3);
			}
			m_rewardItem = ((p3 != null && p3.Count > 0) ? p3.get_Item(0) : null);
		}
		m_rewardObj.SetActiveSafely(flag && m_rewardItem != null);
		if (m_rewardItem != null && null != m_rewardIcon && null != m_rewardNumTxt)
		{
			m_rewardIcon.sprite = AssetUtility.GetSprite(m_rewardItem.ItemConfig.ItemIcon);
			m_rewardNumTxt.text = m_rewardItem.m_count.ToString();
		}
		if (null != m_scoreTxt)
		{
			m_scoreTxt.text = m_score.ToString();
		}
		UpdateSelectState(p2);
	}

	public void UpdateSelectState(BuddhaParameterComp p1)
	{
		if (!(null == p1))
		{
			bool flag = p1.scoreRewardConfig.ContainsKey(m_score);
			bool flag2 = p1.selectScore >= m_score && p1.selectScore > 0;
			bool p2 = p1.selectScore > m_score;
			m_stateCtrl.SetToUIStateExtra(flag2 ? "Normal" : "Lock");
			m_lizi.SetActiveSafely(p2);
			if (null != m_rewardGot)
			{
				m_rewardGot.SetActiveSafely(flag && p1.highestDifficultyScore >= m_score);
			}
		}
	}

	public void ShowActiveLIZI(int p1, int p2)
	{
		if (p1 < p2 && m_score == p2 && !(null == m_tweenLizi))
		{
			m_stateCtrl.SetToUIStateExtra("Active");
			m_tweenLizi.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
			{
				m_tweenLizi.SetToUIStateExtra("Close");
			});
		}
	}

	private void InitChildObject(GameObject p1)
	{
		m_stateCtrl = p1.transform.GetComponent<CommonUIStateController>();
		m_towerStateCtrl = p1.transform.Find("TowerImage").GetComponent<CommonUIStateController>();
		Transform transform = p1.transform.Find("LevelText");
		m_scoreTxt = ((null != transform) ? transform.GetComponent<Text>() : null);
		m_rewardObj = p1.transform.Find("RewardItem");
		m_rewardIcon = ((null != m_rewardObj) ? m_rewardObj.Find("IconImage").GetComponent<Image>() : null);
		m_rewardNumTxt = ((null != m_rewardObj) ? m_rewardObj.Find("CountText").GetComponent<Text>() : null);
		m_rewardGot = ((null != m_rewardObj) ? m_rewardObj.Find("Got") : null);
		m_lizi = p1.transform.Find("Lizi");
		Transform transform2 = p1.transform.Find("ActiveEffect");
		m_tweenLizi = ((null != transform2) ? transform2.GetComponent<CommonUIStateController>() : null);
		Button button = ((null != m_rewardObj) ? m_rewardObj.GetComponent<Button>() : null);
		if (null != button)
		{
			button.onClick.RemoveListener(OnRewardBtnClick);
			button.onClick.AddListener(OnRewardBtnClick);
		}
		if (m_stateCtrl != null)
		{
			UIStateDesc uIStateDescByName = m_stateCtrl.GetUIStateDescByName("Active");
			if (uIStateDescByName != null)
			{
				uIStateDescByName.m_enterStateSound = "EFT_FuTuCheng_Active_Effect";
			}
		}
	}

	private void OnRewardBtnClick()
	{
		if (m_rewardItem != null)
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(m_rewardItem.m_type, m_rewardItem.m_itemId, m_rewardObj.gameObject);
		}
	}
}
